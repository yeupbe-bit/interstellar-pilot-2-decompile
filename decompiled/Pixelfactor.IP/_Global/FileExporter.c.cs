// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1029
// ============================================================================
private sealed class FileExporter.<>c
{
    // ---- Fields ----
    public static readonly FileExporter.<>c <>9; // 0x0
    public static Func<string, bool> <>9__8_1; // 0x8

    // ---- Methods ----

    // RVA: 0x1F04158 Offset: 0x1F04158
    private static void .cctor()
    {
        if ((*(0x3B0AAAD) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.IO.FileExporter.<>c));
            goto L_1F04188;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.IO.FileExporter.<>c));
        *(0x3B0AAAD) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.IO.FileExporter.<>c));
        L_1F04188:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1F041C4;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1F041C4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1F041C8 Offset: 0x1F041C8
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1F041D0 Offset: 0x1F041D0
    internal bool <ExportFilesStandalone>b__8_1(string e)
    {
        return System.IO.File.Exists(e); // tail call
    }
}
