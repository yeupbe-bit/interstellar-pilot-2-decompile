// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions.Bounty
// TypeDefIndex: 2041
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions.Bounty
{
    public class FactionBountyItem
    {
        // ---- Fields ----
        private Faction <Source>k__BackingField; // 0x10
        private Person <Person>k__BackingField; // 0x18
        private int <Bounty>k__BackingField; // 0x20
        private Sector <LastKnownSector>k__BackingField; // 0x28
        private Nullable<Vector3> <LastKnownSectorPosition>k__BackingField; // 0x30
        private Unit <LastKnownPilottedShip>k__BackingField; // 0x40
        private Nullable<double> <TimeOfLastSighting>k__BackingField; // 0x48

        // ---- Methods ----

        // RVA: 0x210EFF0 Offset: 0x210EFF0
        public Faction get_Source()
        {
            return this.<Source>k__BackingField;
        }

        // RVA: 0x210EFF8 Offset: 0x210EFF8
        public void set_Source(Faction value)
        {
            this.<Source>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x210F000 Offset: 0x210F000
        public Person get_Person()
        {
            return this.<Person>k__BackingField;
        }

        // RVA: 0x210F008 Offset: 0x210F008
        public void set_Person(Person value)
        {
            this.<Person>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x210F010 Offset: 0x210F010
        public int get_Bounty()
        {
            return this.<Bounty>k__BackingField;
        }

        // RVA: 0x210F018 Offset: 0x210F018
        public void set_Bounty(int value)
        {
            this.<Bounty>k__BackingField = value;
            return;
        }

        // RVA: 0x210EEB8 Offset: 0x210EEB8
        public bool get_IsValid()
        {
            if ((*(0x3B0BCD9) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_210EEEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BCD9) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_210EEEC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.<Person>k__BackingField;
                goto L_210EF00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.<Person>k__BackingField;
            L_210EF00:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_210EF54;
            if (this.<Person>k__BackingField == 0) {
                x0 = this.<Person>k__BackingField;
                goto L_210EF64;
            }
            t2 = Pixelfactor.IP.Engine.Person.get_IsActiveInGame(this.<Person>k__BackingField);
            if ((t2 & 1) == 0) goto L_210EF54;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = this.<Source>k__BackingField;
                goto L_210EF3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = this.<Source>k__BackingField;
            L_210EF3C:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
            L_210EF54:
            return 0;
            L_210EF64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x210F020 Offset: 0x210F020
        public Sector get_LastKnownSector()
        {
            return this.<LastKnownSector>k__BackingField;
        }

        // RVA: 0x210F028 Offset: 0x210F028
        public void set_LastKnownSector(Sector value)
        {
            this.<LastKnownSector>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x28), value); // tail call
            return;
        }

        // RVA: 0x210F030 Offset: 0x210F030
        public Nullable<Vector3> get_LastKnownSectorPosition()
        {
            return this.<LastKnownSectorPosition>k__BackingField;
        }

        // RVA: 0x210F03C Offset: 0x210F03C
        public void set_LastKnownSectorPosition(Nullable<Vector3> value)
        {
            this.<LastKnownSectorPosition>k__BackingField = value;
            MEM64(this + 0x38) = x2;
            return;
        }

        // RVA: 0x210F044 Offset: 0x210F044
        public Unit get_LastKnownPilottedShip()
        {
            return this.<LastKnownPilottedShip>k__BackingField;
        }

        // RVA: 0x210F04C Offset: 0x210F04C
        public void set_LastKnownPilottedShip(Unit value)
        {
            this.<LastKnownPilottedShip>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x40), value); // tail call
            return;
        }

        // RVA: 0x210F054 Offset: 0x210F054
        public Nullable<double> get_TimeOfLastSighting()
        {
            return this.<TimeOfLastSighting>k__BackingField;
        }

        // RVA: 0x210F060 Offset: 0x210F060
        public void set_TimeOfLastSighting(Nullable<double> value)
        {
            this.<TimeOfLastSighting>k__BackingField = value;
            MEM64(this + 0x50) = x2;
            return;
        }

        // RVA: 0x210F068 Offset: 0x210F068
        public void UpdateLastKnownPilottedShipAndPosition(Unit unit)
        {
            if ((*(0x3B0BCDA) & 1) != 0) {
                x1 = unit;
                x19 = this;
                x20 = unit;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_210F0A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BCDA) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_210F0A4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_210F0B4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_210F0B4:
            t1 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t1 & 1) == 0) goto L_210F108;
            if (unit == 0) {
                x0 = t1;
                goto L_210F13C;
            }
            this.<LastKnownSector>k__BackingField = MEM64(unit + 0x20);
            IL2CPP_WRITE_BARRIER((this + 0x28), MEM64(unit + 0x20));
            t2 = INDIRECT_CALL(MEM64(MEM64(unit) + 0x1B8))(unit, MEM64(MEM64(unit) + 0x1C0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.Engine.Factions.Bounty.FactionBountyItem.UpdateLastKnownPosition(this, MEM64(unit + 0x20), x2); // tail call
            return;
            L_210F108:
            this.<LastKnownSector>k__BackingField = 0;
            IL2CPP_WRITE_BARRIER((this + 0x28), 0);
            this.<LastKnownPilottedShip>k__BackingField = 0;
            IL2CPP_WRITE_BARRIER((this + 0x40), 0);
            MEM64((this + 0x40) - 0x10) = 0;
            MEM64((this + 0x40) - 0x8) = 0;
            return;
            L_210F13C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x210F140 Offset: 0x210F140
        public void UpdateLastKnownPosition(Sector sector, Vector3 position)
        {
            if ((*(0x3B0BCDB) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x19 = this;
                x2 = position;
                x20 = sector;
                x21 = &slot(methodof(System.Nullable<Vector3>..ctor()));
                goto L_210F194;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>..ctor()));
            *(0x3B0BCDB) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x21 = &slot(methodof(System.Nullable<Vector3>..ctor()));
            L_210F194:
            this.<LastKnownSector>k__BackingField = sector;
            IL2CPP_WRITE_BARRIER((this + 0x28), sector);
            local_0 = 0;
            local_8 = 0;
            System.Nullable<Vector3>.ctor(sp, MEM64(x21));
            MEM64((this + 0x28) + 0x8) = 0;
            return;
        }

        // RVA: 0x210ED18 Offset: 0x210ED18
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
