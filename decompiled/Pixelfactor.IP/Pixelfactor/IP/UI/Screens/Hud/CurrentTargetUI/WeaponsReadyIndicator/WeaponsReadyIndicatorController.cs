// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Hud.CurrentTargetUI.WeaponsReadyIndicator
// TypeDefIndex: 719
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Hud.CurrentTargetUI.WeaponsReadyIndicator
{
    public class WeaponsReadyIndicatorController : MonoBehaviour
    {
        // ---- Fields ----
        private WeaponsReadyIndicatorItem[] pool; // 0x18
        private UnitComponentHolder oldShip; // 0x20
        private List<TurretComponent> turrets; // 0x28
        private float lastTimeRefreshedTurrets; // 0x30

        // ---- Methods ----

        // RVA: 0x1E79B2C Offset: 0x1E79B2C
        private void Awake()
        {
            if ((*(0x3B0A4DB) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<WeaponsReadyIndicatorItem>()));
                goto L_1E79B60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<WeaponsReadyIndicatorItem>()));
            *(0x3B0A4DB) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<WeaponsReadyIndicatorItem>()));
            L_1E79B60:
            t1 = UnityEngine.Component.GetComponentsInChildren<object>(this);
            this.pool = t1;
            IL2CPP_WRITE_BARRIER((this + 0x18), t1);
            if (MEM64((this + 0x18)) == 0) goto L_1E79BDC;
            if (MEM32(MEM64((this + 0x18)) + 0x18) < 1) goto L_1E79BD0;
            x19 = MEM64((this + 0x18));
            x20 = 0;
            x8 = MEM32(MEM64((this + 0x18)) + 0x18);
            L_1E79B94:
            if (x20 >= x8) goto L_1E79BE0;
            if (MEM64((x19 + x20) + 0x20) == 0) {
                x0 = MEM64((x19 + x20) + 0x20);
                goto L_1E79BDC;
            }
            t2 = UnityEngine.Component.get_gameObject(MEM64((x19 + x20) + 0x20));
            if (t2 == 0) {
                x0 = t2;
                goto L_1E79BDC;
            }
            UnityEngine.GameObject.SetActive(t2, 0);
            if ((x20 + 1) < MEM32(x19 + 0x18)) {
                x20 = (x20 + 1);
                x8 = MEM32(x19 + 0x18);
                goto L_1E79B94;
            }
            L_1E79BD0:
            return;
            L_1E79BDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E79BE0:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1E79BE4 Offset: 0x1E79BE4
        private bool ShouldShowIndicator(TurretComponent turretComponent)
        {
            if ((*(0x3B0A4DC) & 1) != 0) {
                x0 = this;
                x1 = turretComponent;
                x19 = turretComponent;
                goto L_1E79C1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.LaserTurretComponent));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent));
            *(0x3B0A4DC) = 1;
            L_1E79C1C:
            if (turretComponent == 0) goto L_1E79C84;
            if (MEM8(MEM64(turretComponent) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.LaserTurretComponent) + 0x12C)) {
                x8 = MEM64(turretComponent);
                x9 = MEM8(MEM64(turretComponent) + 0x12C);
                goto L_1E79C54;
            }
            if (MEM64((MEM64(MEM64(turretComponent) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.LaserTurretComponent) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.UnitComponents.LaserTurretComponent)) goto L_1E79C94;
            x8 = MEM64(turretComponent);
            x9 = MEM8(MEM64(turretComponent) + 0x12C);
            L_1E79C54:
            if (x9 < MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent) + 0x12C)) goto L_1E79C84;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent)) {
                x8 = (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent) ? turretComponent : 0);
                goto L_1E79C9C;
            }
            L_1E79C84:
            x0 = 0;
            L_1E79C88:
            return x0;
            L_1E79C94:
            x0 = 1;
            goto L_1E79C88;
            L_1E79C9C:
            if (x8 == 0) goto L_1E79CC4;
            if (MEM64(x8 + 0x88) == 0) goto L_1E79CC4;
            x0 = ((MEM32(MEM64(x8 + 0x88) + 0x110) == 3 ? 1 : 0) | (MEM32(MEM64(x8 + 0x88) + 0x110) == 0 ? 1 : 0));
            goto L_1E79C88;
            L_1E79CC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E79CC8 Offset: 0x1E79CC8
        public void Refresh(UnitComponentHolder ship)
        {
            if ((*(0x3B0A4DD) & 1) != 0) {
                x1 = ship;
                x19 = this;
                x20 = ship;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1E79D1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A4DD) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1E79D1C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.oldShip;
                goto L_1E79D30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.oldShip;
            L_1E79D30:
            t1 = UnityEngine.Object.op_Inequality(ship, x21);
            if ((t1 & 1) != 0) goto L_1E79D60;
            t2 = UnityEngine.Time.get_time();
            if (t2 <= (this.lastTimeRefreshedTurrets + ?)) goto L_1E79D78;
            L_1E79D60:
            t3 = UnityEngine.Time.get_time();
            this.lastTimeRefreshedTurrets = t3;
            Pixelfactor.IP.UI.Screens.Hud.CurrentTargetUI.WeaponsReadyIndicator.WeaponsReadyIndicatorController.RecacheShipTurrets(this, ship);
            L_1E79D78:
            if (this.turrets == 0) {
                x0 = this.turrets;
                goto L_1E79E04;
            }
            x0 = this.turrets;
            x20 = 0;
            x23 = &slot(methodof(System.Collections.Generic.List<TurretComponent>.get_Item()));
            L_1E79D8C:
            if (x20 >= MEM64(x0 + 0x18)) goto L_1E79E08;
            t4 = System.Collections.Generic.List<object>.get_Item(x0, x20);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t4;
                goto L_1E79DBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t4;
            L_1E79DBC:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) goto L_1E79DF8;
            if (this.pool == 0) {
                x0 = t5;
                goto L_1E79E04;
            }
            if (x20 >= MEM32(this.pool + 0x18)) {
                x0 = t5;
                goto L_1E79E18;
            }
            if (MEM64((this.pool + x20) + 0x20) == 0) {
                x0 = MEM64((this.pool + x20) + 0x20);
                goto L_1E79E04;
            }
            Pixelfactor.IP.UI.Screens.Hud.CurrentTargetUI.WeaponsReadyIndicator.WeaponsReadyIndicatorItem.Refresh(MEM64((this.pool + x20) + 0x20), x21);
            L_1E79DF8:
            if (this.turrets != 0) {
                x0 = this.turrets;
                x20 = (x20 + 1);
                goto L_1E79D8C;
            }
            x0 = this.turrets;
            L_1E79E04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E79E08:
            return;
            L_1E79E18:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1E79E1C Offset: 0x1E79E1C
        private void RecacheShipTurrets(UnitComponentHolder ship)
        {
            if ((*(0x3B0A4DE) & 1) != 0) {
                x0 = this;
                x1 = ship;
                x19 = this;
                x20 = ship;
                goto L_1E79ED0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderBy<TurretComponent, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<TurretComponent, int>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<TurretComponent>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<TurretComponent>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Hud.CurrentTargetUI.WeaponsReadyIndicator.WeaponsReadyIndicatorController.<>c.<RecacheShipTurrets>b__7_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Hud.CurrentTargetUI.WeaponsReadyIndicator.WeaponsReadyIndicatorController.<>c));
            *(0x3B0A4DE) = 1;
            L_1E79ED0:
            if (this.turrets == 0) goto L_1E7A2A8;
            MEM32(this.turrets + 0x18) = 0;
            MEM32(this.turrets + 0x1C) = (MEM32(this.turrets + 0x1C) + 1);
            if (MEM32(this.turrets + 0x18) < 1) {
                x2 = MEM32(this.turrets + 0x18);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E79F04;
            }
            System.Array.Clear(MEM64(this.turrets + 0x10), 0, MEM32(this.turrets + 0x18));
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E79F04:
            this.oldShip = ship;
            IL2CPP_WRITE_BARRIER((this + 0x20), ship);
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1E79F24;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1E79F24:
            t1 = UnityEngine.Object.op_Inequality(ship, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1E7A02C;
            }
            if (ship == 0) {
                x0 = t1;
                goto L_1E7A2A8;
            }
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Hud.CurrentTargetUI.WeaponsReadyIndicator.WeaponsReadyIndicatorController.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.Hud.CurrentTargetUI.WeaponsReadyIndicator.WeaponsReadyIndicatorController.<>c);
                x20 = MEM64(ship + 0x178);
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Hud.CurrentTargetUI.WeaponsReadyIndicator.WeaponsReadyIndicatorController.<>c));
                goto L_1E79F5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Hud.CurrentTargetUI.WeaponsReadyIndicator.WeaponsReadyIndicatorController.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.Hud.CurrentTargetUI.WeaponsReadyIndicator.WeaponsReadyIndicatorController.<>c);
            x20 = MEM64(ship + 0x178);
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Hud.CurrentTargetUI.WeaponsReadyIndicator.WeaponsReadyIndicatorController.<>c));
            L_1E79F5C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1E79FC4;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<TurretComponent, int>));
                goto L_1E79F80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<TurretComponent, int>));
            L_1E79F80:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E7A2A8;
            System.Func<object, int>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Hud.CurrentTargetUI.WeaponsReadyIndicator.WeaponsReadyIndicatorController.<>c.<RecacheShipTurrets>b__7_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_1E79FC4:
            t2 = System.Linq.Enumerable.OrderBy<object, int>(x20, x21);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E7A2A8;
            }
            if (MEM16(MEM64(t2) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<TurretComponent>);
                x20 = t2;
                goto L_1E7A01C;
            }
            x0 = t2;
            x1 = typeof(System.Collections.Generic.IEnumerable<TurretComponent>);
            x10 = (MEM64(MEM64(t2) + 0xB0) + 8);
            x20 = t2;
            x8 = MEM64(t2);
            x9 = MEM16(MEM64(t2) + 0x12A);
            L_1E7A004:
            if (MEM64(x10 - 0x8) == x1) goto L_1E7A034;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1E7A004;
            }
            L_1E7A01C:
            il2cpp_helper_0xB00148(x20);
            goto L_1E7A040;
            L_1E7A02C:
            x23 = 0;
            goto L_1E7A258;
            L_1E7A034:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1E7A040:
            t3 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t3 == 0) {
                x0 = t3;
                x20 = t3;
                x24 = &slot(typeof(System.IDisposable));
                goto L_1E7A2E4;
            }
            x0 = t3;
            x20 = t3;
            x22 = &slot(typeof(System.Collections.IEnumerator));
            x23 = 0;
            x24 = &slot(typeof(System.IDisposable));
            x25 = &slot(typeof(System.Collections.Generic.IEnumerator<TurretComponent>));
            x26 = &slot(methodof(System.Collections.Generic.List<TurretComponent>.Add()));
            L_1E7A078:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1E7A0A8;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1E7A090:
            if (MEM64(x10 - 0x8) == x1) goto L_1E7A0B8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1E7A090;
            }
            L_1E7A0A8:
            il2cpp_helper_0xB00148(x20);
            goto L_1E7A0C4;
            L_1E7A0B8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1E7A0C4:
            t4 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1E7A1F4;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_1E7A104;
            }
            x0 = t4;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1E7A0EC:
            if (MEM64(x10 - 0x8) == x1) goto L_1E7A114;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1E7A0EC;
            }
            L_1E7A104:
            il2cpp_helper_0xB00148(x20);
            goto L_1E7A120;
            L_1E7A114:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1E7A120:
            t5 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            t6 = Pixelfactor.IP.UI.Screens.Hud.CurrentTargetUI.WeaponsReadyIndicator.WeaponsReadyIndicatorController.ShouldShowIndicator(t5, t5);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1E7A078;
            }
            if (this.pool == 0) {
                x0 = t6;
                x21 = t5;
                goto L_1E7A2C8;
            }
            if (x23 >= MEM32(this.pool + 0x18)) {
                x0 = t6;
                goto L_1E7A078;
            }
            if (this.turrets == 0) {
                x0 = this.turrets;
                x21 = t5;
                goto L_1E7A2CC;
            }
            MEM32(this.turrets + 0x1C) = (MEM32(this.turrets + 0x1C) + 1);
            if (MEM64(this.turrets + 0x10) == 0) {
                x0 = this.turrets;
                x21 = t5;
                goto L_1E7A2D0;
            }
            if (MEM64(this.turrets + 0x18) >= MEM32(MEM64(this.turrets + 0x10) + 0x18)) {
                x0 = this.turrets;
                x21 = t5;
                x9 = MEM64(x26);
                goto L_1E7A1A0;
            }
            MEM32(this.turrets + 0x18) = (MEM64(this.turrets + 0x18) + 1);
            MEM64((MEM64(this.turrets + 0x10) + MEM64(this.turrets + 0x18)) + 0x20) = t5;
            IL2CPP_WRITE_BARRIER(((MEM64(this.turrets + 0x10) + MEM64(this.turrets + 0x18)) + 0x20), t5);
            x21 = t5;
            goto L_1E7A1B4;
            L_1E7A1A0:
            System.Collections.Generic.List<object>.AddWithResize(x0, x21);
            L_1E7A1B4:
            if (this.pool == 0) goto L_1E7A2D4;
            if (x23 >= MEM32(this.pool + 0x18)) goto L_1E7A2D8;
            if (MEM64((this.pool + x23) + 0x20) == 0) {
                x0 = MEM64((this.pool + x23) + 0x20);
                goto L_1E7A2DC;
            }
            t7 = UnityEngine.Component.get_gameObject(MEM64((this.pool + x23) + 0x20));
            if (t7 == 0) {
                x0 = t7;
                goto L_1E7A2E0;
            }
            UnityEngine.GameObject.SetActive(t7, 1);
            x23 = (x23 + 1);
            goto L_1E7A078;
            L_1E7A1F4:
            x21 = 0;
            L_1E7A1F8:
            if (x20 == 0) goto L_1E7A254;
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_1E7A22C;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1E7A214:
            if (MEM64(x10 - 0x8) == x1) goto L_1E7A23C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1E7A214;
            }
            L_1E7A22C:
            il2cpp_helper_0xB00148(x20);
            goto L_1E7A248;
            L_1E7A23C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1E7A248:
            t8 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t8;
            L_1E7A254:
            if (x21 != 0) goto L_1E7A2E8;
            L_1E7A258:
            if (this.pool == 0) goto L_1E7A2A8;
            x20 = (((x23 & 0xFFFFFFFF) << 3) + 0x20);
            x8 = this.pool;
            L_1E7A268:
            if (x23 >= MEM32(x8 + 0x18)) goto L_1E7A2AC;
            if (x23 >= MEM32(x8 + 0x18)) goto L_1E7A2C4;
            if (MEM64(x8[x20]) == 0) {
                x0 = MEM64(x8[x20]);
                goto L_1E7A2A8;
            }
            t9 = UnityEngine.Component.get_gameObject(MEM64(x8[x20]));
            if (t9 == 0) {
                x0 = t9;
                goto L_1E7A2A8;
            }
            UnityEngine.GameObject.SetActive(t9, 0);
            if (this.pool != 0) {
                x20 = (x20 + 8);
                x23 = (x23 + 1);
                x8 = this.pool;
                goto L_1E7A268;
            }
            L_1E7A2A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E7A2AC:
            return;
            L_1E7A2C4:
            il2cpp_helper_0xB0EBC8(x0);
            L_1E7A2C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E7A2CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E7A2D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E7A2D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E7A2D8:
            il2cpp_helper_0xB0EBC8(x0);
            L_1E7A2DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E7A2E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E7A2E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E7A2E8:
            il2cpp_helper_0xAF5570(x21);
            x22 = x0;
            x23 = 0;
            goto L_1E7A324;
            L_1E7A324:
            if (x1 != 1) goto L_1E7A340;
            t10 = __cxa_begin_catch(x22);
            t11 = __cxa_end_catch(t10);
            x0 = t11;
            x21 = MEM64(t10);
            goto L_1E7A1F8;
            L_1E7A340:
            if (x20 == 0) {
                x21 = 0;
                goto L_1E7A3A0;
            }
            x21 = 0;
            L_1E7A348:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_1E7A378;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1E7A360:
            if (MEM64(x10 - 0x8) == x1) goto L_1E7A388;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1E7A360;
            }
            L_1E7A378:
            il2cpp_helper_0xB00148(x20);
            goto L_1E7A394;
            L_1E7A388:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1E7A394:
            t12 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1E7A3A0:
            if (x21 != 0) goto L_1E7A3AC;
            _Unwind_Resume(x22);
            L_1E7A3AC:
            il2cpp_helper_0xAF5570(x21);
            if (x20 != 0) {
                x22 = x0;
                goto L_1E7A348;
            }
            x22 = x0;
            goto L_1E7A3A0;
        }

        // RVA: 0x1E7A528 Offset: 0x1E7A528
        public void .ctor()
        {
            if ((*(0x3B0A4DF) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<TurretComponent>));
                goto L_1E7A568;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<TurretComponent>));
            *(0x3B0A4DF) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<TurretComponent>));
            L_1E7A568:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E7A5B0;
            System.Collections.Generic.List<object>.ctor(x0, 0x10);
            this.turrets = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1E7A5B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
