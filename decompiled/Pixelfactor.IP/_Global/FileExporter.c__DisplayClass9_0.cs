// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1030
// ============================================================================
private sealed class FileExporter.<>c__DisplayClass9_0
{
    // ---- Fields ----
    public Action<bool> callback; // 0x10

    // ---- Methods ----

    // RVA: 0x1F039F8 Offset: 0x1F039F8
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1F041DC Offset: 0x1F041DC
    internal void <TryExportFilesNative>b__0(bool success)
    {
        if (this.callback == 0) goto L_1F041F8;
        goto MEM64(this.callback + 0x18); // indirect jump / switch
        L_1F041F8:
        return;
    }
}
