// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.FleetOrders
// TypeDefIndex: 1829
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.FleetOrders
{
    public class ProtectOrder : MoveToOrder
    {
        // ---- Methods ----

        // RVA: 0x20853FC Offset: 0x20853FC
        public override string GetDescriptionForFaction(Faction faction, Sector currentSector)
        {
            if ((*(0x3B0B7D6) & 1) != 0) {
                x1 = faction;
                x19 = this;
                x2 = currentSector;
                x20 = currentSector;
                x21 = faction;
                goto L_2085478;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UnitNamer));
            IL2CPP_RUNTIME_CLASS_INIT("Protect [" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Protect " /* string literal */);
            *(0x3B0B7D6) = 1;
            L_2085478:
            if (MEM64(this + 0x70) == 0) goto L_2085650;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = MEM64(MEM64(this + 0x70) + 0x40);
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_208549C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = MEM64(MEM64(this + 0x70) + 0x40);
            x23 = &slot(typeof(UnityEngine.Object));
            L_208549C:
            t1 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_2085524;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_20854C0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_20854C0:
            t2 = UnityEngine.Object.op_Inequality(faction, 0);
            if (MEM64(this + 0x70) == 0) {
                x0 = t2;
                goto L_2085674;
            }
            if (MEM32(typeof(Pixelfactor.IP.UnitNamer) + 0xE0) != 0) {
                x19 = MEM64(MEM64(this + 0x70) + 0x40);
                x22 = t2;
                goto L_20854F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UnitNamer));
            x19 = MEM64(MEM64(this + 0x70) + 0x40);
            x22 = t2;
            L_20854F8:
            if ((x22 & 1) == 0) {
                x23 = &slot("Protect " /* string literal */);
                goto L_2085584;
            }
            t3 = Pixelfactor.IP.UnitNamer.GetFriendlyNameInBracketsAndFactionShortNameAndLastKnownSector(faction, currentSector, x19, 1, 0);
            x0 = t3;
            x23 = &slot("Protect " /* string literal */);
            goto L_2085590;
            L_2085524:
            if (MEM64(x19 + 0x70) == 0) goto L_2085674;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x19 + 0x70) + 0x38);
                goto L_2085540;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(MEM64(x19 + 0x70) + 0x38);
            L_2085540:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if (MEM64(x19 + 0x70) == 0) {
                x0 = t4;
                goto L_2085674;
            }
            if ((t4 & 1) == 0) {
                x21 = &slot("]" /* string literal */);
                x22 = &slot("Protect [" /* string literal */);
                x8 = MEM64(x19 + 0x70);
                goto L_20855B8;
            }
            if (MEM64(MEM64(x19 + 0x70) + 0x38) == 0) {
                x0 = MEM64(MEM64(x19 + 0x70) + 0x38);
                goto L_2085674;
            }
            t5 = Pixelfactor.IP.Engine.Fleet.GetFriendlyName(MEM64(MEM64(x19 + 0x70) + 0x38), 1);
            x0 = t5;
            x21 = &slot("]" /* string literal */);
            x22 = &slot("Protect [" /* string literal */);
            goto L_2085624;
            L_2085584:
            t6 = Pixelfactor.IP.UnitNamer.GetFriendlyNameAndFactionShortNameAndSector(x19);
            x0 = t6;
            L_2085590:
            return System.String.Concat(MEM64(x23), x0); // tail call
            L_20855B8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(x8 + 0x30);
                goto L_20855CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(x8 + 0x30);
            L_20855CC:
            t7 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t7 & 1) == 0) goto L_2085650;
            if (MEM64(x19 + 0x70) == 0) {
                x0 = t7;
                goto L_2085674;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                f10 = MEM32(MEM64(x19 + 0x70) + 0x14);
                f8 = MEM32(MEM64(x19 + 0x70) + 0x18);
                f9 = MEM32(MEM64(x19 + 0x70) + 0x1C);
                x19 = MEM64(MEM64(x19 + 0x70) + 0x30);
                goto L_208560C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            f10 = MEM32(MEM64(x19 + 0x70) + 0x14);
            f8 = MEM32(MEM64(x19 + 0x70) + 0x18);
            f9 = MEM32(MEM64(x19 + 0x70) + 0x1C);
            x19 = MEM64(MEM64(x19 + 0x70) + 0x30);
            L_208560C:
            t8 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatSectorAndPosition(x19, 0);
            x0 = t8;
            L_2085624:
            return System.String.Concat(MEM64(x22), x0, MEM64(x21)); // tail call
            L_2085650:
            goto MEM64(MEM64(x19) + 0x1A8); // indirect jump / switch
            L_2085674:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2085678 Offset: 0x2085678
        public override string GetDescription()
        {
            if ((*(0x3B0B7D7) & 1) != 0) {
                x20 = &slot("Protect" /* string literal */);
                goto L_20856A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Protect" /* string literal */);
            *(0x3B0B7D7) = 1;
            x20 = &slot("Protect" /* string literal */);
            L_20856A8:
            return MEM64(x20);
        }

        // RVA: 0x20856B8 Offset: 0x20856B8
        public override FleetOrderType get_OrderType()
        {
            return 0x12;
        }

        // RVA: 0x20856C0 Offset: 0x20856C0
        protected override ActiveFleetOrder createActiveFleetOrder()
        {
            if ((*(0x3B0B7D8) & 1) != 0) {
                x19 = this;
                goto L_20856EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<ActiveProtectOrder>()));
            *(0x3B0B7D8) = 1;
            L_20856EC:
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2085740;
            }
            t2 = UnityEngine.GameObject.AddComponent<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_2085740;
            }
            MEM64(t2 + 0x50) = this;
            IL2CPP_WRITE_BARRIER((t2 + 0x50), this);
            MEM64(t2 + 0x58) = this;
            IL2CPP_WRITE_BARRIER((t2 + 0x58), this);
            return t2;
            L_2085740:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2085744 Offset: 0x2085744
        public override bool IsRepeatable()
        {
            return 1;
        }

        // RVA: 0x208574C Offset: 0x208574C
        public override string Validate(Fleet fleet)
        {
            if ((*(0x3B0B7D9) & 1) != 0) {
                x19 = this;
                x20 = fleet;
                goto L_20857B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("Should not be assigning order to protect unit {0} in same fleet" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Null target sector" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Null sector target" /* string literal */);
            *(0x3B0B7D9) = 1;
            L_20857B0:
            if (MEM64(this + 0x70) == 0) goto L_2085800;
            t1 = Pixelfactor.IP.Engine.SectorTarget.GetTargetSector(MEM64(this + 0x70));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t1;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20857E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_20857E0:
            t2 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_208581C;
            }
            x8 = &slot("Null target sector" /* string literal */);
            goto L_2085808;
            L_2085800:
            x8 = &slot("Null sector target" /* string literal */);
            L_2085808:
            x0 = MEM64(x8);
            L_208580C:
            return x0;
            L_208581C:
            if (MEM64(this + 0x70) == 0) goto L_20858E4;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(MEM64(this + 0x70) + 0x40);
                goto L_2085838;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(MEM64(this + 0x70) + 0x40);
            L_2085838:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) {
                x0 = 0;
                goto L_208580C;
            }
            if (MEM64(this + 0x70) == 0) {
                x0 = 0;
                goto L_20858E4;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x21 = MEM64(MEM64(this + 0x70) + 0x40);
                goto L_2085878;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x21 = MEM64(MEM64(this + 0x70) + 0x40);
            L_2085878:
            t4 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(x21);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t4;
                goto L_208589C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t4;
            L_208589C:
            t5 = UnityEngine.Object.op_Equality(x21, fleet);
            if ((t5 & 1) == 0) {
                x0 = 0;
                goto L_208580C;
            }
            if (MEM64(this + 0x70) == 0) {
                x0 = 0;
                goto L_20858E4;
            }
            return System.String.Format("Should not be assigning order to protect unit {0} in same fleet" /* string literal */, MEM64(MEM64(this + 0x70) + 0x40)); // tail call
            L_20858E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20858E8 Offset: 0x20858E8
        public void .ctor()
        {
            MEM32(this + 0x24) = 0x3f000000;
            MEM32(this + 0x2C) = 0x43340000;
            MEM8(this + 0x58) = 1;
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
