// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Hud.ShipComponents
// TypeDefIndex: 715
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Hud.ShipComponents
{
    public class ShipComponentsController : MonoBehaviour
    {
        // ---- Fields ----
        public TurretGridUI TurretGrid; // 0x18
        public ShipComponentUI PowerGeneratorComponentUI; // 0x20
        public ShipComponentUI CapacitorComponentUI; // 0x28
        public ShipComponentUI EngineComponentUI; // 0x30
        public ShipComponentUI ShieldComponentUI; // 0x38
        public Unit PlayerUnit; // 0x40

        // ---- Methods ----

        // RVA: 0x1E78A84 Offset: 0x1E78A84
        public void OnPlayerUnitChanged()
        {
            if (this.TurretGrid == 0) {
                x0 = this.TurretGrid;
                goto L_1E78AE0;
            }
            Pixelfactor.IP.UI.TurretGridUI.OnPlayerUnitChanged(this.TurretGrid);
            if (this.PowerGeneratorComponentUI == 0) {
                x0 = this.PowerGeneratorComponentUI;
                goto L_1E78AE0;
            }
            Pixelfactor.IP.UI.Screens.Hud.ShipComponentUI.ClearFlashState(this.PowerGeneratorComponentUI);
            if (this.CapacitorComponentUI == 0) {
                x0 = this.CapacitorComponentUI;
                goto L_1E78AE0;
            }
            Pixelfactor.IP.UI.Screens.Hud.ShipComponentUI.ClearFlashState(this.CapacitorComponentUI);
            if (this.EngineComponentUI == 0) {
                x0 = this.EngineComponentUI;
                goto L_1E78AE0;
            }
            Pixelfactor.IP.UI.Screens.Hud.ShipComponentUI.ClearFlashState(this.EngineComponentUI);
            if (this.ShieldComponentUI == 0) {
                x0 = this.ShieldComponentUI;
                goto L_1E78AE0;
            }
            Pixelfactor.IP.UI.Screens.Hud.ShipComponentUI.ClearFlashState(this.ShieldComponentUI); // tail call
            return;
            L_1E78AE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E78AE4 Offset: 0x1E78AE4
        private void Update()
        {
            if ((*(0x3B0A4CF) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E78B18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A4CF) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E78B18:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1E78B2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1E78B2C:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1E78B48;
            Pixelfactor.IP.UI.Screens.Hud.ShipComponents.ShipComponentsController.RefreshVolatile(this); // tail call
            return;
            L_1E78B48:
            return;
        }

        // RVA: 0x1E78B54 Offset: 0x1E78B54
        private void RefreshVolatile()
        {
            if ((*(0x3B0A4D0) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E78B88;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A4D0) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E78B88:
            t1 = Pixelfactor.IP.UI.Screens.Hud.ShipComponents.ShipComponentsController.get_PlayerUnitComponents(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t1;
                goto L_1E78BA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t1;
            L_1E78BA8:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1E78C18;
            if (x20 == 0) {
                x0 = t2;
                goto L_1E78C24;
            }
            if (this.PowerGeneratorComponentUI == 0) {
                x0 = this.PowerGeneratorComponentUI;
                goto L_1E78C24;
            }
            MEM64(this.PowerGeneratorComponentUI + 0x38) = MEM64(x20 + 0x148);
            IL2CPP_WRITE_BARRIER((this.PowerGeneratorComponentUI + 0x38), MEM64(x20 + 0x148));
            if (this.ShieldComponentUI == 0) {
                x0 = this.ShieldComponentUI;
                goto L_1E78C24;
            }
            MEM64(this.ShieldComponentUI + 0x38) = MEM64(x20 + 0x158);
            IL2CPP_WRITE_BARRIER((this.ShieldComponentUI + 0x38), MEM64(x20 + 0x158));
            if (this.EngineComponentUI == 0) {
                x0 = this.EngineComponentUI;
                goto L_1E78C24;
            }
            MEM64(this.EngineComponentUI + 0x38) = MEM64(x20 + 0x100);
            IL2CPP_WRITE_BARRIER((this.EngineComponentUI + 0x38), MEM64(x20 + 0x100));
            if (this.CapacitorComponentUI == 0) {
                x0 = this.CapacitorComponentUI;
                goto L_1E78C24;
            }
            MEM64(this.CapacitorComponentUI + 0x38) = MEM64(x20 + 0xC0);
            IL2CPP_WRITE_BARRIER((this.CapacitorComponentUI + 0x38), MEM64(x20 + 0xC0)); // tail call
            return;
            L_1E78C18:
            return;
            L_1E78C24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E78CA8 Offset: 0x1E78CA8
        public void Refresh()
        {
            if ((*(0x3B0A4D1) & 1) != 0) {
                x19 = this;
                goto L_1E78CD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<TurretComponent>.Refresh()));
            *(0x3B0A4D1) = 1;
            L_1E78CD4:
            if (this.TurretGrid == 0) {
                x0 = this.TurretGrid;
                goto L_1E78CFC;
            }
            Pixelfactor.IP.UI.ScrollList<object>.Refresh(this.TurretGrid);
            Pixelfactor.IP.UI.Screens.Hud.ShipComponents.ShipComponentsController.RefreshVolatile(this); // tail call
            return;
            L_1E78CFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E78C28 Offset: 0x1E78C28
        public UnitComponentHolder get_PlayerUnitComponents()
        {
            if ((*(0x3B0A4D2) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E78C5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A4D2) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E78C5C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.PlayerUnit;
                goto L_1E78C70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.PlayerUnit;
            L_1E78C70:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_1E78C98;
            }
            if (this.PlayerUnit == 0) {
                x0 = 0;
                goto L_1E78CA4;
            }
            x0 = MEM64(this.PlayerUnit + 0x88);
            L_1E78C98:
            return x0;
            L_1E78CA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E78D00 Offset: 0x1E78D00
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
