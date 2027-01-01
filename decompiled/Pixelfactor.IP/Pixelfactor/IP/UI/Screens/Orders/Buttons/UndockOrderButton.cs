// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Orders.Buttons
// TypeDefIndex: 657
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Orders.Buttons
{
    public class UndockOrderButton : OrderButton
    {
        // ---- Methods ----

        // RVA: 0x21E4BE0 Offset: 0x21E4BE0
        protected override bool ShouldBeInteractable()
        {
            t1 = Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.ShouldBeInteractable(this);
            if ((t1 & 1) == 0) goto L_21E4C0C;
            if (MEM64(this + 0x28) == 0) {
                x0 = t1;
                goto L_21E4C18;
            }
            x0 = (MEM8(MEM64(this + 0x28) + 0x4C) != 0 ? 1 : 0);
            goto L_21E4C10;
            L_21E4C0C:
            x0 = 0;
            L_21E4C10:
            return x0;
            L_21E4C18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21E4C1C Offset: 0x21E4C1C
        protected override void OnButtonClick()
        {
            if ((*(0x3B0C55A) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
                goto L_21E4C54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C55A) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_21E4C54:
            local_c = 0;
            Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.OnButtonClick(this);
            Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.OnOrderIssuing(this, (sp + 12));
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(this + 0x28);
                x21 = 0x3b0c000;
                goto L_21E4C8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(this + 0x28);
            x21 = 0x3b0c000;
            L_21E4C8C:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderUndock(x20, (x21 != 0 ? 1 : 0));
            Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.OnOrderIssued(this);
            return;
        }

        // RVA: 0x21E4CBC Offset: 0x21E4CBC
        public void .ctor()
        {
            Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.ctor(this); // tail call
            return;
        }
    }
}
