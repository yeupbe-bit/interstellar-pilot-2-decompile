// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Orders.Buttons
// TypeDefIndex: 582
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Orders.Buttons
{
    public class AttackMyTargetOrderButton : OrderButton
    {
        // ---- Methods ----

        // RVA: 0x21D500C Offset: 0x21D500C
        protected override bool ShouldBeInteractable()
        {
            if ((*(0x3B0C483) & 1) != 0) {
                x19 = this;
                goto L_21D5038;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C483) = 1;
            L_21D5038:
            t1 = Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.ShouldBeInteractable(this);
            if ((t1 & 1) == 0) goto L_21D5090;
            if (MEM64(this + 0x28) == 0) {
                x0 = t1;
                goto L_21D50A0;
            }
            if (MEM8(MEM64(this + 0x28) + 0x4B) == 0) goto L_21D5090;
            t2 = Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.get_HudTarget(t1);
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x19 = MEM64(this + 0x28);
                x20 = t2;
                goto L_21D5078;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x19 = MEM64(this + 0x28);
            x20 = t2;
            L_21D5078:
            return Pixelfactor.IP.UI.Screens.OrdersHelper.CanOrderAttackTarget(x19, x20); // tail call
            L_21D5090:
            return 0;
            L_21D50A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D5250 Offset: 0x21D5250
        protected override void OnButtonClick()
        {
            if ((*(0x3B0C484) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21D5280;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C484) = 1;
            L_21D5280:
            local_c = 1;
            if (MEM64(this + 0x38) == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
                goto L_21D52B0;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this + 0x38) + 0x18))(MEM64(MEM64(this + 0x38) + 0x40), this, (sp + 12), MEM64(MEM64(this + 0x38) + 0x28), x4, x5, x6, x7);
            x0 = t1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_21D52B0:
            t2 = Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.get_HudTarget(x0);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this + 0x28);
                x21 = t2;
                goto L_21D52D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this + 0x28);
            x21 = t2;
            L_21D52D4:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderAttackUnit(x20, x21, (x22 != 0 ? 1 : 0));
            if (MEM64(this + 0x30) == 0) goto L_21D5308;
            t3 = INDIRECT_CALL(MEM64(MEM64(this + 0x30) + 0x18))(MEM64(MEM64(this + 0x30) + 0x40), this, MEM64(MEM64(this + 0x30) + 0x28), x3, x4, x5, x6, x7);
            L_21D5308:
            return;
        }

        // RVA: 0x21D5368 Offset: 0x21D5368
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
