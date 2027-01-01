// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1974
// ============================================================================
private sealed class FactionIntel.<get_AllDiscoveredUnits>d__59 : IEnumerable<Unit>, IEnumerable, IEnumerator<Unit>, IEnumerator, IDisposable
{
    // ---- Fields ----
    private int <>1__state; // 0x10
    private Unit <>2__current; // 0x18
    private int <>l__initialThreadId; // 0x20
    public FactionIntel <>4__this; // 0x28
    private Dictionary.KeyCollection.Enumerator<int, FactionIntel.DiscoveredUnitData> <>7__wrap1; // 0x30

    // ---- Methods ----

    // RVA: 0x20F6284 Offset: 0x20F6284
    public void .ctor(int <>1__state)
    {
        System.Object.ctor(this);
        this.<>1__state = <>1__state;
        t1 = System.Environment.get_CurrentManagedThreadId();
        this.<>l__initialThreadId = t1;
        return;
    }

    // RVA: 0x20F8E34 Offset: 0x20F8E34
    private void System.IDisposable.Dispose()
    {
        if (this.<>1__state == 1) goto L_20F8E48;
        if (this.<>1__state != 3) goto L_20F8E4C;
        L_20F8E48:
        Pixelfactor.IP.Engine.Factions.FactionIntel.<get_AllDiscoveredUnits>d__59.<>m__Finally1(this); // tail call
        return;
        L_20F8E4C:
        return;
    }

    // RVA: 0x20F8E50 Offset: 0x20F8E50
    private bool MoveNext()
    {
        local_48 = this;
        if ((*(0x3B0BC24) & 1) != 0) {
            x0 = this;
            x19 = 0x3b0b000;
            x20 = this;
            x8 = *(0x3B0BC24);
            goto L_20F8EC8;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionIntel.DiscoveredUnitData>.get_Keys()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.KeyCollection.Enumerator<int, FactionIntel.DiscoveredUnitData>.MoveNext()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.KeyCollection.Enumerator<int, FactionIntel.DiscoveredUnitData>.get_Current()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.KeyCollection<int, FactionIntel.DiscoveredUnitData>.GetEnumerator()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0BC24) = 1;
        x19 = 0x3b0b000;
        x8 = 1;
        L_20F8EC8:
        local_38 = 0;
        local_40 = (sp + 0x48);
        if (this.<>1__state == 1) goto L_20F8F4C;
        if (this.<>1__state != 0) goto L_20F90A8;
        this.<>1__state = -1;
        if (this.<>4__this == 0) goto L_20F904C;
        if (MEM64(this.<>4__this + 0x50) == 0) {
            x0 = MEM64(this.<>4__this + 0x50);
            goto L_20F9050;
        }
        t1 = System.Collections.Generic.Dictionary<int, FactionIntel.DiscoveredUnitData>.get_Keys(MEM64(this.<>4__this + 0x50));
        if (t1 == 0) {
            x0 = t1;
            goto L_20F9054;
        }
        t2 = System.Collections.Generic.Dictionary.KeyCollection<int, FactionIntel.DiscoveredUnitData>.GetEnumerator(t1);
        local_20 = local_8;
        local_30 = local_18;
        MEM64(this + 0x40) = local_18;
        this.<>7__wrap1 = local_8;
        IL2CPP_WRITE_BARRIER((this + 0x30), 0);
        L_20F8F4C:
        this.<>1__state = -3;
        x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
        x22 = &slot(methodof(System.Collections.Generic.Dictionary.KeyCollection.Enumerator<int, FactionIntel.DiscoveredUnitData>.MoveNext()));
        x23 = &slot(typeof(UnityEngine.Object));
        x24 = 0x3b06000;
        x25 = 1;
        L_20F8F74:
        t3 = System.Collections.Generic.Dictionary.KeyCollection.Enumerator<int, FactionIntel.DiscoveredUnitData>.MoveNext((this + 0x30));
        if ((t3 & 1) == 0) {
            x0 = this;
            goto L_20F9030;
        }
        if (MEM32(MEM64(x19) + 0xE0) != 0) {
            x20 = MEM32(this + 0x40);
            goto L_20F8FA4;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
        x20 = MEM32(this + 0x40);
        L_20F8FA4:
        if (MEM8(x24 + 0x7FB) != 0) goto L_20F8FB8;
        IL2CPP_RUNTIME_CLASS_INIT(x19);
        MEM8(x24 + 0x7FB) = x25;
        L_20F8FB8:
        if (MEM32(MEM64(x19) + 0xE0) != 0) {
            x0 = MEM64(x19);
            goto L_20F8FCC;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
        x0 = MEM64(x19);
        L_20F8FCC:
        if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
            x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            goto L_20F9048;
        }
        t4 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(MEM64(MEM64(x0 + 0xB8) + 0x10), x20);
        if (MEM32(MEM64(x23) + 0xE0) != 0) {
            x21 = t4;
            goto L_20F8FF8;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
        x21 = t4;
        L_20F8FF8:
        t5 = UnityEngine.Object.op_Inequality(x21, 0);
        if ((t5 & 1) == 0) {
            x0 = t5;
            goto L_20F8F74;
        }
        MEM64(x20 + 0x18) = x21;
        IL2CPP_WRITE_BARRIER((x20 + 0x18), x21);
        this.<>1__state = 1;
        x0 = 1;
        goto L_20F90AC;
        L_20F9030:
        Pixelfactor.IP.Engine.Factions.FactionIntel.<get_AllDiscoveredUnits>d__59.<>m__Finally1(x0);
        this.<>7__wrap1 = 0;
        MEM64(this + 0x38) = 0;
        MEM64(this + 0x40) = 0;
        x0 = 0;
        goto L_20F90AC;
        L_20F9048:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_20F904C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_20F9050:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_20F9054:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        goto L_20F908C;
        L_20F908C:
        if (x1 != 1) goto L_20F90DC;
        t6 = __cxa_begin_catch(x0);
        local_38 = MEM64(t6);
        t7 = __cxa_end_catch(t6);
        if (MEM64(t6) != 0) {
            x0 = t7;
            x19 = MEM64(t6);
            goto L_20F90C4;
        }
        L_20F90A8:
        x0 = 0;
        L_20F90AC:
        return x0;
        L_20F90C4:
        il2cpp_helper_0xA53950(((sp + 0x38) + 8));
        il2cpp_helper_0xAF5570(x19);
        if (x19 != 0) goto L_20F90E0;
        L_20F90DC:
        _Unwind_Resume(x0);
        L_20F90E0:
        if (this.<>1__state == 1) {
            x0 = this;
            goto L_20F90F8;
        }
        if (this.<>1__state != 3) goto L_20F90FC;
        L_20F90F8:
        Pixelfactor.IP.Engine.Factions.FactionIntel.<get_AllDiscoveredUnits>d__59.<>m__Finally1(this);
        L_20F90FC:
        il2cpp_helper_0xAF5570(x19);
        il2cpp_helper_0x8B290C(x0);
    }

    // RVA: 0x20F9108 Offset: 0x20F9108
    private void <>m__Finally1()
    {
        if ((*(0x3B0BC25) & 1) != 0) {
            x0 = this;
            x19 = this;
            x20 = &slot(methodof(System.Collections.Generic.Dictionary.KeyCollection.Enumerator<int, FactionIntel.DiscoveredUnitData>.Dispose()));
            goto L_20F913C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.KeyCollection.Enumerator<int, FactionIntel.DiscoveredUnitData>.Dispose()));
        *(0x3B0BC25) = 1;
        x20 = &slot(methodof(System.Collections.Generic.Dictionary.KeyCollection.Enumerator<int, FactionIntel.DiscoveredUnitData>.Dispose()));
        L_20F913C:
        this.<>1__state = -1;
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<int, FactionIntel.DiscoveredUnitData>.Dispose((this + 0x30)); // tail call
        return;
    }

    // RVA: 0x20F9158 Offset: 0x20F9158
    private Unit System.Collections.Generic.IEnumerator<Pixelfactor.IP.Engine.Unit>.get_Current()
    {
        return this.<>2__current;
    }

    // RVA: 0x20F9160 Offset: 0x20F9160
    private void System.Collections.IEnumerator.Reset()
    {
        il2cpp_helper_0xB0E95C(typeof(System.NotSupportedException));
        il2cpp_helper_0xB0EBB0(x0);
        il2cpp_helper_0x8B28EC(x0);
        System.NotSupportedException.ctor(x0);
        il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Engine.Factions.FactionIntel.<get_AllDiscoveredUnits>d__59.System.Collections.IEnumerator.Reset()));
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x20F91A0 Offset: 0x20F91A0
    private object System.Collections.IEnumerator.get_Current()
    {
        return this.<>2__current;
    }

    // RVA: 0x20F91A8 Offset: 0x20F91A8
    private IEnumerator<Unit> System.Collections.Generic.IEnumerable<Pixelfactor.IP.Engine.Unit>.GetEnumerator()
    {
        if ((*(0x3B0BC26) & 1) != 0) {
            x19 = this;
            goto L_20F91D4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionIntel.<get_AllDiscoveredUnits>d__59));
        *(0x3B0BC26) = 1;
        L_20F91D4:
        if (this.<>1__state != 2) goto L_20F91FC;
        t1 = System.Environment.get_CurrentManagedThreadId();
        if (this.<>l__initialThreadId != t1) goto L_20F91FC;
        this.<>1__state = 0;
        goto L_20F9240;
        L_20F91FC:
        il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Factions.FactionIntel.<get_AllDiscoveredUnits>d__59));
        if (x0 == 0) goto L_20F9250;
        System.Object.ctor(x0);
        MEM32(x0 + 0x10) = 0;
        t2 = System.Environment.get_CurrentManagedThreadId();
        MEM32(x0 + 0x20) = t2;
        MEM64(x0 + 0x28) = this.<>4__this;
        IL2CPP_WRITE_BARRIER((x0 + 0x28), this.<>4__this);
        x19 = x0;
        L_20F9240:
        return x19;
        L_20F9250:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x20F9254 Offset: 0x20F9254
    private IEnumerator System.Collections.IEnumerable.GetEnumerator()
    {
        return Pixelfactor.IP.Engine.Factions.FactionIntel.<get_AllDiscoveredUnits>d__59.System.Collections.Generic.IEnumerable<Pixelfactor.IP.Engine.Unit>.GetEnumerator(this); // tail call
    }
}
