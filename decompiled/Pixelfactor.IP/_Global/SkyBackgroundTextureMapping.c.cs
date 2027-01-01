// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1640
// ============================================================================
private sealed class SkyBackgroundTextureMapping.<>c
{
    // ---- Fields ----
    public static readonly SkyBackgroundTextureMapping.<>c <>9; // 0x0
    public static Func<SkyBackgroundTextureMappingItem, string> <>9__1_1; // 0x8

    // ---- Methods ----

    // RVA: 0x2025B14 Offset: 0x2025B14
    private static void .cctor()
    {
        if ((*(0x3B0B511) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.SkyBackgrounds.SkyBackgroundTextureMapping.<>c));
            goto L_2025B44;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SkyBackgrounds.SkyBackgroundTextureMapping.<>c));
        *(0x3B0B511) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.SkyBackgrounds.SkyBackgroundTextureMapping.<>c));
        L_2025B44:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_2025B80;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_2025B80:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2025B84 Offset: 0x2025B84
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x2025B8C Offset: 0x2025B8C
    internal string <GetTextureName>b__1_1(SkyBackgroundTextureMappingItem e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_2025BA8;
        }
        if (MEM64(e + 0x18) == 0) {
            x0 = MEM64(e + 0x18);
            goto L_2025BA8;
        }
        return System.String.Trim(MEM64(e + 0x18)); // tail call
        L_2025BA8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
