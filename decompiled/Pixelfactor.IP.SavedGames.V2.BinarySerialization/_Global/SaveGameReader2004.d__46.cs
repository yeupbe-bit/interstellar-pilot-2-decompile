// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.BinarySerialization.dll
// Namespace: (global)
// TypeDefIndex: 7828
// ============================================================================
private sealed class SaveGameReader2004.<ReadFleetSpawners>d__46 : IEnumerable<ModelFleetSpawner>, IEnumerable, IEnumerator<ModelFleetSpawner>, IEnumerator, IDisposable
{
    // ---- Fields ----
    private int <>1__state; // 0x10
    private ModelFleetSpawner <>2__current; // 0x18
    private int <>l__initialThreadId; // 0x20
    private BinaryReader reader; // 0x28
    public BinaryReader <>3__reader; // 0x30
    public SaveGameReader2004 <>4__this; // 0x38
    private int <count>5__2; // 0x40
    private int <i>5__3; // 0x44

    // ---- Methods ----

    // RVA: 0x1DFB490 Offset: 0x1DFB490
    public void .ctor(int <>1__state)
    {
        System.Object.ctor(this);
        this.<>1__state = <>1__state;
        t1 = System.Environment.get_CurrentManagedThreadId();
        this.<>l__initialThreadId = t1;
        return;
    }

    // RVA: 0x1E01774 Offset: 0x1E01774
    private void System.IDisposable.Dispose()
    {
        return;
    }

    // RVA: 0x1E01778 Offset: 0x1E01778
    private bool MoveNext()
    {
        if (this.<>1__state == 1) {
            x19 = this;
            x20 = this.<>4__this;
            goto L_1E017C4;
        }
        if (this.<>1__state != 0) goto L_1E01814;
        this.<>1__state = -1;
        if (this.reader == 0) {
            x0 = this.reader;
            goto L_1E01824;
        }
        t1 = INDIRECT_CALL(MEM64(MEM64(this.reader) + 0x228))(this.reader, MEM64(MEM64(this.reader) + 0x230), x2, x3, x4, x5, x6, x7);
        this.<count>5__2 = t1;
        this.<i>5__3 = 0;
        x0 = t1;
        x20 = this.<>4__this;
        x8 = 0;
        goto L_1E017D8;
        L_1E017C4:
        this.<>1__state = -1;
        this.<i>5__3 = (this.<i>5__3 + 1);
        x0 = this.<count>5__2;
        x8 = (this.<i>5__3 + 1);
        L_1E017D8:
        if (x8 >= x0) goto L_1E01814;
        if (x20 == 0) goto L_1E01824;
        t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2004.ReadFleetSpawner(this.reader, MEM64(x20 + 0x28), MEM64(x20 + 0x20), MEM64(x20 + 0x18), MEM64(x20 + 0x48), x5, MEM64(x20 + 0x30));
        this.<>2__current = t2;
        IL2CPP_WRITE_BARRIER((this + 0x18), t2);
        MEM32((this + 0x18) - 0x8) = 1;
        x0 = 1;
        goto L_1E01818;
        L_1E01814:
        x0 = 0;
        L_1E01818:
        return x0;
        L_1E01824:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E01828 Offset: 0x1E01828
    private ModelFleetSpawner System.Collections.Generic.IEnumerator<Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSpawner>.get_Current()
    {
        return this.<>2__current;
    }

    // RVA: 0x1E01830 Offset: 0x1E01830
    private void System.Collections.IEnumerator.Reset()
    {
        il2cpp_helper_0xB0E95C(typeof(System.NotSupportedException));
        il2cpp_helper_0xB0EBB0(x0);
        il2cpp_helper_0x8B28EC(x0);
        System.NotSupportedException.ctor(x0);
        il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2004.<ReadFleetSpawners>d__46.System.Collections.IEnumerator.Reset()));
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1E01870 Offset: 0x1E01870
    private object System.Collections.IEnumerator.get_Current()
    {
        return this.<>2__current;
    }

    // RVA: 0x1E01878 Offset: 0x1E01878
    private IEnumerator<ModelFleetSpawner> System.Collections.Generic.IEnumerable<Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSpawner>.GetEnumerator()
    {
        if ((*(0x3B0A149) & 1) != 0) {
            x19 = this;
            goto L_1E018A4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2004.<ReadFleetSpawners>d__46));
        *(0x3B0A149) = 1;
        L_1E018A4:
        if (this.<>1__state != 2) goto L_1E018D0;
        t1 = System.Environment.get_CurrentManagedThreadId();
        if (this.<>l__initialThreadId != t1) goto L_1E018D0;
        this.<>1__state = 0;
        x20 = this;
        goto L_1E01910;
        L_1E018D0:
        il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2004.<ReadFleetSpawners>d__46));
        if (x0 == 0) goto L_1E01930;
        System.Object.ctor(x0);
        MEM32(x0 + 0x10) = 0;
        t2 = System.Environment.get_CurrentManagedThreadId();
        MEM32(x0 + 0x20) = t2;
        MEM64(x0 + 0x38) = this.<>4__this;
        IL2CPP_WRITE_BARRIER((x0 + 0x38), this.<>4__this);
        x20 = x0;
        L_1E01910:
        MEM64(x20 + 0x28) = this.<>3__reader;
        IL2CPP_WRITE_BARRIER((x20 + 0x28), this.<>3__reader);
        return x20;
        L_1E01930:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E01934 Offset: 0x1E01934
    private IEnumerator System.Collections.IEnumerable.GetEnumerator()
    {
        return Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2004.<ReadFleetSpawners>d__46.System.Collections.Generic.IEnumerable<Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSpawner>.GetEnumerator(this); // tail call
    }
}
