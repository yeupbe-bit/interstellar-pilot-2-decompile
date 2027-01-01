// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 294
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class TurretUI : MonoBehaviour
    {
        // ---- Fields ----
        private const float timeBetweenAutoLoadTurret = 1.2;
        public const float BayNameDisplayDuration = 3;
        private static List<ActiveTurret> cache; // 0x0
        private float bayNameExpiryTime; // 0x18
        public Text BayNameLabel; // 0x20
        private ActiveProjectileTurret currentProjectileTurret; // 0x28
        private ActiveTurret currentActiveTurret; // 0x30
        public HudScreen Hud; // 0x38
        private float lastTurretConditionValue; // 0x40
        private float nextAutoLoadTurret; // 0x44
        public Color NotReadyColor; // 0x48
        public Color ReadyColor; // 0x58
        public Button SwitchAmmoButton; // 0x68
        public Slider TurretEnergySlider; // 0x70
        public Slider TurretHealthSlider; // 0x78
        public Text TurretLabel; // 0x80

        // ---- Methods ----

        // RVA: 0x20B63AC Offset: 0x20B63AC
        public ActiveTurret get_CurrentTurret()
        {
            return this.currentActiveTurret;
        }

        // RVA: 0x20B63B4 Offset: 0x20B63B4
        public void set_CurrentTurret(ActiveTurret value)
        {
            if ((*(0x3B0B9CF) & 1) != 0) {
                x1 = value;
                x19 = this;
                x22 = value;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_20B6424;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.ActiveTurret.FiredHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.TurretUI.currentTurret_Fired()));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: Changed turret to: {1}" /* string literal */);
            *(0x3B0B9CF) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_20B6424:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = (this + 0x30);
                x21 = this.currentActiveTurret;
                goto L_20B643C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = (this + 0x30);
            x21 = this.currentActiveTurret;
            L_20B643C:
            t1 = UnityEngine.Object.op_Inequality(x21, value);
            if ((t1 & 1) == 0) goto L_20B65B0;
            MEM64(x20) = value;
            IL2CPP_WRITE_BARRIER(x20, value);
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) {
                x21 = MEM64(x20);
                x24 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_20B647C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            x21 = MEM64(x20);
            x24 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_20B647C:
            t2 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t2 & 1) == 0) goto L_20B64D0;
            t3 = System.String.Format("{0}: Changed turret to: {1}" /* string literal */, this, this.currentActiveTurret);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = t3;
                goto L_20B64BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = t3;
            L_20B64BC:
            Pixelfactor.IP.LogWrapper.Log(x22, this, 2);
            L_20B64D0:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_20B64E0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_20B64E0:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x24 = &slot(methodof(Pixelfactor.IP.UI.TurretUI.currentTurret_Fired()));
                x25 = &slot(typeof(Pixelfactor.IP.Engine.ActiveTurret.FiredHandler));
                goto L_20B6538;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.ActiveTurret.FiredHandler));
            if (x0 == 0) goto L_20B65C4;
            Pixelfactor.IP.Engine.ActiveTurret.FiredHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.TurretUI.currentTurret_Fired()));
            if (x21 == 0) goto L_20B65C4;
            Pixelfactor.IP.Engine.ActiveTurret.remove_Fired(x21, x0);
            x24 = &slot(methodof(Pixelfactor.IP.UI.TurretUI.currentTurret_Fired()));
            x25 = &slot(typeof(Pixelfactor.IP.Engine.ActiveTurret.FiredHandler));
            L_20B6538:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x20);
                goto L_20B654C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x20);
            L_20B654C:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) goto L_20B6598;
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_20B65C4;
            Pixelfactor.IP.Engine.ActiveTurret.FiredHandler.ctor(x0, this, MEM64(x24));
            if (MEM64(x20) == 0) goto L_20B65C4;
            Pixelfactor.IP.Engine.ActiveTurret.add_Fired(MEM64(x20), x0);
            L_20B6598:
            Pixelfactor.IP.UI.TurretUI.OnCurrentTurretChanged(this); // tail call
            return;
            L_20B65B0:
            return;
            L_20B65C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B66A4 Offset: 0x20B66A4
        public void ToggleTurret()
        {
            if ((*(0x3B0B9D0) & 1) != 0) {
                x19 = this;
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_20B6780;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderBy<ActiveTurret, TurretGroups>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ThenBy<ActiveTurret, string>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ActiveTurret, string>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ActiveTurret, TurretGroups>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ActiveTurret>.AddRange()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ActiveTurret>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ActiveTurret>.IndexOf()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ActiveTurret>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ActiveTurret>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.TurretUI));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.TurretUI.<>c.<ToggleTurret>b__19_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.TurretUI.<>c.<ToggleTurret>b__19_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.TurretUI.<>c));
            *(0x3B0B9D0) = 1;
            x24 = &slot(typeof(UnityEngine.Object));
            L_20B6780:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = this.Hud;
                goto L_20B6794;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = this.Hud;
            L_20B6794:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20B6A58;
            if (this.Hud == 0) {
                x0 = this.Hud;
                goto L_20B6B74;
            }
            t2 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this.Hud);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = t2;
                goto L_20B67D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = t2;
            L_20B67D0:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_20B6A58;
            if (this.Hud == 0) {
                x0 = this.Hud;
                goto L_20B6B74;
            }
            t4 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this.Hud);
            if (t4 == 0) {
                x0 = t4;
                goto L_20B6B74;
            }
            if (MEM64(t4 + 0x88) == 0) {
                x0 = t4;
                goto L_20B6B74;
            }
            if (MEM64(MEM64(t4 + 0x88) + 0xB0) == 0) {
                x0 = t4;
                goto L_20B6B74;
            }
            if (MEM64(MEM64(MEM64(t4 + 0x88) + 0xB0) + 0x18) == 0) {
                x0 = t4;
                goto L_20B6B74;
            }
            if (MEM32(MEM64(MEM64(MEM64(t4 + 0x88) + 0xB0) + 0x18) + 0x18) < 1) goto L_20B6A58;
            if (MEM32(typeof(Pixelfactor.IP.UI.TurretUI) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.TurretUI);
                x25 = &slot(typeof(Pixelfactor.IP.UI.TurretUI));
                goto L_20B6838;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.TurretUI));
            x0 = typeof(Pixelfactor.IP.UI.TurretUI);
            x25 = &slot(typeof(Pixelfactor.IP.UI.TurretUI));
            L_20B6838:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_20B6B74;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = 0;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) < 1) {
                x2 = MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18);
                x20 = MEM64(MEM64(x0 + 0xB8));
                goto L_20B6874;
            }
            System.Array.Clear(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10), 0, MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18));
            x20 = MEM64(MEM64(MEM64(x25) + 0xB8));
            L_20B6874:
            if (this.Hud == 0) {
                x0 = this.Hud;
                goto L_20B6B74;
            }
            t5 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this.Hud);
            if (t5 == 0) {
                x0 = t5;
                goto L_20B6B74;
            }
            if (MEM64(t5 + 0x88) == 0) {
                x0 = t5;
                goto L_20B6B74;
            }
            if (MEM64(MEM64(t5 + 0x88) + 0xB0) == 0) {
                x0 = t5;
                goto L_20B6B74;
            }
            if (MEM32(typeof(Pixelfactor.IP.UI.TurretUI.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.TurretUI.<>c);
                x21 = MEM64(MEM64(MEM64(t5 + 0x88) + 0xB0) + 0x18);
                x26 = &slot(typeof(Pixelfactor.IP.UI.TurretUI.<>c));
                goto L_20B68B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.TurretUI.<>c));
            x0 = typeof(Pixelfactor.IP.UI.TurretUI.<>c);
            x21 = MEM64(MEM64(MEM64(t5 + 0x88) + 0xB0) + 0x18);
            x26 = &slot(typeof(Pixelfactor.IP.UI.TurretUI.<>c));
            L_20B68B8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x22 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_20B6920;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x22 = &slot(typeof(System.Func<ActiveTurret, TurretGroups>));
                goto L_20B68DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x26);
            x22 = &slot(typeof(System.Func<ActiveTurret, TurretGroups>));
            L_20B68DC:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_20B6B74;
            System.Func<object, Int32Enum>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.TurretUI.<>c.<ToggleTurret>b__19_0()));
            MEM64(MEM64(MEM64(x26) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x26) + 0xB8) + 0x8), x0);
            x22 = x0;
            L_20B6920:
            t6 = System.Linq.Enumerable.OrderBy<object, Int32Enum>(x21, x22);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x21 = t6;
                x8 = MEM64(x26);
                goto L_20B6954;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x21 = t6;
            x8 = MEM64(x26);
            L_20B6954:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x22 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_20B69C0;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x22 = &slot(typeof(System.Func<ActiveTurret, string>));
                goto L_20B697C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x22 = &slot(typeof(System.Func<ActiveTurret, string>));
            x8 = MEM64(x26);
            L_20B697C:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_20B6B74;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.TurretUI.<>c.<ToggleTurret>b__19_1()));
            MEM64(MEM64(MEM64(x26) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x26) + 0xB8) + 0x10), x0);
            x22 = x0;
            L_20B69C0:
            t7 = System.Linq.Enumerable.ThenBy<object, object>(x21, x22);
            if (x20 == 0) {
                x0 = t7;
                goto L_20B6B74;
            }
            System.Collections.Generic.List<object>.AddRange(x20, t7);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = this.currentActiveTurret;
                goto L_20B6A08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = this.currentActiveTurret;
            L_20B6A08:
            t8 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t8 & 1) == 0) goto L_20B6A78;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_20B6A30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_20B6A30:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_20B6B74;
            }
            t9 = System.Collections.Generic.List<object>.IndexOf(MEM64(MEM64(x0 + 0xB8)), this.currentActiveTurret);
            x20 = (t9 + 1);
            goto L_20B6A7C;
            L_20B6A58:
            Pixelfactor.IP.UI.TurretUI.set_CurrentTurret(this, 0); // tail call
            return;
            L_20B6A78:
            x20 = 0;
            L_20B6A7C:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_20B6A90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_20B6A90:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_20B6B74;
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = (x20 < MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) ? x20 : 0);
                x8 = MEM64(MEM64(x0 + 0xB8));
                goto L_20B6AC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            if (MEM64(MEM64(MEM64(x25) + 0xB8)) == 0) goto L_20B6B74;
            x20 = (x20 < MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) ? x20 : 0);
            x8 = MEM64(MEM64(MEM64(x25) + 0xB8));
            L_20B6AC4:
            t10 = System.Collections.Generic.List<object>.get_Item(x8, x20);
            Pixelfactor.IP.UI.TurretUI.set_CurrentTurret(this, t10);
            if (this.BayNameLabel == 0) {
                x0 = this.BayNameLabel;
                goto L_20B6B74;
            }
            t11 = UnityEngine.Component.get_gameObject(this.BayNameLabel);
            if (t11 == 0) {
                x0 = t11;
                goto L_20B6B74;
            }
            UnityEngine.GameObject.SetActive(t11, 1);
            if (this.currentActiveTurret == 0) goto L_20B6B74;
            if (MEM64(this.currentActiveTurret + 0x70) == 0) goto L_20B6B74;
            if (MEM64(MEM64(this.currentActiveTurret + 0x70) + 0x28) == 0) {
                x0 = MEM64(MEM64(this.currentActiveTurret + 0x70) + 0x28);
                goto L_20B6B74;
            }
            t12 = UnityEngine.Object.get_name(MEM64(MEM64(this.currentActiveTurret + 0x70) + 0x28));
            if (this.BayNameLabel == 0) {
                x0 = t12;
                goto L_20B6B74;
            }
            t13 = INDIRECT_CALL(MEM64(MEM64(this.BayNameLabel) + 0x5E8))(this.BayNameLabel, t12, MEM64(MEM64(this.BayNameLabel) + 0x5F0), x3, x4, x5, x6, x7);
            t14 = UnityEngine.Time.get_time();
            this.bayNameExpiryTime = (t14 + ?);
            return;
            L_20B6B74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B6B78 Offset: 0x20B6B78
        public void UpdateLabels()
        {
            if ((*(0x3B0B9D1) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20B6BE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("{0}x {1}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0} - Empty" /* string literal */);
            *(0x3B0B9D1) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_20B6BE4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.currentActiveTurret;
                goto L_20B6BF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.currentActiveTurret;
            L_20B6BF8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if (this.TurretLabel == 0) {
                x0 = t1;
                goto L_20B6EA4;
            }
            t2 = UnityEngine.Component.get_gameObject(this.TurretLabel);
            if (t2 == 0) {
                x0 = t2;
                goto L_20B6EA4;
            }
            UnityEngine.GameObject.SetActive(t2, (t1 & 1));
            if (this.TurretEnergySlider == 0) {
                x0 = this.TurretEnergySlider;
                goto L_20B6EA4;
            }
            t3 = UnityEngine.Component.get_gameObject(this.TurretEnergySlider);
            if (t3 == 0) {
                x0 = t3;
                goto L_20B6EA4;
            }
            UnityEngine.GameObject.SetActive(t3, (t1 & 1));
            if ((t1 & 1) == 0) goto L_20B6DC8;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.currentProjectileTurret;
                goto L_20B6C68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.currentProjectileTurret;
            L_20B6C68:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_20B6DDC;
            if (this.currentProjectileTurret == 0) {
                x0 = this.currentProjectileTurret;
                goto L_20B6EA4;
            }
            t5 = Pixelfactor.IP.Engine.ActiveProjectileTurret.get_CurProjectileClass(this.currentProjectileTurret);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t5;
                goto L_20B6CA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t5;
            L_20B6CA4:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) goto L_20B6E08;
            if (this.currentProjectileTurret == 0) {
                x0 = this.currentProjectileTurret;
                goto L_20B6EA4;
            }
            t7 = Pixelfactor.IP.Engine.ActiveProjectileTurret.get_CurProjectileClass(this.currentProjectileTurret);
            if (t7 == 0) {
                x0 = t7;
                goto L_20B6EA4;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(t7 + 0x38);
                goto L_20B6CE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(t7 + 0x38);
            L_20B6CE4:
            t8 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t8 & 1) == 0) {
                x20 = this.TurretLabel;
                goto L_20B6E74;
            }
            if (this.currentActiveTurret == 0) {
                x0 = t8;
                goto L_20B6EA4;
            }
            if (this.currentProjectileTurret == 0) {
                x0 = this.currentProjectileTurret;
                goto L_20B6EA4;
            }
            t9 = Pixelfactor.IP.Engine.ActiveProjectileTurret.get_CurProjectileClass(this.currentProjectileTurret);
            if (t9 == 0) {
                x0 = t9;
                goto L_20B6EA4;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x20 = this.TurretLabel;
                x21 = MEM64(this.currentActiveTurret + 0x78);
                x22 = MEM64(t9 + 0x38);
                x23 = &slot(typeof(int));
                goto L_20B6D44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x20 = this.TurretLabel;
            x21 = MEM64(this.currentActiveTurret + 0x78);
            x22 = MEM64(t9 + 0x38);
            x23 = &slot(typeof(int));
            L_20B6D44:
            t10 = Pixelfactor.IP.Engine.UnitExtensions.GetCargoCountOf(x21, x22);
            local_c = t10;
            il2cpp_helper_0xB0EA88(MEM64(x23));
            if (this.currentProjectileTurret == 0) goto L_20B6EA4;
            t11 = Pixelfactor.IP.Engine.ActiveProjectileTurret.get_CurProjectileClass(this.currentProjectileTurret);
            if (t11 == 0) {
                x0 = t11;
                goto L_20B6EA4;
            }
            t12 = UnityEngine.Object.get_name(t11);
            t13 = System.String.Format("{0}x {1}" /* string literal */, x0, t12);
            if (x20 == 0) {
                x0 = t13;
                goto L_20B6EA4;
            }
            t14 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x5E8))(x20, t13, MEM64(MEM64(x20) + 0x5F0), x3, x4, x5, x6, x7);
            L_20B6DC8:
            return;
            L_20B6DDC:
            if (MEM64(x19 + 0x30) == 0) {
                x0 = MEM64(x19 + 0x30);
                goto L_20B6EA4;
            }
            t15 = Pixelfactor.IP.Engine.ActiveTurret.get_TurretClass(MEM64(x19 + 0x30));
            if (t15 == 0) {
                x0 = t15;
                goto L_20B6EA4;
            }
            t16 = INDIRECT_CALL(MEM64(MEM64(t15) + 0x178))(t15, MEM64(MEM64(t15) + 0x180), x2, x3, x4, x5, x6, x7);
            if (MEM64(x19 + 0x80) != 0) {
                x0 = t16;
                x19 = MEM64(x19 + 0x80);
                goto L_20B6E4C;
            }
            x0 = t16;
            goto L_20B6EA4;
            L_20B6E08:
            if (MEM64(x19 + 0x30) == 0) {
                x0 = MEM64(x19 + 0x30);
                goto L_20B6EA4;
            }
            t17 = Pixelfactor.IP.Engine.ActiveTurret.get_TurretClass(MEM64(x19 + 0x30));
            if (t17 == 0) {
                x0 = t17;
                goto L_20B6EA4;
            }
            t18 = INDIRECT_CALL(MEM64(MEM64(t17) + 0x178))(t17, MEM64(MEM64(t17) + 0x180), x2, x3, x4, x5, x6, x7);
            t19 = System.String.Format("{0} - Empty" /* string literal */, t18);
            if (MEM64(x19 + 0x80) == 0) {
                x0 = t19;
                goto L_20B6EA4;
            }
            x0 = t19;
            x19 = MEM64(x19 + 0x80);
            L_20B6E4C:
            x8 = MEM64(x19);
            L_20B6E58:
            goto MEM64(x8 + 0x5E8); // indirect jump / switch
            L_20B6E74:
            if (MEM64(x19 + 0x28) == 0) {
                x0 = MEM64(x19 + 0x28);
                goto L_20B6EA4;
            }
            t20 = Pixelfactor.IP.Engine.ActiveProjectileTurret.get_CurProjectileClass(MEM64(x19 + 0x28));
            if (t20 == 0) {
                x0 = t20;
                goto L_20B6EA4;
            }
            t21 = UnityEngine.Object.get_name(t20);
            if (x20 == 0) {
                x0 = t21;
                goto L_20B6EA4;
            }
            x8 = MEM64(x20);
            goto L_20B6E58;
            L_20B6EA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B6EA8 Offset: 0x20B6EA8
        public void SwitchAmmo()
        {
            if ((*(0x3B0B9D2) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_20B6EDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B9D2) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_20B6EDC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.currentProjectileTurret;
                goto L_20B6EF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.currentProjectileTurret;
            L_20B6EF0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20B6F18;
            if (this.currentProjectileTurret == 0) {
                x0 = this.currentProjectileTurret;
                goto L_20B6F54;
            }
            t2 = Pixelfactor.IP.Engine.ActiveTurret.get_IsFiring(this.currentProjectileTurret);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20B6F24;
            }
            L_20B6F18:
            return;
            L_20B6F24:
            if (this.currentProjectileTurret == 0) goto L_20B6F54;
            if (MEM64(this.currentProjectileTurret + 0x98) == 0) {
                x0 = MEM64(this.currentProjectileTurret + 0x98);
                goto L_20B6F54;
            }
            Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent.TrySelectNextProjectileClass(MEM64(this.currentProjectileTurret + 0x98), 0, 0);
            Pixelfactor.IP.UI.TurretUI.UpdateLabels(this); // tail call
            return;
            L_20B6F54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B6F58 Offset: 0x20B6F58
        public void FireTurret()
        {
            if ((*(0x3B0B9D3) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_20B6FC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.ActiveTractorTurret));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Player firing turret: {0}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Player firing selected weapon" /* string literal */);
            *(0x3B0B9D3) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_20B6FC0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20B6FD0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20B6FD0:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_20B7010;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = &slot(typeof(UnityEngine.Object));
                x22 = &slot("Player firing selected weapon" /* string literal */);
                goto L_20B6FFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = &slot(typeof(UnityEngine.Object));
            x22 = &slot("Player firing selected weapon" /* string literal */);
            L_20B6FFC:
            Pixelfactor.IP.LogWrapper.Log(MEM64(x22), this, 3);
            L_20B7010:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.currentActiveTurret;
                goto L_20B7024;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.currentActiveTurret;
            L_20B7024:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_20B7190;
            if (this.currentActiveTurret == 0) {
                x0 = this.currentActiveTurret;
                goto L_20B71B0;
            }
            t3 = Pixelfactor.IP.Engine.ActiveTurret.get_AutoFire(this.currentActiveTurret);
            if ((t3 & 1) != 0) goto L_20B7190;
            if (this.currentActiveTurret == 0) {
                x0 = this.currentActiveTurret;
                goto L_20B71B0;
            }
            t4 = Pixelfactor.IP.Engine.ActiveTurret.get_IsFiring(this.currentActiveTurret);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20B709C;
            }
            if (this.currentActiveTurret == 0) {
                x0 = this.currentActiveTurret;
                goto L_20B709C;
            }
            if (MEM8(MEM64(this.currentActiveTurret) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.ActiveTractorTurret) + 0x12C)) {
                x0 = this.currentActiveTurret;
                goto L_20B709C;
            }
            if (MEM64((MEM64(MEM64(this.currentActiveTurret) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.ActiveTractorTurret) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.ActiveTractorTurret)) {
                x0 = this.currentActiveTurret;
                goto L_20B71A4;
            }
            x0 = this.currentActiveTurret;
            L_20B709C:
            if (this.Hud == 0) goto L_20B71B0;
            if (this.currentActiveTurret == 0) goto L_20B71B0;
            if (MEM64(this.currentActiveTurret + 0x70) == 0) {
                x0 = MEM64(this.currentActiveTurret + 0x70);
                goto L_20B71B0;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(MEM64(this.currentActiveTurret + 0x70)) + 0x2F8))(MEM64(this.currentActiveTurret + 0x70), MEM64(this.Hud + 0x178), 0, MEM64(MEM64(MEM64(this.currentActiveTurret + 0x70)) + 0x300), x4, x5, x6, x7);
            if ((t5 & 1) == 0) goto L_20B7190;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.Hud + 0x178);
                goto L_20B70E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.Hud + 0x178);
            L_20B70E4:
            t6 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_20B713C;
            }
            if (this.currentActiveTurret == 0) {
                x0 = t6;
                goto L_20B71B0;
            }
            t7 = System.String.Format("Player firing turret: {0}" /* string literal */, MEM64(this.currentActiveTurret + 0x70));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = t7;
                goto L_20B7128;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = t7;
            L_20B7128:
            Pixelfactor.IP.LogWrapper.Log(x21, this, 3);
            L_20B713C:
            if (this.currentActiveTurret == 0) goto L_20B71B0;
            if (MEM64(this.currentActiveTurret + 0x70) == 0) {
                x0 = MEM64(this.currentActiveTurret + 0x70);
                goto L_20B71B0;
            }
            t8 = Pixelfactor.IP.Engine.UnitComponents.TurretComponent.Fire(MEM64(this.currentActiveTurret + 0x70), x20);
            if (this.currentActiveTurret == 0) {
                x0 = t8;
                goto L_20B71B0;
            }
            if (MEM64(this.currentActiveTurret + 0x70) == 0) {
                x0 = MEM64(this.currentActiveTurret + 0x70);
                goto L_20B71B0;
            }
            t9 = Pixelfactor.IP.Engine.UnitComponents.TurretComponent.get_IsMineDropper(MEM64(this.currentActiveTurret + 0x70));
            if ((t9 & 1) == 0) goto L_20B7190;
            if (this.currentActiveTurret == 0) {
                x0 = this.currentActiveTurret;
                goto L_20B71B0;
            }
            t10 = Pixelfactor.IP.Engine.ActiveTurret.get_Sector(this.currentActiveTurret);
            if (t10 == 0) {
                x0 = t10;
                goto L_20B71B0;
            }
            Pixelfactor.IP.Engine.Sector.RegisterMineDeployment(t10);
            L_20B7190:
            Pixelfactor.IP.UI.TurretUI.UpdateLabels(this); // tail call
            return;
            L_20B71A4:
            Pixelfactor.IP.Engine.ActiveTurret.CancelFiring(x0);
            goto L_20B7190;
            L_20B71B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B71B4 Offset: 0x20B71B4
        public void TryFireSelectedTurret()
        {
            if ((*(0x3B0B9D4) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20B71E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B9D4) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_20B71E8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.currentActiveTurret;
                goto L_20B71FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.currentActiveTurret;
            L_20B71FC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20B7294;
            if (this.currentActiveTurret == 0) {
                x0 = this.currentActiveTurret;
                goto L_20B72A0;
            }
            t2 = Pixelfactor.IP.Engine.ActiveTurret.get_TurretClass(this.currentActiveTurret);
            if (t2 == 0) {
                x0 = t2;
                goto L_20B72A0;
            }
            if (MEM8(t2 + 0xF0) == 0) goto L_20B7284;
            if (this.Hud == 0) {
                x0 = t2;
                goto L_20B72A0;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.Hud + 0x178);
                goto L_20B7248;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.Hud + 0x178);
            L_20B7248:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_20B7294;
            if (this.Hud == 0) {
                x0 = t3;
                goto L_20B72A0;
            }
            if (this.currentActiveTurret == 0) {
                x0 = this.currentActiveTurret;
                goto L_20B72A0;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(this.currentActiveTurret) + 0x178))(this.currentActiveTurret, MEM64(this.Hud + 0x178), 0, MEM64(MEM64(this.currentActiveTurret) + 0x180), x4, x5, x6, x7);
            if ((t4 & 1) == 0) goto L_20B7294;
            L_20B7284:
            Pixelfactor.IP.UI.TurretUI.FireTurret(this); // tail call
            return;
            L_20B7294:
            return;
            L_20B72A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B72A4 Offset: 0x20B72A4
        public void Refresh()
        {
            Pixelfactor.IP.UI.TurretUI.UpdateLabels(this);
            Pixelfactor.IP.UI.TurretUI.RefreshAmmoButton(this); // tail call
            return;
        }

        // RVA: 0x20B72C0 Offset: 0x20B72C0
        private void Start()
        {
            Pixelfactor.IP.UI.TurretUI.OnCurrentTurretChanged(this);
            Pixelfactor.IP.UI.TurretUI.ToggleTurret(this); // tail call
            return;
        }

        // RVA: 0x20B72D8 Offset: 0x20B72D8
        private void Update()
        {
            if ((*(0x3B0B9D5) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20B7310;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B9D5) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_20B7310:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.currentActiveTurret;
                goto L_20B7324;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.currentActiveTurret;
            L_20B7324:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20B746C;
            if (this.BayNameLabel == 0) {
                x0 = this.BayNameLabel;
                goto L_20B7480;
            }
            t2 = UnityEngine.Component.get_gameObject(this.BayNameLabel);
            if (t2 == 0) {
                x0 = t2;
                goto L_20B7480;
            }
            t3 = UnityEngine.GameObject.get_activeSelf(t2);
            if ((t3 & 1) == 0) goto L_20B738C;
            t4 = UnityEngine.Time.get_time();
            if (t4 <= this.bayNameExpiryTime) goto L_20B738C;
            if (this.BayNameLabel == 0) {
                x0 = this.BayNameLabel;
                goto L_20B7480;
            }
            t5 = UnityEngine.Component.get_gameObject(this.BayNameLabel);
            if (t5 == 0) {
                x0 = t5;
                goto L_20B7480;
            }
            UnityEngine.GameObject.SetActive(t5, 0);
            L_20B738C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.currentProjectileTurret;
                goto L_20B73A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.currentProjectileTurret;
            L_20B73A0:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) goto L_20B73BC;
            Pixelfactor.IP.UI.TurretUI.UpdateAutoAmmoLoad(this);
            L_20B73BC:
            Pixelfactor.IP.UI.TurretUI.RefreshAmmoButton(this);
            if (this.currentActiveTurret == 0) goto L_20B7480;
            if (MEM64(this.currentActiveTurret + 0x70) == 0) {
                x0 = MEM64(this.currentActiveTurret + 0x70);
                goto L_20B7480;
            }
            t7 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_HealthNormalized(MEM64(this.currentActiveTurret + 0x70));
            if (t7 == this.lastTurretConditionValue) goto L_20B7434;
            this.lastTurretConditionValue = t7;
            if (this.TurretHealthSlider == 0) {
                x0 = this.TurretHealthSlider;
                goto L_20B7480;
            }
            t8 = INDIRECT_CALL(MEM64(MEM64(this.TurretHealthSlider) + 0x428))(this.TurretHealthSlider, MEM64(MEM64(this.TurretHealthSlider) + 0x430), x2, x3, x4, x5, x6, x7);
            if (this.TurretHealthSlider == 0) {
                x0 = this.TurretHealthSlider;
                goto L_20B7480;
            }
            t9 = UnityEngine.Component.get_gameObject(this.TurretHealthSlider);
            if (t9 == 0) {
                x0 = t9;
                goto L_20B7480;
            }
            UnityEngine.GameObject.SetActive(t9, (t7 < 0 ? 1 : 0));
            L_20B7434:
            if (this.currentActiveTurret == 0) {
                x0 = this.currentActiveTurret;
                goto L_20B7480;
            }
            Pixelfactor.IP.Engine.ActiveTurret.get_ChargedEnergyNormalized(this.currentActiveTurret);
            if (this.TurretEnergySlider == 0) goto L_20B7480;
            goto MEM64(MEM64(this.TurretEnergySlider) + 0x428); // indirect jump / switch
            L_20B746C:
            Pixelfactor.IP.UI.TurretUI.ToggleTurret(x19); // tail call
            return;
            L_20B7480:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B7484 Offset: 0x20B7484
        private void UpdateAutoAmmoLoad()
        {
            t1 = UnityEngine.Time.get_time();
            if (t1 <= this.nextAutoLoadTurret) goto L_20B74C0;
            Pixelfactor.IP.UI.TurretUI.AutoLoadTurrets(this);
            t2 = UnityEngine.Time.get_time();
            this.nextAutoLoadTurret = (t2 + *(0x2B42328));
            L_20B74C0:
            return;
        }

        // RVA: 0x20B74C8 Offset: 0x20B74C8
        private void AutoLoadTurrets()
        {
            if ((*(0x3B0B9D6) & 1) != 0) {
                x19 = this;
                goto L_20B7520;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent));
            *(0x3B0B9D6) = 1;
            L_20B7520:
            if (this.Hud == 0) {
                x0 = this.Hud;
                goto L_20B7618;
            }
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this.Hud);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_20B7550;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_20B7550:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_20B761C;
            if (x20 == 0) {
                x0 = t2;
                goto L_20B7618;
            }
            if (MEM64(x20 + 0x88) == 0) {
                x0 = t2;
                goto L_20B7618;
            }
            x21 = 0;
            x24 = &slot(methodof(System.Collections.Generic.List<TurretComponent>.get_Item()));
            x25 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent));
            x8 = MEM64(x20 + 0x88);
            L_20B7584:
            if (MEM64(x8 + 0x178) == 0) {
                x0 = MEM64(x8 + 0x178);
                goto L_20B7618;
            }
            if (x21 >= MEM32(MEM64(x8 + 0x178) + 0x18)) goto L_20B761C;
            t3 = System.Collections.Generic.List<object>.get_Item(MEM64(x8 + 0x178), x21);
            if (t3 == 0) goto L_20B75C0;
            if (MEM8(MEM64(t3) + 0x12C) >= MEM8(MEM64(x25) + 0x12C)) {
                x0 = t3;
                x10 = MEM8(MEM64(x25) + 0x12C);
                x8 = MEM64(x25);
                x9 = MEM64(t3);
                goto L_20B75C8;
            }
            L_20B75C0:
            x22 = 0;
            goto L_20B75DC;
            L_20B75C8:
            x22 = (MEM64((MEM64(x9 + 0xC8) + x10) - 0x8) == x8 ? x0 : 0);
            L_20B75DC:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_20B75EC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_20B75EC:
            t4 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20B760C;
            }
            Pixelfactor.IP.UI.TurretUI.AutoLoadTurret(this, x22);
            L_20B760C:
            if (MEM64(x20 + 0x88) != 0) {
                x21 = (x21 + 1);
                x8 = MEM64(x20 + 0x88);
                goto L_20B7584;
            }
            L_20B7618:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B761C:
            return;
        }

        // RVA: 0x20B7630 Offset: 0x20B7630
        private void AutoLoadTurret(ProjectileTurretComponent p)
        {
            if ((*(0x3B0B9D7) & 1) != 0) {
                x0 = this;
                x1 = p;
                x19 = this;
                x20 = p;
                goto L_20B7670;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ProjectileClass>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B9D7) = 1;
            L_20B7670:
            if (p == 0) goto L_20B7748;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(p + 0x80);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20B7690;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(p + 0x80);
            x22 = &slot(typeof(UnityEngine.Object));
            L_20B7690:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) == 0) goto L_20B7738;
            if (MEM64(p + 0x88) == 0) {
                x0 = t1;
                goto L_20B7748;
            }
            if (MEM64(MEM64(p + 0x88) + 0x108) == 0) {
                x0 = t1;
                goto L_20B7748;
            }
            if (MEM32(MEM64(MEM64(p + 0x88) + 0x108) + 0x18) < 1) goto L_20B7738;
            Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent.TrySelectNextProjectileClass(p, 0, 0);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(p + 0x80);
                goto L_20B76E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(p + 0x80);
            L_20B76E8:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_20B7738;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.currentActiveTurret;
                goto L_20B7710;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.currentActiveTurret;
            L_20B7710:
            t3 = UnityEngine.Object.op_Equality(p, x21);
            if ((t3 & 1) == 0) goto L_20B7738;
            Pixelfactor.IP.UI.TurretUI.UpdateLabels(this); // tail call
            return;
            L_20B7738:
            return;
            L_20B7748:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B774C Offset: 0x20B774C
        private void currentTurret_Fired(ActiveTurret sender)
        {
            Pixelfactor.IP.UI.TurretUI.UpdateLabels(this); // tail call
            return;
        }

        // RVA: 0x20B65C8 Offset: 0x20B65C8
        private void OnCurrentTurretChanged()
        {
            if ((*(0x3B0B9D8) & 1) != 0) {
                x19 = this;
                goto L_20B65F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.ActiveProjectileTurret));
            *(0x3B0B9D8) = 1;
            L_20B65F4:
            if (this.currentActiveTurret == 0) goto L_20B6624;
            if (MEM8(MEM64(this.currentActiveTurret) + 0x12C) >= MEM8(typeof(Pixelfactor.IP.Engine.ActiveProjectileTurret) + 0x12C)) {
                x10 = MEM8(typeof(Pixelfactor.IP.Engine.ActiveProjectileTurret) + 0x12C);
                x11 = MEM64(this.currentActiveTurret);
                x8 = this.currentActiveTurret;
                x9 = typeof(Pixelfactor.IP.Engine.ActiveProjectileTurret);
                goto L_20B6634;
            }
            x10 = MEM8(typeof(Pixelfactor.IP.Engine.ActiveProjectileTurret) + 0x12C);
            x11 = 0;
            x8 = this.currentActiveTurret;
            x9 = typeof(Pixelfactor.IP.Engine.ActiveProjectileTurret);
            goto L_20B6648;
            L_20B6624:
            this.currentProjectileTurret = 0;
            x0 = (this + 0x28);
            x1 = 0;
            goto L_20B667C;
            L_20B6634:
            x11 = (MEM64((MEM64(x11 + 0xC8) + x10) - 0x8) == x9 ? x8 : 0);
            L_20B6648:
            this.currentProjectileTurret = x11;
            if (MEM8(MEM64(x8) + 0x12C) >= x10) {
                x0 = (this + 0x28);
                x11 = MEM64(x8);
                goto L_20B6668;
            }
            x0 = (this + 0x28);
            x1 = 0;
            goto L_20B667C;
            L_20B6668:
            x1 = (MEM64((MEM64(x11 + 0xC8) + x10) - 0x8) == x9 ? x8 : 0);
            L_20B667C:
            IL2CPP_WRITE_BARRIER(x0, x1);
            Pixelfactor.IP.UI.TurretUI.UpdateLabels(this);
            Pixelfactor.IP.UI.TurretUI.RefreshAmmoButton(this);
            this.lastTurretConditionValue = -0x40800000;
            return;
        }

        // RVA: 0x20B72BC Offset: 0x20B72BC
        private void RefreshButtonStates()
        {
            Pixelfactor.IP.UI.TurretUI.RefreshAmmoButton(this); // tail call
            return;
        }

        // RVA: 0x20B7750 Offset: 0x20B7750
        private void RefreshAmmoButton()
        {
            if ((*(0x3B0B9D9) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20B7790;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ProjectileClass>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B9D9) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_20B7790:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.SwitchAmmoButton;
                goto L_20B77A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.SwitchAmmoButton;
            L_20B77A4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20B7860;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.currentProjectileTurret;
                goto L_20B77CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.currentProjectileTurret;
            L_20B77CC:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_20B7818;
            if (this.currentProjectileTurret == 0) {
                x0 = this.currentProjectileTurret;
                goto L_20B786C;
            }
            if (MEM64(this.currentProjectileTurret + 0xA0) == 0) {
                x0 = this.currentProjectileTurret;
                goto L_20B786C;
            }
            if (MEM64(MEM64(this.currentProjectileTurret + 0xA0) + 0x108) == 0) {
                x0 = this.currentProjectileTurret;
                goto L_20B786C;
            }
            if (MEM32(MEM64(MEM64(this.currentProjectileTurret + 0xA0) + 0x108) + 0x18) < 2) goto L_20B7818;
            t3 = Pixelfactor.IP.Engine.ActiveTurret.get_IsFiring(this.currentProjectileTurret);
            x20 = 1;
            x21 = (t3 ^ 1);
            goto L_20B7820;
            L_20B7818:
            x20 = 0;
            x21 = 0;
            L_20B7820:
            if (this.SwitchAmmoButton == 0) {
                x0 = this.SwitchAmmoButton;
                goto L_20B786C;
            }
            t4 = UnityEngine.Component.get_gameObject(this.SwitchAmmoButton);
            if (t4 == 0) {
                x0 = t4;
                goto L_20B786C;
            }
            UnityEngine.GameObject.SetActive(t4, x20);
            if (x20 == 0) goto L_20B7860;
            if (this.SwitchAmmoButton == 0) {
                x0 = this.SwitchAmmoButton;
                goto L_20B786C;
            }
            UnityEngine.UI.Selectable.set_interactable(this.SwitchAmmoButton, (x21 & 1)); // tail call
            return;
            L_20B7860:
            return;
            L_20B786C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B7870 Offset: 0x20B7870
        private bool CanFireCurrentTurret()
        {
            if ((*(0x3B0B9DA) & 1) != 0) {
                x19 = this;
                goto L_20B789C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B9DA) = 1;
            L_20B789C:
            if (this.currentActiveTurret == 0) {
                x0 = this.currentActiveTurret;
                goto L_20B7934;
            }
            t1 = Pixelfactor.IP.Engine.ActiveTurret.get_TurretClass(this.currentActiveTurret);
            if (t1 == 0) {
                x0 = t1;
                goto L_20B7934;
            }
            if (MEM8(t1 + 0xF0) == 0) goto L_20B791C;
            if (this.Hud == 0) {
                x0 = t1;
                goto L_20B7934;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.Hud + 0x178);
                goto L_20B78DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.Hud + 0x178);
            L_20B78DC:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_20B7924;
            if (this.Hud == 0) {
                x0 = t2;
                goto L_20B7934;
            }
            if (this.currentActiveTurret == 0) {
                x0 = this.currentActiveTurret;
                goto L_20B7934;
            }
            goto MEM64(MEM64(this.currentActiveTurret) + 0x178); // indirect jump / switch
            L_20B791C:
            x0 = 1;
            goto L_20B7928;
            L_20B7924:
            x0 = 0;
            L_20B7928:
            return x0;
            L_20B7934:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B7938 Offset: 0x20B7938
        public void .ctor()
        {
            this.lastTurretConditionValue = -0x40800000;
            this.NotReadyColor = *(0x2B42460);
            this.ReadyColor = *(0x2B421B0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x20B7960 Offset: 0x20B7960
        private static void .cctor()
        {
            if ((*(0x3B0B9DB) & 1) != 0) {
                x20 = &slot(typeof(System.Collections.Generic.List<ActiveTurret>));
                goto L_20B79A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ActiveTurret>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ActiveTurret>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.TurretUI));
            *(0x3B0B9DB) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<ActiveTurret>));
            L_20B79A8:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_20B79F4;
            System.Collections.Generic.List<object>.ctor(x0);
            MEM64(MEM64(typeof(Pixelfactor.IP.UI.TurretUI) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.UI.TurretUI) + 0xB8), x0); // tail call
            return;
            L_20B79F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
