// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 516
// ============================================================================
private sealed class ShipScanScreen.<>c
{
    // ---- Fields ----
    public static readonly ShipScanScreen.<>c <>9; // 0x0
    public static Func<AsteroidYieldItem, float> <>9__34_0; // 0x8
    public static Func<AsteroidYieldItem, float> <>9__34_1; // 0x10

    // ---- Methods ----

    // RVA: 0x21BA4D4 Offset: 0x21BA4D4
    private static void .cctor()
    {
        if ((*(0x3B0C373) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.ShipScan.ShipScanScreen.<>c));
            goto L_21BA504;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ShipScan.ShipScanScreen.<>c));
        *(0x3B0C373) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.ShipScan.ShipScanScreen.<>c));
        L_21BA504:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_21BA540;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_21BA540:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21BA544 Offset: 0x21BA544
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21BA54C Offset: 0x21BA54C
    internal float <GetAsteroidYieldTypes>b__34_0(AsteroidYieldItem e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_21BA560;
        }
        return this;
        L_21BA560:
        IL2CPP_THROW_NULL_REFERENCE(this);
    }

    // RVA: 0x21BA564 Offset: 0x21BA564
    internal float <GetAsteroidYieldTypes>b__34_1(AsteroidYieldItem e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_21BA578;
        }
        return this;
        L_21BA578:
        IL2CPP_THROW_NULL_REFERENCE(this);
    }
}
