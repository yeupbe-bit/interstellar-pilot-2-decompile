// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.FleetOrders
// TypeDefIndex: 1824
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.FleetOrders
{
    public class MoveToSectorOrder : FleetOrder
    {
        // ---- Fields ----
        public Sector TargetSector; // 0x58

        // ---- Methods ----

        // RVA: 0x2084760 Offset: 0x2084760
        public override FleetOrderType get_OrderType()
        {
            return 0x1d;
        }

        // RVA: 0x2084768 Offset: 0x2084768
        public override string GetDescription()
        {
            if ((*(0x3B0B7CA) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_20847B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Move to " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Move to [Unknown sector]" /* string literal */);
            *(0x3B0B7CA) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_20847B4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.TargetSector;
                goto L_20847C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.TargetSector;
            L_20847C8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2084804;
            if (this.TargetSector == 0) {
                x0 = t1;
                goto L_208481C;
            }
            return System.String.Concat("Move to " /* string literal */, MEM64(this.TargetSector + 0xB0)); // tail call
            L_2084804:
            return "Move to [Unknown sector]" /* string literal */;
            L_208481C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2084820 Offset: 0x2084820
        public override string GetDescriptionForFaction(Faction faction, Sector currentSector)
        {
            if ((*(0x3B0B7CB) & 1) != 0) {
                x1 = faction;
                x19 = currentSector;
                x2 = currentSector;
                x20 = faction;
                x21 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2084878;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UnitNamer));
            IL2CPP_RUNTIME_CLASS_INIT("Move to " /* string literal */);
            *(0x3B0B7CB) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2084878:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = this.TargetSector;
                goto L_208488C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = this.TargetSector;
            L_208488C:
            t1 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t1 & 1) == 0) goto L_20848F8;
            if (MEM32(typeof(Pixelfactor.IP.UnitNamer) + 0xE0) != 0) {
                x21 = &slot("Move to " /* string literal */);
                goto L_20848C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UnitNamer));
            x21 = &slot("Move to " /* string literal */);
            L_20848C0:
            t2 = Pixelfactor.IP.UnitNamer.GetSectorNameAndDistanceForFaction(faction, currentSector, x22, 0);
            return System.String.Concat(MEM64(x21), t2); // tail call
            L_20848F8:
            goto MEM64(MEM64(x21) + 0x1A8); // indirect jump / switch
        }

        // RVA: 0x2084914 Offset: 0x2084914
        protected override ActiveFleetOrder createActiveFleetOrder()
        {
            if ((*(0x3B0B7CC) & 1) != 0) {
                x19 = this;
                goto L_2084940;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<ActiveMoveToSectorOrder>()));
            *(0x3B0B7CC) = 1;
            L_2084940:
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2084984;
            }
            t2 = UnityEngine.GameObject.AddComponent<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_2084984;
            }
            MEM64(t2 + 0x50) = this;
            IL2CPP_WRITE_BARRIER((t2 + 0x50), this);
            return t2;
            L_2084984:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2084988 Offset: 0x2084988
        public override bool IsRepeatable()
        {
            return 1;
        }

        // RVA: 0x2084990 Offset: 0x2084990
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
