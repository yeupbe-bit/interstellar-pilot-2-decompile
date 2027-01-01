// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1035
// ============================================================================
private sealed class FileImporter.<ShowFileBrowserDialogCoroutine>d__4 : IEnumerator<object>, IEnumerator, IDisposable
{
    // ---- Fields ----
    private int <>1__state; // 0x10
    private object <>2__current; // 0x18
    public Action<string> callback; // 0x20

    // ---- Methods ----

    // RVA: 0x1F048E4 Offset: 0x1F048E4
    public void .ctor(int <>1__state)
    {
        System.Object.ctor(this);
        this.<>1__state = <>1__state;
        return;
    }

    // RVA: 0x1F05148 Offset: 0x1F05148
    private void System.IDisposable.Dispose()
    {
        return;
    }

    // RVA: 0x1F0514C Offset: 0x1F0514C
    private bool MoveNext()
    {
        if ((*(0x3B0AAB7) & 1) != 0) {
            x19 = this;
            goto L_1F051BC;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(bool));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(SimpleFileBrowser.FileBrowser));
        IL2CPP_RUNTIME_CLASS_INIT("Choose file to import" /* string literal */);
        IL2CPP_RUNTIME_CLASS_INIT("FileBrowser return status: {0}" /* string literal */);
        IL2CPP_RUNTIME_CLASS_INIT("Import" /* string literal */);
        *(0x3B0AAB7) = 1;
        L_1F051BC:
        if (this.<>1__state == 1) {
            x21 = &slot(typeof(SimpleFileBrowser.FileBrowser));
            goto L_1F05238;
        }
        if (this.<>1__state != 0) goto L_1F05430;
        this.<>1__state = -1;
        if (MEM32(typeof(SimpleFileBrowser.FileBrowser) + 0xE0) != 0) {
            x20 = &slot("Import" /* string literal */);
            x21 = &slot("Choose file to import" /* string literal */);
            goto L_1F051FC;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(SimpleFileBrowser.FileBrowser));
        x20 = &slot("Import" /* string literal */);
        x21 = &slot("Choose file to import" /* string literal */);
        L_1F051FC:
        t1 = SimpleFileBrowser.FileBrowser.WaitForLoadDialog(0, 0, 0, 0, MEM64(x21), MEM64(x20));
        this.<>2__current = t1;
        IL2CPP_WRITE_BARRIER((this + 0x18), t1);
        MEM32((this + 0x18) - 0x8) = 1;
        x0 = 1;
        goto L_1F05434;
        L_1F05238:
        MEM32(x19 + 0x10) = -1;
        if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F05250;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        L_1F05250:
        if (*(0x3B0AB52) != 0) {
            x22 = 0x3b0a000;
            goto L_1F05270;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(SimpleFileBrowser.FileBrowser));
        *(0x3B0AB52) = 1;
        x22 = 0x3b0a000;
        L_1F05270:
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x0 = MEM64(x21);
            x20 = &slot(typeof(UnityEngine.Debug));
            x23 = &slot("FileBrowser return status: {0}" /* string literal */);
            x24 = &slot(typeof(bool));
            goto L_1F0529C;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x0 = MEM64(x21);
        x20 = &slot(typeof(UnityEngine.Debug));
        x23 = &slot("FileBrowser return status: {0}" /* string literal */);
        x24 = &slot(typeof(bool));
        L_1F0529C:
        local_c = MEM8(MEM64(x0 + 0xB8) + 0x1);
        il2cpp_helper_0xB0EA88(MEM64(x24));
        t2 = System.String.Format(MEM64(x23), x0);
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x20 = t2;
            goto L_1F052E0;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x20 = t2;
        L_1F052E0:
        UnityEngine.Debug.Log(x20);
        if (MEM8(x22 + 0xB52) != 0) goto L_1F05308;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(SimpleFileBrowser.FileBrowser));
        MEM8(x22 + 0xB52) = 1;
        L_1F05308:
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x0 = MEM64(x21);
            goto L_1F0531C;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x0 = MEM64(x21);
        L_1F0531C:
        if (MEM8(MEM64(x0 + 0xB8) + 0x1) == 0) goto L_1F05430;
        if (MEM32(x0 + 0xE0) != 0) goto L_1F05334;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
        L_1F05334:
        if (*(0x3B0AB53) != 0) {
            x20 = 0x3b0a000;
            goto L_1F05354;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(SimpleFileBrowser.FileBrowser));
        *(0x3B0AB53) = 1;
        x20 = 0x3b0a000;
        L_1F05354:
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x0 = MEM64(x21);
            goto L_1F05368;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x0 = MEM64(x21);
        L_1F05368:
        if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F05430;
        if (MEM32(x0 + 0xE0) != 0) goto L_1F05380;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
        L_1F05380:
        if (MEM8(x20 + 0xB53) != 0) goto L_1F0539C;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(SimpleFileBrowser.FileBrowser));
        MEM8(x20 + 0xB53) = 1;
        L_1F0539C:
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x0 = MEM64(x21);
            goto L_1F053B0;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x0 = MEM64(x21);
        L_1F053B0:
        if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F05448;
        if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x18) == 0) goto L_1F05430;
        if (MEM32(x0 + 0xE0) != 0) {
            x19 = MEM64(x19 + 0x20);
            goto L_1F053D4;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
        x19 = MEM64(x19 + 0x20);
        L_1F053D4:
        if (MEM8(x20 + 0xB53) != 0) goto L_1F053F0;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(SimpleFileBrowser.FileBrowser));
        MEM8(x20 + 0xB53) = 1;
        L_1F053F0:
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x0 = MEM64(x21);
            goto L_1F05404;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x0 = MEM64(x21);
        L_1F05404:
        if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F05448;
        if (MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x18) == 0) goto L_1F0544C;
        if (x19 == 0) goto L_1F05448;
        t3 = INDIRECT_CALL(MEM64(x19 + 0x18))(MEM64(x19 + 0x40), MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x20), MEM64(x19 + 0x28), x3, x4, x5, x6, x7);
        L_1F05430:
        x0 = 0;
        L_1F05434:
        return x0;
        L_1F05448:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_1F0544C:
        il2cpp_helper_0xB0EBC8(x0);
    }

    // RVA: 0x1F05450 Offset: 0x1F05450
    private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
    {
        return this.<>2__current;
    }

    // RVA: 0x1F05458 Offset: 0x1F05458
    private void System.Collections.IEnumerator.Reset()
    {
        il2cpp_helper_0xB0E95C(typeof(System.NotSupportedException));
        il2cpp_helper_0xB0EBB0(x0);
        il2cpp_helper_0x8B28EC(x0);
        System.NotSupportedException.ctor(x0);
        il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.IO.FileImporter.<ShowFileBrowserDialogCoroutine>d__4.System.Collections.IEnumerator.Reset()));
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1F05498 Offset: 0x1F05498
    private object System.Collections.IEnumerator.get_Current()
    {
        return this.<>2__current;
    }
}
