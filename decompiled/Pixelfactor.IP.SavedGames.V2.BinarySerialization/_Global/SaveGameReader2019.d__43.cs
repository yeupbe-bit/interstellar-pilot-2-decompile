// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.BinarySerialization.dll
// Namespace: (global)
// TypeDefIndex: 7853
// ============================================================================
private sealed class SaveGameReader2019.<ReadMoons>d__43 : IEnumerable<ModelMoon>, IEnumerable, IEnumerator<ModelMoon>, IEnumerator, IDisposable
{
    // ---- Fields ----
    private int <>1__state; // 0x10
    private ModelMoon <>2__current; // 0x18
    private int <>l__initialThreadId; // 0x20
    private BinaryReader reader; // 0x28
    public BinaryReader <>3__reader; // 0x30
    public SaveGameReader2019 <>4__this; // 0x38
    private int <count>5__2; // 0x40
    private int <i>5__3; // 0x44

    // ---- Methods ----

    // RVA: 0x1E2E6E8 Offset: 0x1E2E6E8
    public void .ctor(int <>1__state)
    {
        System.Object.ctor(this);
        this.<>1__state = <>1__state;
        t1 = System.Environment.get_CurrentManagedThreadId();
        this.<>l__initialThreadId = t1;
        return;
    }

    // RVA: 0x1E2E71C Offset: 0x1E2E71C
    private void System.IDisposable.Dispose()
    {
        return;
    }

    // RVA: 0x1E2E720 Offset: 0x1E2E720
    private bool MoveNext()
    {
        if ((*(0x3B0A2A4) & 1) != 0) {
            x19 = this;
            goto L_1E2E764;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelMoon));
        *(0x3B0A2A4) = 1;
        L_1E2E764:
        if (this.<>1__state == 1) {
            x23 = this.<>4__this;
            goto L_1E2E7A4;
        }
        if (this.<>1__state != 0) goto L_1E2E85C;
        this.<>1__state = -1;
        if (this.reader == 0) {
            x0 = this.reader;
            goto L_1E2E8DC;
        }
        t1 = INDIRECT_CALL(MEM64(MEM64(this.reader) + 0x228))(this.reader, MEM64(MEM64(this.reader) + 0x230), x2, x3, x4, x5, x6, x7);
        this.<count>5__2 = t1;
        this.<i>5__3 = 0;
        x0 = t1;
        x23 = this.<>4__this;
        x8 = 0;
        goto L_1E2E854;
        L_1E2E7A4:
        this.<>1__state = -1;
        goto L_1E2E848;
        L_1E2E7B0:
        if (this.reader == 0) {
            x0 = this.reader;
            goto L_1E2E8DC;
        }
        t2 = INDIRECT_CALL(MEM64(MEM64(this.reader) + 0x228))(this.reader, MEM64(MEM64(this.reader) + 0x230), x2, x3, x4, x5, x6, x7);
        if (this.reader == 0) {
            x0 = t2;
            goto L_1E2E8DC;
        }
        t3 = INDIRECT_CALL(MEM64(MEM64(this.reader) + 0x228))(this.reader, MEM64(MEM64(this.reader) + 0x230), x2, x3, x4, x5, x6, x7);
        t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadVec3(this.reader);
        if (x23 == 0) {
            x0 = t4;
            goto L_1E2E8DC;
        }
        t5 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(MEM64(x23 + 0x18), t2);
        t6 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(MEM64(x23 + 0x18), t3);
        if (t5 == 0) goto L_1E2E848;
        if (t6 != 0) {
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x20 = t6;
            x21 = t5;
            goto L_1E2E864;
        }
        L_1E2E848:
        this.<i>5__3 = (this.<i>5__3 + 1);
        x0 = this.<count>5__2;
        x8 = (this.<i>5__3 + 1);
        L_1E2E854:
        if (x8 < x0) goto L_1E2E7B0;
        L_1E2E85C:
        x0 = 0;
        goto L_1E2E8C4;
        L_1E2E864:
        il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelMoon));
        if (x0 == 0) goto L_1E2E8DC;
        Pixelfactor.IP.SavedGames.V2.Model.ModelMoon.ctor(x0);
        MEM64(x0 + 0x10) = x21;
        IL2CPP_WRITE_BARRIER((x0 + 0x10), x21);
        MEM64(x0 + 0x18) = x20;
        IL2CPP_WRITE_BARRIER((x0 + 0x18), x20);
        MEM64(x0 + 0x20) = f8;
        MEM64(x0 + 0x28) = f9;
        MEM32(x0 + 0x28) = f10;
        this.<>2__current = x0;
        IL2CPP_WRITE_BARRIER((this + 0x18), x0);
        MEM32((this + 0x18) - 0x8) = 1;
        x0 = 1;
        L_1E2E8C4:
        return x0;
        L_1E2E8DC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E2E8E0 Offset: 0x1E2E8E0
    private ModelMoon System.Collections.Generic.IEnumerator<Pixelfactor.IP.SavedGames.V2.Model.ModelMoon>.get_Current()
    {
        return this.<>2__current;
    }

    // RVA: 0x1E2E8E8 Offset: 0x1E2E8E8
    private void System.Collections.IEnumerator.Reset()
    {
        il2cpp_helper_0xB0E95C(typeof(System.NotSupportedException));
        il2cpp_helper_0xB0EBB0(x0);
        il2cpp_helper_0x8B28EC(x0);
        System.NotSupportedException.ctor(x0);
        il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2019.<ReadMoons>d__43.System.Collections.IEnumerator.Reset()));
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1E2E928 Offset: 0x1E2E928
    private object System.Collections.IEnumerator.get_Current()
    {
        return this.<>2__current;
    }

    // RVA: 0x1E2E930 Offset: 0x1E2E930
    private IEnumerator<ModelMoon> System.Collections.Generic.IEnumerable<Pixelfactor.IP.SavedGames.V2.Model.ModelMoon>.GetEnumerator()
    {
        if ((*(0x3B0A2A5) & 1) != 0) {
            x19 = this;
            goto L_1E2E95C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2019.<ReadMoons>d__43));
        *(0x3B0A2A5) = 1;
        L_1E2E95C:
        if (this.<>1__state != 2) goto L_1E2E988;
        t1 = System.Environment.get_CurrentManagedThreadId();
        if (this.<>l__initialThreadId != t1) goto L_1E2E988;
        this.<>1__state = 0;
        x20 = this;
        goto L_1E2E9C8;
        L_1E2E988:
        il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2019.<ReadMoons>d__43));
        if (x0 == 0) goto L_1E2E9E8;
        System.Object.ctor(x0);
        MEM32(x0 + 0x10) = 0;
        t2 = System.Environment.get_CurrentManagedThreadId();
        MEM32(x0 + 0x20) = t2;
        MEM64(x0 + 0x38) = this.<>4__this;
        IL2CPP_WRITE_BARRIER((x0 + 0x38), this.<>4__this);
        x20 = x0;
        L_1E2E9C8:
        MEM64(x20 + 0x28) = this.<>3__reader;
        IL2CPP_WRITE_BARRIER((x20 + 0x28), this.<>3__reader);
        return x20;
        L_1E2E9E8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E2E9EC Offset: 0x1E2E9EC
    private IEnumerator System.Collections.IEnumerable.GetEnumerator()
    {
        return Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2019.<ReadMoons>d__43.System.Collections.Generic.IEnumerable<Pixelfactor.IP.SavedGames.V2.Model.ModelMoon>.GetEnumerator(this); // tail call
    }
}
