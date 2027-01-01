// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.FleetOrders
// TypeDefIndex: 1819
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.FleetOrders
{
    public class ManualSellShipOrder : FleetOrder
    {
        // ---- Fields ----
        public Unit ShipTraderUnit; // 0x58

        // ---- Methods ----

        // RVA: 0x2083C04 Offset: 0x2083C04
        public override FleetOrderType get_OrderType()
        {
            return 0x25;
        }

        // RVA: 0x2083C0C Offset: 0x2083C0C
        protected override ActiveFleetOrder createActiveFleetOrder()
        {
            if ((*(0x3B0B7BC) & 1) != 0) {
                x19 = this;
                goto L_2083C38;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<ActiveManualSellShipOrder>()));
            *(0x3B0B7BC) = 1;
            L_2083C38:
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2083C7C;
            }
            t2 = UnityEngine.GameObject.AddComponent<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_2083C7C;
            }
            MEM64(t2 + 0x60) = this;
            IL2CPP_WRITE_BARRIER((t2 + 0x60), this);
            return t2;
            L_2083C7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2083C80 Offset: 0x2083C80
        public override bool get_CanSpendCredits()
        {
            return 0;
        }

        // RVA: 0x2083C88 Offset: 0x2083C88
        public override string GetDescription()
        {
            if ((*(0x3B0B7BD) & 1) != 0) {
                x20 = &slot("Sell ship" /* string literal */);
                goto L_2083CB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Sell ship" /* string literal */);
            *(0x3B0B7BD) = 1;
            x20 = &slot("Sell ship" /* string literal */);
            L_2083CB8:
            return MEM64(x20);
        }

        // RVA: 0x2083CC8 Offset: 0x2083CC8
        public override string GetDescriptionForFaction(Faction faction, Sector currentSector)
        {
            if ((*(0x3B0B7BE) & 1) != 0) {
                x1 = faction;
                x19 = currentSector;
                x2 = currentSector;
                x20 = faction;
                x21 = this;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_2083D2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UnitNamer));
            IL2CPP_RUNTIME_CLASS_INIT("Sell ship at " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Sell ship" /* string literal */);
            *(0x3B0B7BE) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_2083D2C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_2083D3C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_2083D3C:
            t1 = UnityEngine.Object.op_Inequality(faction, 0);
            if ((t1 & 1) == 0) goto L_2083E08;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = this.ShipTraderUnit;
                goto L_2083D64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = this.ShipTraderUnit;
            L_2083D64:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_2083E08;
            if (this.ShipTraderUnit == 0) {
                x0 = t2;
                goto L_2083E24;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(this.ShipTraderUnit + 0x20);
                goto L_2083D94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(this.ShipTraderUnit + 0x20);
            L_2083D94:
            t3 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t3 & 1) == 0) goto L_2083E08;
            if (MEM32(typeof(Pixelfactor.IP.UnitNamer) + 0xE0) != 0) {
                x21 = this.ShipTraderUnit;
                x22 = &slot("Sell ship at " /* string literal */);
                goto L_2083DCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UnitNamer));
            x21 = this.ShipTraderUnit;
            x22 = &slot("Sell ship at " /* string literal */);
            L_2083DCC:
            t4 = Pixelfactor.IP.UnitNamer.GetFriendlyNameInBracketsAndFactionShortNameAndLastKnownSector(faction, currentSector, x21, 1, 0);
            return System.String.Concat(MEM64(x22), t4); // tail call
            L_2083E08:
            return "Sell ship" /* string literal */;
            L_2083E24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2083E28 Offset: 0x2083E28
        protected override bool CanBeStackedOnInternal()
        {
            return 0;
        }

        // RVA: 0x2083E30 Offset: 0x2083E30
        public override bool IsRepeatable()
        {
            return 0;
        }

        // RVA: 0x2083E38 Offset: 0x2083E38
        public void .ctor()
        {
            MEM32(this + 0x24) = 0x3f000000;
            MEM32(this + 0x2C) = 0x43340000;
            MEM8(this + 0x18) = 1;
            MEM8(this + 0x20) = 1;
            MEM8(this + 0x28) = 1;
            MEM8(this + 0x34) = 1;
            MEM32(this + 0x38) = 1;
            MEM32(this + 0x48) = -1;
            MEM32(this + 0x50) = -1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
