// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1975
// ============================================================================
private sealed class FactionIntel.<get_AllDiscoveredUnitsExcludingOwned>d__61 : IEnumerable<Unit>, IEnumerable, IEnumerator<Unit>, IEnumerator, IDisposable
{
    // ---- Fields ----
    private int <>1__state; // 0x10
    private Unit <>2__current; // 0x18
    private int <>l__initialThreadId; // 0x20
    public FactionIntel <>4__this; // 0x28
    private Dictionary.KeyCollection.Enumerator<int, FactionIntel.DiscoveredUnitData> <>7__wrap1; // 0x30

    // ---- Methods ----

    // RVA: 0x20F633C Offset: 0x20F633C
    public void .ctor(int <>1__state)
    {
        System.Object.ctor(this);
        this.<>1__state = <>1__state;
        t1 = System.Environment.get_CurrentManagedThreadId();
        this.<>l__initialThreadId = t1;
        return;
    }

    // RVA: 0x20F9258 Offset: 0x20F9258
    private void System.IDisposable.Dispose()
    {
        if (this.<>1__state == 1) goto L_20F926C;
        if (this.<>1__state != 3) goto L_20F9270;
        L_20F926C:
        Pixelfactor.IP.Engine.Factions.FactionIntel.<get_AllDiscoveredUnitsExcludingOwned>d__61.<>m__Finally1(this); // tail call
        return;
        L_20F9270:
        return;
    }

    // RVA: 0x20F9274 Offset: 0x20F9274
    private bool MoveNext()
    {
        local_48 = this;
        if ((*(0x3B0BC27) & 1) != 0) {
            x0 = this;
            x19 = 0x3b0b000;
            x20 = this;
            x8 = *(0x3B0BC27);
            goto L_20F92F0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionIntel.DiscoveredUnitData>.get_Keys()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.KeyCollection.Enumerator<int, FactionIntel.DiscoveredUnitData>.MoveNext()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.KeyCollection.Enumerator<int, FactionIntel.DiscoveredUnitData>.get_Current()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.KeyCollection<int, FactionIntel.DiscoveredUnitData>.GetEnumerator()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0BC27) = 1;
        x19 = 0x3b0b000;
        x8 = 1;
        L_20F92F0:
        local_38 = 0;
        local_40 = (sp + 0x48);
        if (this.<>1__state == 1) {
            x23 = this.<>4__this;
            goto L_20F9374;
        }
        if (this.<>1__state != 0) goto L_20F9520;
        this.<>1__state = -1;
        if (this.<>4__this == 0) goto L_20F94B4;
        if (MEM64(this.<>4__this + 0x50) == 0) {
            x0 = MEM64(this.<>4__this + 0x50);
            goto L_20F94B8;
        }
        t1 = System.Collections.Generic.Dictionary<int, FactionIntel.DiscoveredUnitData>.get_Keys(MEM64(this.<>4__this + 0x50));
        if (t1 == 0) {
            x0 = t1;
            goto L_20F94BC;
        }
        t2 = System.Collections.Generic.Dictionary.KeyCollection<int, FactionIntel.DiscoveredUnitData>.GetEnumerator(t1);
        local_20 = local_8;
        local_30 = local_18;
        MEM64(this + 0x40) = local_18;
        this.<>7__wrap1 = local_8;
        IL2CPP_WRITE_BARRIER((this + 0x30), 0);
        x23 = this.<>4__this;
        L_20F9374:
        this.<>1__state = -3;
        x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
        x24 = &slot(methodof(System.Collections.Generic.Dictionary.KeyCollection.Enumerator<int, FactionIntel.DiscoveredUnitData>.MoveNext()));
        x25 = &slot(typeof(UnityEngine.Object));
        x26 = 0x3b06000;
        x27 = 1;
        L_20F939C:
        t3 = System.Collections.Generic.Dictionary.KeyCollection.Enumerator<int, FactionIntel.DiscoveredUnitData>.MoveNext((this + 0x30));
        if ((t3 & 1) == 0) {
            x0 = this;
            goto L_20F9470;
        }
        if (MEM32(MEM64(x19) + 0xE0) != 0) {
            x20 = MEM32(this + 0x40);
            goto L_20F93CC;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
        x20 = MEM32(this + 0x40);
        L_20F93CC:
        if (MEM8(x26 + 0x7FB) != 0) goto L_20F93E0;
        IL2CPP_RUNTIME_CLASS_INIT(x19);
        MEM8(x26 + 0x7FB) = x27;
        L_20F93E0:
        if (MEM32(MEM64(x19) + 0xE0) != 0) {
            x0 = MEM64(x19);
            goto L_20F93F4;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
        x0 = MEM64(x19);
        L_20F93F4:
        if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
            x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            goto L_20F94A8;
        }
        t4 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(MEM64(MEM64(x0 + 0xB8) + 0x10), x20);
        if (MEM32(MEM64(x25) + 0xE0) != 0) {
            x20 = t4;
            goto L_20F9420;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
        x20 = t4;
        L_20F9420:
        t5 = UnityEngine.Object.op_Inequality(x20, 0);
        if ((t5 & 1) == 0) {
            x0 = t5;
            goto L_20F9468;
        }
        if (x20 == 0) {
            x0 = t5;
            goto L_20F94AC;
        }
        if (x23 == 0) {
            x0 = t5;
            goto L_20F94B0;
        }
        if (MEM32(MEM64(x25) + 0xE0) != 0) {
            x21 = MEM64(x20 + 0xA8);
            x22 = MEM64(x23 + 0x30);
            goto L_20F9454;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
        x21 = MEM64(x20 + 0xA8);
        x22 = MEM64(x23 + 0x30);
        L_20F9454:
        t6 = UnityEngine.Object.op_Inequality(x21, x22);
        if ((t6 & 1) != 0) goto L_20F9488;
        x0 = t6;
        L_20F9468:
        goto L_20F939C;
        L_20F9470:
        Pixelfactor.IP.Engine.Factions.FactionIntel.<get_AllDiscoveredUnitsExcludingOwned>d__61.<>m__Finally1(x0);
        this.<>7__wrap1 = 0;
        MEM64(this + 0x38) = 0;
        MEM64(this + 0x40) = 0;
        x0 = 0;
        goto L_20F9524;
        L_20F9488:
        this.<>2__current = x20;
        IL2CPP_WRITE_BARRIER((this + 0x18), x20);
        this.<>1__state = 1;
        x0 = 1;
        goto L_20F9524;
        L_20F94A8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_20F94AC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_20F94B0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_20F94B4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_20F94B8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_20F94BC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        goto L_20F9504;
        L_20F9504:
        if (x1 != 1) goto L_20F9558;
        t7 = __cxa_begin_catch(x0);
        local_38 = MEM64(t7);
        t8 = __cxa_end_catch(t7);
        if (MEM64(t7) != 0) {
            x0 = t8;
            x19 = MEM64(t7);
            goto L_20F9540;
        }
        L_20F9520:
        x0 = 0;
        L_20F9524:
        return x0;
        L_20F9540:
        il2cpp_helper_0xA53970(((sp + 0x38) + 8));
        il2cpp_helper_0xAF5570(x19);
        if (x19 != 0) goto L_20F955C;
        L_20F9558:
        _Unwind_Resume(x0);
        L_20F955C:
        if (this.<>1__state == 1) {
            x0 = this;
            goto L_20F9574;
        }
        if (this.<>1__state != 3) goto L_20F9578;
        L_20F9574:
        Pixelfactor.IP.Engine.Factions.FactionIntel.<get_AllDiscoveredUnitsExcludingOwned>d__61.<>m__Finally1(this);
        L_20F9578:
        il2cpp_helper_0xAF5570(x19);
        il2cpp_helper_0x8B290C(x0);
    }

    // RVA: 0x20F9584 Offset: 0x20F9584
    private void <>m__Finally1()
    {
        if ((*(0x3B0BC28) & 1) != 0) {
            x0 = this;
            x19 = this;
            x20 = &slot(methodof(System.Collections.Generic.Dictionary.KeyCollection.Enumerator<int, FactionIntel.DiscoveredUnitData>.Dispose()));
            goto L_20F95B8;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.KeyCollection.Enumerator<int, FactionIntel.DiscoveredUnitData>.Dispose()));
        *(0x3B0BC28) = 1;
        x20 = &slot(methodof(System.Collections.Generic.Dictionary.KeyCollection.Enumerator<int, FactionIntel.DiscoveredUnitData>.Dispose()));
        L_20F95B8:
        this.<>1__state = -1;
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<int, FactionIntel.DiscoveredUnitData>.Dispose((this + 0x30)); // tail call
        return;
    }

    // RVA: 0x20F95D4 Offset: 0x20F95D4
    private Unit System.Collections.Generic.IEnumerator<Pixelfactor.IP.Engine.Unit>.get_Current()
    {
        return this.<>2__current;
    }

    // RVA: 0x20F95DC Offset: 0x20F95DC
    private void System.Collections.IEnumerator.Reset()
    {
        il2cpp_helper_0xB0E95C(typeof(System.NotSupportedException));
        il2cpp_helper_0xB0EBB0(x0);
        il2cpp_helper_0x8B28EC(x0);
        System.NotSupportedException.ctor(x0);
        il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Engine.Factions.FactionIntel.<get_AllDiscoveredUnitsExcludingOwned>d__61.System.Collections.IEnumerator.Reset()));
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x20F961C Offset: 0x20F961C
    private object System.Collections.IEnumerator.get_Current()
    {
        return this.<>2__current;
    }

    // RVA: 0x20F9624 Offset: 0x20F9624
    private IEnumerator<Unit> System.Collections.Generic.IEnumerable<Pixelfactor.IP.Engine.Unit>.GetEnumerator()
    {
        if ((*(0x3B0BC29) & 1) != 0) {
            x19 = this;
            goto L_20F9650;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionIntel.<get_AllDiscoveredUnitsExcludingOwned>d__61));
        *(0x3B0BC29) = 1;
        L_20F9650:
        if (this.<>1__state != 2) goto L_20F9678;
        t1 = System.Environment.get_CurrentManagedThreadId();
        if (this.<>l__initialThreadId != t1) goto L_20F9678;
        this.<>1__state = 0;
        goto L_20F96BC;
        L_20F9678:
        il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Factions.FactionIntel.<get_AllDiscoveredUnitsExcludingOwned>d__61));
        if (x0 == 0) goto L_20F96CC;
        System.Object.ctor(x0);
        MEM32(x0 + 0x10) = 0;
        t2 = System.Environment.get_CurrentManagedThreadId();
        MEM32(x0 + 0x20) = t2;
        MEM64(x0 + 0x28) = this.<>4__this;
        IL2CPP_WRITE_BARRIER((x0 + 0x28), this.<>4__this);
        x19 = x0;
        L_20F96BC:
        return x19;
        L_20F96CC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x20F96D0 Offset: 0x20F96D0
    private IEnumerator System.Collections.IEnumerable.GetEnumerator()
    {
        return Pixelfactor.IP.Engine.Factions.FactionIntel.<get_AllDiscoveredUnitsExcludingOwned>d__61.System.Collections.Generic.IEnumerable<Pixelfactor.IP.Engine.Unit>.GetEnumerator(this); // tail call
    }
}
