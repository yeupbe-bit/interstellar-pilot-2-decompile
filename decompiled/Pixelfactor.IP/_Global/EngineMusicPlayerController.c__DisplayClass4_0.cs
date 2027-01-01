// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1059
// ============================================================================
private sealed class EngineMusicPlayerController.<>c__DisplayClass4_0
{
    // ---- Fields ----
    public int minPlayCount; // 0x10

    // ---- Methods ----

    // RVA: 0x1F085E0 Offset: 0x1F085E0
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1F08784 Offset: 0x1F08784
    internal bool <GetRandomJukeboxTrackToPlay>b__2(<>f__AnonymousType0<string, int> e)
    {
        if ((*(0x3B0AAD4) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            x20 = this;
            goto L_1F087B4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(<>f__AnonymousType0<string, int>.get_Count()));
        *(0x3B0AAD4) = 1;
        L_1F087B4:
        if (e == 0) goto L_1F087D4;
        return (MEM32(e + 0x18) == this.minPlayCount ? 1 : 0);
        L_1F087D4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
