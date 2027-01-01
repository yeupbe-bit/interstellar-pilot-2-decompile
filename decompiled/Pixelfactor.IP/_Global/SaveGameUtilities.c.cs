// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1712
// ============================================================================
private sealed class SaveGameUtilities.<>c
{
    // ---- Fields ----
    public static readonly SaveGameUtilities.<>c <>9; // 0x0
    public static Func<EngineSaveGameHeader, DateTime> <>9__7_0; // 0x8
    public static Func<string, DateTime> <>9__16_0; // 0x10

    // ---- Methods ----

    // RVA: 0x20634CC Offset: 0x20634CC
    private static void .cctor()
    {
        if ((*(0x3B0B676) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities.<>c));
            goto L_20634FC;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities.<>c));
        *(0x3B0B676) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities.<>c));
        L_20634FC:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_2063538;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_2063538:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x206353C Offset: 0x206353C
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x2063544 Offset: 0x2063544
    internal DateTime <GetMostRecentSaveGame>b__7_0(EngineSaveGameHeader e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_2063558;
        }
        return MEM64(e + 0x70);
        L_2063558:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x206355C Offset: 0x206355C
    internal DateTime <GetOrderedSaveGames>b__16_0(string e)
    {
        if ((*(0x3B0B677) & 1) != 0) {
            x1 = e;
            x19 = e;
            x21 = &slot(typeof(System.IO.FileInfo));
            goto L_2063590;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IO.FileInfo));
        *(0x3B0B677) = 1;
        x21 = &slot(typeof(System.IO.FileInfo));
        L_2063590:
        il2cpp_helper_0xB0EBB0(MEM64(x21));
        if (x0 == 0) goto L_20635C0;
        System.IO.FileInfo.ctor(x0, e);
        return System.IO.FileSystemInfo.get_LastWriteTime(x0); // tail call
        L_20635C0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
