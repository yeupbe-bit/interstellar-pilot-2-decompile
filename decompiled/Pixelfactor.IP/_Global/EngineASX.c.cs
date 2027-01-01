// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1093
// ============================================================================
private sealed class EngineASX.<>c
{
    // ---- Fields ----
    public static readonly EngineASX.<>c <>9; // 0x0
    public static Func<Sector, float> <>9__756_0; // 0x8
    public static Func<FleetFormationDesignPosition, float> <>9__770_0; // 0x10
    public static Func<FleetFormationDesignPosition, Vector3> <>9__770_1; // 0x18
    public static Func<CargoClass, bool> <>9__792_0; // 0x20

    // ---- Methods ----

    // RVA: 0x1F10D1C Offset: 0x1F10D1C
    private static void .cctor()
    {
        if ((*(0x3B0AB08) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX.<>c));
            goto L_1F10D4C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX.<>c));
        *(0x3B0AB08) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX.<>c));
        L_1F10D4C:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1F10D88;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1F10D88:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1F10D8C Offset: 0x1F10D8C
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1F10D94 Offset: 0x1F10D94
    internal float <RefreshSectorDistancesFromUniverseCenter>b__756_0(Sector e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1F10DA8;
        }
        return this;
        L_1F10DA8:
        IL2CPP_THROW_NULL_REFERENCE(this);
    }

    // RVA: 0x1F10DAC Offset: 0x1F10DAC
    internal float <GetOrderedFleetFormationPosition>b__770_0(FleetFormationDesignPosition e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1F10DC0;
        }
        return this;
        L_1F10DC0:
        IL2CPP_THROW_NULL_REFERENCE(this);
    }

    // RVA: 0x1F10DC4 Offset: 0x1F10DC4
    internal Vector3 <GetOrderedFleetFormationPosition>b__770_1(FleetFormationDesignPosition e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1F10DE8;
        }
        t1 = UnityEngine.Component.get_transform(e);
        if (t1 == 0) {
            x0 = t1;
            goto L_1F10DE8;
        }
        return UnityEngine.Transform.get_localPosition(t1); // tail call
        L_1F10DE8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1F10DEC Offset: 0x1F10DEC
    internal bool <get_TradableCargoClasses>b__792_0(CargoClass e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1F10E18;
        }
        if (MEM8(e + 0x4A) == 0) goto L_1F10E0C;
        x0 = (MEM8(e + 0x25) == 0 ? 1 : 0);
        goto L_1F10E10;
        L_1F10E0C:
        x0 = 0;
        L_1F10E10:
        return x0;
        L_1F10E18:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
