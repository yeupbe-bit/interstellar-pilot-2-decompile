// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Orders.Buttons
// TypeDefIndex: 620
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Orders.Buttons
{
    public class MoveToMyWaypointOrderButton : OrderButton
    {
        // ---- Methods ----

        // RVA: 0x21DD78C Offset: 0x21DD78C
        protected override bool ShouldBeInteractable()
        {
            if ((*(0x3B0C4FA) & 1) != 0) {
                x19 = this;
                goto L_21DD7D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<PlayerWaypoint>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C4FA) = 1;
            L_21DD7D4:
            local_40 = f0;
            local_48 = f0;
            local_30 = f0;
            t1 = Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.ShouldBeInteractable(this);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_21DD934;
            }
            if (MEM64(this + 0x28) == 0) {
                x0 = t1;
                goto L_21DD968;
            }
            if (MEM8(MEM64(this + 0x28) + 0x48) == 0) {
                x0 = t1;
                x8 = MEM8(MEM64(this + 0x28) + 0x48);
                goto L_21DD938;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21DD814;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21DD814:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_21DD834;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_21DD834:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21DD848;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21DD848:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21DD968;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
                goto L_21DD968;
            }
            t2 = Pixelfactor.IP.Engine.GamePlayer.get_HasCustomWaypoint(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21DD934;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21DD878;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21DD878:
            if (MEM8(x21 + 0x7FB) != 0) goto L_21DD894;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_21DD894:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21DD8A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21DD8A8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21DD968;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
                goto L_21DD968;
            }
            t3 = Pixelfactor.IP.Engine.GamePlayer.get_WaypointController(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0));
            if (t3 == 0) {
                x0 = t3;
                goto L_21DD968;
            }
            if (MEM64(t3 + 0x18) == 0) {
                x0 = t3;
                goto L_21DD968;
            }
            local_40 = MEM64(MEM64(t3 + 0x18) + 0x38);
            local_48 = MEM64(MEM64(t3 + 0x18) + 0x48);
            local_30 = MEM64(MEM64(t3 + 0x18) + 0x28);
            System.Nullable<PlayerWaypoint>.get_Value((sp + 0x30));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21DD918;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = &slot(typeof(UnityEngine.Object));
            L_21DD918:
            t4 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t4 & 1) == 0) goto L_21DD94C;
            x0 = t4;
            x8 = 1;
            goto L_21DD938;
            L_21DD934:
            x8 = 0;
            L_21DD938:
            return (x8 & 1);
            L_21DD94C:
            if (MEM64(this + 0x28) == 0) {
                x0 = MEM64(this + 0x28);
                goto L_21DD968;
            }
            t5 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.IsUnitOrdered(MEM64(this + 0x28), x20);
            x0 = t5;
            x8 = (t5 ^ 1);
            goto L_21DD938;
            L_21DD968:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21DD96C Offset: 0x21DD96C
        protected override void OnButtonClick()
        {
            if ((*(0x3B0C4FB) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21DD9C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<PlayerWaypoint>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C4FB) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21DD9C0:
            local_80 = 0;
            local_9c = 0;
            local_60 = f0;
            local_68 = f0;
            local_40 = f0;
            local_48 = f0;
            local_30 = f0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21DD9E8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21DD9E8:
            if (*(0x3B067FB) != 0) goto L_21DDA08;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21DDA08:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21DDA1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21DDA1C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21DDB28;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
                goto L_21DDB28;
            }
            t1 = Pixelfactor.IP.Engine.GamePlayer.get_WaypointController(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0));
            if (t1 == 0) {
                x0 = t1;
                goto L_21DDB28;
            }
            if (MEM64(t1 + 0x18) == 0) {
                x0 = t1;
                goto L_21DDB28;
            }
            local_40 = MEM64(MEM64(t1 + 0x18) + 0x38);
            local_48 = MEM64(MEM64(t1 + 0x18) + 0x48);
            local_30 = MEM64(MEM64(t1 + 0x18) + 0x28);
            t2 = System.Nullable<PlayerWaypoint>.get_Value((sp + 0x30));
            local_60 = local_8;
            local_68 = local_18;
            local_80 = local_28;
            t3 = Pixelfactor.IP.Engine.PlayerWaypoint.CreateSectorTarget((sp + 0x60));
            local_9c = 1;
            if (MEM64(this + 0x38) == 0) {
                x20 = t3;
                x21 = 1;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
                goto L_21DDAD0;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(this + 0x38) + 0x18))(MEM64(MEM64(this + 0x38) + 0x40), this, (sp + 0x9c), MEM64(MEM64(this + 0x38) + 0x28), x4, x5, x6, x7);
            x20 = t3;
            x21 = (1 != 0 ? 1 : 0);
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_21DDAD0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = MEM64(this + 0x28);
                goto L_21DDAE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = MEM64(this + 0x28);
            L_21DDAE4:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderMoveToSectorTarget(x22, x20, x21);
            if (MEM64(this + 0x30) == 0) goto L_21DDB14;
            t5 = INDIRECT_CALL(MEM64(MEM64(this + 0x30) + 0x18))(MEM64(MEM64(this + 0x30) + 0x40), this, MEM64(MEM64(this + 0x30) + 0x28), x3, x4, x5, x6, x7);
            L_21DDB14:
            return;
            L_21DDB28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21DDB2C Offset: 0x21DDB2C
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
