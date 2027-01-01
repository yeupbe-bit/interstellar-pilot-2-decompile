// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Hud
// TypeDefIndex: 708
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Hud
{
    public class ShipComponentUI : MonoBehaviour
    {
        // ---- Fields ----
        public float PoweredDownFlashInterval; // 0x18
        public float PoweredDownFlashOnInterval; // 0x1C
        public Transform Root; // 0x20
        public ShipComponentUI.ShipComponentUIAutoHideMode AutoHideMode; // 0x28
        public Slider HealthSlider; // 0x30
        public ComponentBase Component; // 0x38
        public Graphic HealthGraphic; // 0x40
        public ComponentDamageFlashController FlashController; // 0x48
        public Graphic PoweredDownGraphic; // 0x50

        // ---- Methods ----

        // RVA: 0x21FDD34 Offset: 0x21FDD34
        private void Awake()
        {
            if ((*(0x3B0C657) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21FDD6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0C657) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21FDD6C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.PoweredDownGraphic;
                goto L_21FDD80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.PoweredDownGraphic;
            L_21FDD80:
            if (*(0x3B07B16) != 0) goto L_21FDDA0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_21FDDA0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21FDDB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21FDDB4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FDE6C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_21FDE6C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xE8) == 0) goto L_21FDE6C;
            if (x20 == 0) goto L_21FDE6C;
            t1 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x2A8))(x20, MEM64(MEM64(x20) + 0x2B0), x2, x3, x4, x5, x6, x7);
            if (this.AutoHideMode == 1) goto L_21FDE30;
            if (this.AutoHideMode != 2) goto L_21FDE5C;
            if (this.HealthSlider == 0) {
                x0 = this.HealthSlider;
                goto L_21FDE6C;
            }
            t2 = UnityEngine.Component.get_gameObject(this.HealthSlider);
            if (t2 == 0) {
                x0 = t2;
                goto L_21FDE6C;
            }
            UnityEngine.GameObject.SetActive(t2, 0);
            if (this.Root != 0) {
                x0 = this.Root;
                goto L_21FDE38;
            }
            x0 = this.Root;
            goto L_21FDE6C;
            L_21FDE30:
            if (this.HealthSlider == 0) {
                x0 = this.HealthSlider;
                goto L_21FDE6C;
            }
            x0 = this.HealthSlider;
            L_21FDE38:
            t3 = UnityEngine.Component.get_gameObject(x0);
            if (t3 == 0) {
                x0 = t3;
                goto L_21FDE6C;
            }
            UnityEngine.GameObject.SetActive(t3, 0); // tail call
            return;
            L_21FDE5C:
            return;
            L_21FDE6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21FDE70 Offset: 0x21FDE70
        public void RefreshVolatile()
        {
            if ((*(0x3B0C658) & 1) != 0) {
                x19 = this;
                goto L_21FDEB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C658) = 1;
            L_21FDEB0:
            if (this.FlashController == 0) {
                x0 = this.FlashController;
                goto L_21FE0B8;
            }
            MEM64(this.FlashController + 0x20) = this.Component;
            IL2CPP_WRITE_BARRIER((this.FlashController + 0x20), this.Component);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.Component;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21FDEE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.Component;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21FDEE0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21FE080;
            t2 = Pixelfactor.IP.UI.Screens.Hud.ShipComponentUI.ShouldShowRoot(this);
            if (this.Root == 0) {
                x0 = t2;
                goto L_21FE0B8;
            }
            t3 = UnityEngine.Component.get_gameObject(this.Root);
            if (t3 == 0) {
                x0 = t3;
                goto L_21FE0B8;
            }
            UnityEngine.GameObject.SetActive(t3, (t2 & 1));
            if ((t2 & 1) == 0) goto L_21FE080;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.HealthSlider;
                goto L_21FDF3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.HealthSlider;
            L_21FDF3C:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_21FE050;
            if (this.Component == 0) {
                x0 = this.Component;
                goto L_21FE0B8;
            }
            t5 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_IsDamaged(this.Component);
            if (this.AutoHideMode == 0) {
                x20 = t5;
                goto L_21FDF8C;
            }
            if (this.HealthSlider == 0) {
                x0 = this.HealthSlider;
                goto L_21FE0B8;
            }
            t6 = UnityEngine.Component.get_gameObject(this.HealthSlider);
            if (t6 == 0) {
                x0 = t6;
                goto L_21FE0B8;
            }
            UnityEngine.GameObject.SetActive(t6, (t5 & 1));
            x20 = t5;
            L_21FDF8C:
            if ((x20 & 1) == 0) goto L_21FE050;
            if (this.Component == 0) {
                x0 = this.Component;
                goto L_21FE0B8;
            }
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_HealthNormalized(this.Component);
            if (this.HealthSlider == 0) goto L_21FE0B8;
            t7 = INDIRECT_CALL(MEM64(MEM64(this.HealthSlider) + 0x428))(this.HealthSlider, MEM64(MEM64(this.HealthSlider) + 0x430), x2, x3, x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = this.HealthGraphic;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21FDFD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = this.HealthGraphic;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21FDFD8:
            if (*(0x3B067FB) != 0) goto L_21FDFF8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21FDFF8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21FE00C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21FE00C:
            if (this.Component == 0) goto L_21FE0B8;
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_HealthNormalized(this.Component);
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21FE0B8;
            t8 = Pixelfactor.IP.Engine.EngineASX.GetHullColor(MEM64(MEM64(x0 + 0xB8) + 0x10), 0);
            if (x20 == 0) {
                x0 = t8;
                goto L_21FE0B8;
            }
            t9 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x2A8))(x20, MEM64(MEM64(x20) + 0x2B0), x2, x3, x4, x5, x6, x7);
            L_21FE050:
            t10 = Pixelfactor.IP.UI.Screens.Hud.ShipComponentUI.ShouldShowPoweredDown(this);
            if ((t10 & 1) == 0) {
                x0 = t10;
                x20 = this.PoweredDownGraphic;
                goto L_21FE094;
            }
            RealTime.get_time();
            t11 = fmodf(f0, this.PoweredDownFlashInterval);
            if (this.PoweredDownGraphic != 0) {
                x20 = this.PoweredDownGraphic;
                goto L_21FE09C;
            }
            x1 = (t11 > this.PoweredDownFlashOnInterval ? 1 : 0);
            goto L_21FE0B8;
            L_21FE080:
            return;
            L_21FE094:
            if (x20 == 0) {
                x1 = 0;
                goto L_21FE0B8;
            }
            L_21FE09C:
            UnityEngine.Behaviour.set_enabled(x20, 0); // tail call
            return;
            L_21FE0B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21FE100 Offset: 0x21FE100
        private bool ShouldShowPoweredDown()
        {
            if (this.Component == 0) {
                x0 = this.Component;
                goto L_21FE140;
            }
            t1 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_CanChangeUserPowered(this.Component);
            if ((t1 & 1) == 0) goto L_21FE134;
            if (this.Component == 0) {
                x0 = t1;
                goto L_21FE140;
            }
            x0 = (MEM8(this.Component + 0x48) == 0 ? 1 : 0);
            goto L_21FE138;
            L_21FE134:
            x0 = 0;
            L_21FE138:
            return x0;
            L_21FE140:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21FE0BC Offset: 0x21FE0BC
        public bool ShouldShowRoot()
        {
            if (this.AutoHideMode != 2) goto L_21FE0E4;
            if (this.Component == 0) {
                x0 = this.Component;
                goto L_21FE0FC;
            }
            t1 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_IsDamaged(this.Component);
            if ((t1 & 1) == 0) {
                x19 = this;
                goto L_21FE0F0;
            }
            L_21FE0E4:
            return 1;
            L_21FE0F0:
            return Pixelfactor.IP.UI.Screens.Hud.ShipComponentUI.ShouldShowPoweredDown(this); // tail call
            L_21FE0FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21FE144 Offset: 0x21FE144
        public void ClearFlashState()
        {
            if (this.FlashController == 0) {
                x0 = this.FlashController;
                goto L_21FE158;
            }
            Pixelfactor.IP.UI.Screens.Hud.ComponentDamageFlashController.ClearState(this.FlashController); // tail call
            return;
            L_21FE158:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21FE15C Offset: 0x21FE15C
        private void Update()
        {
            Pixelfactor.IP.UI.Screens.Hud.ShipComponentUI.RefreshVolatile(this); // tail call
            return;
        }

        // RVA: 0x21FE160 Offset: 0x21FE160
        public void .ctor()
        {
            this.AutoHideMode = 1;
            this.PoweredDownFlashInterval = *(0x2B455C8);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
