// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Orders.Buttons
// TypeDefIndex: 607
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Orders.Buttons
{
    public class FollowOrderButton : OrderButton
    {
        // ---- Methods ----

        // RVA: 0x21DA4A8 Offset: 0x21DA4A8
        protected virtual Unit GetTargetUnit()
        {
            return 0;
        }

        // RVA: 0x21DA4B0 Offset: 0x21DA4B0
        protected override bool ShouldBeInteractable()
        {
            if ((*(0x3B0C4D0) & 1) != 0) {
                x19 = this;
                goto L_21DA4DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C4D0) = 1;
            L_21DA4DC:
            t1 = Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.ShouldBeInteractable(this);
            if ((t1 & 1) == 0) goto L_21DA538;
            t2 = INDIRECT_CALL(MEM64(MEM64(this) + 0x208))(this, MEM64(MEM64(this) + 0x210), x2, x3, x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x19 = t2;
                x20 = MEM64(this + 0x28);
                goto L_21DA520;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x19 = t2;
            x20 = MEM64(this + 0x28);
            L_21DA520:
            return Pixelfactor.IP.UI.Screens.OrdersHelper.CanFleetFollowTarget(x20, x19); // tail call
            L_21DA538:
            return 0;
        }

        // RVA: 0x21DA548 Offset: 0x21DA548
        protected override void OnButtonClick()
        {
            if ((*(0x3B0C4D1) & 1) != 0) {
                x19 = this;
                goto L_21DA578;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C4D1) = 1;
            L_21DA578:
            local_c = 1;
            if (MEM64(this + 0x38) == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
                goto L_21DA5A8;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this + 0x38) + 0x18))(MEM64(MEM64(this + 0x38) + 0x40), this, (sp + 12), MEM64(MEM64(this + 0x38) + 0x28), x4, x5, x6, x7);
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_21DA5A8:
            t2 = INDIRECT_CALL(MEM64(MEM64(this) + 0x208))(this, MEM64(MEM64(this) + 0x210), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this + 0x28);
                x21 = t2;
                goto L_21DA5DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this + 0x28);
            x21 = t2;
            L_21DA5DC:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderFollowTarget(x20, x21, (x22 != 0 ? 1 : 0));
            if (MEM64(this + 0x30) == 0) goto L_21DA610;
            t3 = INDIRECT_CALL(MEM64(MEM64(this + 0x30) + 0x18))(MEM64(MEM64(this + 0x30) + 0x40), this, MEM64(MEM64(this + 0x30) + 0x28), x3, x4, x5, x6, x7);
            L_21DA610:
            return;
        }

        // RVA: 0x21DA494 Offset: 0x21DA494
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
