// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Hypersleep
// TypeDefIndex: 1779
// ============================================================================
namespace Pixelfactor.IP.Engine.Hypersleep
{
    public static class HypersleepHelper
    {
        // ---- Fields ----
        private static object MessageBox; // 0x0

        // ---- Methods ----

        // RVA: 0x2079D7C Offset: 0x2079D7C
        public static bool ShouldShowHypersleepOption()
        {
            if ((*(0x3B0B74C) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2079DAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0B74C) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2079DAC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_2079DBC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_2079DBC:
            if (*(0x3B067FB) != 0) goto L_2079DDC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2079DDC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_2079DF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_2079DF0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2079E20;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_2079E20;
            }
            t1 = Pixelfactor.IP.Engine.WorldBase.get_Permissions(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            if (t1 == 0) {
                x0 = t1;
                goto L_2079E20;
            }
            return MEM8(t1 + 0x2C);
            L_2079E20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2079E24 Offset: 0x2079E24
        public static bool IsHypersleepAvailable(out string reason)
        {
            if ((*(0x3B0B74D) & 1) != 0) {
                x19 = reason;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2079E9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("ship" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Cannot enter hypersleep when current " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("station" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" is under attack" /* string literal */);
            *(0x3B0B74D) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2079E9C:
            MEM64(reason) = 0;
            IL2CPP_WRITE_BARRIER(reason, 0);
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_2079EBC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_2079EBC:
            if (*(0x3B067FB) != 0) goto L_2079EDC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2079EDC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2079EF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2079EF0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2079FB0;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalRootUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_2079FB0;
            }
            t2 = Pixelfactor.IP.Engine.Unit.IsUnderAttack(t1, 0);
            if ((t2 & 1) == 0) goto L_2079F98;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(" is under attack" /* string literal */);
                x22 = &slot("ship" /* string literal */);
                x23 = &slot("station" /* string literal */);
                x24 = &slot("Cannot enter hypersleep when current " /* string literal */);
                goto L_2079F54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x20 = t1;
            x21 = &slot(" is under attack" /* string literal */);
            x22 = &slot("ship" /* string literal */);
            x23 = &slot("station" /* string literal */);
            x24 = &slot("Cannot enter hypersleep when current " /* string literal */);
            L_2079F54:
            t3 = Pixelfactor.IP.Engine.UnitExtensions.IsShip(x20);
            t4 = System.String.Concat(MEM64(x24), MEM64(((t3 & 1) != 0 ? x22 : x23)), MEM64(x21));
            MEM64(reason) = t4;
            IL2CPP_WRITE_BARRIER(reason, t4);
            x0 = 0;
            goto L_2079F9C;
            L_2079F98:
            x0 = 1;
            L_2079F9C:
            return x0;
            L_2079FB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2079FB4 Offset: 0x2079FB4
        public static void TryEnterHypersleep()
        {
            local_8 = 0;
            t1 = Pixelfactor.IP.Engine.Hypersleep.HypersleepHelper.IsHypersleepAvailable((sp + 8));
            if (*(0x3B067FC) != 0) {
                x19 = t1;
                goto L_2079FEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x19 = t1;
            L_2079FEC:
            if ((x19 & 1) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_207A018;
            }
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_207A048;
            }
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowHypersleepScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58));
            goto L_207A03C;
            L_207A018:
            if (x0 == 0) goto L_207A048;
            Pixelfactor.IP.UI.UIController.ShowMessageBox(x0, 0, 1, 0, 1, 0, 0x202);
            L_207A03C:
            return;
            L_207A048:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x207A04C Offset: 0x207A04C
        public static bool IsHypersleepActive()
        {
            if ((*(0x3B0B74E) & 1) != 0) goto L_207A070;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Hypersleep.HypersleepScreen));
            *(0x3B0B74E) = 1;
            L_207A070:
            if (*(0x3B067FC) != 0) goto L_207A090;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_207A090:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_207A100;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                goto L_207A100;
            }
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_CurrentScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58));
            if (t1 == 0) {
                x0 = t1;
                goto L_207A0F8;
            }
            if (MEM8(MEM64(t1) + 0x12C) >= MEM8(typeof(Pixelfactor.IP.UI.Screens.Hypersleep.HypersleepScreen) + 0x12C)) {
                x10 = MEM8(typeof(Pixelfactor.IP.UI.Screens.Hypersleep.HypersleepScreen) + 0x12C);
                x8 = typeof(Pixelfactor.IP.UI.Screens.Hypersleep.HypersleepScreen);
                x9 = MEM64(t1);
                goto L_207A0E4;
            }
            x0 = 0;
            goto L_207A0F8;
            L_207A0E4:
            x0 = (MEM64((MEM64(x9 + 0xC8) + x10) - 0x8) == x8 ? 1 : 0);
            L_207A0F8:
            return x0;
            L_207A100:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
