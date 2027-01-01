// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1369
// ============================================================================
private sealed class WorldBase.<>c
{
    // ---- Fields ----
    public static readonly WorldBase.<>c <>9; // 0x0
    public static Func<Sector, bool> <>9__129_0; // 0x8
    public static Func<ScenarioInfo, bool> <>9__129_1; // 0x10

    // ---- Methods ----

    // RVA: 0x1FD10EC Offset: 0x1FD10EC
    private static void .cctor()
    {
        if ((*(0x3B0B2A8) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldBase.<>c));
            goto L_1FD111C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldBase.<>c));
        *(0x3B0B2A8) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldBase.<>c));
        L_1FD111C:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1FD1158;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1FD1158:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1FD115C Offset: 0x1FD115C
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1FD1164 Offset: 0x1FD1164
    internal bool <FixIncorrectScenarioInfo>b__129_0(Sector e)
    {
        if ((*(0x3B0B2A9) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_1FD1190;
        }
        IL2CPP_RUNTIME_CLASS_INIT("Siris" /* string literal */);
        *(0x3B0B2A9) = 1;
        L_1FD1190:
        if (e == 0) goto L_1FD11B8;
        if (MEM64(e + 0xB0) == 0) {
            x0 = MEM64(e + 0xB0);
            goto L_1FD11B8;
        }
        return System.String.Contains(MEM64(e + 0xB0), "Siris" /* string literal */); // tail call
        L_1FD11B8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1FD11BC Offset: 0x1FD11BC
    internal bool <FixIncorrectScenarioInfo>b__129_1(ScenarioInfo e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1FD11D8;
        }
        return (MEM32(e + 0x90) == 0xfd2 ? 1 : 0);
        L_1FD11D8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
