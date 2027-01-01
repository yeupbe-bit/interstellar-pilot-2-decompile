// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.FleetOrders
// TypeDefIndex: 1817
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.FleetOrders
{
    public class ManualRearmOrder : RearmOrder
    {
        // ---- Fields ----
        public Unit SpecificRearmLocation; // 0x60

        // ---- Methods ----

        // RVA: 0x2083808 Offset: 0x2083808
        public override FleetOrderType get_OrderType()
        {
            return 0x20;
        }

        // RVA: 0x2083810 Offset: 0x2083810
        protected override ActiveFleetOrder createActiveFleetOrder()
        {
            if ((*(0x3B0B7B8) & 1) != 0) {
                x19 = this;
                goto L_208383C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<ActiveManualRearmOrder>()));
            *(0x3B0B7B8) = 1;
            L_208383C:
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2083890;
            }
            t2 = UnityEngine.GameObject.AddComponent<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_2083890;
            }
            MEM64(t2 + 0x70) = this;
            IL2CPP_WRITE_BARRIER((t2 + 0x70), this);
            MEM64(t2 + 0x58) = this;
            IL2CPP_WRITE_BARRIER((t2 + 0x58), this);
            return t2;
            L_2083890:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2083894 Offset: 0x2083894
        public override string GetDescriptionForFaction(Faction faction, Sector currentSector)
        {
            if ((*(0x3B0B7B9) & 1) != 0) {
                x1 = faction;
                x19 = currentSector;
                x2 = currentSector;
                x20 = faction;
                x21 = this;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_2083908;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UnitNamer));
            IL2CPP_RUNTIME_CLASS_INIT("Rearm" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Rearm at " /* string literal */);
            *(0x3B0B7B9) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_2083908:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_2083918;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_2083918:
            t1 = UnityEngine.Object.op_Inequality(faction, 0);
            if ((t1 & 1) == 0) goto L_2083A14;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = this.SpecificRearmLocation;
                goto L_2083940;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = this.SpecificRearmLocation;
            L_2083940:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_2083A14;
            if (this.SpecificRearmLocation == 0) {
                x0 = t2;
                goto L_2083A34;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(this.SpecificRearmLocation + 0x20);
                goto L_2083970;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(this.SpecificRearmLocation + 0x20);
            L_2083970:
            t3 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t3 & 1) == 0) goto L_2083A14;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x22 = this.SpecificRearmLocation;
                x24 = &slot(typeof(Pixelfactor.IP.UnitNamer));
                goto L_20839A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x22 = this.SpecificRearmLocation;
            x24 = &slot(typeof(Pixelfactor.IP.UnitNamer));
            L_20839A8:
            Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(x22, 0);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = this.SpecificRearmLocation;
                x23 = &slot("Rearm at " /* string literal */);
                goto L_20839D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = this.SpecificRearmLocation;
            x23 = &slot("Rearm at " /* string literal */);
            L_20839D4:
            t4 = Pixelfactor.IP.UnitNamer.GetFriendlyNameInBracketsAndFactionShortNameAndLastKnownSector(faction, currentSector, x21, 1, 0);
            return System.String.Concat(MEM64(x23), t4); // tail call
            L_2083A14:
            return "Rearm" /* string literal */;
            L_2083A34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2083A38 Offset: 0x2083A38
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
