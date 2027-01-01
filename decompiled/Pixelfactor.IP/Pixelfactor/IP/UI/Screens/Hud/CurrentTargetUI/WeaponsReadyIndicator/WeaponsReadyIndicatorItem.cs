// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Hud.CurrentTargetUI.WeaponsReadyIndicator
// TypeDefIndex: 720
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Hud.CurrentTargetUI.WeaponsReadyIndicator
{
    public class WeaponsReadyIndicatorItem : MonoBehaviour
    {
        // ---- Fields ----
        public Image ReadySprite; // 0x18
        public float Alpha; // 0x20

        // ---- Methods ----

        // RVA: 0x1E7A3C4 Offset: 0x1E7A3C4
        public void Refresh(TurretComponent turretComponent)
        {
            if ((*(0x3B0A4E1) & 1) != 0) {
                x1 = turretComponent;
                x19 = this;
                x20 = turretComponent;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E7A40C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A4E1) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E7A40C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1E7A41C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1E7A41C:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_1E7A43C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_1E7A43C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1E7A450;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1E7A450:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1E7A524;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480);
                goto L_1E7A478;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480);
            L_1E7A478:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1E7A514;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1E7A49C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1E7A49C:
            if (MEM8(x23 + 0x7FB) != 0) goto L_1E7A4B8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_1E7A4B8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1E7A4CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1E7A4CC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1E7A524;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_1E7A524;
            Pixelfactor.IP.UI.Screens.Hud.CurrentTargetUI.WeaponsReadyIndicator.WeaponsReadyIndicatorItem.GetColor(x0, turretComponent, MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178));
            if (this.ReadySprite == 0) {
                x0 = this.ReadySprite;
                goto L_1E7A524;
            }
            goto MEM64(MEM64(this.ReadySprite) + 0x2A8); // indirect jump / switch
            L_1E7A514:
            return;
            L_1E7A524:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7A64C Offset: 0x1E7A64C
        private Color GetColor(TurretComponent turretComponent, Unit currentTarget)
        {
            if ((*(0x3B0A4E2) & 1) != 0) {
                x0 = this;
                x1 = turretComponent;
                x19 = currentTarget;
                x2 = currentTarget;
                x20 = turretComponent;
                goto L_1E7A67C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0A4E2) = 1;
            L_1E7A67C:
            if (turretComponent == 0) goto L_1E7A804;
            t1 = Pixelfactor.IP.Engine.UnitComponents.TurretComponent.get_AutoFireActive(turretComponent);
            if ((t1 & 1) == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1E7A734;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(turretComponent) + 0x2F8))(turretComponent, currentTarget, 0, MEM64(MEM64(turretComponent) + 0x300), x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = t2;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x9 = MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0);
                goto L_1E7A6CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = t2;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1E7A6CC:
            if (*(0x3B07B16) != 0) goto L_1E7A6EC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1E7A6EC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1E7A700;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1E7A700:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1E7A804;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1E7A804;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xE8) == 0) goto L_1E7A804;
            if ((x19 & 1) == 0) {
                x11 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xE8);
                x8 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268);
                goto L_1E7A7C4;
            }
            x10 = (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xE8) + 0x78);
            x11 = (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xE8) + 0x7c);
            x8 = (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xE8) + 0x70);
            x9 = (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xE8) + 0x74);
            goto L_1E7A7E8;
            L_1E7A734:
            t3 = Pixelfactor.IP.UI.TurretGridUI.CanFireTurret(x20, x19);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t3;
                x9 = MEM32(MEM64(x21) + 0xE0);
                goto L_1E7A75C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t3;
            L_1E7A75C:
            if (*(0x3B07B16) != 0) goto L_1E7A77C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1E7A77C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1E7A790;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1E7A790:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1E7A804;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1E7A804;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xE8) == 0) goto L_1E7A804;
            if ((x19 & 1) == 0) {
                x11 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xE8);
                x8 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268);
                goto L_1E7A7D8;
            }
            x10 = (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xE8) + 0x58);
            x11 = (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xE8) + 0x5c);
            x8 = (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xE8) + 0x50);
            x9 = (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xE8) + 0x54);
            goto L_1E7A7E8;
            L_1E7A7C4:
            x10 = (x11 + 0x88);
            x11 = (x11 + 0x8c);
            x8 = (x11 + 0x80);
            x9 = (x11 + 0x84);
            goto L_1E7A7E8;
            L_1E7A7D8:
            x10 = (x11 + 0x68);
            x11 = (x11 + 0x6c);
            x8 = (x11 + 0x60);
            x9 = (x11 + 0x64);
            L_1E7A7E8:
            return x0;
            L_1E7A804:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7A808 Offset: 0x1E7A808
        private void SetColor(Color c)
        {
            if (this.ReadySprite == 0) {
                x0 = this.ReadySprite;
                x1 = c;
                goto L_1E7A830;
            }
            goto MEM64(MEM64(this.ReadySprite) + 0x2A8); // indirect jump / switch
            L_1E7A830:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7A834 Offset: 0x1E7A834
        public void .ctor()
        {
            this.Alpha = 0x3f59;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
