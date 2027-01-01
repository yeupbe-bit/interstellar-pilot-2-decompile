// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 880
// ============================================================================
private sealed class LoadGameHelper.<>c__DisplayClass2_0
{
    // ---- Fields ----
    public Action<EngineSaveGameHeader> successfulCallback; // 0x10

    // ---- Methods ----

    // RVA: 0x1EB1770 Offset: 0x1EB1770
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1EB1EA8 Offset: 0x1EB1EA8
    internal void <GetSaveGameHeader>b__0(string filePath)
    {
        t1 = Pixelfactor.IP.UI.Screens.LoadGame.LoadGameHelper.GetSaveGameHeaderFromFilePath(filePath);
        if (t1 == 0) goto L_1EB1EDC;
        if (this.successfulCallback == 0) {
            x0 = t1;
            goto L_1EB1EE4;
        }
        goto MEM64(this.successfulCallback + 0x18); // indirect jump / switch
        L_1EB1EDC:
        return;
        L_1EB1EE4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
