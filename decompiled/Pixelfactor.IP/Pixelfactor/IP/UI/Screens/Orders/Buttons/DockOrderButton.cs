// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Orders.Buttons
// TypeDefIndex: 596
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Orders.Buttons
{
    public class DockOrderButton : OrderButton
    {
        // ---- Methods ----

        // RVA: 0x21D8934 Offset: 0x21D8934
        protected virtual Unit GetTargetUnit()
        {
            return 0;
        }

        // RVA: 0x21D893C Offset: 0x21D893C
        protected override bool ShouldBeInteractable()
        {
            if ((*(0x3B0C4B5) & 1) != 0) {
                x19 = this;
                goto L_21D8968;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C4B5) = 1;
            L_21D8968:
            t1 = Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.ShouldBeInteractable(this);
            if ((t1 & 1) == 0) goto L_21D89C4;
            t2 = INDIRECT_CALL(MEM64(MEM64(this) + 0x208))(this, MEM64(MEM64(this) + 0x210), x2, x3, x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x19 = t2;
                x20 = MEM64(this + 0x28);
                goto L_21D89AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x19 = t2;
            x20 = MEM64(this + 0x28);
            L_21D89AC:
            return Pixelfactor.IP.UI.Screens.OrdersHelper.CanOrderDockAtTarget(x20, x19); // tail call
            L_21D89C4:
            return 0;
        }

        // RVA: 0x21D89D4 Offset: 0x21D89D4
        protected override void OnButtonClick()
        {
            if ((*(0x3B0C4B6) & 1) != 0) {
                x19 = this;
                goto L_21D8A04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C4B6) = 1;
            L_21D8A04:
            local_c = 1;
            if (MEM64(this + 0x38) == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
                goto L_21D8A34;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this + 0x38) + 0x18))(MEM64(MEM64(this + 0x38) + 0x40), this, (sp + 12), MEM64(MEM64(this + 0x38) + 0x28), x4, x5, x6, x7);
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_21D8A34:
            t2 = INDIRECT_CALL(MEM64(MEM64(this) + 0x208))(this, MEM64(MEM64(this) + 0x210), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this + 0x28);
                x21 = t2;
                goto L_21D8A68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this + 0x28);
            x21 = t2;
            L_21D8A68:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderDockAtTarget(x20, x21, (x22 != 0 ? 1 : 0));
            if (MEM64(this + 0x30) == 0) goto L_21D8A9C;
            t3 = INDIRECT_CALL(MEM64(MEM64(this + 0x30) + 0x18))(MEM64(MEM64(this + 0x30) + 0x40), this, MEM64(MEM64(this + 0x30) + 0x28), x3, x4, x5, x6, x7);
            L_21D8A9C:
            return;
        }

        // RVA: 0x21D80CC Offset: 0x21D80CC
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
