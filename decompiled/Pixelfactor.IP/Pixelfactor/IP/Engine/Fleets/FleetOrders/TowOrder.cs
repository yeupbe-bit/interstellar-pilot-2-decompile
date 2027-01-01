// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.FleetOrders
// TypeDefIndex: 1838
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.FleetOrders
{
    public class TowOrder : FleetOrder
    {
        // ---- Fields ----
        public Unit TargetUnit; // 0x58
        public SectorTarget Destination; // 0x60

        // ---- Methods ----

        // RVA: 0x2086220 Offset: 0x2086220
        public override FleetOrderType get_OrderType()
        {
            return 0x26;
        }

        // RVA: 0x2086228 Offset: 0x2086228
        protected override ActiveFleetOrder createActiveFleetOrder()
        {
            if ((*(0x3B0B7EA) & 1) != 0) {
                x19 = this;
                goto L_2086254;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<ActiveTowOrder>()));
            *(0x3B0B7EA) = 1;
            L_2086254:
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2086298;
            }
            t2 = UnityEngine.GameObject.AddComponent<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_2086298;
            }
            MEM64(t2 + 0x50) = this;
            IL2CPP_WRITE_BARRIER((t2 + 0x50), this);
            return t2;
            L_2086298:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x208629C Offset: 0x208629C
        protected override bool CanBeStackedOnInternal()
        {
            return 1;
        }

        // RVA: 0x20862A4 Offset: 0x20862A4
        public override bool get_CanSpendCredits()
        {
            return 0;
        }

        // RVA: 0x20862AC Offset: 0x20862AC
        public override string GetDescriptionForFaction(Faction faction, Sector currentSector)
        {
            if ((*(0x3B0B7EB) & 1) != 0) {
                x1 = faction;
                x19 = currentSector;
                x2 = currentSector;
                x20 = faction;
                x21 = this;
                x27 = &slot(typeof(UnityEngine.Object));
                goto L_2086348;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UnitNamer));
            IL2CPP_RUNTIME_CLASS_INIT(" in " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" to " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Tow" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Tow " /* string literal */);
            *(0x3B0B7EB) = 1;
            x27 = &slot(typeof(UnityEngine.Object));
            L_2086348:
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x22 = this.TargetUnit;
                goto L_208635C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x22 = this.TargetUnit;
            L_208635C:
            t1 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t1 & 1) == 0) goto L_2086394;
            return "Tow" /* string literal */;
            L_2086394:
            if (this.Destination == 0) {
                x23 = &slot("Tow " /* string literal */);
                x26 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_20864B8;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x22 = MEM64(this.Destination + 0x40);
                x23 = &slot("Tow " /* string literal */);
                x26 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_20863C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x22 = MEM64(this.Destination + 0x40);
            x23 = &slot("Tow " /* string literal */);
            x26 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_20863C0:
            t2 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t2 & 1) != 0) {
                x24 = &slot(typeof(Pixelfactor.IP.UnitNamer));
                x25 = &slot(" to " /* string literal */);
                goto L_208641C;
            }
            if (this.Destination == 0) {
                x0 = t2;
                goto L_2086740;
            }
            if (MEM64(this.Destination + 0x40) == 0) {
                x0 = t2;
                goto L_2086740;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x22 = MEM64(MEM64(this.Destination + 0x40) + 0x20);
                x24 = &slot(typeof(Pixelfactor.IP.UnitNamer));
                x25 = &slot(" to " /* string literal */);
                goto L_2086408;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x22 = MEM64(MEM64(this.Destination + 0x40) + 0x20);
            x24 = &slot(typeof(Pixelfactor.IP.UnitNamer));
            x25 = &slot(" to " /* string literal */);
            L_2086408:
            t3 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t3 & 1) == 0) goto L_2086504;
            L_208641C:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = this.TargetUnit;
                goto L_2086430;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = this.TargetUnit;
            L_2086430:
            t4 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(x22, 1);
            if (this.Destination == 0) {
                x0 = t4;
                goto L_2086740;
            }
            t5 = Pixelfactor.IP.Engine.SectorTarget.GetTargetSector(this.Destination);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = t4;
                x22 = t5;
                goto L_2086470;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = t4;
            x22 = t5;
            L_2086470:
            t6 = Pixelfactor.IP.UnitNamer.GetSectorNameAndDistanceForFaction(faction, currentSector, x22, 0);
            return System.String.Concat(MEM64(x23), x21, MEM64(x25), t6); // tail call
            L_20864B8:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x19 = MEM64(x21 + 0x58);
                goto L_20864CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x19 = MEM64(x21 + 0x58);
            L_20864CC:
            t7 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(x19, 1);
            return System.String.Concat(MEM64(x23), t7); // tail call
            L_2086504:
            il2cpp_helper_0xB0E9F0(typeof(string[]));
            if (x0 == 0) goto L_2086740;
            if (MEM64(x23) == 0) {
                x1 = MEM64(x23);
                x22 = x0;
                goto L_208654C;
            }
            il2cpp_helper_0xB0EA84(MEM64(x23));
            if (x0 == 0) goto L_2086748;
            x1 = MEM64(x23);
            x22 = x0;
            x8 = MEM64(x23);
            goto L_2086550;
            L_208654C:
            x8 = 0;
            L_2086550:
            if (MEM32(x22 + 0x18) == 0) goto L_2086744;
            MEM64(x22 + 0x20) = x8;
            IL2CPP_WRITE_BARRIER((x22 + 0x20), x1);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x23 = MEM64(x21 + 0x58);
                goto L_2086578;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x23 = MEM64(x21 + 0x58);
            L_2086578:
            t8 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(x23, 1);
            if (t8 == 0) {
                x0 = t8;
                x23 = t8;
                goto L_20865A4;
            }
            il2cpp_helper_0xB0EA84(t8);
            if (x0 == 0) goto L_2086748;
            x23 = t8;
            L_20865A4:
            if (MEM32(x22 + 0x18) <= 1) goto L_2086744;
            MEM64(x22 + 0x28) = x23;
            IL2CPP_WRITE_BARRIER((x22 + 0x28), x23);
            if (MEM64(x25) == 0) {
                x1 = MEM64(x25);
                goto L_20865EC;
            }
            il2cpp_helper_0xB0EA84(MEM64(x25));
            if (x0 == 0) goto L_2086748;
            x1 = MEM64(x25);
            x8 = MEM64(x25);
            goto L_20865F0;
            L_20865EC:
            x8 = 0;
            L_20865F0:
            if (MEM32(x22 + 0x18) <= 2) goto L_2086744;
            MEM64(x22 + 0x30) = x8;
            IL2CPP_WRITE_BARRIER((x22 + 0x30), x1);
            if (MEM64(x21 + 0x60) == 0) goto L_2086740;
            t9 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(MEM64(MEM64(x21 + 0x60) + 0x40), 1);
            if (t9 == 0) {
                x0 = t9;
                x23 = t9;
                goto L_208663C;
            }
            il2cpp_helper_0xB0EA84(t9);
            if (x0 == 0) goto L_2086748;
            x23 = t9;
            L_208663C:
            if (MEM32(x22 + 0x18) <= 3) goto L_2086744;
            MEM64(x22 + 0x38) = x23;
            IL2CPP_WRITE_BARRIER((x22 + 0x38), x23);
            if (" in " /* string literal */ == 0) {
                x1 = " in " /* string literal */;
                goto L_208668C;
            }
            il2cpp_helper_0xB0EA84(" in " /* string literal */);
            if (x0 == 0) goto L_2086748;
            x1 = " in " /* string literal */;
            x8 = " in " /* string literal */;
            goto L_2086690;
            L_208668C:
            x8 = 0;
            L_2086690:
            if (MEM32(x22 + 0x18) <= 4) goto L_2086744;
            MEM64(x22 + 0x40) = x8;
            IL2CPP_WRITE_BARRIER((x22 + 0x40), x1);
            if (MEM64(x21 + 0x60) == 0) {
                x0 = MEM64(x21 + 0x60);
                goto L_2086740;
            }
            t10 = Pixelfactor.IP.Engine.SectorTarget.GetTargetSector(MEM64(x21 + 0x60));
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = t10;
                goto L_20866D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = t10;
            L_20866D0:
            t11 = Pixelfactor.IP.UnitNamer.GetSectorNameAndDistanceForFaction(faction, x19, x21, 0);
            if (t11 == 0) {
                x0 = t11;
                x19 = t11;
                goto L_2086704;
            }
            il2cpp_helper_0xB0EA84(t11);
            if (x0 == 0) goto L_2086748;
            x19 = t11;
            L_2086704:
            if (MEM32(x22 + 0x18) <= 5) goto L_2086744;
            MEM64(x22 + 0x48) = x19;
            IL2CPP_WRITE_BARRIER((x22 + 0x48), x19);
            return System.String.Concat(x22); // tail call
            L_2086740:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2086744:
            il2cpp_helper_0xB0EBC8(x0);
            L_2086748:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x2086754 Offset: 0x2086754
        public override string GetDescription()
        {
            if ((*(0x3B0B7EC) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_20867BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(" to " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Tow" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Tow " /* string literal */);
            *(0x3B0B7EC) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_20867BC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.TargetUnit;
                goto L_20867D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.TargetUnit;
            L_20867D0:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_2086800;
            return "Tow" /* string literal */;
            L_2086800:
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x20 = this.TargetUnit;
                x22 = this.Destination;
                goto L_208681C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x20 = this.TargetUnit;
            x22 = this.Destination;
            L_208681C:
            t2 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(x20, 1);
            if (x22 == 0) {
                x20 = t2;
                x21 = &slot("Tow " /* string literal */);
                goto L_208687C;
            }
            if (this.Destination == 0) {
                x0 = this.Destination;
                goto L_2086898;
            }
            t3 = Pixelfactor.IP.Engine.SectorTarget.GetTargetSector(this.Destination);
            if (t3 == 0) {
                x0 = t3;
                goto L_2086898;
            }
            return System.String.Concat("Tow " /* string literal */, t2, " to " /* string literal */, MEM64(t3 + 0xB0)); // tail call
            L_208687C:
            return System.String.Concat(MEM64(x21), x20); // tail call
            L_2086898:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x208689C Offset: 0x208689C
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
