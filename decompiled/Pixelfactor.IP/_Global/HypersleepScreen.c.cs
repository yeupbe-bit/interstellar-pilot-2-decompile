// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 687
// ============================================================================
private sealed class HypersleepScreen.<>c
{
    // ---- Fields ----
    public static readonly HypersleepScreen.<>c <>9; // 0x0
    public static Func<HypersleepTimescaleSetting, float> <>9__25_0; // 0x8

    // ---- Methods ----

    // RVA: 0x21EF888 Offset: 0x21EF888
    private static void .cctor()
    {
        if ((*(0x3B0C5C5) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Hypersleep.HypersleepScreen.<>c));
            goto L_21EF8B8;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Hypersleep.HypersleepScreen.<>c));
        *(0x3B0C5C5) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Hypersleep.HypersleepScreen.<>c));
        L_21EF8B8:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_21EF8F4;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_21EF8F4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21EF8F8 Offset: 0x21EF8F8
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21EF900 Offset: 0x21EF900
    internal float <awake>b__25_0(HypersleepTimescaleSetting e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_21EF914;
        }
        return this;
        L_21EF914:
        IL2CPP_THROW_NULL_REFERENCE(this);
    }
}
