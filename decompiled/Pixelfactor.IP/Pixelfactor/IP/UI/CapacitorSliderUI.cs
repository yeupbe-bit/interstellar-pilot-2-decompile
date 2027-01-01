// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 84
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class CapacitorSliderUI : MonoBehaviour
    {
        // ---- Fields ----
        public float AutoHideChargeThreshold; // 0x18
        public HudScreen Hud; // 0x20
        public Slider Slider; // 0x28
        public bool AutoHide; // 0x30

        // ---- Methods ----

        // RVA: 0x1D790F4 Offset: 0x1D790F4
        private void Update()
        {
            if ((*(0x3B09D6E) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1D79138;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09D6E) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1D79138:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1D7914C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1D7914C:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1D79258;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.Hud;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1D79174;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.Hud;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1D79174:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1D79258;
            if (this.Hud == 0) {
                x0 = this.Hud;
                goto L_1D79290;
            }
            t2 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this.Hud);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t2;
                goto L_1D791B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t2;
            L_1D791B0:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1D79258;
            t4 = Pixelfactor.IP.UI.CapacitorSliderUI.ShouldShowCapacitor(this, x20);
            if (this.Slider == 0) {
                x0 = t4;
                goto L_1D79290;
            }
            t5 = UnityEngine.Component.get_gameObject(this.Slider);
            if (t5 == 0) {
                x0 = t5;
                goto L_1D79290;
            }
            UnityEngine.GameObject.SetActive(t5, (t4 & 1));
            if ((t4 & 1) == 0) goto L_1D79258;
            if (x20 == 0) goto L_1D79290;
            if (MEM64(x20 + 0x88) == 0) goto L_1D79290;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(MEM64(x20 + 0x88) + 0xC0);
                goto L_1D7921C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(MEM64(x20 + 0x88) + 0xC0);
            L_1D7921C:
            t6 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                x19 = this.Slider;
                goto L_1D79268;
            }
            if (MEM64(x20 + 0x88) == 0) {
                x0 = t6;
                goto L_1D79290;
            }
            if (MEM64(MEM64(x20 + 0x88) + 0xC0) == 0) {
                x0 = MEM64(MEM64(x20 + 0x88) + 0xC0);
                goto L_1D79290;
            }
            Pixelfactor.IP.Engine.UnitComponents.CapacitorComponent.get_ChargeNormalized(MEM64(MEM64(x20 + 0x88) + 0xC0));
            if (this.Slider == 0) goto L_1D79290;
            x19 = this.Slider;
            x8 = MEM64(this.Slider);
            goto L_1D79274;
            L_1D79258:
            return;
            L_1D79268:
            if (x19 == 0) goto L_1D79290;
            x8 = MEM64(x19);
            L_1D79274:
            goto MEM64(x8 + 0x428); // indirect jump / switch
            L_1D79290:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D79294 Offset: 0x1D79294
        private bool ShouldShowCapacitor(Unit unit)
        {
            if ((*(0x3B09D6F) & 1) != 0) {
                x1 = unit;
                x19 = this;
                x20 = unit;
                goto L_1D792E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B09D6F) = 1;
            L_1D792E0:
            if (this.AutoHide == 0) goto L_1D793D4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1D79300;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1D79300:
            if (*(0x3B067FB) != 0) goto L_1D79320;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1D79320:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1D79334;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1D79334:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1D793F0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_1D793F0;
            }
            t1 = Pixelfactor.IP.Engine.WorldBase.get_Permissions(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            if (t1 == 0) {
                x0 = t1;
                goto L_1D793F0;
            }
            if (MEM8(t1 + 0x2E) == 0) goto L_1D793D4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1D7937C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x21 = &slot(typeof(UnityEngine.Object));
            L_1D7937C:
            t2 = Pixelfactor.IP.Engine.UnitExtensions.GetCapacitor(unit);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t2;
                goto L_1D793A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t2;
            L_1D793A0:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1D793DC;
            if (x20 == 0) {
                x0 = t3;
                goto L_1D793F0;
            }
            t4 = Pixelfactor.IP.Engine.UnitComponents.CapacitorComponent.get_ChargeNormalized(x20);
            x0 = (t4 < 0 ? 1 : 0);
            goto L_1D793E0;
            L_1D793D4:
            x0 = 1;
            goto L_1D793E0;
            L_1D793DC:
            x0 = 0;
            L_1D793E0:
            return x0;
            L_1D793F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D793F4 Offset: 0x1D793F4
        public void .ctor()
        {
            this.AutoHideChargeThreshold = 0x3f66;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
