// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.FleetOrders
// TypeDefIndex: 1802
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.FleetOrders
{
    public class AttackTargetOrder : FleetOrder
    {
        // ---- Fields ----
        public float AttackPriority; // 0x54
        public bool CompleteWhenNotHostile; // 0x58
        public bool CompleteWhenChangedFaction; // 0x59
        public Unit TargetUnit; // 0x60

        // ---- Methods ----

        // RVA: 0x20816C4 Offset: 0x20816C4
        public override FleetOrderType get_OrderType()
        {
            return 8;
        }

        // RVA: 0x20816CC Offset: 0x20816CC
        public override string GetDescription()
        {
            if ((*(0x3B0B791) & 1) != 0) {
                x20 = &slot("Attack" /* string literal */);
                goto L_20816FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Attack" /* string literal */);
            *(0x3B0B791) = 1;
            x20 = &slot("Attack" /* string literal */);
            L_20816FC:
            return MEM64(x20);
        }

        // RVA: 0x208170C Offset: 0x208170C
        public override string GetDescriptionForFaction(Faction faction, Sector currentSector)
        {
            if ((*(0x3B0B792) & 1) != 0) {
                x1 = faction;
                x19 = currentSector;
                x2 = currentSector;
                x20 = faction;
                x21 = this;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_2081764;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UnitNamer));
            IL2CPP_RUNTIME_CLASS_INIT("Attack " /* string literal */);
            *(0x3B0B792) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_2081764:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = this.TargetUnit;
                goto L_2081778;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = this.TargetUnit;
            L_2081778:
            t1 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t1 & 1) == 0) goto L_20817FC;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.UnitNamer));
                goto L_20817A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = &slot(typeof(Pixelfactor.IP.UnitNamer));
            L_20817A4:
            t2 = UnityEngine.Object.op_Inequality(faction, 0);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.TargetUnit;
                x22 = t2;
                goto L_20817D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.TargetUnit;
            x22 = t2;
            L_20817D0:
            if ((x22 & 1) == 0) {
                x23 = &slot("Attack " /* string literal */);
                goto L_2081818;
            }
            t3 = Pixelfactor.IP.UnitNamer.GetFriendlyNameInBracketsAndFactionShortNameAndLastKnownSector(faction, currentSector, x21, 1, 0);
            x0 = t3;
            x23 = &slot("Attack " /* string literal */);
            goto L_2081824;
            L_20817FC:
            goto MEM64(MEM64(x21) + 0x1A8); // indirect jump / switch
            L_2081818:
            t4 = Pixelfactor.IP.UnitNamer.GetFriendlyNameAndFactionShortNameAndSector(x21);
            x0 = t4;
            L_2081824:
            return System.String.Concat(MEM64(x23), x0); // tail call
        }

        // RVA: 0x2081844 Offset: 0x2081844
        protected override ActiveFleetOrder createActiveFleetOrder()
        {
            if ((*(0x3B0B793) & 1) != 0) {
                x19 = this;
                goto L_2081870;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<ActiveAttackTargetOrder>()));
            *(0x3B0B793) = 1;
            L_2081870:
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_20818B4;
            }
            t2 = UnityEngine.GameObject.AddComponent<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_20818B4;
            }
            MEM64(t2 + 0x50) = this;
            IL2CPP_WRITE_BARRIER((t2 + 0x50), this);
            return t2;
            L_20818B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20818B8 Offset: 0x20818B8
        public override bool get_IsOffensive()
        {
            return 1;
        }

        // RVA: 0x20818C0 Offset: 0x20818C0
        public void .ctor()
        {
            this.CompleteWhenNotHostile = 0x101;
            MEM32(this + 0x24) = 0x3f000000;
            MEM8(this + 0x18) = 1;
            MEM8(this + 0x20) = 1;
            MEM8(this + 0x28) = 1;
            MEM8(this + 0x34) = 1;
            MEM32(this + 0x38) = 1;
            MEM32(this + 0x2C) = 0x43340000;
            MEM32(this + 0x48) = -1;
            MEM64(this + 0x50) = -0xffff0000bde0;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
