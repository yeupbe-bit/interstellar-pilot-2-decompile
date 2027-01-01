// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1036
// ============================================================================
private sealed class FileImporter.<>c__DisplayClass5_0
{
    // ---- Fields ----
    public Action<string> callback; // 0x10

    // ---- Methods ----

    // RVA: 0x1F04B58 Offset: 0x1F04B58
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1F054A0 Offset: 0x1F054A0
    internal void <TryGetFileFromBrowserNative>b__0(string path)
    {
        if (path == 0) goto L_1F054D0;
        if (MEM32(path + 0x10) < 1) goto L_1F054D0;
        if (this.callback == 0) {
            x0 = this;
            x1 = path;
            goto L_1F054D8;
        }
        goto MEM64(this.callback + 0x18); // indirect jump / switch
        L_1F054D0:
        return;
        L_1F054D8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
