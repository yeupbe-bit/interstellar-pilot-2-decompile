// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 452
// ============================================================================
private sealed class KillOptionsGenerator.<>c
{
    // ---- Fields ----
    public static readonly KillOptionsGenerator.<>c <>9; // 0x0
    public static MessageBoxScreen.MessageBoxDismissedHandler <>9__15_0; // 0x8

    // ---- Methods ----

    // RVA: 0x219FE68 Offset: 0x219FE68
    private static void .cctor()
    {
        if ((*(0x3B0C276) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.KillOptionsGenerator.<>c));
            goto L_219FE98;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.KillOptionsGenerator.<>c));
        *(0x3B0C276) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.KillOptionsGenerator.<>c));
        L_219FE98:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_219FED4;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_219FED4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x219FED8 Offset: 0x219FED8
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x219FEE0 Offset: 0x219FEE0
    internal void <DestroyAsteroidsButtonClick>b__15_0(MessageBoxScreen screen, MessageBoxResult result)
    {
        if ((*(0x3B0C277) & 1) != 0) {
            x1 = screen;
            x19 = result;
            x2 = result;
            goto L_219FFA4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
        IL2CPP_RUNTIME_CLASS_INIT("{0} asteroids destroyed" /* string literal */);
        IL2CPP_RUNTIME_CLASS_INIT("No asteroids found" /* string literal */);
        *(0x3B0C277) = 1;
        L_219FFA4:
        local_48 = 0;
        local_50 = 0;
        local_40 = 0;
        local_28 = 0;
        local_30 = 0;
        local_20 = 0;
        if (result != 1) goto L_21A0208;
        if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            goto L_219FFD4;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
        x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
        L_219FFD4:
        if (*(0x3B067FB) != 0) goto L_219FFF4;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        *(0x3B067FB) = 1;
        L_219FFF4:
        if (MEM32(MEM64(x19) + 0xE0) != 0) {
            x0 = MEM64(x19);
            goto L_21A0008;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
        x0 = MEM64(x19);
        L_21A0008:
        if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21A0258;
        if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
            x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
            goto L_21A0258;
        }
        t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
        local_40 = local_8;
        local_50 = local_18;
        x0 = t1;
        x21 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
        x22 = &slot("{0} asteroids destroyed" /* string literal */);
        x23 = &slot(typeof(int));
        x24 = &slot("No asteroids found" /* string literal */);
        x25 = 0;
        x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
        x27 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
        x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
        L_21A0084:
        t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
        if ((t2 & 1) == 0) {
            x0 = t2;
            goto L_21A0164;
        }
        if (local_18 == 0) {
            x0 = local_18;
            goto L_21A0254;
        }
        t3 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(local_18, 0x10);
        if (t3 == 0) {
            x0 = t3;
            goto L_21A0084;
        }
        t4 = System.Collections.Generic.HashSet<object>.GetEnumerator(t3);
        local_20 = local_8;
        local_30 = local_18;
        x0 = t4;
        L_21A00C8:
        t5 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
        if ((t5 & 1) == 0) {
            x0 = t5;
            goto L_21A00F8;
        }
        if (local_18 == 0) {
            x0 = t5;
            goto L_21A0120;
        }
        if (MEM64(local_18 + 0x90) == 0) {
            x0 = MEM64(local_18 + 0x90);
            goto L_21A0128;
        }
        t6 = Pixelfactor.IP.Engine.DestructableUnit.KillAnonymously(MEM64(local_18 + 0x90));
        x0 = t6;
        x25 = (x25 + 1);
        goto L_21A00C8;
        L_21A00F8:
        System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
        if (0 != 0) {
            x19 = 0;
            goto L_21A025C;
        }
        if (3 == 3) {
            x19 = 0;
            goto L_21A0084;
        }
        if (3 == 0) {
            x19 = 0;
            goto L_21A0084;
        }
        goto L_21A0228;
        L_21A0120:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        goto L_21A0258;
        L_21A0128:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        goto L_21A0254;
        L_21A0164:
        System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
        L_21A0170:
        if (*(0x3B067FC) != 0) goto L_21A0190;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
        *(0x3B067FC) = 1;
        L_21A0190:
        if (x25 == 0) {
            x19 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
            goto L_21A01E0;
        }
        local_8 = x25;
        il2cpp_helper_0xB0EA88(MEM64(x23));
        t7 = System.String.Format(MEM64(x22), x0);
        if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
            x0 = t7;
            x19 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
            goto L_21A0258;
        }
        x1 = t7;
        x19 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
        x2 = 1;
        x4 = 3;
        goto L_21A01F0;
        L_21A01E0:
        if (x19 == 0) goto L_21A0258;
        x1 = MEM64(x24);
        x2 = 1;
        x4 = 5;
        L_21A01F0:
        Pixelfactor.IP.UI.UIController.ShowMessageBox(x19, x1, x2, 0, x4, 0, 0x202);
        L_21A0208:
        return;
        L_21A0228:
        System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
        goto L_21A0208;
        L_21A0254:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_21A0258:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_21A025C:
        il2cpp_helper_0xAF5570(x19);
        goto L_21A0284;
        L_21A0284:
        local_0 = x0;
        if (x1 != 1) goto L_21A02BC;
        t8 = __cxa_begin_catch(x0);
        t9 = __cxa_end_catch(t8);
        System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
        if (MEM64(t8) == 0) goto L_21A0170;
        il2cpp_helper_0xAF5570(MEM64(t8));
        L_21A02BC:
        x19 = 0;
        goto L_21A02C8;
        L_21A02C8:
        System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
        if (x19 != 0) goto L_21A02E0;
        _Unwind_Resume(x0);
        L_21A02E0:
        il2cpp_helper_0xAF5570(x19);
        il2cpp_helper_0x8B290C(x0);
    }
}
