// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 490
// ============================================================================
private sealed class EditUnitScreen.<>c
{
    // ---- Fields ----
    public static readonly EditUnitScreen.<>c <>9; // 0x0
    public static Action<EnterNumberScreen> <>9__26_10; // 0x8
    public static Action<EnterNumberScreen> <>9__26_12; // 0x10
    public static Action<EnterNumberScreen> <>9__26_14; // 0x18

    // ---- Methods ----

    // RVA: 0x21AF95C Offset: 0x21AF95C
    private static void .cctor()
    {
        if ((*(0x3B0C302) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<>c));
            goto L_21AF98C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<>c));
        *(0x3B0C302) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<>c));
        L_21AF98C:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_21AF9C8;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_21AF9C8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21AF9CC Offset: 0x21AF9CC
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21AF9D4 Offset: 0x21AF9D4
    internal void <awake>b__26_10(EnterNumberScreen screen)
    {
        if (screen == 0) {
            x0 = this;
            x1 = screen;
            goto L_21AF9F0;
        }
        MEM64(screen + 0xC8) = *(0x2B454D8);
        return;
        L_21AF9F0:
        IL2CPP_THROW_NULL_REFERENCE(this);
    }

    // RVA: 0x21AF9F4 Offset: 0x21AF9F4
    internal void <awake>b__26_12(EnterNumberScreen screen)
    {
        if (screen == 0) {
            x0 = this;
            x1 = screen;
            goto L_21AFA10;
        }
        MEM64(screen + 0xC8) = *(0x2B454D8);
        return;
        L_21AFA10:
        IL2CPP_THROW_NULL_REFERENCE(this);
    }

    // RVA: 0x21AFA14 Offset: 0x21AFA14
    internal void <awake>b__26_14(EnterNumberScreen screen)
    {
        if (screen == 0) {
            x0 = this;
            x1 = screen;
            goto L_21AFA30;
        }
        MEM64(screen + 0xC8) = *(0x2B454D8);
        return;
        L_21AFA30:
        IL2CPP_THROW_NULL_REFERENCE(this);
    }
}
