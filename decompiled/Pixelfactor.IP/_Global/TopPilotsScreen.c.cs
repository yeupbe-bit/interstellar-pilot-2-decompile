// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 416
// ============================================================================
private sealed class TopPilotsScreen.<>c
{
    // ---- Fields ----
    public static readonly TopPilotsScreen.<>c <>9; // 0x0
    public static Func<Person, bool> <>9__9_0; // 0x8
    public static Func<Person, int> <>9__9_1; // 0x10

    // ---- Methods ----

    // RVA: 0x2191B54 Offset: 0x2191B54
    private static void .cctor()
    {
        if ((*(0x3B0C1F9) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.TopPilots.TopPilotsScreen.<>c));
            goto L_2191B84;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.TopPilots.TopPilotsScreen.<>c));
        *(0x3B0C1F9) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.TopPilots.TopPilotsScreen.<>c));
        L_2191B84:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_2191BC0;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_2191BC0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2191BC4 Offset: 0x2191BC4
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x2191BCC Offset: 0x2191BCC
    internal bool <GetTopPilots>b__9_0(Person e)
    {
        if ((*(0x3B0C1FA) & 1) != 0) {
            x1 = e;
            x19 = e;
            x20 = &slot(typeof(UnityEngine.Object));
            goto L_2191C00;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0C1FA) = 1;
        x20 = &slot(typeof(UnityEngine.Object));
        L_2191C00:
        if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_2191C10;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        L_2191C10:
        t1 = UnityEngine.Object.op_Inequality(e, 0);
        if ((t1 & 1) == 0) goto L_2191C7C;
        if (e == 0) {
            x0 = t1;
            goto L_2191C8C;
        }
        t2 = Pixelfactor.IP.Engine.Person.get_IsActiveInGame(e);
        if ((t2 & 1) == 0) goto L_2191C7C;
        if (MEM32(e + 0x50) < 1) goto L_2191C7C;
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x20 = MEM64(e + 0x88);
            goto L_2191C58;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x20 = MEM64(e + 0x88);
        L_2191C58:
        t3 = UnityEngine.Object.op_Inequality(x20, 0);
        if ((t3 & 1) == 0) goto L_2191C7C;
        x0 = (MEM8(e + 0xC0) == 0 ? 1 : 0);
        goto L_2191C80;
        L_2191C7C:
        x0 = 0;
        L_2191C80:
        return x0;
        L_2191C8C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2191C90 Offset: 0x2191C90
    internal int <GetTopPilots>b__9_1(Person e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_2191CA4;
        }
        return MEM32(e + 0x50);
        L_2191CA4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
