// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 2119
// ============================================================================
private sealed class CustomUnitVariantIO.<>c
{
    // ---- Fields ----
    public static readonly CustomUnitVariantIO.<>c <>9; // 0x0
    public static Func<ManageUnitVariantItemWrapper, CustomUnitVariant> <>9__6_0; // 0x8
    public static Func<CustomUnitVariant, bool> <>9__6_1; // 0x10
    public static Func<ManageUnitVariantItemWrapper, CustomUnitVariant> <>9__7_0; // 0x18
    public static Func<CustomUnitVariant, bool> <>9__7_1; // 0x20

    // ---- Methods ----

    // RVA: 0x211E258 Offset: 0x211E258
    private static void .cctor()
    {
        if ((*(0x3B0BD59) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.<>c));
            goto L_211E288;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.<>c));
        *(0x3B0BD59) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.<>c));
        L_211E288:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_211E2C4;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_211E2C4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x211E2C8 Offset: 0x211E2C8
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x211E2D0 Offset: 0x211E2D0
    internal CustomUnitVariant <LoadCustomVariantShips>b__6_0(ManageUnitVariantItemWrapper e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_211E2E4;
        }
        return MEM64(e + 0x10);
        L_211E2E4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x211E2E8 Offset: 0x211E2E8
    internal bool <LoadCustomVariantShips>b__6_1(CustomUnitVariant e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_211E324;
        }
        t1 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant.IsValid(e);
        if ((t1 & 1) == 0) goto L_211E318;
        if (MEM64(e + 0x20) == 0) {
            x0 = t1;
            goto L_211E324;
        }
        x0 = (MEM32(MEM64(e + 0x20) + 0xE0) == 1 ? 1 : 0);
        goto L_211E31C;
        L_211E318:
        x0 = 0;
        L_211E31C:
        return x0;
        L_211E324:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x211E328 Offset: 0x211E328
    internal CustomUnitVariant <LoadCustomVariantStations>b__7_0(ManageUnitVariantItemWrapper e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_211E33C;
        }
        return MEM64(e + 0x10);
        L_211E33C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x211E340 Offset: 0x211E340
    internal bool <LoadCustomVariantStations>b__7_1(CustomUnitVariant e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_211E37C;
        }
        t1 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant.IsValid(e);
        if ((t1 & 1) == 0) goto L_211E370;
        if (MEM64(e + 0x20) == 0) {
            x0 = t1;
            goto L_211E37C;
        }
        x0 = (MEM32(MEM64(e + 0x20) + 0xE0) == 2 ? 1 : 0);
        goto L_211E374;
        L_211E370:
        x0 = 0;
        L_211E374:
        return x0;
        L_211E37C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
