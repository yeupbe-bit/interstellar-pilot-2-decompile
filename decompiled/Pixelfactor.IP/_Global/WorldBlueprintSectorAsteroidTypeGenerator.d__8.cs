// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1580
// ============================================================================
private sealed class WorldBlueprintSectorAsteroidTypeGenerator.<GetMissingAsteroidTypes>d__8 : IEnumerable<AsteroidType>, IEnumerable, IEnumerator<AsteroidType>, IEnumerator, IDisposable
{
    // ---- Fields ----
    private int <>1__state; // 0x10
    private AsteroidType <>2__current; // 0x18
    private int <>l__initialThreadId; // 0x20
    private WorldGeneratorSettings settings; // 0x28
    public WorldGeneratorSettings <>3__settings; // 0x30
    public WorldBlueprintSectorAsteroidTypeGenerator <>4__this; // 0x38
    private IEnumerable<SectorBlueprint> sectors; // 0x40
    public IEnumerable<SectorBlueprint> <>3__sectors; // 0x48
    private List.Enumerator<AsteroidType> <>7__wrap1; // 0x50

    // ---- Methods ----

    // RVA: 0x2019A80 Offset: 0x2019A80
    public void .ctor(int <>1__state)
    {
        System.Object.ctor(this);
        this.<>1__state = <>1__state;
        t1 = System.Environment.get_CurrentManagedThreadId();
        this.<>l__initialThreadId = t1;
        return;
    }

    // RVA: 0x2019BCC Offset: 0x2019BCC
    private void System.IDisposable.Dispose()
    {
        if (this.<>1__state == 1) goto L_2019BE0;
        if (this.<>1__state != 3) goto L_2019BE4;
        L_2019BE0:
        Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorAsteroidTypeGenerator.<GetMissingAsteroidTypes>d__8.<>m__Finally1(this); // tail call
        return;
        L_2019BE4:
        return;
    }

    // RVA: 0x2019BE8 Offset: 0x2019BE8
    private bool MoveNext()
    {
        local_50 = x22;
        local_58 = this;
        if ((*(0x3B0B4AD) & 1) != 0) {
            x0 = this;
            x20 = this;
            x8 = *(0x3B0B4AD);
            goto L_2019C34;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<AsteroidType>.MoveNext()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<AsteroidType>.get_Current()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AsteroidType>.GetEnumerator()));
        *(0x3B0B4AD) = 1;
        x8 = 1;
        L_2019C34:
        local_40 = 0;
        local_48 = (sp + 0x58);
        if (this.<>1__state == 1) {
            x19 = this.<>4__this;
            goto L_2019CA8;
        }
        if (this.<>1__state != 0) goto L_2019D70;
        this.<>1__state = -1;
        if (this.settings == 0) {
            x19 = this.<>4__this;
            goto L_2019D2C;
        }
        if (MEM64(this.settings + 0x60) == 0) {
            x0 = MEM64(this.settings + 0x60);
            x19 = this.<>4__this;
            goto L_2019D30;
        }
        t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.settings + 0x60));
        local_20 = local_8;
        local_30 = local_18;
        MEM64(this + 0x60) = local_18;
        this.<>7__wrap1 = local_8;
        IL2CPP_WRITE_BARRIER((this + 0x50), 0);
        x19 = this.<>4__this;
        L_2019CA8:
        this.<>1__state = -3;
        x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<AsteroidType>.MoveNext()));
        L_2019CB8:
        t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((this + 0x50));
        if ((t2 & 1) == 0) {
            x0 = this;
            goto L_2019D10;
        }
        if (x19 == 0) goto L_2019D28;
        t3 = Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorAsteroidTypeGenerator.GetSectorCountOfAsteroidType(x19, this.sectors, MEM64(this + 0x60));
        if (t3 != 0) {
            x0 = t3;
            goto L_2019CB8;
        }
        this.<>2__current = MEM64(this + 0x60);
        IL2CPP_WRITE_BARRIER((this + 0x18), MEM64(this + 0x60));
        this.<>1__state = 1;
        x0 = 1;
        goto L_2019D74;
        L_2019D10:
        Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorAsteroidTypeGenerator.<GetMissingAsteroidTypes>d__8.<>m__Finally1(x0);
        this.<>7__wrap1 = 0;
        MEM64(this + 0x58) = 0;
        MEM64(this + 0x60) = 0;
        x0 = 0;
        goto L_2019D74;
        L_2019D28:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_2019D2C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_2019D30:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        goto L_2019D54;
        L_2019D54:
        if (x1 != 1) goto L_2019DA0;
        t4 = __cxa_begin_catch(x0);
        local_40 = MEM64(t4);
        t5 = __cxa_end_catch(t4);
        if (MEM64(t4) != 0) {
            x0 = t5;
            x19 = MEM64(t4);
            goto L_2019D88;
        }
        L_2019D70:
        x0 = 0;
        L_2019D74:
        return x0;
        L_2019D88:
        il2cpp_helper_0xA528C8(((sp + 0x40) + 8));
        il2cpp_helper_0xAF5570(x19);
        if (x19 != 0) goto L_2019DA4;
        L_2019DA0:
        _Unwind_Resume(x0);
        L_2019DA4:
        if (this.<>1__state == 1) {
            x0 = this;
            goto L_2019DBC;
        }
        if (this.<>1__state != 3) goto L_2019DC0;
        L_2019DBC:
        Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorAsteroidTypeGenerator.<GetMissingAsteroidTypes>d__8.<>m__Finally1(this);
        L_2019DC0:
        il2cpp_helper_0xAF5570(x19);
        il2cpp_helper_0x8B290C(x0);
    }

    // RVA: 0x2019DCC Offset: 0x2019DCC
    private void <>m__Finally1()
    {
        if ((*(0x3B0B4AE) & 1) != 0) {
            x0 = this;
            x19 = this;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<AsteroidType>.Dispose()));
            goto L_2019E00;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<AsteroidType>.Dispose()));
        *(0x3B0B4AE) = 1;
        x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<AsteroidType>.Dispose()));
        L_2019E00:
        this.<>1__state = -1;
        System.Collections.Generic.List.Enumerator<object>.Dispose((this + 0x50)); // tail call
        return;
    }

    // RVA: 0x2019E1C Offset: 0x2019E1C
    private AsteroidType System.Collections.Generic.IEnumerator<Pixelfactor.IP.Engine.AsteroidType>.get_Current()
    {
        return this.<>2__current;
    }

    // RVA: 0x2019E24 Offset: 0x2019E24
    private void System.Collections.IEnumerator.Reset()
    {
        il2cpp_helper_0xB0E95C(typeof(System.NotSupportedException));
        il2cpp_helper_0xB0EBB0(x0);
        il2cpp_helper_0x8B28EC(x0);
        System.NotSupportedException.ctor(x0);
        il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorAsteroidTypeGenerator.<GetMissingAsteroidTypes>d__8.System.Collections.IEnumerator.Reset()));
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x2019E64 Offset: 0x2019E64
    private object System.Collections.IEnumerator.get_Current()
    {
        return this.<>2__current;
    }

    // RVA: 0x2019E6C Offset: 0x2019E6C
    private IEnumerator<AsteroidType> System.Collections.Generic.IEnumerable<Pixelfactor.IP.Engine.AsteroidType>.GetEnumerator()
    {
        if ((*(0x3B0B4AF) & 1) != 0) {
            x19 = this;
            goto L_2019E98;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorAsteroidTypeGenerator.<GetMissingAsteroidTypes>d__8));
        *(0x3B0B4AF) = 1;
        L_2019E98:
        if (this.<>1__state != 2) goto L_2019EC4;
        t1 = System.Environment.get_CurrentManagedThreadId();
        if (this.<>l__initialThreadId != t1) goto L_2019EC4;
        this.<>1__state = 0;
        x20 = this;
        goto L_2019F04;
        L_2019EC4:
        il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorAsteroidTypeGenerator.<GetMissingAsteroidTypes>d__8));
        if (x0 == 0) goto L_2019F34;
        System.Object.ctor(x0);
        MEM32(x0 + 0x10) = 0;
        t2 = System.Environment.get_CurrentManagedThreadId();
        MEM32(x0 + 0x20) = t2;
        MEM64(x0 + 0x38) = this.<>4__this;
        IL2CPP_WRITE_BARRIER((x0 + 0x38), this.<>4__this);
        x20 = x0;
        L_2019F04:
        MEM64(x20 + 0x40) = this.<>3__sectors;
        IL2CPP_WRITE_BARRIER((x20 + 0x40), this.<>3__sectors);
        MEM64(x20 + 0x28) = this.<>3__settings;
        IL2CPP_WRITE_BARRIER((x20 + 0x28), this.<>3__settings);
        return x20;
        L_2019F34:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2019F38 Offset: 0x2019F38
    private IEnumerator System.Collections.IEnumerable.GetEnumerator()
    {
        return Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorAsteroidTypeGenerator.<GetMissingAsteroidTypes>d__8.System.Collections.Generic.IEnumerable<Pixelfactor.IP.Engine.AsteroidType>.GetEnumerator(this); // tail call
    }
}
