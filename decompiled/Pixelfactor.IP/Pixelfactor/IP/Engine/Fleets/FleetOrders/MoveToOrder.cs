// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.FleetOrders
// TypeDefIndex: 1823
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.FleetOrders
{
    public class MoveToOrder : FleetOrder
    {
        // ---- Fields ----
        public float ArrivalThreshold; // 0x54
        public bool CompleteOnReachTarget; // 0x58
        public bool MatchTargetOrientation; // 0x59
        public Nullable<Vector3> PreferredRelativeVectorFromTarget; // 0x5C
        public SectorTarget Target; // 0x70

        // ---- Methods ----

        // RVA: 0x20843F0 Offset: 0x20843F0
        public override FleetOrderType get_OrderType()
        {
            return 13;
        }

        // RVA: 0x20843F8 Offset: 0x20843F8
        public override string GetDescription()
        {
            if ((*(0x3B0B7C7) & 1) != 0) {
                x20 = &slot("Move" /* string literal */);
                goto L_2084428;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Move" /* string literal */);
            *(0x3B0B7C7) = 1;
            x20 = &slot("Move" /* string literal */);
            L_2084428:
            return MEM64(x20);
        }

        // RVA: 0x2084438 Offset: 0x2084438
        public override string GetDescriptionForFaction(Faction faction, Sector currentSector)
        {
            if ((*(0x3B0B7C8) & 1) != 0) {
                x1 = faction;
                x19 = currentSector;
                x2 = currentSector;
                x20 = faction;
                x21 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20844C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UnitNamer));
            IL2CPP_RUNTIME_CLASS_INIT("} in " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Move to {" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Move to " /* string literal */);
            *(0x3B0B7C8) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_20844C0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20844D0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20844D0:
            t1 = UnityEngine.Object.op_Inequality(faction, 0);
            if ((t1 & 1) == 0) goto L_2084678;
            if (this.Target == 0) goto L_2084678;
            if (MEM8(this.Target + 0x10) == 0) {
                x0 = this.Target;
                x23 = &slot(typeof(Pixelfactor.IP.UnitNamer));
                goto L_2084594;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = MEM64(this.Target + 0x40);
                x23 = &slot(typeof(Pixelfactor.IP.UnitNamer));
                goto L_2084514;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = MEM64(this.Target + 0x40);
            x23 = &slot(typeof(Pixelfactor.IP.UnitNamer));
            L_2084514:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_2084678;
            if (this.Target == 0) {
                x0 = t2;
                goto L_20846A0;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(this.Target + 0x40);
                x22 = &slot("Move to " /* string literal */);
                goto L_208454C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(this.Target + 0x40);
            x22 = &slot("Move to " /* string literal */);
            L_208454C:
            t3 = Pixelfactor.IP.UnitNamer.GetFriendlyNameInBracketsAndFactionShortNameAndLastKnownSector(faction, currentSector, x21, 1, 0);
            return System.String.Concat(MEM64(x22), t3); // tail call
            L_2084594:
            t4 = Pixelfactor.IP.Engine.SectorTarget.GetTargetSector(x0);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = t4;
                goto L_20845B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = t4;
            L_20845B4:
            t5 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t5 & 1) == 0) goto L_2084678;
            if (MEM64(x21 + 0x70) == 0) {
                x0 = t5;
                goto L_20846A0;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                f10 = MEM32(MEM64(x21 + 0x70) + 0x14);
                f8 = MEM32(MEM64(x21 + 0x70) + 0x18);
                f9 = MEM32(MEM64(x21 + 0x70) + 0x1C);
                goto L_20845F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            f10 = MEM32(MEM64(x21 + 0x70) + 0x14);
            f8 = MEM32(MEM64(x21 + 0x70) + 0x18);
            f9 = MEM32(MEM64(x21 + 0x70) + 0x1C);
            L_20845F0:
            t6 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatSectorPosition(0);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t6;
                x24 = &slot("Move to {" /* string literal */);
                x25 = &slot("} in " /* string literal */);
                goto L_208462C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t6;
            x24 = &slot("Move to {" /* string literal */);
            x25 = &slot("} in " /* string literal */);
            L_208462C:
            t7 = Pixelfactor.IP.UnitNamer.GetSectorNameAndDistanceForFaction(faction, currentSector, x22, 0);
            return System.String.Concat(MEM64(x24), x21, MEM64(x25), t7); // tail call
            L_2084678:
            goto MEM64(MEM64(x21) + 0x1A8); // indirect jump / switch
            L_20846A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20846A4 Offset: 0x20846A4
        protected override ActiveFleetOrder createActiveFleetOrder()
        {
            if ((*(0x3B0B7C9) & 1) != 0) {
                x19 = this;
                goto L_20846D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<ActiveMoveToOrder>()));
            *(0x3B0B7C9) = 1;
            L_20846D0:
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2084714;
            }
            t2 = UnityEngine.GameObject.AddComponent<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_2084714;
            }
            MEM64(t2 + 0x50) = this;
            IL2CPP_WRITE_BARRIER((t2 + 0x50), this);
            return t2;
            L_2084714:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2084718 Offset: 0x2084718
        public override bool IsRepeatable()
        {
            return 1;
        }

        // RVA: 0x2084720 Offset: 0x2084720
        public void .ctor()
        {
            MEM32(this + 0x24) = 0x3f000000;
            MEM32(this + 0x2C) = 0x43340000;
            this.CompleteOnReachTarget = 1;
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
