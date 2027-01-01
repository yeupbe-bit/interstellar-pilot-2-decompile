// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1033
// ============================================================================
private sealed class FileExporter.<>c__DisplayClass13_0
{
    // ---- Fields ----
    public Action<bool> callback; // 0x10

    // ---- Methods ----

    // RVA: 0x1F03EB0 Offset: 0x1F03EB0
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1F04764 Offset: 0x1F04764
    internal void <TryExportFileNative>b__0(bool success)
    {
        if (this.callback == 0) goto L_1F04780;
        goto MEM64(this.callback + 0x18); // indirect jump / switch
        L_1F04780:
        return;
    }
}
