// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.BinarySerialization.dll
// Namespace: (global)
// TypeDefIndex: 7815
// ============================================================================
private sealed class SaveGameReader2000.<ReadPatrolPaths>d__102 : IEnumerable<ModelSectorPatrolPath>, IEnumerable, IEnumerator<ModelSectorPatrolPath>, IEnumerator, IDisposable
{
    // ---- Fields ----
    private int <>1__state; // 0x10
    private ModelSectorPatrolPath <>2__current; // 0x18
    private int <>l__initialThreadId; // 0x20
    private BinaryReader reader; // 0x28
    public BinaryReader <>3__reader; // 0x30
    public SaveGameReader2000 <>4__this; // 0x38
    private int <count>5__2; // 0x40
    private int <i>5__3; // 0x44

    // ---- Methods ----

    // RVA: 0x1DE02B4 Offset: 0x1DE02B4
    public void .ctor(int <>1__state)
    {
        System.Object.ctor(this);
        this.<>1__state = <>1__state;
        t1 = System.Environment.get_CurrentManagedThreadId();
        this.<>l__initialThreadId = t1;
        return;
    }

    // RVA: 0x1DE4304 Offset: 0x1DE4304
    private void System.IDisposable.Dispose()
    {
        return;
    }

    // RVA: 0x1DE4308 Offset: 0x1DE4308
    private bool MoveNext()
    {
        if (this.<>1__state == 1) {
            x19 = this;
            x20 = this.<>4__this;
            goto L_1DE4354;
        }
        if (this.<>1__state != 0) goto L_1DE439C;
        this.<>1__state = -1;
        if (this.reader == 0) {
            x0 = this.reader;
            goto L_1DE43AC;
        }
        t1 = INDIRECT_CALL(MEM64(MEM64(this.reader) + 0x228))(this.reader, MEM64(MEM64(this.reader) + 0x230), x2, x3, x4, x5, x6, x7);
        this.<count>5__2 = t1;
        this.<i>5__3 = 0;
        x0 = t1;
        x20 = this.<>4__this;
        x8 = 0;
        goto L_1DE4368;
        L_1DE4354:
        this.<>1__state = -1;
        this.<i>5__3 = (this.<i>5__3 + 1);
        x0 = this.<count>5__2;
        x8 = (this.<i>5__3 + 1);
        L_1DE4368:
        if (x8 >= x0) goto L_1DE439C;
        if (x20 == 0) goto L_1DE43AC;
        t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2000.ReadPatrolPath(x20, this.reader);
        this.<>2__current = t2;
        IL2CPP_WRITE_BARRIER((this + 0x18), t2);
        MEM32((this + 0x18) - 0x8) = 1;
        x0 = 1;
        goto L_1DE43A0;
        L_1DE439C:
        x0 = 0;
        L_1DE43A0:
        return x0;
        L_1DE43AC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1DE43B0 Offset: 0x1DE43B0
    private ModelSectorPatrolPath System.Collections.Generic.IEnumerator<Pixelfactor.IP.SavedGames.V2.Model.ModelSectorPatrolPath>.get_Current()
    {
        return this.<>2__current;
    }

    // RVA: 0x1DE43B8 Offset: 0x1DE43B8
    private void System.Collections.IEnumerator.Reset()
    {
        il2cpp_helper_0xB0E95C(typeof(System.NotSupportedException));
        il2cpp_helper_0xB0EBB0(x0);
        il2cpp_helper_0x8B28EC(x0);
        System.NotSupportedException.ctor(x0);
        il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2000.<ReadPatrolPaths>d__102.System.Collections.IEnumerator.Reset()));
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1DE43F8 Offset: 0x1DE43F8
    private object System.Collections.IEnumerator.get_Current()
    {
        return this.<>2__current;
    }

    // RVA: 0x1DE4400 Offset: 0x1DE4400
    private IEnumerator<ModelSectorPatrolPath> System.Collections.Generic.IEnumerable<Pixelfactor.IP.SavedGames.V2.Model.ModelSectorPatrolPath>.GetEnumerator()
    {
        if ((*(0x3B0A06D) & 1) != 0) {
            x19 = this;
            goto L_1DE442C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2000.<ReadPatrolPaths>d__102));
        *(0x3B0A06D) = 1;
        L_1DE442C:
        if (this.<>1__state != 2) goto L_1DE4458;
        t1 = System.Environment.get_CurrentManagedThreadId();
        if (this.<>l__initialThreadId != t1) goto L_1DE4458;
        this.<>1__state = 0;
        x20 = this;
        goto L_1DE4498;
        L_1DE4458:
        il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2000.<ReadPatrolPaths>d__102));
        if (x0 == 0) goto L_1DE44B8;
        System.Object.ctor(x0);
        MEM32(x0 + 0x10) = 0;
        t2 = System.Environment.get_CurrentManagedThreadId();
        MEM32(x0 + 0x20) = t2;
        MEM64(x0 + 0x38) = this.<>4__this;
        IL2CPP_WRITE_BARRIER((x0 + 0x38), this.<>4__this);
        x20 = x0;
        L_1DE4498:
        MEM64(x20 + 0x28) = this.<>3__reader;
        IL2CPP_WRITE_BARRIER((x20 + 0x28), this.<>3__reader);
        return x20;
        L_1DE44B8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1DE44BC Offset: 0x1DE44BC
    private IEnumerator System.Collections.IEnumerable.GetEnumerator()
    {
        return Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2000.<ReadPatrolPaths>d__102.System.Collections.Generic.IEnumerable<Pixelfactor.IP.SavedGames.V2.Model.ModelSectorPatrolPath>.GetEnumerator(this); // tail call
    }
}
