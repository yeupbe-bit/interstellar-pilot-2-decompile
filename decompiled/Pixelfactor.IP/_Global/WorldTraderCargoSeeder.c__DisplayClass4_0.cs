// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1445
// ============================================================================
private sealed class WorldTraderCargoSeeder.<>c__DisplayClass4_0
{
    // ---- Fields ----
    public CargoClass cargoClass; // 0x10
    public Func<AsteroidYieldItem, bool> <>9__0; // 0x18
    public Func<AsteroidYieldItem, bool> <>9__1; // 0x20

    // ---- Methods ----

    // RVA: 0x1FEC09C Offset: 0x1FEC09C
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1FEC0A4 Offset: 0x1FEC0A4
    internal bool <IsOreFoundInSector>b__0(AsteroidYieldItem e)
    {
        if ((*(0x3B0B38A) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            x20 = this;
            goto L_1FEC0D4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0B38A) = 1;
        L_1FEC0D4:
        if (e == 0) goto L_1FEC110;
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x19 = MEM64(e + 0x10);
            x20 = this.cargoClass;
            goto L_1FEC0F8;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x19 = MEM64(e + 0x10);
        x20 = this.cargoClass;
        L_1FEC0F8:
        return UnityEngine.Object.op_Equality(x19, x20); // tail call
        L_1FEC110:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1FEC114 Offset: 0x1FEC114
    internal bool <IsOreFoundInSector>b__1(AsteroidYieldItem e)
    {
        if ((*(0x3B0B38B) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            x20 = this;
            goto L_1FEC144;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0B38B) = 1;
        L_1FEC144:
        if (e == 0) goto L_1FEC180;
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x19 = MEM64(e + 0x10);
            x20 = this.cargoClass;
            goto L_1FEC168;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x19 = MEM64(e + 0x10);
        x20 = this.cargoClass;
        L_1FEC168:
        return UnityEngine.Object.op_Equality(x19, x20); // tail call
        L_1FEC180:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
