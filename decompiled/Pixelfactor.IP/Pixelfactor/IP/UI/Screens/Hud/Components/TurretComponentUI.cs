// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Hud.Components
// TypeDefIndex: 722
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Hud.Components
{
    public class TurretComponentUI : MonoBehaviour
    {
        // ---- Fields ----
        public Slider HealthSlider; // 0x18
        public ComponentBase Component; // 0x20
        public Graphic HealthGraphic; // 0x28
        public ComponentDamageFlashController FlashController; // 0x30
        public Graphic PoweredDownGraphic; // 0x38

        // ---- Methods ----

        // RVA: 0x1E7AABC Offset: 0x1E7AABC
        private void Awake()
        {
            if ((*(0x3B0A4E5) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1E7AAF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0A4E5) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1E7AAF0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = this.PoweredDownGraphic;
                goto L_1E7AB04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = this.PoweredDownGraphic;
            L_1E7AB04:
            if (*(0x3B07B16) != 0) goto L_1E7AB24;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1E7AB24:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1E7AB38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1E7AB38:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1E7AB7C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1E7AB7C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xE8) == 0) goto L_1E7AB7C;
            if (x19 == 0) goto L_1E7AB7C;
            goto MEM64(MEM64(x19) + 0x2A8); // indirect jump / switch
            L_1E7AB7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7AB80 Offset: 0x1E7AB80
        public void RefreshVolatile()
        {
            if ((*(0x3B0A4E6) & 1) != 0) {
                x19 = this;
                goto L_1E7ABC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A4E6) = 1;
            L_1E7ABC0:
            if (this.FlashController == 0) {
                x0 = this.FlashController;
                goto L_1E7AD78;
            }
            MEM64(this.FlashController + 0x20) = this.Component;
            IL2CPP_WRITE_BARRIER((this.FlashController + 0x20), this.Component);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.Component;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E7ABF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.Component;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E7ABF0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E7AD40;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.HealthSlider;
                goto L_1E7AC18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.HealthSlider;
            L_1E7AC18:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1E7AD0C;
            if (this.Component == 0) {
                x0 = this.Component;
                goto L_1E7AD78;
            }
            t3 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_HealthNormalized(this.Component);
            if (this.HealthSlider == 0) {
                x0 = this.HealthSlider;
                goto L_1E7AD78;
            }
            t4 = UnityEngine.Component.get_gameObject(this.HealthSlider);
            if (t4 == 0) {
                x0 = t4;
                goto L_1E7AD78;
            }
            UnityEngine.GameObject.SetActive(t4, (t3 < 0 ? 1 : 0));
            if (t3 >= 0) goto L_1E7AD0C;
            if (this.HealthSlider == 0) {
                x0 = this.HealthSlider;
                goto L_1E7AD78;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(this.HealthSlider) + 0x428))(this.HealthSlider, MEM64(MEM64(this.HealthSlider) + 0x430), x2, x3, x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f8 = t3;
                x20 = this.HealthGraphic;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E7ACA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f8 = t3;
            x20 = this.HealthGraphic;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E7ACA8:
            if (*(0x3B067FB) != 0) goto L_1E7ACC8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E7ACC8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1E7ACDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1E7ACDC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E7AD78;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.GetHullColor(MEM64(MEM64(x0 + 0xB8) + 0x10), 0);
            if (x20 == 0) {
                x0 = t6;
                goto L_1E7AD78;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x2A8))(x20, MEM64(MEM64(x20) + 0x2B0), x2, x3, x4, x5, x6, x7);
            L_1E7AD0C:
            if (this.Component == 0) {
                x0 = this.Component;
                goto L_1E7AD78;
            }
            t8 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_CanChangeUserPowered(this.Component);
            if ((t8 & 1) == 0) {
                x0 = t8;
                x20 = this.PoweredDownGraphic;
                goto L_1E7AD54;
            }
            if (this.Component == 0) {
                x0 = t8;
                goto L_1E7AD78;
            }
            if (this.PoweredDownGraphic != 0) {
                x20 = this.PoweredDownGraphic;
                goto L_1E7AD5C;
            }
            x0 = t8;
            x1 = (MEM8(this.Component + 0x48) == 0 ? 1 : 0);
            goto L_1E7AD78;
            L_1E7AD40:
            return;
            L_1E7AD54:
            if (x20 == 0) {
                x1 = 0;
                goto L_1E7AD78;
            }
            L_1E7AD5C:
            UnityEngine.Behaviour.set_enabled(x20, 0); // tail call
            return;
            L_1E7AD78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7AD7C Offset: 0x1E7AD7C
        public bool ShouldShowHealthSlider(float healthNormalized)
        {
            return (f0 < 0 ? 1 : 0);
        }

        // RVA: 0x1E7AD8C Offset: 0x1E7AD8C
        public void ClearFlashState()
        {
            if (this.FlashController == 0) {
                x0 = this.FlashController;
                goto L_1E7ADA4;
            }
            Pixelfactor.IP.UI.Screens.Hud.ComponentDamageFlashController.ClearState(this.FlashController); // tail call
            return;
            L_1E7ADA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7ADA8 Offset: 0x1E7ADA8
        private void Update()
        {
            Pixelfactor.IP.UI.Screens.Hud.Components.TurretComponentUI.RefreshVolatile(this); // tail call
            return;
        }

        // RVA: 0x1E7ADAC Offset: 0x1E7ADAC
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
