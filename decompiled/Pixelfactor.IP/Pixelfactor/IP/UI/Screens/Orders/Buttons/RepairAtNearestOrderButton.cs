// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Orders.Buttons
// TypeDefIndex: 641
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Orders.Buttons
{
    public class RepairAtNearestOrderButton : OrderButton
    {
        // ---- Methods ----

        // RVA: 0x21E1114 Offset: 0x21E1114
        protected override void OnButtonClick()
        {
            if ((*(0x3B0C534) & 1) != 0) {
                x19 = this;
                goto L_21E1144;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C534) = 1;
            L_21E1144:
            local_c = 1;
            if (MEM64(this + 0x38) == 0) {
                x20 = 1;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
                goto L_21E1180;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this + 0x38) + 0x18))(MEM64(MEM64(this + 0x38) + 0x40), this, (sp + 12), MEM64(MEM64(this + 0x38) + 0x28), x4, x5, x6, x7);
            x20 = (1 != 0 ? 1 : 0);
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_21E1180:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(this + 0x28);
                goto L_21E1194;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(this + 0x28);
            L_21E1194:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderRepairAtNearest(x21, x20);
            if (MEM64(this + 0x30) == 0) goto L_21E11C0;
            t2 = INDIRECT_CALL(MEM64(MEM64(this + 0x30) + 0x18))(MEM64(MEM64(this + 0x30) + 0x40), this, MEM64(MEM64(this + 0x30) + 0x28), x3, x4, x5, x6, x7);
            L_21E11C0:
            return;
        }

        // RVA: 0x21E11D0 Offset: 0x21E11D0
        protected override bool ShouldBeInteractable()
        {
            t1 = Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.ShouldBeInteractable(this);
            if ((t1 & 1) == 0) goto L_21E11F8;
            if (MEM64(this + 0x28) == 0) {
                x0 = t1;
                goto L_21E1204;
            }
            x0 = (MEM8(MEM64(this + 0x28) + 0x49) != 0 ? 1 : 0);
            goto L_21E11FC;
            L_21E11F8:
            x0 = 0;
            L_21E11FC:
            return x0;
            L_21E1204:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21E1208 Offset: 0x21E1208
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
