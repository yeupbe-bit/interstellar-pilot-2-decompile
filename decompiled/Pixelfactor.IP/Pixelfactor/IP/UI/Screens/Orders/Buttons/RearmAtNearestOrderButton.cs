// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Orders.Buttons
// TypeDefIndex: 635
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Orders.Buttons
{
    public class RearmAtNearestOrderButton : OrderButton
    {
        // ---- Methods ----

        // RVA: 0x21E0294 Offset: 0x21E0294
        protected override void OnButtonClick()
        {
            if ((*(0x3B0C525) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.EnterSlider.EnterSliderIngameScreen.EnterSliderConfirmedHandler));
                goto L_21E02D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.EnterSlider.EnterSliderIngameScreen.EnterSliderConfirmedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.RearmAtNearestOrderButton.<OnButtonClick>b__0_0()));
            *(0x3B0C525) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.EnterSlider.EnterSliderIngameScreen.EnterSliderConfirmedHandler));
            L_21E02D4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21E030C;
            Pixelfactor.IP.UI.Screens.EnterSlider.EnterSliderIngameScreen.EnterSliderConfirmedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.RearmAtNearestOrderButton.<OnButtonClick>b__0_0()));
            Pixelfactor.IP.UI.Screens.Orders.Buttons.RearmOrderHelper.ShowEquipmentUsagePrompt(x0); // tail call
            return;
            L_21E030C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21E040C Offset: 0x21E040C
        protected override bool ShouldBeInteractable()
        {
            t1 = Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.ShouldBeInteractable(this);
            if ((t1 & 1) == 0) goto L_21E0434;
            if (MEM64(this + 0x28) == 0) {
                x0 = t1;
                goto L_21E0440;
            }
            x0 = (MEM8(MEM64(this + 0x28) + 0x49) != 0 ? 1 : 0);
            goto L_21E0438;
            L_21E0434:
            x0 = 0;
            L_21E0438:
            return x0;
            L_21E0440:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21E0444 Offset: 0x21E0444
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x21E044C Offset: 0x21E044C
        private void <OnButtonClick>b__0_0(EnterSliderIngameScreen handler, bool enteredValue, float newValue)
        {
            if ((*(0x3B0C526) & 1) != 0) {
                f8 = f0;
                x1 = handler;
                x19 = this;
                x2 = enteredValue;
                x20 = enteredValue;
                x3 = newValue;
                goto L_21E0484;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C526) = 1;
            f8 = f0;
            L_21E0484:
            local_c = 0;
            if ((enteredValue & 1) == 0) goto L_21E050C;
            local_c = 1;
            if (MEM64(this + 0x38) == 0) {
                x20 = 1;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
                goto L_21E04C8;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this + 0x38) + 0x18))(MEM64(MEM64(this + 0x38) + 0x40), this, (sp + 12), MEM64(MEM64(this + 0x38) + 0x28), x4, x5, x6, x7);
            x20 = (1 != 0 ? 1 : 0);
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_21E04C8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(this + 0x28);
                goto L_21E04DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(this + 0x28);
            L_21E04DC:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderRearmAtNearest(x21, x20, 0);
            if (MEM64(this + 0x30) == 0) goto L_21E050C;
            t2 = INDIRECT_CALL(MEM64(MEM64(this + 0x30) + 0x18))(MEM64(MEM64(this + 0x30) + 0x40), this, MEM64(MEM64(this + 0x30) + 0x28), x3, x4, x5, x6, x7);
            L_21E050C:
            return;
        }
    }
}
