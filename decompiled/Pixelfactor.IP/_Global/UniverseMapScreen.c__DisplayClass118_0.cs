// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 381
// ============================================================================
private sealed class UniverseMapScreen.<>c__DisplayClass118_0
{
    // ---- Fields ----
    public Sector sector; // 0x10

    // ---- Methods ----

    // RVA: 0x21816B4 Offset: 0x21816B4
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x2183A20 Offset: 0x2183A20
    internal bool <GetSectorItem>b__0(UniverseMapItemUI e)
    {
        if ((*(0x3B0C16B) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            x20 = this;
            goto L_2183A54;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0C16B) = 1;
        L_2183A54:
        if (e == 0) goto L_2183AD0;
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x21 = MEM64(e + 0x88);
            x22 = &slot(typeof(UnityEngine.Object));
            goto L_2183A74;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x21 = MEM64(e + 0x88);
        x22 = &slot(typeof(UnityEngine.Object));
        L_2183A74:
        t1 = UnityEngine.Object.op_Inequality(x21, 0);
        if ((t1 & 1) == 0) goto L_2183ABC;
        if (MEM32(MEM64(x22) + 0xE0) != 0) {
            x19 = MEM64(e + 0x88);
            x20 = this.sector;
            goto L_2183AA0;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
        x19 = MEM64(e + 0x88);
        x20 = this.sector;
        L_2183AA0:
        return UnityEngine.Object.op_Equality(x19, x20); // tail call
        L_2183ABC:
        return 0;
        L_2183AD0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
