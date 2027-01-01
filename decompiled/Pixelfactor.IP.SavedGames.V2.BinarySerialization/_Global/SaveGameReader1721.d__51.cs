// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.BinarySerialization.dll
// Namespace: (global)
// TypeDefIndex: 7784
// ============================================================================
private sealed class SaveGameReader1721.<ReadHangerItems>d__51 : IEnumerable<ValueTuple<int, int>>, IEnumerable, IEnumerator<ValueTuple<int, int>>, IEnumerator, IDisposable
{
    // ---- Fields ----
    private int <>1__state; // 0x10
    private ValueTuple<int, int> <>2__current; // 0x14
    private int <>l__initialThreadId; // 0x1C
    private BinaryReader reader; // 0x20
    public BinaryReader <>3__reader; // 0x28
    private int <dockedUnitCount>5__2; // 0x30
    private int <j>5__3; // 0x34

    // ---- Methods ----

    // RVA: 0x1DB9DEC Offset: 0x1DB9DEC
    public void .ctor(int <>1__state)
    {
        System.Object.ctor(this);
        this.<>1__state = <>1__state;
        t1 = System.Environment.get_CurrentManagedThreadId();
        this.<>l__initialThreadId = t1;
        return;
    }

    // RVA: 0x1DB9E20 Offset: 0x1DB9E20
    private void System.IDisposable.Dispose()
    {
        return;
    }

    // RVA: 0x1DB9E24 Offset: 0x1DB9E24
    private bool MoveNext()
    {
        if ((*(0x3B09F1D) & 1) != 0) {
            x19 = this;
            goto L_1DB9E54;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.ValueTuple<int, int>..ctor()));
        *(0x3B09F1D) = 1;
        L_1DB9E54:
        if (this.<>1__state == 1) goto L_1DB9E90;
        if (this.<>1__state != 0) goto L_1DB9F18;
        this.<>1__state = -1;
        if (this.reader == 0) {
            x0 = this.reader;
            goto L_1DB9F2C;
        }
        t1 = INDIRECT_CALL(MEM64(MEM64(this.reader) + 0x228))(this.reader, MEM64(MEM64(this.reader) + 0x230), x2, x3, x4, x5, x6, x7);
        this.<dockedUnitCount>5__2 = t1;
        this.<j>5__3 = 0;
        x0 = t1;
        x8 = 0;
        goto L_1DB9EA4;
        L_1DB9E90:
        this.<>1__state = -1;
        this.<j>5__3 = (this.<j>5__3 + 1);
        x0 = this.<dockedUnitCount>5__2;
        x8 = (this.<j>5__3 + 1);
        L_1DB9EA4:
        if (x8 >= x0) goto L_1DB9F18;
        if (this.reader == 0) {
            x0 = this.reader;
            goto L_1DB9F2C;
        }
        t2 = INDIRECT_CALL(MEM64(MEM64(this.reader) + 0x228))(this.reader, MEM64(MEM64(this.reader) + 0x230), x2, x3, x4, x5, x6, x7);
        if (this.reader == 0) {
            x0 = t2;
            goto L_1DB9F2C;
        }
        t3 = INDIRECT_CALL(MEM64(MEM64(this.reader) + 0x228))(this.reader, MEM64(MEM64(this.reader) + 0x230), x2, x3, x4, x5, x6, x7);
        local_8 = 0;
        System.ValueTuple<int, int>.ctor((sp + 8), t2, t3);
        this.<>1__state = 1;
        this.<>2__current = 0;
        x0 = 1;
        goto L_1DB9F1C;
        L_1DB9F18:
        x0 = 0;
        L_1DB9F1C:
        return x0;
        L_1DB9F2C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1DB9F30 Offset: 0x1DB9F30
    private ValueTuple<int, int> System.Collections.Generic.IEnumerator<(System.Int32bayId,System.Int32dockedUnitId)>.get_Current()
    {
        return this.<>2__current;
    }

    // RVA: 0x1DB9F38 Offset: 0x1DB9F38
    private void System.Collections.IEnumerator.Reset()
    {
        il2cpp_helper_0xB0E95C(typeof(System.NotSupportedException));
        il2cpp_helper_0xB0EBB0(x0);
        il2cpp_helper_0x8B28EC(x0);
        System.NotSupportedException.ctor(x0);
        il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader1721.<ReadHangerItems>d__51.System.Collections.IEnumerator.Reset()));
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1DB9F78 Offset: 0x1DB9F78
    private object System.Collections.IEnumerator.get_Current()
    {
        if ((*(0x3B09F1E) & 1) != 0) {
            x19 = this;
            x20 = &slot(typeof(System.ValueTuple<int, int>));
            goto L_1DB9FB0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(System.ValueTuple<int, int>));
        *(0x3B09F1E) = 1;
        x20 = &slot(typeof(System.ValueTuple<int, int>));
        L_1DB9FB0:
        local_8 = this.<>2__current;
        il2cpp_helper_0xB0EA88(MEM64(x20));
        return x0;
    }

    // RVA: 0x1DB9FD4 Offset: 0x1DB9FD4
    private IEnumerator<ValueTuple<int, int>> System.Collections.Generic.IEnumerable<(System.Int32bayId,System.Int32dockedUnitId)>.GetEnumerator()
    {
        if ((*(0x3B09F1F) & 1) != 0) {
            x1 = System.Int32bayId;
            x19 = this;
            x2 = System.Int32dockedUnitId)>.GetEnumerator(;
            goto L_1DBA000;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader1721.<ReadHangerItems>d__51));
        *(0x3B09F1F) = 1;
        L_1DBA000:
        if (this.<>1__state != 2) goto L_1DBA02C;
        t1 = System.Environment.get_CurrentManagedThreadId();
        if (this.<>l__initialThreadId != t1) goto L_1DBA02C;
        this.<>1__state = 0;
        x20 = this;
        goto L_1DBA05C;
        L_1DBA02C:
        il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader1721.<ReadHangerItems>d__51));
        if (x0 == 0) goto L_1DBA07C;
        System.Object.ctor(x0);
        MEM32(x0 + 0x10) = 0;
        t2 = System.Environment.get_CurrentManagedThreadId();
        MEM32(x0 + 0x1C) = t2;
        x20 = x0;
        L_1DBA05C:
        MEM64(x20 + 0x20) = this.<>3__reader;
        IL2CPP_WRITE_BARRIER((x20 + 0x20), this.<>3__reader);
        return x20;
        L_1DBA07C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1DBA080 Offset: 0x1DBA080
    private IEnumerator System.Collections.IEnumerable.GetEnumerator()
    {
        return Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader1721.<ReadHangerItems>d__51.System.Collections.Generic.IEnumerable<(System.Int32bayId,System.Int32dockedUnitId)>.GetEnumerator(this); // tail call
    }
}
