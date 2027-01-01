// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1573
// ============================================================================
private sealed class WorldStationSeeder.<>c__DisplayClass25_0
{
    // ---- Fields ----
    public Sector sector; // 0x10

    // ---- Methods ----

    // RVA: 0x201673C Offset: 0x201673C
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x2017B08 Offset: 0x2017B08
    internal bool <GetBestStationToDefendInSector>b__0(Unit e)
    {
        if ((*(0x3B0B4A0) & 1) != 0) {
            x1 = e;
            x19 = e;
            x20 = this;
            x21 = &slot(typeof(UnityEngine.Object));
            goto L_2017B44;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0B4A0) = 1;
        x21 = &slot(typeof(UnityEngine.Object));
        L_2017B44:
        if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2017B54;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        L_2017B54:
        t1 = UnityEngine.Object.op_Inequality(e, 0);
        if ((t1 & 1) == 0) goto L_2017BBC;
        if (e == 0) {
            x0 = t1;
            goto L_2017BD0;
        }
        if (MEM8(e + 0x30) == 0) goto L_2017BBC;
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x20 = this.sector;
            x21 = MEM64(e + 0x20);
            goto L_2017B8C;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x20 = this.sector;
        x21 = MEM64(e + 0x20);
        L_2017B8C:
        t2 = UnityEngine.Object.op_Equality(x21, x20);
        if ((t2 & 1) == 0) goto L_2017BBC;
        if (MEM64(e + 0xE0) == 0) {
            x0 = MEM64(e + 0xE0);
            goto L_2017BD0;
        }
        return Pixelfactor.IP.Engine.UnitClass.StationPurposeRequiresDefence(MEM64(e + 0xE0)); // tail call
        L_2017BBC:
        return 0;
        L_2017BD0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
