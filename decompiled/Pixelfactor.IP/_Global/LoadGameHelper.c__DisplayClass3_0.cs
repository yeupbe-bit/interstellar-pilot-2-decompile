// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 881
// ============================================================================
private sealed class LoadGameHelper.<>c__DisplayClass3_0
{
    // ---- Fields ----
    public Action<IEnumerable<EngineSaveGameHeader>> successfulCallback; // 0x10

    // ---- Methods ----

    // RVA: 0x1EB1778 Offset: 0x1EB1778
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1EB1EE8 Offset: 0x1EB1EE8
    internal void <GetMultipleSaveGameHeaders>b__0(string[] filePaths)
    {
        if ((*(0x3B0A76E) & 1) != 0) {
            x0 = this;
            x1 = filePaths;
            x19 = this;
            x20 = filePaths;
            goto L_1EB1F44;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineSaveGameHeader[]));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<EngineSaveGameHeader>.Add()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<EngineSaveGameHeader>..ctor()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<EngineSaveGameHeader>));
        *(0x3B0A76E) = 1;
        L_1EB1F44:
        if (filePaths == 0) goto L_1EB20D8;
        if (MEM64(filePaths + 0x18) == 0) goto L_1EB20C4;
        if (MEM64(filePaths + 0x18) != 1) goto L_1EB1FCC;
        t1 = Pixelfactor.IP.UI.Screens.LoadGame.LoadGameHelper.GetSaveGameHeaderFromFilePath(MEM64(filePaths + 0x20));
        if (t1 == 0) goto L_1EB20C4;
        il2cpp_helper_0xB0E9F0(typeof(Pixelfactor.IP.Engine.EngineSaveGameHeader[]));
        if (x0 == 0) goto L_1EB20D8;
        il2cpp_helper_0xB0EA84(t1);
        if (x0 == 0) goto L_1EB20E0;
        if (MEM32(x0 + 0x18) == 0) goto L_1EB20DC;
        MEM64(x0 + 0x20) = t1;
        IL2CPP_WRITE_BARRIER((x0 + 0x20), t1);
        if (this.successfulCallback == 0) goto L_1EB20D8;
        goto L_1EB20B0;
        L_1EB1FCC:
        il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<EngineSaveGameHeader>));
        if (x0 == 0) goto L_1EB20D8;
        System.Collections.Generic.List<object>.ctor(x0, (MEM32(x20 + 0x18) << 1));
        if (MEM64(x20 + 0x18) < 1) {
            x21 = x0;
            goto L_1EB2098;
        }
        x21 = x0;
        x22 = 0;
        x23 = &slot(methodof(System.Collections.Generic.List<EngineSaveGameHeader>.Add()));
        x24 = (x20 + 0x20);
        x8 = (MEM64(x20 + 0x18) & 0xffffffff);
        L_1EB201C:
        if (x22 >= x8) goto L_1EB20DC;
        t2 = Pixelfactor.IP.UI.Screens.LoadGame.LoadGameHelper.GetSaveGameHeaderFromFilePath(MEM64(x24[x22]));
        if (t2 == 0) goto L_1EB20C4;
        MEM32(x21 + 0x1C) = (MEM32(x21 + 0x1C) + 1);
        if (MEM64(x21 + 0x10) == 0) {
            x0 = t2;
            goto L_1EB20D8;
        }
        if (MEM64(x21 + 0x18) >= MEM32(MEM64(x21 + 0x10) + 0x18)) {
            x1 = t2;
            x9 = MEM64(x23);
            goto L_1EB2074;
        }
        MEM32(x21 + 0x18) = (MEM64(x21 + 0x18) + 1);
        MEM64((MEM64(x21 + 0x10) + MEM64(x21 + 0x18)) + 0x20) = t2;
        IL2CPP_WRITE_BARRIER(((MEM64(x21 + 0x10) + MEM64(x21 + 0x18)) + 0x20), t2);
        goto L_1EB2088;
        L_1EB2074:
        System.Collections.Generic.List<object>.AddWithResize(x21, x1);
        L_1EB2088:
        if ((x22 + 1) < MEM32(x20 + 0x18)) {
            x22 = (x22 + 1);
            x8 = MEM32(x20 + 0x18);
            goto L_1EB201C;
        }
        L_1EB2098:
        if (MEM64(x19 + 0x10) == 0) goto L_1EB20D8;
        L_1EB20B0:
        goto MEM64(MEM64(x19 + 0x10) + 0x18); // indirect jump / switch
        L_1EB20C4:
        return;
        L_1EB20D8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_1EB20DC:
        il2cpp_helper_0xB0EBC8(x0);
        L_1EB20E0:
        il2cpp_helper_0xB0EBE4(x0);
        il2cpp_helper_0xB0EA70(x0);
    }
}
