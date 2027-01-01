// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1031
// ============================================================================
private sealed class FileExporter.<>c__DisplayClass11_0
{
    // ---- Fields ----
    public string currentPath; // 0x10
    public Action<bool> callback; // 0x18

    // ---- Methods ----

    // RVA: 0x1F03E80 Offset: 0x1F03E80
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1F041FC Offset: 0x1F041FC
    internal void <TryExportFileStandalone>b__0(string exportLocation)
    {
        if ((*(0x3B0AAAE) & 1) != 0) {
            x19 = this;
            x20 = exportLocation;
            goto L_1F04230;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(string[]));
        *(0x3B0AAAE) = 1;
        L_1F04230:
        t1 = System.String.IsNullOrWhiteSpace(exportLocation);
        if ((t1 & 1) == 0) goto L_1F04268;
        x0 = t1;
        L_1F04240:
        if (this.callback == 0) goto L_1F043D0;
        goto MEM64(this.callback + 0x18); // indirect jump / switch
        L_1F04268:
        il2cpp_helper_0xB0E9F0(typeof(string[]));
        if (x0 == 0) goto L_1F042F4;
        if (this.currentPath == 0) {
            x21 = x0;
            x22 = this.currentPath;
            goto L_1F042A0;
        }
        il2cpp_helper_0xB0EA84(this.currentPath);
        if (x0 == 0) goto L_1F04300;
        x21 = x0;
        x22 = this.currentPath;
        L_1F042A0:
        if (MEM32(x21 + 0x18) == 0) goto L_1F042F8;
        MEM64(x21 + 0x20) = x22;
        IL2CPP_WRITE_BARRIER((x21 + 0x20), x22);
        Pixelfactor.IP.IO.FileExporter.ExportFilesStandalone(x21, exportLocation, this.callback);
        if (this.callback == 0) goto L_1F042FC;
        t2 = INDIRECT_CALL(MEM64(this.callback + 0x18))(MEM64(this.callback + 0x40), 1, MEM64(this.callback + 0x28), x3, x4, x5, x6, x7);
        return;
        L_1F042F4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_1F042F8:
        il2cpp_helper_0xB0EBC8(x0);
        L_1F042FC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_1F04300:
        il2cpp_helper_0xB0EBE4(x0);
        il2cpp_helper_0xB0EA70(x0);
        goto L_1F04318;
        L_1F04318:
        if (x1 != 1) {
            x20 = x0;
            goto L_1F043FC;
        }
        t3 = __cxa_begin_catch(x0);
        il2cpp_helper_0xB0E95C(typeof(System.Exception));
        il2cpp_helper_0xB0EEE4(x0);
        if ((x0 & 1) == 0) {
            x20 = t3;
            goto L_1F043D4;
        }
        __cxa_end_catch(x0);
        il2cpp_helper_0xB0E95C(typeof(UnityEngine.Debug));
        if (MEM32(x0 + 0xE0) != 0) {
            x20 = MEM64(t3);
            goto L_1F0436C;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
        x20 = MEM64(t3);
        L_1F0436C:
        UnityEngine.Debug.LogException(x20);
        if (*(0x3B067FC) != 0) goto L_1F04398;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
        *(0x3B067FC) = 1;
        L_1F04398:
        if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
            x20 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
            goto L_1F043D0;
        }
        il2cpp_helper_0xB0E95C("An error occured while attempting to export the file (code: 2)." /* string literal */);
        Pixelfactor.IP.UI.UIController.ShowError(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), x0);
        x20 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
        goto L_1F04240;
        L_1F043D0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_1F043D4:
        t4 = __cxa_allocate_exception(8);
        MEM64(t4) = MEM64(x20);
        t5 = __cxa_throw(t4);
        __cxa_end_catch(t5);
        x20 = t5;
        L_1F043FC:
        t6 = _Unwind_Resume(x20);
        il2cpp_helper_0x8B290C(t6);
    }
}
