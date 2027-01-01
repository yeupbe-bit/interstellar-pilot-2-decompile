// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1028
// ============================================================================
private sealed class FileExporter.<>c__DisplayClass8_0
{
    // ---- Fields ----
    public string exportLocation; // 0x10
    public string[] pathsArray; // 0x18
    public string[] writeLocations; // 0x20
    public Action<bool> callback; // 0x28

    // ---- Methods ----

    // RVA: 0x1F039F0 Offset: 0x1F039F0
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1F04028 Offset: 0x1F04028
    internal string <ExportFilesStandalone>b__0(string e)
    {
        if ((*(0x3B0AAAC) & 1) != 0) {
            x1 = e;
            x19 = e;
            x20 = this;
            x21 = &slot(typeof(System.IO.Path));
            goto L_1F04064;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IO.Path));
        *(0x3B0AAAC) = 1;
        x21 = &slot(typeof(System.IO.Path));
        L_1F04064:
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x20 = this.exportLocation;
            goto L_1F04078;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x20 = this.exportLocation;
        L_1F04078:
        t1 = System.IO.Path.GetFileName(e);
        return System.IO.Path.Combine(x20, t1); // tail call
    }

    // RVA: 0x1F040A0 Offset: 0x1F040A0
    internal void <ExportFilesStandalone>b__2(MessageBoxScreen sender, MessageBoxResult result)
    {
        if (result != 1) {
            x0 = this;
            x1 = sender;
            x19 = this;
            x2 = result;
            goto L_1F04110;
        }
        if (this.pathsArray == 0) goto L_1F04154;
        x20 = 4;
        x8 = this.pathsArray;
        L_1F040C0:
        if ((x20 - 4) >= MEM32(x8 + 0x18)) goto L_1F0412C;
        if ((x20 - 4) >= MEM32(x8 + 0x18)) goto L_1F04150;
        if (this.writeLocations == 0) goto L_1F04154;
        if ((x20 - 4) >= MEM32(this.writeLocations + 0x18)) goto L_1F04150;
        System.IO.File.Copy(MEM64(x8[x20]), MEM64(this.writeLocations[x20]), 1);
        if (this.pathsArray != 0) {
            x20 = (x20 + 1);
            x8 = this.pathsArray;
            goto L_1F040C0;
        }
        goto L_1F04154;
        L_1F04110:
        if (this.callback == 0) goto L_1F04154;
        goto L_1F04144;
        L_1F0412C:
        if (this.callback == 0) goto L_1F04154;
        L_1F04144:
        goto MEM64(this.callback + 0x18); // indirect jump / switch
        L_1F04150:
        il2cpp_helper_0xB0EBC8(x0);
        L_1F04154:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
