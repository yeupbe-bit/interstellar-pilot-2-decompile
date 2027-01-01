// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1027
// ============================================================================
private sealed class FileExporter.<>c__DisplayClass7_0
{
    // ---- Fields ----
    public IEnumerable<string> paths; // 0x10
    public Action<bool> callback; // 0x18

    // ---- Methods ----

    // RVA: 0x1F035FC Offset: 0x1F035FC
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1F03EB8 Offset: 0x1F03EB8
    internal void <TryExportFilesStandalone>b__0(string exportLocation)
    {
        t1 = System.String.IsNullOrWhiteSpace(exportLocation);
        if ((t1 & 1) == 0) {
            x19 = this;
            x20 = exportLocation;
            goto L_1F03EFC;
        }
        x0 = t1;
        L_1F03ED8:
        if (this.callback == 0) goto L_1F03FF0;
        goto MEM64(this.callback + 0x18); // indirect jump / switch
        L_1F03EFC:
        Pixelfactor.IP.IO.FileExporter.ExportFilesStandalone(this.paths, exportLocation, this.callback);
        if (this.callback == 0) goto L_1F03F30;
        t2 = INDIRECT_CALL(MEM64(this.callback + 0x18))(MEM64(this.callback + 0x40), 1, MEM64(this.callback + 0x28), x3, x4, x5, x6, x7);
        return;
        L_1F03F30:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_1F03F38:
        if (x1 != 1) {
            x20 = x0;
            goto L_1F0401C;
        }
        t3 = __cxa_begin_catch(x0);
        il2cpp_helper_0xB0E95C(typeof(System.Exception));
        il2cpp_helper_0xB0EEE4(x0);
        if ((x0 & 1) == 0) {
            x20 = t3;
            goto L_1F03FF4;
        }
        __cxa_end_catch(x0);
        il2cpp_helper_0xB0E95C(typeof(UnityEngine.Debug));
        if (MEM32(x0 + 0xE0) != 0) {
            x20 = MEM64(t3);
            goto L_1F03F8C;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
        x20 = MEM64(t3);
        L_1F03F8C:
        UnityEngine.Debug.LogException(x20);
        if (*(0x3B067FC) != 0) goto L_1F03FB8;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
        *(0x3B067FC) = 1;
        L_1F03FB8:
        if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
            x20 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
            goto L_1F03FF0;
        }
        il2cpp_helper_0xB0E95C("An error occured while attempting to export the files (code: 2)." /* string literal */);
        Pixelfactor.IP.UI.UIController.ShowError(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), x0);
        x20 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
        goto L_1F03ED8;
        L_1F03FF0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_1F03FF4:
        t4 = __cxa_allocate_exception(8);
        MEM64(t4) = MEM64(x20);
        t5 = __cxa_throw(t4);
        __cxa_end_catch(t5);
        x20 = t5;
        L_1F0401C:
        t6 = _Unwind_Resume(x20);
        il2cpp_helper_0x8B290C(t6);
    }
}
