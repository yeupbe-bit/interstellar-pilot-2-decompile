// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 2016
// ============================================================================
private class FleetHomeBaseFinder.FleetHomeBaseSearchOperation : UnitSearchOperation
{
    // ---- Fields ----
    private FactionAIBase <FactionAI>k__BackingField; // 0xA8
    private Fleet <Fleet>k__BackingField; // 0xB0

    // ---- Methods ----

    // RVA: 0x2107AE4 Offset: 0x2107AE4
    public FactionAIBase get_FactionAI()
    {
        return this.<FactionAI>k__BackingField;
    }

    // RVA: 0x2107AEC Offset: 0x2107AEC
    public void set_FactionAI(FactionAIBase value)
    {
        this.<FactionAI>k__BackingField = value;
        IL2CPP_WRITE_BARRIER((this + 0xA8), value); // tail call
        return;
    }

    // RVA: 0x2107AF4 Offset: 0x2107AF4
    public Fleet get_Fleet()
    {
        return this.<Fleet>k__BackingField;
    }

    // RVA: 0x2107AFC Offset: 0x2107AFC
    public void set_Fleet(Fleet value)
    {
        this.<Fleet>k__BackingField = value;
        IL2CPP_WRITE_BARRIER((this + 0xB0), value); // tail call
        return;
    }

    // RVA: 0x2107B04 Offset: 0x2107B04
    protected override void QueueUnitsInSector(Sector sector)
    {
        if ((*(0x3B0BCA2) & 1) != 0) {
            x0 = this;
            x1 = sector;
            x19 = this;
            x20 = sector;
            goto L_2107B70;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<UnitSearchOperationItem>.Enqueue()));
        *(0x3B0BCA2) = 1;
        L_2107B70:
        local_28 = 0;
        local_30 = 0;
        local_20 = 0;
        local_48 = 0;
        if (sector == 0) goto L_2107C54;
        t1 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(sector, 2);
        if (t1 == 0) goto L_2107C34;
        t2 = System.Collections.Generic.HashSet<object>.GetEnumerator(t1);
        local_20 = local_8;
        local_30 = local_18;
        x0 = t2;
        x22 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
        x23 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
        x24 = &slot(methodof(System.Collections.Generic.Queue<UnitSearchOperationItem>.Enqueue()));
        L_2107BD0:
        t3 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
        if ((t3 & 1) == 0) {
            x0 = t3;
            goto L_2107C28;
        }
        if (this.<FactionAI>k__BackingField == 0) {
            x0 = this.<FactionAI>k__BackingField;
            goto L_2107C4C;
        }
        t4 = Pixelfactor.IP.Engine.Factions.FactionAIBase.CanUnitBeHomeBase(this.<FactionAI>k__BackingField, sector);
        if ((t4 & 1) == 0) {
            x0 = t4;
            goto L_2107BD0;
        }
        local_48 = sector;
        IL2CPP_WRITE_BARRIER((sp + 0x48), sector);
        if (MEM64(this + 0x28) == 0) goto L_2107C50;
        System.Collections.Generic.Queue<UnitSearchOperationItem>.Enqueue(MEM64(this + 0x28), sector);
        goto L_2107BD0;
        L_2107C28:
        System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
        L_2107C34:
        return;
        L_2107C4C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_2107C50:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_2107C54:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        goto L_2107C6C;
        L_2107C6C:
        if (x1 != 1) {
            x19 = x0;
            goto L_2107CA0;
        }
        t5 = __cxa_begin_catch(x0);
        t6 = __cxa_end_catch(t5);
        System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
        if (MEM64(t5) == 0) goto L_2107C34;
        il2cpp_helper_0xAF5570(MEM64(t5));
        x19 = x0;
        L_2107CA0:
        x20 = 0;
        goto L_2107CAC;
        L_2107CAC:
        System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
        if (x20 != 0) goto L_2107CC4;
        _Unwind_Resume(x19);
        L_2107CC4:
        il2cpp_helper_0xAF5570(x20);
        il2cpp_helper_0x8B290C(x0);
    }

    // RVA: 0x2107CD0 Offset: 0x2107CD0
    protected override Nullable<float> ScoreUnit(Unit unit, float distance)
    {
        if (this.<FactionAI>k__BackingField == 0) {
            x0 = this.<FactionAI>k__BackingField;
            x1 = unit;
            x2 = distance;
            goto L_2107CFC;
        }
        goto MEM64(MEM64(this.<FactionAI>k__BackingField) + 0x428); // indirect jump / switch
        L_2107CFC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2107634 Offset: 0x2107634
    public void .ctor()
    {
        Pixelfactor.IP.Engine.Fleets.ActiveOrders.UnitSearchOperation.ctor(this); // tail call
        return;
    }
}
