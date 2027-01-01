// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 333
// ============================================================================
public class MessageBoxScreen.PanelDeactivateArgs
{
    // ---- Fields ----
    public ScreenBase Screen; // 0x10

    // ---- Methods ----

    // RVA: 0x215A2F4 Offset: 0x215A2F4
    public static MessageBoxScreen.PanelDeactivateArgs Create(ScreenBase screen)
    {
        if ((*(0x3B0BFE8) & 1) != 0) {
            x19 = screen;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.PanelDeactivateArgs));
            goto L_215A328;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.PanelDeactivateArgs));
        *(0x3B0BFE8) = 1;
        x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.PanelDeactivateArgs));
        L_215A328:
        il2cpp_helper_0xB0EBB0(MEM64(x21));
        if (x0 == 0) goto L_215A374;
        System.Object.ctor(x0);
        MEM64(x0 + 0x10) = screen;
        IL2CPP_WRITE_BARRIER((x0 + 0x10), screen);
        Pixelfactor.IP.UI.Screens.MessageBoxScreen.PanelDeactivateArgs.SetCanvasGroupsInteractable(x0, 0);
        Pixelfactor.IP.UI.Screens.MessageBoxScreen.PanelDeactivateArgs.FadeCanvasGroups(x0);
        return x0;
        L_215A374:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x215A3B4 Offset: 0x215A3B4
    public void Restore()
    {
        Pixelfactor.IP.UI.Screens.MessageBoxScreen.PanelDeactivateArgs.SetCanvasGroupsInteractable(this, 1); // tail call
        return;
    }

    // RVA: 0x215A828 Offset: 0x215A828
    private void FadeCanvasGroups()
    {
        if ((*(0x3B0BFE9) & 1) != 0) {
            x19 = this;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            goto L_215A85C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
        *(0x3B0BFE9) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
        L_215A85C:
        if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_215A86C;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        L_215A86C:
        if (*(0x3B07B16) != 0) goto L_215A88C;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
        *(0x3B07B16) = 1;
        L_215A88C:
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x0 = MEM64(x20);
            goto L_215A8A0;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x0 = MEM64(x20);
        L_215A8A0:
        if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_215A8C0;
        Pixelfactor.IP.UI.Screens.MessageBoxScreen.PanelDeactivateArgs.SetCanvasGroupsAlpha(this, x1); // tail call
        return;
        L_215A8C0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x215AA60 Offset: 0x215AA60
    private void RestoreCanvasGroupsAlpha()
    {
        return;
    }

    // RVA: 0x215AA64 Offset: 0x215AA64
    private void SetCanvasGroupsAlpha(float alpha)
    {
        if (this.Screen == 0) {
            x0 = this.Screen;
            x1 = alpha;
            goto L_215AAA4;
        }
        if ((f0 >= 0 ? min(f0, ?) : 0) == MEM32(this.Screen + 0x48)) goto L_215AA9C;
        MEM32(this.Screen + 0x48) = (f0 >= 0 ? min(f0, ?) : 0);
        Pixelfactor.IP.UI.Screens.ScreenBase.SetCanvasGroupsAlpha(this.Screen, alpha); // tail call
        return;
        L_215AA9C:
        return;
        L_215AAA4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x215A820 Offset: 0x215A820
    private void DisableCanvasGroupsInput()
    {
        Pixelfactor.IP.UI.Screens.MessageBoxScreen.PanelDeactivateArgs.SetCanvasGroupsInteractable(this, 0); // tail call
        return;
    }

    // RVA: 0x215A8C4 Offset: 0x215A8C4
    private void SetCanvasGroupsInteractable(bool interactable)
    {
        if ((*(0x3B0BFEA) & 1) != 0) {
            x0 = this;
            x1 = interactable;
            x19 = interactable;
            x20 = this;
            x21 = 0x3b0b000;
            goto L_215A92C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CanvasGroup>.Dispose()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CanvasGroup>.MoveNext()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CanvasGroup>.get_Current()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CanvasGroup>.GetEnumerator()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0BFEA) = 1;
        x21 = 0x3b0b000;
        L_215A92C:
        local_10 = 0;
        local_18 = 0;
        local_8 = 0;
        if (this.Screen == 0) goto L_215A9E8;
        if (MEM64(this.Screen + 0x40) == 0) {
            x0 = MEM64(this.Screen + 0x40);
            goto L_215A9E8;
        }
        t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.Screen + 0x40));
        x0 = t1;
        x19 = (interactable & 1);
        x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<CanvasGroup>.Dispose()));
        x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<CanvasGroup>.MoveNext()));
        x23 = &slot(typeof(UnityEngine.Object));
        L_215A974:
        t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
        if ((t2 & 1) == 0) {
            x0 = t2;
            goto L_215A9C4;
        }
        if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_215A998;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
        L_215A998:
        t3 = UnityEngine.Object.op_Inequality(this, 0);
        if ((t3 & 1) == 0) {
            x0 = t3;
            goto L_215A974;
        }
        if (this == 0) {
            x0 = t3;
            goto L_215A9E4;
        }
        UnityEngine.CanvasGroup.set_interactable(this, x19);
        goto L_215A974;
        L_215A9C4:
        System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
        L_215A9D0:
        return;
        L_215A9E4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_215A9E8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        goto L_215A9FC;
        L_215A9FC:
        if (x1 != 1) {
            x19 = x0;
            goto L_215AA30;
        }
        t4 = __cxa_begin_catch(x0);
        t5 = __cxa_end_catch(t4);
        System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
        if (MEM64(t4) == 0) goto L_215A9D0;
        il2cpp_helper_0xAF5570(MEM64(t4));
        x19 = x0;
        L_215AA30:
        x20 = 0;
        goto L_215AA3C;
        L_215AA3C:
        System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
        if (x20 != 0) goto L_215AA54;
        _Unwind_Resume(x19);
        L_215AA54:
        il2cpp_helper_0xAF5570(x20);
        il2cpp_helper_0x8B290C(x0);
    }

    // RVA: 0x215A818 Offset: 0x215A818
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }
}
