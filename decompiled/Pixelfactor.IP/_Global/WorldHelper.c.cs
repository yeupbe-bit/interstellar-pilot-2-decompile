// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1376
// ============================================================================
private sealed class WorldHelper.<>c
{
    // ---- Fields ----
    public static readonly WorldHelper.<>c <>9; // 0x0
    public static Func<Unit, bool> <>9__17_1; // 0x8

    // ---- Methods ----

    // RVA: 0x1FD534C Offset: 0x1FD534C
    private static void .cctor()
    {
        if ((*(0x3B0B2D1) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper.<>c));
            goto L_1FD537C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper.<>c));
        *(0x3B0B2D1) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper.<>c));
        L_1FD537C:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1FD53B8;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1FD53B8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1FD53BC Offset: 0x1FD53BC
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1FD53C4 Offset: 0x1FD53C4
    internal bool <GetNearestSellerOfUnitClass>b__17_1(Unit unit)
    {
        if (unit == 0) {
            x0 = this;
            x1 = unit;
            goto L_1FD53D4;
        }
        return Pixelfactor.IP.Engine.Unit.get_IsDockable(unit); // tail call
        L_1FD53D4:
        local_-10 = x30;
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
