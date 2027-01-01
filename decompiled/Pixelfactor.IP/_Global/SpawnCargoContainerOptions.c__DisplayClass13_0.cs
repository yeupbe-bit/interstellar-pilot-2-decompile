// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 458
// ============================================================================
private sealed class SpawnCargoContainerOptions.<>c__DisplayClass13_0
{
    // ---- Fields ----
    public CargoClass cargoClass; // 0x10
    public SpawnCargoContainerOptions <>4__this; // 0x18

    // ---- Methods ----

    // RVA: 0x21A10CC Offset: 0x21A10CC
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21A17F4 Offset: 0x21A17F4
    internal void <CreateButtons>b__0()
    {
        if ((*(0x3B0C283) & 1) != 0) {
            x0 = this;
            x19 = this;
            goto L_21A186C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
        IL2CPP_RUNTIME_CLASS_INIT("Failed to spawn any units" /* string literal */);
        IL2CPP_RUNTIME_CLASS_INIT("{0} spawned in current sector for {1} ({2})" /* string literal */);
        IL2CPP_RUNTIME_CLASS_INIT(" spawned" /* string literal */);
        IL2CPP_RUNTIME_CLASS_INIT("Abandoned " /* string literal */);
        *(0x3B0C283) = 1;
        L_21A186C:
        local_8 = 0;
        if (this.<>4__this == 0) goto L_21A1A64;
        Pixelfactor.IP.UI.Screens.Test.SpawnCargoContainerOptions.get_SpawnQuantity(this.<>4__this);
        t1 = Pixelfactor.IP.UI.Screens.Test.SpawnCargoContainerOptions.TrySpawnCargoContainer(this.<>4__this, this.cargoClass, x2, (sp + 8));
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x19 = t1;
            x21 = &slot(typeof(UnityEngine.Object));
            goto L_21A18B4;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x19 = t1;
        x21 = &slot(typeof(UnityEngine.Object));
        L_21A18B4:
        t2 = UnityEngine.Object.op_Inequality(x19, 0);
        if ((t2 & 1) == 0) goto L_21A194C;
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x20 = this.<>4__this;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            goto L_21A18E4;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x20 = this.<>4__this;
        x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
        L_21A18E4:
        t3 = UnityEngine.Object.op_Equality(x20, 0);
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x20 = t3;
            goto L_21A190C;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x20 = t3;
        L_21A190C:
        t4 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(x19, 0);
        if ((x20 & 1) == 0) {
            x19 = t4;
            goto L_21A199C;
        }
        t5 = System.String.Concat("Abandoned " /* string literal */, t4, " spawned" /* string literal */);
        x0 = t5;
        goto L_21A19F8;
        L_21A194C:
        if (*(0x3B067FC) != 0) goto L_21A196C;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
        *(0x3B067FC) = 1;
        L_21A196C:
        if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
            x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
            goto L_21A1A64;
        }
        Pixelfactor.IP.UI.UIController.ShowError(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), "Failed to spawn any units" /* string literal */);
        goto L_21A1A54;
        L_21A199C:
        if (0 == 0) {
            x0 = 0;
            goto L_21A1A64;
        }
        t6 = Pixelfactor.IP.Engine.Factions.Faction.GetShortNameElseLong(0);
        if (0 == 0) {
            x0 = t6;
            goto L_21A1A64;
        }
        local_4 = *(0x1F4);
        il2cpp_helper_0xB0EA88(typeof(int));
        t7 = System.String.Format("{0} spawned in current sector for {1} ({2})" /* string literal */, x19, t6, x0);
        x0 = t7;
        L_21A19F8:
        if (*(0x3B067FC) != 0) {
            x19 = x0;
            goto L_21A1A1C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
        *(0x3B067FC) = 1;
        x19 = x0;
        L_21A1A1C:
        if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
            x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
            goto L_21A1A64;
        }
        Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), x19, 1, 0, 3, 0, 0x202);
        L_21A1A54:
        return;
        L_21A1A64:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
