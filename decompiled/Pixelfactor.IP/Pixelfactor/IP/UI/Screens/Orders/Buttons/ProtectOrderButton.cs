// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Orders.Buttons
// TypeDefIndex: 633
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Orders.Buttons
{
    public class ProtectOrderButton : OrderButton
    {
        // ---- Methods ----

        // RVA: 0x21DF894 Offset: 0x21DF894
        protected virtual Unit GetTargetUnit()
        {
            return 0;
        }

        // RVA: 0x21DF89C Offset: 0x21DF89C
        protected override bool ShouldBeInteractable()
        {
            if ((*(0x3B0C51B) & 1) != 0) {
                x19 = this;
                goto L_21DF8C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C51B) = 1;
            L_21DF8C8:
            t1 = Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.ShouldBeInteractable(this);
            if ((t1 & 1) == 0) goto L_21DF924;
            t2 = INDIRECT_CALL(MEM64(MEM64(this) + 0x208))(this, MEM64(MEM64(this) + 0x210), x2, x3, x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x19 = t2;
                x20 = MEM64(this + 0x28);
                goto L_21DF90C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x19 = t2;
            x20 = MEM64(this + 0x28);
            L_21DF90C:
            return Pixelfactor.IP.UI.Screens.OrdersHelper.CanOrderProtectTarget(x20, x19); // tail call
            L_21DF924:
            return 0;
        }

        // RVA: 0x21DF934 Offset: 0x21DF934
        protected override void OnButtonClick()
        {
            if ((*(0x3B0C51C) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.SectorTarget));
                goto L_21DF97C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SectorTarget));
            *(0x3B0C51C) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.SectorTarget));
            L_21DF97C:
            local_c = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_21DFA58;
            Pixelfactor.IP.Engine.SectorTarget.ctor(x0);
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x208))(this, MEM64(MEM64(this) + 0x210), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x40) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x40), t1);
            MEM8((x0 + 0x40) - 0x30) = 1;
            local_c = 1;
            if (MEM64(this + 0x38) == 0) {
                x20 = x0;
                x21 = 1;
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
                goto L_21DFA00;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this + 0x38) + 0x18))(MEM64(MEM64(this + 0x38) + 0x40), this, (sp + 12), MEM64(MEM64(this + 0x38) + 0x28), x4, x5, x6, x7);
            x20 = x0;
            x21 = (1 != 0 ? 1 : 0);
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_21DFA00:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(this + 0x28);
                goto L_21DFA14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(this + 0x28);
            L_21DFA14:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderProtectTarget(x22, x20, x21);
            if (MEM64(this + 0x30) == 0) goto L_21DFA44;
            t3 = INDIRECT_CALL(MEM64(MEM64(this + 0x30) + 0x18))(MEM64(MEM64(this + 0x30) + 0x40), this, MEM64(MEM64(this + 0x30) + 0x28), x3, x4, x5, x6, x7);
            L_21DFA44:
            return;
            L_21DFA58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21DF880 Offset: 0x21DF880
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
