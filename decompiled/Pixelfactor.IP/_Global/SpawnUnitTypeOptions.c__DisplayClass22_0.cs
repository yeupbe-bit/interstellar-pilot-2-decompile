// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 464
// ============================================================================
private sealed class SpawnUnitTypeOptions.<>c__DisplayClass22_0
{
    // ---- Fields ----
    public SpawnUnitTypeOptions.SpawnUnitWrapper spawnItem; // 0x10
    public UnitClass unitClass; // 0x20
    public SpawnUnitTypeOptions <>4__this; // 0x28

    // ---- Methods ----

    // RVA: 0x21A4AA4 Offset: 0x21A4AA4
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21A5D9C Offset: 0x21A5D9C
    internal void <CreateButtons>b__0()
    {
        if ((*(0x3B0C2A1) & 1) != 0) {
            x19 = this;
            goto L_21A5E18;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.get_Count()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(object[]));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        IL2CPP_RUNTIME_CLASS_INIT("Failed to spawn any units" /* string literal */);
        IL2CPP_RUNTIME_CLASS_INIT("{0}x abandoned {1} spawned" /* string literal */);
        IL2CPP_RUNTIME_CLASS_INIT("{0}x {1} spawned in current sector for {2} ({3})" /* string literal */);
        *(0x3B0C2A1) = 1;
        L_21A5E18:
        local_8 = 0;
        if (this.<>4__this == 0) {
            x0 = this.<>4__this;
            goto L_21A6154;
        }
        t1 = Pixelfactor.IP.UI.Screens.Test.SpawnUnitTypeOptions.get_SpawnUnitCount(this.<>4__this);
        t2 = Pixelfactor.IP.UI.Screens.Test.SpawnUnitTypeOptions.ValidateSpawnUnitClass(t1, this.unitClass, t1);
        t3 = System.String.IsNullOrWhiteSpace(t2);
        if ((t3 & 1) == 0) {
            x20 = t2;
            goto L_21A5EF0;
        }
        if (this.<>4__this == 0) {
            x0 = this.<>4__this;
            goto L_21A6154;
        }
        t4 = Pixelfactor.IP.UI.Screens.Test.SpawnUnitTypeOptions.TrySpawnItem(this.<>4__this, this.spawnItem, MEM64(this + 0x18));
        if (t4 == 0) {
            x0 = t4;
            goto L_21A6154;
        }
        if (MEM32(t4 + 0x18) < 1) goto L_21A5F3C;
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x20 = (this + 0x10);
            x21 = t4;
            goto L_21A5E90;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x20 = (this + 0x10);
        x21 = t4;
        L_21A5E90:
        t5 = UnityEngine.Object.op_Equality(x22, 0);
        if ((t5 & 1) == 0) {
            x23 = &slot(typeof(int));
            goto L_21A5F8C;
        }
        local_4 = MEM32(x21 + 0x18);
        il2cpp_helper_0xB0EA88(typeof(int));
        t6 = Pixelfactor.IP.UI.Screens.Test.SpawnUnitTypeOptions.SpawnUnitWrapper.GetClassAndSeriesName(x20);
        t7 = System.String.Format("{0}x abandoned {1} spawned" /* string literal */, x0, t6);
        x0 = t7;
        goto L_21A60E4;
        L_21A5EF0:
        if (*(0x3B067FC) != 0) goto L_21A5F10;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
        *(0x3B067FC) = 1;
        L_21A5F10:
        if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
            x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
            goto L_21A6154;
        }
        x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
        x1 = x20;
        x2 = 1;
        x4 = 2;
        x6 = 0x202;
        goto L_21A6130;
        L_21A5F3C:
        if (*(0x3B067FC) != 0) goto L_21A5F5C;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
        *(0x3B067FC) = 1;
        L_21A5F5C:
        if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
            x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
            goto L_21A6154;
        }
        Pixelfactor.IP.UI.UIController.ShowError(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), "Failed to spawn any units" /* string literal */);
        goto L_21A6140;
        L_21A5F8C:
        il2cpp_helper_0xB0E9F0(typeof(object[]));
        local_4 = MEM32(x21 + 0x18);
        il2cpp_helper_0xB0EA88(MEM64(x23));
        if (x0 == 0) goto L_21A6154;
        if (x0 == 0) {
            x19 = x0;
            x21 = x0;
            goto L_21A5FD8;
        }
        il2cpp_helper_0xB0EA84(x0);
        if (x0 == 0) goto L_21A615C;
        x19 = x0;
        x21 = x0;
        L_21A5FD8:
        if (MEM32(x19 + 0x18) == 0) goto L_21A6158;
        MEM64(x19 + 0x20) = x21;
        IL2CPP_WRITE_BARRIER((x19 + 0x20), x21);
        t8 = Pixelfactor.IP.UI.Screens.Test.SpawnUnitTypeOptions.SpawnUnitWrapper.GetClassAndSeriesName(x20);
        if (t8 == 0) {
            x0 = t8;
            x20 = t8;
            goto L_21A6014;
        }
        il2cpp_helper_0xB0EA84(t8);
        if (x0 == 0) goto L_21A615C;
        x20 = t8;
        L_21A6014:
        if (MEM32(x19 + 0x18) <= 1) goto L_21A6158;
        MEM64(x19 + 0x28) = x20;
        IL2CPP_WRITE_BARRIER((x19 + 0x28), x20);
        if (0 == 0) {
            x0 = 0;
            goto L_21A6154;
        }
        t9 = Pixelfactor.IP.Engine.Factions.Faction.GetShortNameElseLong(0);
        if (t9 == 0) {
            x0 = t9;
            x20 = t9;
            goto L_21A605C;
        }
        il2cpp_helper_0xB0EA84(t9);
        if (x0 == 0) goto L_21A615C;
        x20 = t9;
        L_21A605C:
        if (MEM32(x19 + 0x18) <= 2) goto L_21A6158;
        MEM64(x19 + 0x30) = x20;
        IL2CPP_WRITE_BARRIER((x19 + 0x30), x20);
        if (0 == 0) goto L_21A6154;
        local_0 = *(0x1F4);
        il2cpp_helper_0xB0EA88(MEM64(x23));
        if (x0 == 0) {
            x20 = x0;
            goto L_21A60B0;
        }
        il2cpp_helper_0xB0EA84(x0);
        if (x0 == 0) goto L_21A615C;
        x20 = x0;
        L_21A60B0:
        if (MEM32(x19 + 0x18) <= 3) goto L_21A6158;
        MEM64(x19 + 0x38) = x20;
        IL2CPP_WRITE_BARRIER((x19 + 0x38), x20);
        t10 = System.String.Format("{0}x {1} spawned in current sector for {2} ({3})" /* string literal */, x19);
        x0 = t10;
        L_21A60E4:
        if (*(0x3B067FC) != 0) {
            x19 = x0;
            goto L_21A6108;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
        *(0x3B067FC) = 1;
        x19 = x0;
        L_21A6108:
        if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
            x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
            goto L_21A6154;
        }
        x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
        x1 = x19;
        x2 = 1;
        x4 = 3;
        x6 = 0x202;
        L_21A6130:
        Pixelfactor.IP.UI.UIController.ShowMessageBox(x0, x1, x2, 0, x4, 0, x6);
        L_21A6140:
        return;
        L_21A6154:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_21A6158:
        il2cpp_helper_0xB0EBC8(x0);
        L_21A615C:
        il2cpp_helper_0xB0EBE4(x0);
        il2cpp_helper_0xB0EA70(x0);
    }
}
