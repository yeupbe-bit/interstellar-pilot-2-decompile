// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 879
// ============================================================================
private sealed class LoadGameHelper.<>c__DisplayClass1_0
{
    // ---- Fields ----
    public Action<IEnumerable<EngineSaveGameHeader>> successfulCallback; // 0x10

    // ---- Methods ----

    // RVA: 0x1EB15D0 Offset: 0x1EB15D0
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1EB1DEC Offset: 0x1EB1DEC
    internal void <GetSaveGameHeaders>b__0(EngineSaveGameHeader item)
    {
        if ((*(0x3B0A76D) & 1) != 0) {
            x19 = item;
            x20 = this;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineSaveGameHeader[]));
            goto L_1EB1E28;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineSaveGameHeader[]));
        *(0x3B0A76D) = 1;
        x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineSaveGameHeader[]));
        L_1EB1E28:
        il2cpp_helper_0xB0E9F0(MEM64(x22));
        if (x0 == 0) goto L_1EB1E94;
        if (item == 0) {
            x20 = x0;
            x21 = this.successfulCallback;
            goto L_1EB1E58;
        }
        il2cpp_helper_0xB0EA84(item);
        if (x0 == 0) goto L_1EB1E9C;
        x20 = x0;
        x21 = this.successfulCallback;
        L_1EB1E58:
        if (MEM32(x20 + 0x18) == 0) goto L_1EB1E98;
        MEM64(x20 + 0x20) = item;
        IL2CPP_WRITE_BARRIER((x20 + 0x20), item);
        if (x21 == 0) goto L_1EB1E94;
        goto MEM64(x21 + 0x18); // indirect jump / switch
        L_1EB1E94:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_1EB1E98:
        il2cpp_helper_0xB0EBC8(x0);
        L_1EB1E9C:
        il2cpp_helper_0xB0EBE4(x0);
        il2cpp_helper_0xB0EA70(x0);
    }
}
