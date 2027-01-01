// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Orders.Buttons
// TypeDefIndex: 599
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Orders.Buttons
{
    public class EnterMyWaypointWormholeOrderButton : OrderButton
    {
        // ---- Methods ----

        // RVA: 0x21D8D2C Offset: 0x21D8D2C
        protected override bool ShouldBeInteractable()
        {
            if ((*(0x3B0C4BA) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21D8D6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C4BA) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21D8D6C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21D8D7C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21D8D7C:
            if (*(0x3B067FB) != 0) goto L_21D8D9C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21D8D9C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21D8DB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21D8DB0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21D8E50;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
                goto L_21D8E50;
            }
            t1 = Pixelfactor.IP.Engine.GamePlayer.get_CustomUnitWaypoint(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0));
            t2 = Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.ShouldBeInteractable(this);
            if ((t2 & 1) == 0) goto L_21D8E40;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                goto L_21D8DF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            L_21D8DF4:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_21D8E40;
            if (x20 == 0) {
                x0 = t3;
                goto L_21D8E50;
            }
            t4 = Pixelfactor.IP.Engine.Unit.get_UnitType(x20);
            if (t4 != 8) goto L_21D8E40;
            if (MEM8(x20 + 0x30) == 0) goto L_21D8E40;
            if (MEM64(this + 0x28) == 0) {
                x0 = t4;
                goto L_21D8E50;
            }
            x0 = (MEM8(MEM64(this + 0x28) + 0x48) != 0 ? 1 : 0);
            goto L_21D8E44;
            L_21D8E40:
            x0 = 0;
            L_21D8E44:
            return x0;
            L_21D8E50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D8E54 Offset: 0x21D8E54
        protected override void OnButtonClick()
        {
            if ((*(0x3B0C4BB) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21D8EA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C4BB) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21D8EA4:
            local_c = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21D8EB8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21D8EB8:
            if (*(0x3B067FB) != 0) goto L_21D8ED8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21D8ED8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21D8EEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21D8EEC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21D8FD0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
                goto L_21D8FD0;
            }
            t1 = Pixelfactor.IP.Engine.GamePlayer.get_CustomUnitWaypoint(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                goto L_21D8F28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            L_21D8F28:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21D8FC0;
            local_c = 1;
            if (MEM64(this + 0x38) == 0) {
                x0 = t2;
                goto L_21D8F64;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this + 0x38) + 0x18))(MEM64(MEM64(this + 0x38) + 0x40), this, (sp + 12), MEM64(MEM64(this + 0x38) + 0x28), x4, x5, x6, x7);
            x0 = t3;
            L_21D8F64:
            if (x20 == 0) goto L_21D8FD0;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x20 = MEM64(x20 + 0xB8);
                x21 = MEM64(this + 0x28);
                goto L_21D8F8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x20 = MEM64(x20 + 0xB8);
            x21 = MEM64(this + 0x28);
            L_21D8F8C:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderEnterWormhole(x21, x20, (x22 != 0 ? 1 : 0));
            if (MEM64(this + 0x30) == 0) goto L_21D8FC0;
            t4 = INDIRECT_CALL(MEM64(MEM64(this + 0x30) + 0x18))(MEM64(MEM64(this + 0x30) + 0x40), this, MEM64(MEM64(this + 0x30) + 0x28), x3, x4, x5, x6, x7);
            L_21D8FC0:
            return;
            L_21D8FD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D8FD4 Offset: 0x21D8FD4
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
