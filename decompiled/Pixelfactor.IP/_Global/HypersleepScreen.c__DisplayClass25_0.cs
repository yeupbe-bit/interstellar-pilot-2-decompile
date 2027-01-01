// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 686
// ============================================================================
private sealed class HypersleepScreen.<>c__DisplayClass25_0
{
    // ---- Fields ----
    public HypersleepTimescaleSetting timeMultiplierOption; // 0x10

    // ---- Methods ----

    // RVA: 0x21EE0A0 Offset: 0x21EE0A0
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21EF7E4 Offset: 0x21EF7E4
    internal void <awake>b__1(bool value)
    {
        if ((*(0x3B0C5C4) & 1) != 0) {
            x1 = value;
            x19 = this;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            goto L_21EF818;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
        *(0x3B0C5C4) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
        L_21EF818:
        if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21EF828;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        L_21EF828:
        if (*(0x3B07B16) != 0) goto L_21EF848;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
        *(0x3B07B16) = 1;
        L_21EF848:
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x0 = MEM64(x20);
            goto L_21EF85C;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x0 = MEM64(x20);
        L_21EF85C:
        if (this.timeMultiplierOption == 0) goto L_21EF884;
        if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21EF884;
        MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x394) = MEM32(this.timeMultiplierOption + 0x10);
        return;
        L_21EF884:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
