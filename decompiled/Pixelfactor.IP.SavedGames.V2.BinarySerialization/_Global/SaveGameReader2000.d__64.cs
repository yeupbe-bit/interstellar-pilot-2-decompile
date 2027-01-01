// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.BinarySerialization.dll
// Namespace: (global)
// TypeDefIndex: 7811
// ============================================================================
private sealed class SaveGameReader2000.<ReadHangerItems>d__64 : IEnumerable<ValueTuple<int, int>>, IEnumerable, IEnumerator<ValueTuple<int, int>>, IEnumerator, IDisposable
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

    // RVA: 0x1DDE94C Offset: 0x1DDE94C
    public void .ctor(int <>1__state)
    {
        System.Object.ctor(this);
        this.<>1__state = <>1__state;
        t1 = System.Environment.get_CurrentManagedThreadId();
        this.<>l__initialThreadId = t1;
        return;
    }

    // RVA: 0x1DE3CE4 Offset: 0x1DE3CE4
    private void System.IDisposable.Dispose()
    {
        return;
    }

    // RVA: 0x1DE3CE8 Offset: 0x1DE3CE8
    private bool MoveNext()
    {
        if ((*(0x3B0A068) & 1) != 0) {
            x19 = this;
            goto L_1DE3D18;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.ValueTuple<int, int>..ctor()));
        *(0x3B0A068) = 1;
        L_1DE3D18:
        if (this.<>1__state == 1) goto L_1DE3D54;
        if (this.<>1__state != 0) goto L_1DE3DDC;
        this.<>1__state = -1;
        if (this.reader == 0) {
            x0 = this.reader;
            goto L_1DE3DF0;
        }
        t1 = INDIRECT_CALL(MEM64(MEM64(this.reader) + 0x228))(this.reader, MEM64(MEM64(this.reader) + 0x230), x2, x3, x4, x5, x6, x7);
        this.<dockedUnitCount>5__2 = t1;
        this.<j>5__3 = 0;
        x0 = t1;
        x8 = 0;
        goto L_1DE3D68;
        L_1DE3D54:
        this.<>1__state = -1;
        this.<j>5__3 = (this.<j>5__3 + 1);
        x0 = this.<dockedUnitCount>5__2;
        x8 = (this.<j>5__3 + 1);
        L_1DE3D68:
        if (x8 >= x0) goto L_1DE3DDC;
        if (this.reader == 0) {
            x0 = this.reader;
            goto L_1DE3DF0;
        }
        t2 = INDIRECT_CALL(MEM64(MEM64(this.reader) + 0x228))(this.reader, MEM64(MEM64(this.reader) + 0x230), x2, x3, x4, x5, x6, x7);
        if (this.reader == 0) {
            x0 = t2;
            goto L_1DE3DF0;
        }
        t3 = INDIRECT_CALL(MEM64(MEM64(this.reader) + 0x228))(this.reader, MEM64(MEM64(this.reader) + 0x230), x2, x3, x4, x5, x6, x7);
        local_8 = 0;
        System.ValueTuple<int, int>.ctor((sp + 8), t2, t3);
        this.<>1__state = 1;
        this.<>2__current = 0;
        x0 = 1;
        goto L_1DE3DE0;
        L_1DE3DDC:
        x0 = 0;
        L_1DE3DE0:
        return x0;
        L_1DE3DF0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1DE3DF4 Offset: 0x1DE3DF4
    private ValueTuple<int, int> System.Collections.Generic.IEnumerator<(System.Int32bayId,System.Int32dockedUnitId)>.get_Current()
    {
        return this.<>2__current;
    }

    // RVA: 0x1DE3DFC Offset: 0x1DE3DFC
    private void System.Collections.IEnumerator.Reset()
    {
        il2cpp_helper_0xB0E95C(typeof(System.NotSupportedException));
        il2cpp_helper_0xB0EBB0(x0);
        il2cpp_helper_0x8B28EC(x0);
        System.NotSupportedException.ctor(x0);
        il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2000.<ReadHangerItems>d__64.System.Collections.IEnumerator.Reset()));
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1DE3E3C Offset: 0x1DE3E3C
    private object System.Collections.IEnumerator.get_Current()
    {
        if ((*(0x3B0A069) & 1) != 0) {
            x19 = this;
            x20 = &slot(typeof(System.ValueTuple<int, int>));
            goto L_1DE3E74;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(System.ValueTuple<int, int>));
        *(0x3B0A069) = 1;
        x20 = &slot(typeof(System.ValueTuple<int, int>));
        L_1DE3E74:
        local_8 = this.<>2__current;
        il2cpp_helper_0xB0EA88(MEM64(x20));
        return x0;
    }

    // RVA: 0x1DE3E98 Offset: 0x1DE3E98
    private IEnumerator<ValueTuple<int, int>> System.Collections.Generic.IEnumerable<(System.Int32bayId,System.Int32dockedUnitId)>.GetEnumerator()
    {
        if ((*(0x3B0A06A) & 1) != 0) {
            x1 = System.Int32bayId;
            x19 = this;
            x2 = System.Int32dockedUnitId)>.GetEnumerator(;
            goto L_1DE3EC4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2000.<ReadHangerItems>d__64));
        *(0x3B0A06A) = 1;
        L_1DE3EC4:
        if (this.<>1__state != 2) goto L_1DE3EF0;
        t1 = System.Environment.get_CurrentManagedThreadId();
        if (this.<>l__initialThreadId != t1) goto L_1DE3EF0;
        this.<>1__state = 0;
        x20 = this;
        goto L_1DE3F20;
        L_1DE3EF0:
        il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2000.<ReadHangerItems>d__64));
        if (x0 == 0) goto L_1DE3F40;
        System.Object.ctor(x0);
        MEM32(x0 + 0x10) = 0;
        t2 = System.Environment.get_CurrentManagedThreadId();
        MEM32(x0 + 0x1C) = t2;
        x20 = x0;
        L_1DE3F20:
        MEM64(x20 + 0x20) = this.<>3__reader;
        IL2CPP_WRITE_BARRIER((x20 + 0x20), this.<>3__reader);
        return x20;
        L_1DE3F40:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1DE3F44 Offset: 0x1DE3F44
    private IEnumerator System.Collections.IEnumerable.GetEnumerator()
    {
        return Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2000.<ReadHangerItems>d__64.System.Collections.Generic.IEnumerable<(System.Int32bayId,System.Int32dockedUnitId)>.GetEnumerator(this); // tail call
    }
}
