// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 2131
// ============================================================================
private sealed class CargoBayComponent.<>c
{
    // ---- Fields ----
    public static readonly CargoBayComponent.<>c <>9; // 0x0
    public static Func<CargoClass, bool> <>9__72_0; // 0x8

    // ---- Methods ----

    // RVA: 0x21206BC Offset: 0x21206BC
    private static void .cctor()
    {
        if ((*(0x3B0BD7B) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.<>c));
            goto L_21206EC;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.<>c));
        *(0x3B0BD7B) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.<>c));
        L_21206EC:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_2120728;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_2120728:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x212072C Offset: 0x212072C
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x2120734 Offset: 0x2120734
    internal bool <RemoveAllEquipment>b__72_0(CargoClass e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_2120748;
        }
        return MEM8(e + 0x48);
        L_2120748:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
