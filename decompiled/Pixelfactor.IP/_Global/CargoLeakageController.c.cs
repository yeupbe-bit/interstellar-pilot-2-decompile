// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 2262
// ============================================================================
private sealed class CargoLeakageController.<>c
{
    // ---- Fields ----
    public static readonly CargoLeakageController.<>c <>9; // 0x0
    public static Func<KeyValuePair<CargoClass, int>, float> <>9__5_0; // 0x8
    public static Func<KeyValuePair<CargoClass, int>, CargoClass> <>9__5_1; // 0x10

    // ---- Methods ----

    // RVA: 0x21438A4 Offset: 0x21438A4
    private static void .cctor()
    {
        if ((*(0x3B0BEEE) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.CargoLeakage.CargoLeakageController.<>c));
            goto L_21438D4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CargoLeakage.CargoLeakageController.<>c));
        *(0x3B0BEEE) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.CargoLeakage.CargoLeakageController.<>c));
        L_21438D4:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_2143910;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_2143910:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2143914 Offset: 0x2143914
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x214391C Offset: 0x214391C
    internal float <GetCargoItemsToLeak>b__5_0(KeyValuePair<CargoClass, int> e)
    {
        if ((*(0x3B0BEEF) & 1) != 0) {
            x1 = e;
            x19 = x2;
            x20 = e;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.CargoLeakage.CargoLeakageController));
            goto L_2143970;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CargoLeakage.CargoLeakageController));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<CargoClass, int>.get_Key()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<CargoClass, int>.get_Value()));
        *(0x3B0BEEF) = 1;
        x19 = x2;
        x21 = &slot(typeof(Pixelfactor.IP.Engine.CargoLeakage.CargoLeakageController));
        L_2143970:
        if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2143980;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        L_2143980:
        return Pixelfactor.IP.Engine.CargoLeakage.CargoLeakageController.ScoreProbabilityOfCargoLeak(e, x19); // tail call
    }

    // RVA: 0x2143998 Offset: 0x2143998
    internal CargoClass <GetCargoItemsToLeak>b__5_1(KeyValuePair<CargoClass, int> e)
    {
        if ((*(0x3B0BEF0) & 1) != 0) {
            x19 = e;
            goto L_21439C4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<CargoClass, int>.get_Key()));
        *(0x3B0BEF0) = 1;
        L_21439C4:
        return e;
    }
}
