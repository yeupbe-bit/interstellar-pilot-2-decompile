// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.FleetOrders
// TypeDefIndex: 1821
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.FleetOrders
{
    public class MineOrder : FleetOrder
    {
        // ---- Fields ----
        public Asteroid ManualMineTarget; // 0x58
        public float FullCargoThreshold; // 0x60
        public Sector TargetSector; // 0x68
        public CollectCargoOwnerMode CollectOwnerMode; // 0x70

        // ---- Methods ----

        // RVA: 0x2083F88 Offset: 0x2083F88
        public override FleetOrderType get_OrderType()
        {
            return 12;
        }

        // RVA: 0x2083F90 Offset: 0x2083F90
        public override string GetDescription()
        {
            if ((*(0x3B0B7C1) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2083FDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(" in " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Mine " /* string literal */);
            *(0x3B0B7C1) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2083FDC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.TargetSector;
                goto L_2083FF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.TargetSector;
            L_2083FF0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            t2 = Pixelfactor.IP.Engine.Fleets.FleetOrders.MineOrder.PluralizeAsteroid(this);
            if ((t1 & 1) == 0) {
                x21 = &slot("Mine " /* string literal */);
                goto L_2084048;
            }
            if (this.TargetSector == 0) {
                x0 = t2;
                x1 = t2;
                goto L_208405C;
            }
            return System.String.Concat("Mine " /* string literal */, t2, " in " /* string literal */, MEM64(this.TargetSector + 0xB0)); // tail call
            L_2084048:
            return System.String.Concat(MEM64(x21), t2); // tail call
            L_208405C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20840F8 Offset: 0x20840F8
        public override string GetDescriptionForFaction(Faction faction, Sector currentSector)
        {
            if ((*(0x3B0B7C2) & 1) != 0) {
                x1 = faction;
                x19 = currentSector;
                x2 = currentSector;
                x20 = faction;
                x21 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2084160;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UnitNamer));
            IL2CPP_RUNTIME_CLASS_INIT(" in " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Mine " /* string literal */);
            *(0x3B0B7C2) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2084160:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = this.TargetSector;
                goto L_2084174;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = this.TargetSector;
            L_2084174:
            t1 = UnityEngine.Object.op_Inequality(x22, 0);
            t2 = Pixelfactor.IP.Engine.Fleets.FleetOrders.MineOrder.PluralizeAsteroid(this);
            if ((t1 & 1) == 0) {
                x22 = t2;
                x24 = &slot("Mine " /* string literal */);
                goto L_2084208;
            }
            if (MEM32(typeof(Pixelfactor.IP.UnitNamer) + 0xE0) != 0) {
                x21 = this.TargetSector;
                x22 = t2;
                x23 = &slot(" in " /* string literal */);
                x24 = &slot("Mine " /* string literal */);
                goto L_20841C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UnitNamer));
            x21 = this.TargetSector;
            x22 = t2;
            x23 = &slot(" in " /* string literal */);
            x24 = &slot("Mine " /* string literal */);
            L_20841C4:
            t3 = Pixelfactor.IP.UnitNamer.GetSectorNameAndDistanceForFaction(faction, currentSector, x21, 0);
            return System.String.Concat(MEM64(x24), x22, MEM64(x23), t3); // tail call
            L_2084208:
            return System.String.Concat(MEM64(x24), x22); // tail call
        }

        // RVA: 0x2084060 Offset: 0x2084060
        private string PluralizeAsteroid()
        {
            if ((*(0x3B0B7C3) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_20840AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("asteroids" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("asteroid" /* string literal */);
            *(0x3B0B7C3) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_20840AC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = this.ManualMineTarget;
                x20 = &slot("asteroid" /* string literal */);
                x21 = &slot("asteroids" /* string literal */);
                goto L_20840D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = this.ManualMineTarget;
            x20 = &slot("asteroid" /* string literal */);
            x21 = &slot("asteroids" /* string literal */);
            L_20840D0:
            t1 = UnityEngine.Object.op_Inequality(x19, 0);
            return MEM64(((t1 & 1) != 0 ? x20 : x21));
        }

        // RVA: 0x2084228 Offset: 0x2084228
        protected override ActiveFleetOrder createActiveFleetOrder()
        {
            if ((*(0x3B0B7C4) & 1) != 0) {
                x19 = this;
                goto L_2084254;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<ActiveMineOrder>()));
            *(0x3B0B7C4) = 1;
            L_2084254:
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2084298;
            }
            t2 = UnityEngine.GameObject.AddComponent<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_2084298;
            }
            MEM64(t2 + 0x58) = this;
            IL2CPP_WRITE_BARRIER((t2 + 0x58), this);
            return t2;
            L_2084298:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x208429C Offset: 0x208429C
        public override bool IsRepeatable()
        {
            return 1;
        }

        // RVA: 0x20842A4 Offset: 0x20842A4
        public void .ctor()
        {
            this.FullCargoThreshold = 0x3f66;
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
