// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1368
// ============================================================================
private sealed class WorldBase.<>c__DisplayClass105_0
{
    // ---- Fields ----
    public Sector sector; // 0x10
    public Func<Sector, int> <>9__1; // 0x18

    // ---- Methods ----

    // RVA: 0x1FC67A0 Offset: 0x1FC67A0
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1FD102C Offset: 0x1FD102C
    internal bool <FindPlayerRespawnUnit>b__0(Sector e)
    {
        if ((*(0x3B0B2A7) & 1) != 0) {
            x1 = e;
            x19 = e;
            x20 = this;
            x21 = &slot(typeof(UnityEngine.Object));
            goto L_1FD1068;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0B2A7) = 1;
        x21 = &slot(typeof(UnityEngine.Object));
        L_1FD1068:
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x21 = this.sector;
            goto L_1FD107C;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x21 = this.sector;
        L_1FD107C:
        t1 = UnityEngine.Object.op_Inequality(e, x21);
        if ((t1 & 1) == 0) goto L_1FD10B0;
        if (e == 0) {
            x0 = t1;
            goto L_1FD10C4;
        }
        t2 = Pixelfactor.IP.Engine.Sector.GetJumpDistanceTo(e, this.sector);
        x0 = ((-t2) >> 31);
        goto L_1FD10B4;
        L_1FD10B0:
        x0 = 0;
        L_1FD10B4:
        return x0;
        L_1FD10C4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1FD10C8 Offset: 0x1FD10C8
    internal int <FindPlayerRespawnUnit>b__1(Sector e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1FD10E8;
        }
        return Pixelfactor.IP.Engine.Sector.GetJumpDistanceTo(e, this.sector); // tail call
        L_1FD10E8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
