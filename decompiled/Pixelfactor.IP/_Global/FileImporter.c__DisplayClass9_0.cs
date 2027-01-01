// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1038
// ============================================================================
private sealed class FileImporter.<>c__DisplayClass9_0
{
    // ---- Fields ----
    public Action<string[]> callback; // 0x10

    // ---- Methods ----

    // RVA: 0x1F050FC Offset: 0x1F050FC
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1F05824 Offset: 0x1F05824
    internal void <TryGetFilesFromBrowserNative>b__0(string[] paths)
    {
        if (paths == 0) goto L_1F05850;
        if (MEM64(paths + 0x18) == 0) goto L_1F05850;
        if (this.callback == 0) {
            x0 = this;
            x1 = paths;
            goto L_1F05858;
        }
        goto MEM64(this.callback + 0x18); // indirect jump / switch
        L_1F05850:
        return;
        L_1F05858:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
