// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Test
// TypeDefIndex: 451
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Test
{
    public static class GodModeUtils
    {
        // ---- Methods ----

        // RVA: 0x219ED48 Offset: 0x219ED48
        public static void OnGodModeActionExecuted()
        {
            if ((*(0x3B0C26B) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_219ED78;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C26B) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_219ED78:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_219ED88;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_219ED88:
            if (*(0x3B067FB) != 0) goto L_219EDA8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_219EDA8:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_219EDBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_219EDBC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_219EDE4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) goto L_219EDE4;
            MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x5E) = 1;
            return;
            L_219EDE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x219B41C Offset: 0x219B41C
        public static void TryResetPauseState()
        {
            if ((*(0x3B0C26C) & 1) != 0) goto L_219B45C;
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigator.IsScreenOfTypeInNavigationStack<GodModeScreen>()));
            *(0x3B0C26C) = 1;
            L_219B45C:
            local_8 = 0;
            UnityEngine.Time.get_timeScale();
            if (*(0x3B067FC) != 0) goto L_219B488;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_219B488:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_219B504;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                goto L_219B504;
            }
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigator.IsScreenOfTypeInNavigationStack<object>(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), (sp + 8));
            if ((t1 & 1) == 0) goto L_219B4F8;
            if (0 == 0) {
                x0 = t1;
                goto L_219B504;
            }
            if (*(0x7C) == 0) {
                x8 = 0;
                goto L_219B4F4;
            }
            System.Nullable<float>.get_Value(0x7c);
            UnityEngine.Time.set_timeScale(0);
            if (0 == 0) goto L_219B504;
            x8 = 0;
            L_219B4F4:
            MEM64(x8 + 0x7C) = 0;
            L_219B4F8:
            return;
            L_219B504:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
