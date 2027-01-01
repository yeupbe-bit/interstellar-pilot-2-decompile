// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1060
// ============================================================================
private sealed class EngineMusicPlayerController.<>c
{
    // ---- Fields ----
    public static readonly EngineMusicPlayerController.<>c <>9; // 0x0
    public static Func<<>f__AnonymousType0<string, int>, int> <>9__4_1; // 0x8

    // ---- Methods ----

    // RVA: 0x1F087D8 Offset: 0x1F087D8
    private static void .cctor()
    {
        if ((*(0x3B0AAD5) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineMusicPlayerController.<>c));
            goto L_1F08808;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineMusicPlayerController.<>c));
        *(0x3B0AAD5) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineMusicPlayerController.<>c));
        L_1F08808:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1F08844;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1F08844:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1F08848 Offset: 0x1F08848
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1F08850 Offset: 0x1F08850
    internal int <GetRandomJukeboxTrackToPlay>b__4_1(<>f__AnonymousType0<string, int> e)
    {
        if ((*(0x3B0AAD6) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_1F0887C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(<>f__AnonymousType0<string, int>.get_Count()));
        *(0x3B0AAD6) = 1;
        L_1F0887C:
        if (e == 0) goto L_1F08890;
        return MEM32(e + 0x18);
        L_1F08890:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
