// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Orders.Buttons
// TypeDefIndex: 658
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Orders.Buttons
{
    public class WaitForAutoRepairOrderButton : OrderButton
    {
        // ---- Methods ----

        // RVA: 0x21E4CC4 Offset: 0x21E4CC4
        protected override bool ShouldBeInteractable()
        {
            t1 = Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.ShouldBeInteractable(this);
            if ((t1 & 1) == 0) goto L_21E4CF4;
            if (MEM64(this + 0x28) == 0) {
                x0 = MEM64(this + 0x28);
                goto L_21E4D00;
            }
            return Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.AnyUnitNeedsRepair(MEM64(this + 0x28), x1, x2, x3); // tail call
            L_21E4CF4:
            return 0;
            L_21E4D00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21E4ED8 Offset: 0x21E4ED8
        protected override void OnButtonClick()
        {
            if ((*(0x3B0C55B) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
                goto L_21E4F10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C55B) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_21E4F10:
            local_c = 0;
            Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.OnButtonClick(this);
            Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.OnOrderIssuing(this, (sp + 12));
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(this + 0x28);
                x21 = 0x3b0c000;
                goto L_21E4F48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(this + 0x28);
            x21 = 0x3b0c000;
            L_21E4F48:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderWaitForAutoRepair(x20, (x21 != 0 ? 1 : 0));
            Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.OnOrderIssued(this);
            return;
        }

        // RVA: 0x21E4F78 Offset: 0x21E4F78
        public void .ctor()
        {
            Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.ctor(this); // tail call
            return;
        }
    }
}
