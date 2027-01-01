// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Core.Units
// TypeDefIndex: 2180
// ============================================================================
namespace Pixelfactor.IP.Engine.Core.Units
{
    public class KillData
    {
        // ---- Fields ----
        private Faction <KillerFaction>k__BackingField; // 0x10
        private Unit <KillerUnit>k__BackingField; // 0x18
        private List<KilledPerson> <KilledPeople>k__BackingField; // 0x20
        private List<KilledUnit> <KilledUnits>k__BackingField; // 0x28
        private DamageDirectType <DamageDirectType>k__BackingField; // 0x30

        // ---- Methods ----

        // RVA: 0x2131520 Offset: 0x2131520
        public Faction get_KillerFaction()
        {
            return this.<KillerFaction>k__BackingField;
        }

        // RVA: 0x2131528 Offset: 0x2131528
        public void set_KillerFaction(Faction value)
        {
            this.<KillerFaction>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x2131530 Offset: 0x2131530
        public Unit get_KillerUnit()
        {
            return this.<KillerUnit>k__BackingField;
        }

        // RVA: 0x2131538 Offset: 0x2131538
        public void set_KillerUnit(Unit value)
        {
            this.<KillerUnit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x2131540 Offset: 0x2131540
        public List<KilledPerson> get_KilledPeople()
        {
            return this.<KilledPeople>k__BackingField;
        }

        // RVA: 0x2131548 Offset: 0x2131548
        public void set_KilledPeople(List<KilledPerson> value)
        {
            this.<KilledPeople>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x2131550 Offset: 0x2131550
        public List<KilledUnit> get_KilledUnits()
        {
            return this.<KilledUnits>k__BackingField;
        }

        // RVA: 0x2131558 Offset: 0x2131558
        public void set_KilledUnits(List<KilledUnit> value)
        {
            this.<KilledUnits>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x28), value); // tail call
            return;
        }

        // RVA: 0x2131560 Offset: 0x2131560
        public DamageDirectType get_DamageDirectType()
        {
            return this.<DamageDirectType>k__BackingField;
        }

        // RVA: 0x2131568 Offset: 0x2131568
        public void set_DamageDirectType(DamageDirectType value)
        {
            this.<DamageDirectType>k__BackingField = value;
            return;
        }

        // RVA: 0x2131570 Offset: 0x2131570
        public void .ctor()
        {
            if ((*(0x3B0BE26) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<KilledPerson>));
                goto L_21315C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<KilledPerson>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<KilledUnit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<KilledPerson>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<KilledUnit>));
            *(0x3B0BE26) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<KilledPerson>));
            L_21315C8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2131644;
            System.Collections.Generic.List<KilledPerson>.ctor(x0);
            this.<KilledPeople>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<KilledUnit>));
            if (x0 == 0) goto L_2131644;
            System.Collections.Generic.List<KilledUnit>.ctor(x0);
            this.<KilledUnits>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            System.Object.ctor(this); // tail call
            return;
            L_2131644:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
