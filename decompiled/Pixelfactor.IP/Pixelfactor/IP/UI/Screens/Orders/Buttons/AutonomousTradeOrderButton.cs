// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Orders.Buttons
// TypeDefIndex: 584
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Orders.Buttons
{
    public class AutonomousTradeOrderButton : OrderButton
    {
        // ---- Methods ----

        // RVA: 0x21D5AE4 Offset: 0x21D5AE4
        protected override bool ShouldBeInteractable()
        {
            t1 = Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.ShouldBeInteractable(this);
            if ((t1 & 1) == 0) goto L_21D5B14;
            if (MEM64(this + 0x28) == 0) {
                x0 = t1;
                goto L_21D5B20;
            }
            if (MEM8(MEM64(this + 0x28) + 0x48) == 0) goto L_21D5B14;
            x0 = (MEM8(MEM64(this + 0x28) + 0x49) != 0 ? 1 : 0);
            goto L_21D5B18;
            L_21D5B14:
            x0 = 0;
            L_21D5B18:
            return x0;
            L_21D5B20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D5B24 Offset: 0x21D5B24
        protected override void OnButtonClick()
        {
            if ((*(0x3B0C48D) & 1) != 0) {
                x19 = this;
                goto L_21D5B54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C48D) = 1;
            L_21D5B54:
            local_c = 1;
            if (MEM64(this + 0x38) == 0) {
                x20 = 1;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
                goto L_21D5B90;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this + 0x38) + 0x18))(MEM64(MEM64(this + 0x38) + 0x40), this, (sp + 12), MEM64(MEM64(this + 0x38) + 0x28), x4, x5, x6, x7);
            x20 = (1 != 0 ? 1 : 0);
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_21D5B90:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(this + 0x28);
                goto L_21D5BA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(this + 0x28);
            L_21D5BA4:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderAutonomousTrade(x21, x20, 0);
            if (MEM64(this + 0x30) == 0) goto L_21D5BD4;
            t2 = INDIRECT_CALL(MEM64(MEM64(this + 0x30) + 0x18))(MEM64(MEM64(this + 0x30) + 0x40), this, MEM64(MEM64(this + 0x30) + 0x28), x3, x4, x5, x6, x7);
            L_21D5BD4:
            return;
        }

        // RVA: 0x21D5BE4 Offset: 0x21D5BE4
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
