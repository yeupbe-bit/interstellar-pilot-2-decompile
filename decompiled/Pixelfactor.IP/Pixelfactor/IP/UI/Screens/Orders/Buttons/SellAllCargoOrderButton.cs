// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Orders.Buttons
// TypeDefIndex: 645
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Orders.Buttons
{
    public class SellAllCargoOrderButton : OrderButton
    {
        // ---- Methods ----

        // RVA: 0x21E1B2C Offset: 0x21E1B2C
        protected override bool ShouldBeInteractable()
        {
            t1 = Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.ShouldBeInteractable(this);
            if ((t1 & 1) == 0) goto L_21E1B5C;
            if (MEM64(this + 0x28) == 0) {
                x0 = t1;
                goto L_21E1B68;
            }
            if (MEM8(MEM64(this + 0x28) + 0x48) == 0) goto L_21E1B5C;
            x0 = (MEM8(MEM64(this + 0x28) + 0x49) != 0 ? 1 : 0);
            goto L_21E1B60;
            L_21E1B5C:
            x0 = 0;
            L_21E1B60:
            return x0;
            L_21E1B68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21E1B6C Offset: 0x21E1B6C
        protected override void OnButtonClick()
        {
            if ((*(0x3B0C53E) & 1) != 0) {
                x19 = this;
                goto L_21E1BC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<SellCargoOrder>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.SellAllCargoOrderButton.<>c.<OnButtonClick>b__1_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.SellAllCargoOrderButton.<>c));
            *(0x3B0C53E) = 1;
            L_21E1BC4:
            local_c = 1;
            if (MEM64(this + 0x38) == 0) {
                x23 = 1;
                x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.SellAllCargoOrderButton.<>c));
                goto L_21E1BF8;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this + 0x38) + 0x18))(MEM64(MEM64(this + 0x38) + 0x40), this, (sp + 12), MEM64(MEM64(this + 0x38) + 0x28), x4, x5, x6, x7);
            x23 = 1;
            x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.SellAllCargoOrderButton.<>c));
            L_21E1BF8:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                x20 = MEM64(this + 0x28);
                goto L_21E1C10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            x20 = MEM64(this + 0x28);
            L_21E1C10:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_21E1C78;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Action<SellCargoOrder>));
                goto L_21E1C34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x24);
            x21 = &slot(typeof(System.Action<SellCargoOrder>));
            L_21E1C34:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21E1CD8;
            System.Action<object>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.SellAllCargoOrderButton.<>c.<OnButtonClick>b__1_0()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_21E1C78:
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) goto L_21E1C90;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_21E1C90:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderSellCargo(x20, (x23 != 0 ? 1 : 0), x21);
            if (MEM64(this + 0x30) == 0) goto L_21E1CC4;
            t2 = INDIRECT_CALL(MEM64(MEM64(this + 0x30) + 0x18))(MEM64(MEM64(this + 0x30) + 0x40), this, MEM64(MEM64(this + 0x30) + 0x28), x3, x4, x5, x6, x7);
            L_21E1CC4:
            return;
            L_21E1CD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21E1CDC Offset: 0x21E1CDC
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
