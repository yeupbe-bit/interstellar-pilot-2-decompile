// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1706
// ============================================================================
private sealed class SaveGameModelImporter170.<>c
{
    // ---- Fields ----
    public static readonly SaveGameModelImporter170.<>c <>9; // 0x0
    public static Action<Unit> <>9__5_0; // 0x8
    public static Func<ComponentBay, bool> <>9__21_0; // 0x10
    public static Func<ModelFleet, bool> <>9__33_0; // 0x18
    public static Func<Unit, bool> <>9__43_1; // 0x20
    public static Action<Unit> <>9__47_0; // 0x28
    public static Func<Unit, bool> <>9__47_1; // 0x30

    // ---- Methods ----

    // RVA: 0x2061098 Offset: 0x2061098
    private static void .cctor()
    {
        if ((*(0x3B0B662) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c));
            goto L_20610C8;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c));
        *(0x3B0B662) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c));
        L_20610C8:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_2061104;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_2061104:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2061108 Offset: 0x2061108
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x2061110 Offset: 0x2061110
    internal void <FixUpUnitMaxHealths>b__5_0(Unit unit)
    {
        if ((*(0x3B0B663) & 1) != 0) {
            x0 = this;
            x1 = unit;
            x19 = unit;
            goto L_206113C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0B663) = 1;
        L_206113C:
        if (unit == 0) goto L_20611AC;
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x20 = MEM64(unit + 0x90);
            goto L_206115C;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x20 = MEM64(unit + 0x90);
        L_206115C:
        t1 = UnityEngine.Object.op_Inequality(x20, 0);
        if ((t1 & 1) == 0) goto L_20611A0;
        if (MEM64(unit + 0x90) == 0) {
            x0 = t1;
            goto L_20611AC;
        }
        if (MEM32(MEM64(unit + 0x90) + 0x3C) != 0x42c80000) goto L_20611A0;
        if (MEM64(unit + 0xE0) == 0) {
            x0 = MEM64(unit + 0xE0);
            goto L_20611AC;
        }
        t2 = Pixelfactor.IP.Engine.UnitClass.GetMaxHealth(MEM64(unit + 0xE0));
        MEM32(MEM64(unit + 0x90) + 0x3C) = t2;
        L_20611A0:
        return;
        L_20611AC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x20611B0 Offset: 0x20611B0
    internal bool <FixUpMissingComponents>b__21_0(ComponentBay e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_20611D4;
        }
        if (MEM64(e + 0x18) == 0) goto L_20611D4;
        return (MEM32(MEM64(e + 0x18) + 0x20) == 7 ? 1 : 0);
        L_20611D4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x20611D8 Offset: 0x20611D8
    internal bool <ImportNamedFleets>b__33_0(ModelFleet e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_20611FC;
        }
        t1 = System.String.IsNullOrWhiteSpace(MEM64(e + 0x18));
        return ((-t1) & 1);
        L_20611FC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2061200 Offset: 0x2061200
    internal bool <InstallModdedUnitComponents>b__43_1(Unit unit)
    {
        if ((*(0x3B0B664) & 1) != 0) {
            x0 = this;
            x1 = unit;
            x19 = unit;
            goto L_206122C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0B664) = 1;
        L_206122C:
        if (unit == 0) goto L_2061264;
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x19 = MEM64(unit + 0x88);
            goto L_206124C;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x19 = MEM64(unit + 0x88);
        L_206124C:
        return UnityEngine.Object.op_Inequality(x19, 0); // tail call
        L_2061264:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2061268 Offset: 0x2061268
    internal void <ImportModdedComponents>b__47_0(Unit unit)
    {
        if (unit == 0) {
            x0 = this;
            x1 = unit;
            goto L_2061284;
        }
        if (MEM64(unit + 0x88) == 0) {
            x0 = MEM64(unit + 0x88);
            goto L_2061284;
        }
        Pixelfactor.IP.Engine.UnitComponentHolder.RefreshIsModded(MEM64(unit + 0x88)); // tail call
        return;
        L_2061284:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2061288 Offset: 0x2061288
    internal bool <ImportModdedComponents>b__47_1(Unit unit)
    {
        if ((*(0x3B0B665) & 1) != 0) {
            x0 = this;
            x1 = unit;
            x19 = unit;
            goto L_20612B4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0B665) = 1;
        L_20612B4:
        if (unit == 0) goto L_20612EC;
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x19 = MEM64(unit + 0x88);
            goto L_20612D4;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x19 = MEM64(unit + 0x88);
        L_20612D4:
        return UnityEngine.Object.op_Inequality(x19, 0); // tail call
        L_20612EC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
