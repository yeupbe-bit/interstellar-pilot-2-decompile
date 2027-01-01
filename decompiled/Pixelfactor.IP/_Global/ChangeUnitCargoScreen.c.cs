// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 493
// ============================================================================
private sealed class ChangeUnitCargoScreen.<>c
{
    // ---- Fields ----
    public static readonly ChangeUnitCargoScreen.<>c <>9; // 0x0
    public static Action<CargoPickerScreen> <>9__21_0; // 0x8
    public static Func<CargoClass, int> <>9__23_0; // 0x10
    public static Func<CargoBayItem, float> <>9__24_0; // 0x18

    // ---- Methods ----

    // RVA: 0x21B130C Offset: 0x21B130C
    private static void .cctor()
    {
        if ((*(0x3B0C311) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.<>c));
            goto L_21B133C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.<>c));
        *(0x3B0C311) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen.<>c));
        L_21B133C:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_21B1378;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_21B1378:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21B137C Offset: 0x21B137C
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21B1384 Offset: 0x21B1384
    internal void <AddCargoButtonClick>b__21_0(CargoPickerScreen screen)
    {
        if (screen == 0) {
            x0 = this;
            x1 = screen;
            goto L_21B1398;
        }
        MEM8(screen + 0xF8) = 0;
        return;
        L_21B1398:
        IL2CPP_THROW_NULL_REFERENCE(this);
    }

    // RVA: 0x21B139C Offset: 0x21B139C
    internal int <GetAddableCargoItems>b__23_0(CargoClass e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_21B13B0;
        }
        return MEM32(e + 0x60);
        L_21B13B0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21B13B4 Offset: 0x21B13B4
    internal float <refresh>b__24_0(CargoBayItem e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_21B13C4;
        }
        return Pixelfactor.IP.Engine.CargoBayItem.get_Load(e); // tail call
        L_21B13C4:
        local_-10 = x30;
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
