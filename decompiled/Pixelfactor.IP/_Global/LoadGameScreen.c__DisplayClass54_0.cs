// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 877
// ============================================================================
private sealed class LoadGameScreen.<>c__DisplayClass54_0
{
    // ---- Fields ----
    public EngineSaveGameHeader item; // 0x10
    public LoadGameScreen <>4__this; // 0x18
    public RenameUnitScreen.RenameConfirmedHandler <>9__1; // 0x20

    // ---- Methods ----

    // RVA: 0x1EB05B4 Offset: 0x1EB05B4
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1EB11BC Offset: 0x1EB11BC
    internal void <TryRenameItem>b__0(RenameUnitScreen screen)
    {
        if ((*(0x3B0A765) & 1) != 0) {
            x0 = this;
            x1 = screen;
            x19 = screen;
            x20 = this;
            goto L_1EB122C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IO.Path));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.<>c__DisplayClass54_0.<TryRenameItem>b__1()));
        IL2CPP_RUNTIME_CLASS_INIT("Rename save file..." /* string literal */);
        IL2CPP_RUNTIME_CLASS_INIT("^[a-zA-Z0-9_-]*$" /* string literal */);
        IL2CPP_RUNTIME_CLASS_INIT("The input text is invalid. Acceptable characters: a-z, A-Z, 0-9, '-' and '_'" /* string literal */);
        *(0x3B0A765) = 1;
        L_1EB122C:
        if (screen == 0) goto L_1EB1338;
        Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.set_TitleText(screen, "Rename save file..." /* string literal */);
        MEM32(screen + 0xF8) = 1;
        Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.set_MaxCharacters(screen, 0xc8);
        MEM64(screen + 0xB0) = "^[a-zA-Z0-9_-]*$" /* string literal */;
        IL2CPP_WRITE_BARRIER((screen + 0xB0), "^[a-zA-Z0-9_-]*$" /* string literal */);
        MEM64(screen + 0xB8) = "The input text is invalid. Acceptable characters: a-z, A-Z, 0-9, '-' and '_'" /* string literal */;
        IL2CPP_WRITE_BARRIER((screen + 0xB8), "The input text is invalid. Acceptable characters: a-z, A-Z, 0-9, '-' and '_'" /* string literal */);
        if (this.item == 0) goto L_1EB1338;
        if (MEM32(typeof(System.IO.Path) + 0xE0) != 0) {
            x21 = MEM64(this.item + 0x20);
            goto L_1EB12B4;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.IO.Path));
        x21 = MEM64(this.item + 0x20);
        L_1EB12B4:
        t1 = System.IO.Path.GetFileNameWithoutExtension(x21);
        MEM64(screen + 0xE8) = t1;
        IL2CPP_WRITE_BARRIER((screen + 0xE8), t1);
        if (this.<>9__1 != 0) {
            x21 = this.<>9__1;
            goto L_1EB131C;
        }
        il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler));
        if (x0 == 0) goto L_1EB1338;
        Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.<>c__DisplayClass54_0.<TryRenameItem>b__1()));
        this.<>9__1 = x0;
        IL2CPP_WRITE_BARRIER((this + 0x20), x0);
        x21 = x0;
        L_1EB131C:
        Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.add_RenameConfirmed(screen, x21); // tail call
        return;
        L_1EB1338:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1EB133C Offset: 0x1EB133C
    internal void <TryRenameItem>b__1(RenameUnitScreen handler, bool rename, string newName)
    {
        if ((*(0x3B0A766) & 1) != 0) {
            x1 = handler;
            x19 = this;
            x2 = rename;
            x20 = newName;
            x21 = rename;
            x3 = newName;
            goto L_1EB1398;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IO.Path));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<EngineSaveGameHeader>.get_FirstSelectedItem()));
        IL2CPP_RUNTIME_CLASS_INIT("." /* string literal */);
        *(0x3B0A766) = 1;
        L_1EB1398:
        if ((rename & 1) == 0) goto L_1EB1470;
        if (MEM32(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities) + 0xE0) != 0) {
            x0 = typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities);
            goto L_1EB13B8;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
        x0 = typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities);
        L_1EB13B8:
        t1 = System.String.Concat(newName, "." /* string literal */, MEM64(MEM64(x0 + 0xB8) + 0x8));
        if (this.item == 0) {
            x0 = t1;
            goto L_1EB1480;
        }
        if (MEM32(typeof(System.IO.Path) + 0xE0) != 0) {
            x20 = t1;
            x21 = MEM64(this.item + 0x20);
            goto L_1EB1400;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.IO.Path));
        x20 = t1;
        x21 = MEM64(this.item + 0x20);
        L_1EB1400:
        t2 = System.IO.Path.GetDirectoryName(x21);
        t3 = System.IO.Path.Combine(t2, x20);
        if (this.<>4__this == 0) {
            x0 = t3;
            goto L_1EB1484;
        }
        if (MEM64(this.<>4__this + 0xD8) == 0) {
            x0 = MEM64(this.<>4__this + 0xD8);
            goto L_1EB1488;
        }
        t4 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(MEM64(this.<>4__this + 0xD8));
        if (t4 == 0) {
            x0 = t4;
            goto L_1EB148C;
        }
        System.IO.File.Move(MEM64(t4 + 0x20), t3);
        if (this.item == 0) {
            x0 = this.item;
            goto L_1EB1490;
        }
        MEM64(this.item + 0x20) = t3;
        IL2CPP_WRITE_BARRIER((this.item + 0x20), t3);
        if (this.<>4__this == 0) {
            x0 = this.<>4__this;
            goto L_1EB1494;
        }
        Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.RefreshItemData(this.<>4__this);
        L_1EB1470:
        return;
        L_1EB1480:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_1EB1484:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_1EB1488:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_1EB148C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_1EB1490:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_1EB1494:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        goto L_1EB14C4;
        L_1EB14C4:
        if (x1 != 1) {
            x19 = x0;
            goto L_1EB15C4;
        }
        t5 = __cxa_begin_catch(x0);
        il2cpp_helper_0xB0E95C(typeof(System.Exception));
        il2cpp_helper_0xB0EEE4(x0);
        if ((x0 & 1) == 0) {
            x19 = t5;
            goto L_1EB1598;
        }
        __cxa_end_catch(x0);
        il2cpp_helper_0xB0E95C(typeof(UnityEngine.Debug));
        if (MEM32(x0 + 0xE0) != 0) {
            x19 = MEM64(t5);
            goto L_1EB1518;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
        x19 = MEM64(t5);
        L_1EB1518:
        UnityEngine.Debug.LogException(x19);
        if (*(0x3B067FC) != 0) goto L_1EB1544;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
        *(0x3B067FC) = 1;
        L_1EB1544:
        if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1EB15B8;
        il2cpp_helper_0xB0E95C("Unable to rename the save file. Ensure that the new name is unique" /* string literal */);
        Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), x0, 1, 0, 2, 0, 0x202); // tail call
        return;
        L_1EB1598:
        t6 = __cxa_allocate_exception(8);
        MEM64(t6) = MEM64(x19);
        t7 = __cxa_throw(t6);
        x0 = t7;
        L_1EB15B8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        __cxa_end_catch(x0);
        x19 = x0;
        L_1EB15C4:
        t8 = _Unwind_Resume(x19);
        il2cpp_helper_0x8B290C(t8);
    }
}
