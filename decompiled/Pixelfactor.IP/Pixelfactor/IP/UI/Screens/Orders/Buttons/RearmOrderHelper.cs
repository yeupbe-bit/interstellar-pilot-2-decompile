// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Orders.Buttons
// TypeDefIndex: 640
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Orders.Buttons
{
    public static class RearmOrderHelper
    {
        // ---- Methods ----

        // RVA: 0x21E0310 Offset: 0x21E0310
        public static void ShowEquipmentUsagePrompt(EnterSliderIngameScreen.EnterSliderConfirmedHandler handler)
        {
            if ((*(0x3B0C530) & 1) != 0) {
                x20 = handler;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.RearmOrderHelper.<>c__DisplayClass0_0));
                goto L_21E035C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<EnterSliderIngameScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.RearmOrderHelper.<>c__DisplayClass0_0.<ShowEquipmentUsagePrompt>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.RearmOrderHelper.<>c__DisplayClass0_0));
            *(0x3B0C530) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.RearmOrderHelper.<>c__DisplayClass0_0));
            L_21E035C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21E0408;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = handler;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), handler);
            if (*(0x3B067FC) != 0) {
                x19 = x0;
                goto L_21E03A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x19 = x0;
            L_21E03A4:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21E0408;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<EnterSliderIngameScreen>));
            if (x0 == 0) goto L_21E0408;
            System.Action<object>.ctor(x0, x19, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.RearmOrderHelper.<>c__DisplayClass0_0.<ShowEquipmentUsagePrompt>b__0()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowEnterSliderScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), x0); // tail call
            return;
            L_21E0408:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
