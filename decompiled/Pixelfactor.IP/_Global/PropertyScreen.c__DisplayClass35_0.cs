// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 341
// ============================================================================
private sealed class PropertyScreen.<>c__DisplayClass35_0
{
    // ---- Fields ----
    public FleetPickerItem fleetToAssignTo; // 0x10

    // ---- Methods ----

    // RVA: 0x216B1EC Offset: 0x216B1EC
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x216CB30 Offset: 0x216CB30
    internal bool <AssignUnitsToFleet>b__4(Unit e)
    {
        if ((*(0x3B0C086) & 1) != 0) {
            x1 = e;
            x19 = this;
            x20 = e;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            goto L_216CB78;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
        *(0x3B0C086) = 1;
        x23 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
        L_216CB78:
        if (MEM32(MEM64(x23) + 0xE0) != 0) {
            x22 = &slot(typeof(UnityEngine.Object));
            goto L_216CB90;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
        x22 = &slot(typeof(UnityEngine.Object));
        L_216CB90:
        t1 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(e);
        if (MEM32(MEM64(x22) + 0xE0) != 0) {
            x21 = t1;
            goto L_216CBB4;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
        x21 = t1;
        L_216CBB4:
        t2 = UnityEngine.Object.op_Equality(x21, 0);
        if ((t2 & 1) == 0) goto L_216CBDC;
        return 1;
        L_216CBDC:
        if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_216CBEC;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
        L_216CBEC:
        t3 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(e);
        if (this.fleetToAssignTo == 0) {
            x0 = t3;
            goto L_216CC34;
        }
        if (MEM32(MEM64(x22) + 0xE0) != 0) {
            x19 = t3;
            x20 = MEM64(this.fleetToAssignTo + 0x10);
            goto L_216CC18;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
        x19 = t3;
        x20 = MEM64(this.fleetToAssignTo + 0x10);
        L_216CC18:
        return UnityEngine.Object.op_Inequality(x19, x20); // tail call
        L_216CC34:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
