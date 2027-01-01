// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 100
// ============================================================================
private sealed class ComponentInfoUI.<>c
{
    // ---- Fields ----
    public static readonly ComponentInfoUI.<>c <>9; // 0x0
    public static Func<ProjectileClass, bool> <>9__9_0; // 0x8

    // ---- Methods ----

    // RVA: 0x1E64140 Offset: 0x1E64140
    private static void .cctor()
    {
        if ((*(0x3B0A3F6) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.ComponentInfoUI.<>c));
            goto L_1E64170;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ComponentInfoUI.<>c));
        *(0x3B0A3F6) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.ComponentInfoUI.<>c));
        L_1E64170:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1E641AC;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1E641AC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E641B0 Offset: 0x1E641B0
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1E641B8 Offset: 0x1E641B8
    internal bool <ProjectilesWithAmmoCount>b__9_0(ProjectileClass e)
    {
        if ((*(0x3B0A3F7) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_1E641E4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0A3F7) = 1;
        L_1E641E4:
        if (e == 0) goto L_1E6421C;
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x19 = MEM64(e + 0x38);
            goto L_1E64204;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x19 = MEM64(e + 0x38);
        L_1E64204:
        return UnityEngine.Object.op_Inequality(x19, 0); // tail call
        L_1E6421C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
