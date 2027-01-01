// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.FleetOrders
// TypeDefIndex: 1805
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.FleetOrders
{
    public class AutonomousTradeOrder : TradeOrder
    {
        // ---- Fields ----
        public bool TradeOnlySpecificCargoTypes; // 0x5C
        public List<CargoClass> TradeSpecificCargoTypes; // 0x60

        // ---- Methods ----

        // RVA: 0x2081AA0 Offset: 0x2081AA0
        public override FleetOrderType get_OrderType()
        {
            return 10;
        }

        // RVA: 0x2081AA8 Offset: 0x2081AA8
        public override string GetDescription()
        {
            if ((*(0x3B0B796) & 1) != 0) {
                x20 = &slot("Trade" /* string literal */);
                goto L_2081AD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Trade" /* string literal */);
            *(0x3B0B796) = 1;
            x20 = &slot("Trade" /* string literal */);
            L_2081AD8:
            return MEM64(x20);
        }

        // RVA: 0x2081AE8 Offset: 0x2081AE8
        protected override ActiveFleetOrder createActiveFleetOrder()
        {
            if ((*(0x3B0B797) & 1) != 0) {
                x19 = this;
                goto L_2081B14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<ActiveAutonomousTradeOrder>()));
            *(0x3B0B797) = 1;
            L_2081B14:
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2081B68;
            }
            t2 = UnityEngine.GameObject.AddComponent<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_2081B68;
            }
            MEM64(t2 + 0x60) = this;
            IL2CPP_WRITE_BARRIER((t2 + 0x60), this);
            MEM64(t2 + 0x70) = this;
            IL2CPP_WRITE_BARRIER((t2 + 0x70), this);
            return t2;
            L_2081B68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2081B6C Offset: 0x2081B6C
        public override bool IsRepeatable()
        {
            return 1;
        }

        // RVA: 0x2081B74 Offset: 0x2081B74
        public override bool get_CanSpendCredits()
        {
            return 1;
        }

        // RVA: 0x2081B7C Offset: 0x2081B7C
        public override float get_AIDefaultMaxDuration()
        {
            return this;
        }

        // RVA: 0x2081B84 Offset: 0x2081B84
        public void .ctor()
        {
            if ((*(0x3B0B798) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<CargoClass>));
                goto L_2081BC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<CargoClass>));
            *(0x3B0B798) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<CargoClass>));
            L_2081BC4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2081C40;
            System.Collections.Generic.List<object>.ctor(x0);
            this.TradeSpecificCargoTypes = x0;
            IL2CPP_WRITE_BARRIER((this + 0x60), x0);
            MEM32(this + 0x24) = 0x3f000000;
            MEM32(this + 0x2C) = 0x43340000;
            MEM32(this + 0x58) = 1;
            MEM8(this + 0x18) = 1;
            MEM8(this + 0x20) = 1;
            MEM8(this + 0x28) = 1;
            MEM8(this + 0x34) = 1;
            MEM32(this + 0x38) = 1;
            MEM32(this + 0x48) = -1;
            MEM32(this + 0x50) = -1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_2081C40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
