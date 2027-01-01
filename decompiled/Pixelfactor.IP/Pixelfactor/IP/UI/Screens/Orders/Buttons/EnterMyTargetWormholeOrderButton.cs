// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Orders.Buttons
// TypeDefIndex: 598
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Orders.Buttons
{
    public class EnterMyTargetWormholeOrderButton : OrderButton
    {
        // ---- Methods ----

        // RVA: 0x21D8B48 Offset: 0x21D8B48
        protected override bool ShouldBeInteractable()
        {
            if ((*(0x3B0C4B8) & 1) != 0) {
                x19 = this;
                goto L_21D8B74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C4B8) = 1;
            L_21D8B74:
            t1 = Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.ShouldBeInteractable(this);
            if ((t1 & 1) == 0) goto L_21D8BF8;
            t2 = Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.get_HudTarget(t1);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t2;
                goto L_21D8BA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t2;
            L_21D8BA4:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_21D8BF8;
            t4 = Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.get_HudTarget(t3);
            if (t4 == 0) {
                x0 = t4;
                goto L_21D8C08;
            }
            t5 = Pixelfactor.IP.Engine.Unit.get_UnitType(t4);
            if (t5 != 8) goto L_21D8BF8;
            t6 = Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.get_HudTarget(t5);
            if (t6 == 0) {
                x0 = t6;
                goto L_21D8C08;
            }
            if (MEM8(t6 + 0x30) == 0) goto L_21D8BF8;
            if (MEM64(this + 0x28) == 0) {
                x0 = t6;
                goto L_21D8C08;
            }
            x0 = (MEM8(MEM64(this + 0x28) + 0x48) != 0 ? 1 : 0);
            goto L_21D8BFC;
            L_21D8BF8:
            x0 = 0;
            L_21D8BFC:
            return x0;
            L_21D8C08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D8C0C Offset: 0x21D8C0C
        protected override void OnButtonClick()
        {
            if ((*(0x3B0C4B9) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21D8C50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C4B9) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21D8C50:
            local_c = 0;
            t1 = Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.get_HudTarget(x0);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t1;
                goto L_21D8C70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t1;
            L_21D8C70:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21D8D10;
            local_c = 1;
            if (MEM64(this + 0x38) == 0) {
                x0 = t2;
                goto L_21D8CAC;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this + 0x38) + 0x18))(MEM64(MEM64(this + 0x38) + 0x40), this, (sp + 12), MEM64(MEM64(this + 0x38) + 0x28), x4, x5, x6, x7);
            x0 = t3;
            L_21D8CAC:
            t4 = Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.get_HudTarget(x0);
            if (t4 == 0) {
                x0 = t4;
                goto L_21D8D20;
            }
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x20 = MEM64(this + 0x28);
                x21 = MEM64(t4 + 0xB8);
                goto L_21D8CDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x20 = MEM64(this + 0x28);
            x21 = MEM64(t4 + 0xB8);
            L_21D8CDC:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderEnterWormhole(x20, x21, (x22 != 0 ? 1 : 0));
            if (MEM64(this + 0x30) == 0) goto L_21D8D10;
            t5 = INDIRECT_CALL(MEM64(MEM64(this + 0x30) + 0x18))(MEM64(MEM64(this + 0x30) + 0x40), this, MEM64(MEM64(this + 0x30) + 0x28), x3, x4, x5, x6, x7);
            L_21D8D10:
            return;
            L_21D8D20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D8D24 Offset: 0x21D8D24
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
