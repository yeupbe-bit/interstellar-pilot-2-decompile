// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Broadcasting
// TypeDefIndex: 2276
// ============================================================================
namespace Pixelfactor.IP.Engine.Broadcasting
{
    public class Broadcast
    {
        // ---- Fields ----
        private int <Id>k__BackingField; // 0x10
        private BroadcastType <Type>k__BackingField; // 0x14
        private int <Range>k__BackingField; // 0x18
        private Unit <SenderUnit>k__BackingField; // 0x20
        private Faction <SenderFaction>k__BackingField; // 0x28
        private Person <SenderPerson>k__BackingField; // 0x30
        private Fleet <SenderFleet>k__BackingField; // 0x38
        private float <TimeOfCall>k__BackingField; // 0x40
        private Sector <Sector>k__BackingField; // 0x48
        private Vector3 <SectorPosition>k__BackingField; // 0x50
        private Faction <AttackingFaction>k__BackingField; // 0x60
        private Faction <SubjectFaction>k__BackingField; // 0x68
        private Unit <SubjectUnit>k__BackingField; // 0x70

        // ---- Methods ----

        // RVA: 0x2147DB0 Offset: 0x2147DB0
        public int get_Id()
        {
            return this.<Id>k__BackingField;
        }

        // RVA: 0x2147DB8 Offset: 0x2147DB8
        public void set_Id(int value)
        {
            this.<Id>k__BackingField = value;
            return;
        }

        // RVA: 0x2147DC0 Offset: 0x2147DC0
        public BroadcastType get_Type()
        {
            return this.<Type>k__BackingField;
        }

        // RVA: 0x2147DC8 Offset: 0x2147DC8
        public void set_Type(BroadcastType value)
        {
            this.<Type>k__BackingField = value;
            return;
        }

        // RVA: 0x2147DD0 Offset: 0x2147DD0
        public int get_Range()
        {
            return this.<Range>k__BackingField;
        }

        // RVA: 0x2147DD8 Offset: 0x2147DD8
        public void set_Range(int value)
        {
            this.<Range>k__BackingField = value;
            return;
        }

        // RVA: 0x2147DE0 Offset: 0x2147DE0
        public Unit get_SenderUnit()
        {
            return this.<SenderUnit>k__BackingField;
        }

        // RVA: 0x2147DE8 Offset: 0x2147DE8
        public void set_SenderUnit(Unit value)
        {
            this.<SenderUnit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x2147DF0 Offset: 0x2147DF0
        public Faction get_SenderFaction()
        {
            return this.<SenderFaction>k__BackingField;
        }

        // RVA: 0x2147DF8 Offset: 0x2147DF8
        public void set_SenderFaction(Faction value)
        {
            this.<SenderFaction>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x28), value); // tail call
            return;
        }

        // RVA: 0x2147E00 Offset: 0x2147E00
        public Person get_SenderPerson()
        {
            return this.<SenderPerson>k__BackingField;
        }

        // RVA: 0x2147E08 Offset: 0x2147E08
        public void set_SenderPerson(Person value)
        {
            this.<SenderPerson>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x30), value); // tail call
            return;
        }

        // RVA: 0x2147E10 Offset: 0x2147E10
        public Fleet get_SenderFleet()
        {
            return this.<SenderFleet>k__BackingField;
        }

        // RVA: 0x2147E18 Offset: 0x2147E18
        public void set_SenderFleet(Fleet value)
        {
            this.<SenderFleet>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x38), value); // tail call
            return;
        }

        // RVA: 0x2147E20 Offset: 0x2147E20
        public float get_TimeOfCall()
        {
            return this;
        }

        // RVA: 0x2147E28 Offset: 0x2147E28
        public void set_TimeOfCall(float value)
        {
            this.<TimeOfCall>k__BackingField = f0;
            return;
        }

        // RVA: 0x2147E30 Offset: 0x2147E30
        public Sector get_Sector()
        {
            return this.<Sector>k__BackingField;
        }

        // RVA: 0x2147E38 Offset: 0x2147E38
        public void set_Sector(Sector value)
        {
            this.<Sector>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x48), value); // tail call
            return;
        }

        // RVA: 0x2147E40 Offset: 0x2147E40
        public Vector3 get_SectorPosition()
        {
            return this;
        }

        // RVA: 0x2147E4C Offset: 0x2147E4C
        public void set_SectorPosition(Vector3 value)
        {
            this.<SectorPosition>k__BackingField = f0;
            MEM64(this + 0x58) = f1;
            MEM32(this + 0x58) = f2;
            return;
        }

        // RVA: 0x2147E58 Offset: 0x2147E58
        public Faction get_AttackingFaction()
        {
            return this.<AttackingFaction>k__BackingField;
        }

        // RVA: 0x2147E60 Offset: 0x2147E60
        internal void set_AttackingFaction(Faction value)
        {
            this.<AttackingFaction>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x60), value); // tail call
            return;
        }

        // RVA: 0x2147E68 Offset: 0x2147E68
        public Faction get_SubjectFaction()
        {
            return this.<SubjectFaction>k__BackingField;
        }

        // RVA: 0x2147E70 Offset: 0x2147E70
        public void set_SubjectFaction(Faction value)
        {
            this.<SubjectFaction>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x68), value); // tail call
            return;
        }

        // RVA: 0x2147E78 Offset: 0x2147E78
        public Unit get_SubjectUnit()
        {
            return this.<SubjectUnit>k__BackingField;
        }

        // RVA: 0x2147E80 Offset: 0x2147E80
        public void set_SubjectUnit(Unit value)
        {
            this.<SubjectUnit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x70), value); // tail call
            return;
        }

        // RVA: 0x2147E88 Offset: 0x2147E88
        public bool get_IsValid()
        {
            if ((*(0x3B0BF1C) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2147EBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BF1C) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2147EBC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.<SenderFaction>k__BackingField;
                goto L_2147ED0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.<SenderFaction>k__BackingField;
            L_2147ED0:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_2147EEC;
            L_2147EE4:
            x0 = 0;
            goto L_2147F74;
            L_2147EEC:
            if (this.<Type>k__BackingField != 3) goto L_2147F70;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.<SubjectUnit>k__BackingField;
                goto L_2147F0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.<SubjectUnit>k__BackingField;
            L_2147F0C:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t2 & 1) != 0) goto L_2147EE4;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.<SubjectFaction>k__BackingField;
                goto L_2147F34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.<SubjectFaction>k__BackingField;
            L_2147F34:
            t3 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t3 & 1) != 0) goto L_2147EE4;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = this.<SenderUnit>k__BackingField;
                goto L_2147F5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = this.<SenderUnit>k__BackingField;
            L_2147F5C:
            t4 = UnityEngine.Object.op_Equality(x19, 0);
            if ((t4 & 1) != 0) goto L_2147EE4;
            L_2147F70:
            x0 = 1;
            L_2147F74:
            return x0;
        }

        // RVA: 0x2147F80 Offset: 0x2147F80
        public void .ctor()
        {
            this.<Id>k__BackingField = -1;
            this.<Range>k__BackingField = 1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
