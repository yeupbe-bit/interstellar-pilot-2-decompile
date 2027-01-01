// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1068
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class CurrentUnitChanger : MonoBehaviour
    {
        // ---- Methods ----

        // RVA: 0x1F0EB88 Offset: 0x1F0EB88
        public void ChangeUnit(Person player, Unit unit)
        {
            if ((*(0x3B0AB01) & 1) != 0) {
                x0 = this;
                x1 = player;
                x19 = unit;
                x2 = unit;
                x20 = player;
                goto L_1F0EBD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AB01) = 1;
            L_1F0EBD8:
            if (unit == 0) goto L_1F0ED2C;
            if (MEM64(unit + 0x20) == 0) {
                x0 = MEM64(unit + 0x20);
                goto L_1F0ED2C;
            }
            t1 = Pixelfactor.IP.Engine.Sector.get_IsActive(MEM64(unit + 0x20));
            if ((t1 & 1) == 0) goto L_1F0ED10;
            t2 = UnityEngine.Time.get_timeScale();
            if (*(0x3B067FC) != 0) {
                f8 = t2;
                x22 = 0x3b06000;
                goto L_1F0EC1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            f8 = t2;
            x22 = 0x3b06000;
            L_1F0EC1C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1F0ED2C;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                goto L_1F0ED2C;
            }
            t3 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_CurrentScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t3;
                x23 = &slot(typeof(Pixelfactor.IP.UI.UIController));
                goto L_1F0EC64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t3;
            x23 = &slot(typeof(Pixelfactor.IP.UI.UIController));
            L_1F0EC64:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F0EC9C;
            }
            if (x21 == 0) {
                x0 = t4;
                goto L_1F0ED2C;
            }
            if (MEM8(x21 + 0x7C) == 0) {
                x0 = t4;
                goto L_1F0EC9C;
            }
            t5 = System.Nullable<float>.get_Value((x21 + 0x7C));
            f8 = t5;
            L_1F0EC9C:
            if (MEM8(x22 + 0x7FC) != 0) goto L_1F0ECB8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            MEM8(x22 + 0x7FC) = 1;
            L_1F0ECB8:
            if (MEM64(MEM64(MEM64(x23) + 0xB8)) == 0) goto L_1F0ED2C;
            if (MEM64(MEM64(MEM64(MEM64(x23) + 0xB8)) + 0x58) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(x23) + 0xB8)) + 0x58);
                goto L_1F0ED2C;
            }
            Pixelfactor.IP.UI.Screens.ScreenNavigator.RemoveAllInStack(MEM64(MEM64(MEM64(MEM64(x23) + 0xB8)) + 0x58), 0);
            UnityEngine.Time.set_timeScale(0);
            Pixelfactor.IP.Engine.CurrentUnitChanger.ChangeUnitInternal(player, unit);
            UnityEngine.Time.set_timeScale(0); // tail call
            return;
            L_1F0ED10:
            Pixelfactor.IP.Engine.CurrentUnitChanger.ChangeUnitToInactiveSector(0, player, unit); // tail call
            return;
            L_1F0ED2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F0EE74 Offset: 0x1F0EE74
        private void ChangeUnitToInactiveSector(Person player, Unit unit)
        {
            if ((*(0x3B0AB02) & 1) != 0) {
                x0 = this;
                x1 = player;
                x19 = unit;
                x2 = unit;
                x21 = player;
                goto L_1F0EEC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AB02) = 1;
            L_1F0EEC8:
            if (player == 0) goto L_1F0F07C;
            t1 = UnityEngine.Time.get_timeScale();
            if (*(0x3B067FC) != 0) {
                f8 = t1;
                x20 = MEM64(player + 0x80);
                x24 = 0x3b06000;
                goto L_1F0EEFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            f8 = t1;
            x20 = MEM64(player + 0x80);
            x24 = 0x3b06000;
            L_1F0EEFC:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1F0F07C;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                goto L_1F0F07C;
            }
            t2 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_CurrentScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = t2;
                x23 = &slot(typeof(UnityEngine.Object));
                x25 = &slot(typeof(Pixelfactor.IP.UI.UIController));
                goto L_1F0EF44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = t2;
            x23 = &slot(typeof(UnityEngine.Object));
            x25 = &slot(typeof(Pixelfactor.IP.UI.UIController));
            L_1F0EF44:
            t3 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t3 & 1) == 0) goto L_1F0EF7C;
            if (x22 == 0) {
                x0 = t3;
                goto L_1F0F07C;
            }
            if (MEM8(x22 + 0x7C) == 0) goto L_1F0EF7C;
            t4 = System.Nullable<float>.get_Value((x22 + 0x7C));
            f8 = t4;
            L_1F0EF7C:
            UnityEngine.Time.set_timeScale(0);
            if (x20 == 0) goto L_1F0F07C;
            Pixelfactor.IP.Engine.EngineASX.set_ActiveSector(x20, 0);
            if (MEM8(x24 + 0x7FC) != 0) goto L_1F0EFB8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            MEM8(x24 + 0x7FC) = 1;
            L_1F0EFB8:
            if (MEM64(MEM64(MEM64(x25) + 0xB8)) == 0) goto L_1F0F07C;
            if (MEM64(MEM64(MEM64(MEM64(x25) + 0xB8)) + 0x58) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(x25) + 0xB8)) + 0x58);
                goto L_1F0F07C;
            }
            Pixelfactor.IP.UI.Screens.ScreenNavigator.RemoveAllInStack(MEM64(MEM64(MEM64(MEM64(x25) + 0xB8)) + 0x58), 0);
            if (MEM8(x24 + 0x7FC) != 0) goto L_1F0EFF8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            MEM8(x24 + 0x7FC) = 1;
            L_1F0EFF8:
            if (MEM64(MEM64(MEM64(x25) + 0xB8)) == 0) goto L_1F0F07C;
            if (MEM64(MEM64(MEM64(MEM64(x25) + 0xB8)) + 0x60) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(x25) + 0xB8)) + 0x60);
                goto L_1F0F07C;
            }
            Pixelfactor.IP.UI.HudQuickMsg.ClearMessages(MEM64(MEM64(MEM64(MEM64(x25) + 0xB8)) + 0x60));
            Pixelfactor.IP.Engine.CurrentUnitChanger.ChangeUnitInternal(player, unit);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x19 = MEM64(x20 + 0x2C8);
                goto L_1F0F038;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x19 = MEM64(x20 + 0x2C8);
            L_1F0F038:
            t5 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t5 & 1) == 0) goto L_1F0F05C;
            if (MEM64(x20 + 0x2C8) == 0) {
                x0 = MEM64(x20 + 0x2C8);
                goto L_1F0F07C;
            }
            Pixelfactor.IP.Engine.Sector.SeparateOverlappingShips(MEM64(x20 + 0x2C8));
            L_1F0F05C:
            UnityEngine.Time.set_timeScale(0); // tail call
            return;
            L_1F0F07C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F0ED30 Offset: 0x1F0ED30
        private static void ChangeUnitInternal(Person player, Unit unit)
        {
            if ((*(0x3B0AB03) & 1) != 0) {
                x0 = player;
                x1 = unit;
                x19 = player;
                x21 = unit;
                goto L_1F0ED60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0AB03) = 1;
            L_1F0ED60:
            if (*(0x3B067FC) != 0) goto L_1F0ED80;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1F0ED80:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1F0EE70;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60);
                goto L_1F0EE70;
            }
            Pixelfactor.IP.UI.HudQuickMsg.ClearMessages(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60));
            if (player == 0) goto L_1F0EE70;
            if (MEM64(player + 0x80) == 0) goto L_1F0EE70;
            Pixelfactor.IP.Engine.EngineASX.CreateIntroFader(MEM64(player + 0x80));
            if (unit == 0) goto L_1F0EE70;
            if (MEM64(unit + 0xE0) == 0) goto L_1F0EE70;
            if (MEM8(MEM64(unit + 0xE0) + 0xA7) == 0) {
                x20 = MEM64(player + 0x80);
                goto L_1F0EDFC;
            }
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x20 = MEM64(player + 0x80);
                goto L_1F0EDEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x20 = MEM64(player + 0x80);
            L_1F0EDEC:
            t1 = Pixelfactor.IP.UI.Screens.OrdersHelper.IsPilottedByNpc(unit);
            if ((t1 & 1) == 0) goto L_1F0EE10;
            L_1F0EDFC:
            Pixelfactor.IP.Engine.Person.set_CurrentUnit(player, unit);
            goto L_1F0EE24;
            L_1F0EE10:
            if (MEM64(unit + 0x88) == 0) {
                x0 = MEM64(unit + 0x88);
                goto L_1F0EE70;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.set_PilotPerson(MEM64(unit + 0x88), player);
            L_1F0EE24:
            Pixelfactor.IP.Engine.EngineASX.SetUIFromPlayerStatus(x20, 0);
            t2 = Pixelfactor.IP.Engine.EngineASX.get_HudCamera(x20);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F0EE70;
            }
            t3 = UnityEngine.Behaviour.get_isActiveAndEnabled(t2);
            if ((t3 & 1) == 0) goto L_1F0EE64;
            Pixelfactor.IP.Engine.EngineASX.SnapHudCameraToTarget(x20); // tail call
            return;
            L_1F0EE64:
            return;
            L_1F0EE70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F0F080 Offset: 0x1F0F080
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
