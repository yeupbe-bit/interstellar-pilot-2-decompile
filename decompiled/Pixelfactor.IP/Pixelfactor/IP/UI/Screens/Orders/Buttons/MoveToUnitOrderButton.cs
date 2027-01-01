// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Orders.Buttons
// TypeDefIndex: 623
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Orders.Buttons
{
    public class MoveToUnitOrderButton : OrderButton
    {
        // ---- Methods ----

        // RVA: 0x21DE5A4 Offset: 0x21DE5A4
        protected override bool ShouldBeInteractable()
        {
            if ((*(0x3B0C506) & 1) != 0) {
                x19 = this;
                goto L_21DE5D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C506) = 1;
            L_21DE5D0:
            t1 = Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.ShouldBeInteractable(this);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_21DE668;
            }
            if (MEM64(this + 0x28) == 0) {
                x0 = t1;
                goto L_21DE67C;
            }
            if (MEM8(MEM64(this + 0x28) + 0x48) == 0) {
                x0 = t1;
                x8 = MEM8(MEM64(this + 0x28) + 0x48);
                goto L_21DE66C;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this) + 0x208))(this, MEM64(MEM64(this) + 0x210), x2, x3, x4, x5, x6, x7);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t2;
                goto L_21DE620;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t2;
            L_21DE620:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_21DE668;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(this) + 0x208))(this, MEM64(MEM64(this) + 0x210), x2, x3, x4, x5, x6, x7);
            if (MEM64(this + 0x28) == 0) {
                x0 = t4;
                goto L_21DE67C;
            }
            t5 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.IsUnitOrdered(MEM64(this + 0x28), t4);
            x0 = t5;
            x8 = (t5 ^ 1);
            goto L_21DE66C;
            L_21DE668:
            x8 = 0;
            L_21DE66C:
            return (x8 & 1);
            L_21DE67C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21DE680 Offset: 0x21DE680
        protected virtual Unit GetTargetUnit()
        {
            return 0;
        }

        // RVA: 0x21DE688 Offset: 0x21DE688
        protected override void OnButtonClick()
        {
            if ((*(0x3B0C507) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.SectorTarget));
                goto L_21DE6D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SectorTarget));
            *(0x3B0C507) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.SectorTarget));
            L_21DE6D0:
            local_c = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_21DE7AC;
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
                goto L_21DE754;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this + 0x38) + 0x18))(MEM64(MEM64(this + 0x38) + 0x40), this, (sp + 12), MEM64(MEM64(this + 0x38) + 0x28), x4, x5, x6, x7);
            x20 = x0;
            x21 = (1 != 0 ? 1 : 0);
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_21DE754:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(this + 0x28);
                goto L_21DE768;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(this + 0x28);
            L_21DE768:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderMoveToSectorTarget(x22, x20, x21);
            if (MEM64(this + 0x30) == 0) goto L_21DE798;
            t3 = INDIRECT_CALL(MEM64(MEM64(this + 0x30) + 0x18))(MEM64(MEM64(this + 0x30) + 0x40), this, MEM64(MEM64(this + 0x30) + 0x28), x3, x4, x5, x6, x7);
            L_21DE798:
            return;
            L_21DE7AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21DD784 Offset: 0x21DD784
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
