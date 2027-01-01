// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 781
// ============================================================================
private sealed class CreateUnitVariantCargoScreen.<>c
{
    // ---- Fields ----
    public static readonly CreateUnitVariantCargoScreen.<>c <>9; // 0x0
    public static Action<CargoPickerScreen> <>9__23_0; // 0x8
    public static Func<CargoClass, int> <>9__25_0; // 0x10
    public static Func<CargoBayItem, float> <>9__26_0; // 0x18

    // ---- Methods ----

    // RVA: 0x1E8D690 Offset: 0x1E8D690
    private static void .cctor()
    {
        if ((*(0x3B0A5CB) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.<>c));
            goto L_1E8D6C0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.<>c));
        *(0x3B0A5CB) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen.<>c));
        L_1E8D6C0:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1E8D6FC;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1E8D6FC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E8D700 Offset: 0x1E8D700
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1E8D708 Offset: 0x1E8D708
    internal void <AddCargoButtonClick>b__23_0(CargoPickerScreen screen)
    {
        if (screen == 0) {
            x0 = this;
            x1 = screen;
            goto L_1E8D71C;
        }
        MEM8(screen + 0xF8) = 0;
        return;
        L_1E8D71C:
        IL2CPP_THROW_NULL_REFERENCE(this);
    }

    // RVA: 0x1E8D720 Offset: 0x1E8D720
    internal int <GetAddableCargoItems>b__25_0(CargoClass e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1E8D734;
        }
        return MEM32(e + 0x60);
        L_1E8D734:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E8D738 Offset: 0x1E8D738
    internal float <refresh>b__26_0(CargoBayItem e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1E8D748;
        }
        return Pixelfactor.IP.Engine.CargoBayItem.get_Load(e); // tail call
        L_1E8D748:
        local_-10 = x30;
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
