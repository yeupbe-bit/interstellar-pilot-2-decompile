// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.BinarySerialization.dll
// Namespace: (global)
// TypeDefIndex: 7752
// ============================================================================
private sealed class SaveGameWriter.<GetDialogOptionStageTargets>d__7 : IEnumerable<ValueTuple<int, int>>, IEnumerable, IEnumerator<ValueTuple<int, int>>, IEnumerator, IDisposable
{
    // ---- Fields ----
    private int <>1__state; // 0x10
    private ValueTuple<int, int> <>2__current; // 0x14
    private int <>l__initialThreadId; // 0x1C
    private List<ModelDialog> dialogs; // 0x20
    public List<ModelDialog> <>3__dialogs; // 0x28
    private List.Enumerator<ModelDialog> <>7__wrap1; // 0x30
    private ModelDialog <dialog>5__3; // 0x48
    private int <i>5__4; // 0x50
    private ModelDialogStage <stage>5__5; // 0x58
    private int <j>5__6; // 0x60

    // ---- Methods ----

    // RVA: 0x1D911D0 Offset: 0x1D911D0
    public void .ctor(int <>1__state)
    {
        System.Object.ctor(this);
        this.<>1__state = <>1__state;
        t1 = System.Environment.get_CurrentManagedThreadId();
        this.<>l__initialThreadId = t1;
        return;
    }

    // RVA: 0x1D97F08 Offset: 0x1D97F08
    private void System.IDisposable.Dispose()
    {
        if (this.<>1__state == 1) goto L_1D97F1C;
        if (this.<>1__state != 3) goto L_1D97F20;
        L_1D97F1C:
        Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<GetDialogOptionStageTargets>d__7.<>m__Finally1(this); // tail call
        return;
        L_1D97F20:
        return;
    }

    // RVA: 0x1D97F24 Offset: 0x1D97F24
    private bool MoveNext()
    {
        local_50 = x20;
        local_58 = this;
        if ((*(0x3B09E23) & 1) != 0) {
            x0 = this;
            x19 = this;
            x8 = *(0x3B09E23);
            goto L_1D97FA8;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelDialog>.MoveNext()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelDialog>.get_Current()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelDialog>.GetEnumerator()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelDialogStage>.get_Count()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelDialogOption>.get_Count()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelDialogOption>.get_Item()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelDialogStage>.get_Item()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.ValueTuple<int, int>..ctor()));
        *(0x3B09E23) = 1;
        x8 = 1;
        L_1D97FA8:
        local_40 = 0;
        local_48 = (sp + 0x58);
        if (this.<>1__state == 1) goto L_1D9801C;
        if (this.<>1__state != 0) goto L_1D98038;
        this.<>1__state = -1;
        if (this.dialogs == 0) {
            x0 = this.dialogs;
            goto L_1D98028;
        }
        t1 = System.Collections.Generic.List<object>.GetEnumerator(this.dialogs);
        local_20 = local_8;
        local_30 = local_18;
        MEM64(this + 0x40) = local_18;
        this.<>7__wrap1 = local_8;
        IL2CPP_WRITE_BARRIER((this + 0x30), 0);
        this.<>1__state = -3;
        x8 = this;
        goto L_1D980B8;
        L_1D9801C:
        this.<>1__state = -3;
        goto L_1D9812C;
        L_1D98028:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        goto L_1D981EC;
        L_1D98038:
        x0 = 0;
        goto L_1D981B4;
        L_1D98040:
        MEM64(x0 + 0x48) = MEM64(x0 + 0x40);
        IL2CPP_WRITE_BARRIER((x0 + 0x48), MEM64(x0 + 0x40));
        this.<i>5__4 = 0;
        x8 = this;
        x9 = 0;
        goto L_1D9816C;
        L_1D98060:
        if (x9 >= MEM32(x10 + 0x18)) goto L_1D980A4;
        t2 = System.Collections.Generic.List<object>.get_Item(x10, x9);
        this.<stage>5__5 = t2;
        IL2CPP_WRITE_BARRIER((this + 0x58), t2);
        this.<j>5__6 = 0;
        x8 = 0;
        goto L_1D98138;
        L_1D980A4:
        MEM64(x8) = 0;
        IL2CPP_WRITE_BARRIER(x8, 0);
        x8 = this;
        L_1D980B8:
        t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((this + 0x30));
        if ((t3 & 1) != 0) {
            x0 = this;
            goto L_1D98040;
        }
        Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<GetDialogOptionStageTargets>d__7.<>m__Finally1(this);
        this.<>7__wrap1 = 0;
        MEM64(this + 0x38) = 0;
        MEM64(this + 0x40) = 0;
        x0 = 0;
        goto L_1D981B4;
        L_1D980F8:
        if (x8 >= MEM32(x9 + 0x18)) goto L_1D9814C;
        t4 = System.Collections.Generic.List<object>.get_Item(x9, x8);
        if (t4 == 0) {
            x0 = t4;
            goto L_1D981CC;
        }
        if (MEM64(t4 + 0x18) != 0) {
            x0 = t4;
            x8 = MEM64(t4 + 0x18);
            goto L_1D98180;
        }
        x0 = t4;
        L_1D9812C:
        this.<j>5__6 = (this.<j>5__6 + 1);
        x8 = (this.<j>5__6 + 1);
        L_1D98138:
        if (this.<stage>5__5 == 0) {
            x19 = (this + 0x58);
            goto L_1D981C8;
        }
        if (MEM64(this.<stage>5__5 + 0x18) != 0) {
            x19 = (this + 0x58);
            x9 = MEM64(this.<stage>5__5 + 0x18);
            goto L_1D980F8;
        }
        IL2CPP_THROW_NULL_REFERENCE(x0);
        x19 = (this + 0x58);
        L_1D9814C:
        MEM64(x19) = 0;
        IL2CPP_WRITE_BARRIER(x19, 0);
        this.<i>5__4 = (this.<i>5__4 + 1);
        x8 = this;
        x9 = (this.<i>5__4 + 1);
        L_1D9816C:
        if (this.<dialog>5__3 == 0) goto L_1D981C4;
        if (MEM64(this.<dialog>5__3 + 0x28) != 0) {
            x10 = MEM64(this.<dialog>5__3 + 0x28);
            x8 = (this + 0x48);
            goto L_1D98060;
        }
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_1D98180:
        local_20 = 0;
        System.ValueTuple<int, int>.ctor((sp + 0x20), MEM32(x0 + 0x2C), MEM32(x8 + 0x20));
        this.<>1__state = 1;
        this.<>2__current = 0;
        x0 = 1;
        L_1D981B4:
        return x0;
        L_1D981C4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_1D981C8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_1D981CC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        goto L_1D981EC;
        L_1D981EC:
        if (x1 != 1) goto L_1D98220;
        t5 = __cxa_begin_catch(x0);
        local_40 = MEM64(t5);
        t6 = __cxa_end_catch(t5);
        if (MEM64(t5) == 0) goto L_1D98038;
        il2cpp_helper_0xA4A2A0(((sp + 0x40) + 8));
        il2cpp_helper_0xAF5570(MEM64(t5));
        if (MEM64(t5) != 0) {
            x19 = MEM64(t5);
            goto L_1D98224;
        }
        x19 = MEM64(t5);
        L_1D98220:
        _Unwind_Resume(x0);
        L_1D98224:
        if (this.<>1__state == 1) {
            x0 = this;
            goto L_1D9823C;
        }
        if (this.<>1__state != 3) goto L_1D98240;
        L_1D9823C:
        Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<GetDialogOptionStageTargets>d__7.<>m__Finally1(this);
        L_1D98240:
        il2cpp_helper_0xAF5570(x19);
        il2cpp_helper_0x8B290C(x0);
    }

    // RVA: 0x1D9824C Offset: 0x1D9824C
    private void <>m__Finally1()
    {
        if ((*(0x3B09E24) & 1) != 0) {
            x0 = this;
            x19 = this;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelDialog>.Dispose()));
            goto L_1D98280;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelDialog>.Dispose()));
        *(0x3B09E24) = 1;
        x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelDialog>.Dispose()));
        L_1D98280:
        this.<>1__state = -1;
        System.Collections.Generic.List.Enumerator<object>.Dispose((this + 0x30)); // tail call
        return;
    }

    // RVA: 0x1D9829C Offset: 0x1D9829C
    private ValueTuple<int, int> System.Collections.Generic.IEnumerator<(System.Int32dialogOptionId,System.Int32targetDialogStageId)>.get_Current()
    {
        return this.<>2__current;
    }

    // RVA: 0x1D982A4 Offset: 0x1D982A4
    private void System.Collections.IEnumerator.Reset()
    {
        il2cpp_helper_0xB0E95C(typeof(System.NotSupportedException));
        il2cpp_helper_0xB0EBB0(x0);
        il2cpp_helper_0x8B28EC(x0);
        System.NotSupportedException.ctor(x0);
        il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<GetDialogOptionStageTargets>d__7.System.Collections.IEnumerator.Reset()));
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1D982E4 Offset: 0x1D982E4
    private object System.Collections.IEnumerator.get_Current()
    {
        if ((*(0x3B09E25) & 1) != 0) {
            x19 = this;
            x20 = &slot(typeof(System.ValueTuple<int, int>));
            goto L_1D9831C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(System.ValueTuple<int, int>));
        *(0x3B09E25) = 1;
        x20 = &slot(typeof(System.ValueTuple<int, int>));
        L_1D9831C:
        local_8 = this.<>2__current;
        il2cpp_helper_0xB0EA88(MEM64(x20));
        return x0;
    }

    // RVA: 0x1D98340 Offset: 0x1D98340
    private IEnumerator<ValueTuple<int, int>> System.Collections.Generic.IEnumerable<(System.Int32dialogOptionId,System.Int32targetDialogStageId)>.GetEnumerator()
    {
        if ((*(0x3B09E26) & 1) != 0) {
            x1 = System.Int32dialogOptionId;
            x19 = this;
            x2 = System.Int32targetDialogStageId)>.GetEnumerator(;
            goto L_1D9836C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<GetDialogOptionStageTargets>d__7));
        *(0x3B09E26) = 1;
        L_1D9836C:
        if (this.<>1__state != 2) goto L_1D98398;
        t1 = System.Environment.get_CurrentManagedThreadId();
        if (this.<>l__initialThreadId != t1) goto L_1D98398;
        this.<>1__state = 0;
        x20 = this;
        goto L_1D983C8;
        L_1D98398:
        il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<GetDialogOptionStageTargets>d__7));
        if (x0 == 0) goto L_1D983E8;
        System.Object.ctor(x0);
        MEM32(x0 + 0x10) = 0;
        t2 = System.Environment.get_CurrentManagedThreadId();
        MEM32(x0 + 0x1C) = t2;
        x20 = x0;
        L_1D983C8:
        MEM64(x20 + 0x20) = this.<>3__dialogs;
        IL2CPP_WRITE_BARRIER((x20 + 0x20), this.<>3__dialogs);
        return x20;
        L_1D983E8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D983EC Offset: 0x1D983EC
    private IEnumerator System.Collections.IEnumerable.GetEnumerator()
    {
        return Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<GetDialogOptionStageTargets>d__7.System.Collections.Generic.IEnumerable<(System.Int32dialogOptionId,System.Int32targetDialogStageId)>.GetEnumerator(this); // tail call
    }
}
