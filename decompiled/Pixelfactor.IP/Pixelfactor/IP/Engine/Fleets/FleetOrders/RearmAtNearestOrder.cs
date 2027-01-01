// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.FleetOrders
// TypeDefIndex: 1830
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.FleetOrders
{
    public class RearmAtNearestOrder : RearmOrder
    {
        // ---- Methods ----

        // RVA: 0x2085928 Offset: 0x2085928
        protected override ActiveFleetOrder createActiveFleetOrder()
        {
            if ((*(0x3B0B7DA) & 1) != 0) {
                x19 = this;
                goto L_2085954;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<ActiveRearmAtNearestOrder>()));
            *(0x3B0B7DA) = 1;
            L_2085954:
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2085998;
            }
            t2 = UnityEngine.GameObject.AddComponent<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_2085998;
            }
            MEM64(t2 + 0x58) = this;
            IL2CPP_WRITE_BARRIER((t2 + 0x58), this);
            return t2;
            L_2085998:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x208599C Offset: 0x208599C
        public override FleetOrderType get_OrderType()
        {
            return 0x21;
        }

        // RVA: 0x20859A4 Offset: 0x20859A4
        public override string GetDescriptionForFaction(Faction faction, Sector currentSector)
        {
            if ((*(0x3B0B7DB) & 1) != 0) {
                x20 = &slot("Rearm at nearest" /* string literal */);
                goto L_20859D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Rearm at nearest" /* string literal */);
            *(0x3B0B7DB) = 1;
            x20 = &slot("Rearm at nearest" /* string literal */);
            L_20859D4:
            return MEM64(x20);
        }

        // RVA: 0x20859E4 Offset: 0x20859E4
        public void .ctor()
        {
            MEM32(this + 0x58) = 0x3f000000;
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
