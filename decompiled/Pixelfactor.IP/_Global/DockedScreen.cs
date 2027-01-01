// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 5
// ============================================================================
public class DockedScreen : EngineScreen
{
    // ---- Fields ----
    public CurrentUnitUI ShipUI; // 0xB8
    public DockFacilitiesUI DockFacilitiesUI; // 0xC0
    private Unit playerCurrentUnit; // 0xC8

    // ---- Methods ----

    // RVA: 0x1D67D88 Offset: 0x1D67D88
    protected override void refresh()
    {
        Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
        DockedScreen.RefreshShipUIAvailable(this);
        DockedScreen.RefreshDockUIAvailable(this);
        if (this.DockFacilitiesUI == 0) {
            x0 = this.DockFacilitiesUI;
            goto L_1D67DD8;
        }
        t1 = UnityEngine.Behaviour.get_isActiveAndEnabled(this.DockFacilitiesUI);
        if ((t1 & 1) == 0) goto L_1D67DD0;
        if (this.DockFacilitiesUI == 0) {
            x0 = this.DockFacilitiesUI;
            goto L_1D67DD8;
        }
        Pixelfactor.IP.UI.DockFacilitiesUI.Refresh(this.DockFacilitiesUI); // tail call
        return;
        L_1D67DD0:
        return;
        L_1D67DD8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D67E50 Offset: 0x1D67E50
    protected override void update()
    {
        if ((*(0x3B09CAF) & 1) != 0) {
            x19 = this;
            goto L_1D67E8C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B09CAF) = 1;
        L_1D67E8C:
        Pixelfactor.IP.UI.Screens.ScreenBase.update(this);
        t1 = Pixelfactor.IP.UI.Screens.ScreenBase.get_IsCurrentScreen(this);
        if ((t1 & 1) == 0) goto L_1D67F68;
        if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            goto L_1D67EC0;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
        x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
        L_1D67EC0:
        if (*(0x3B067FB) != 0) {
            x21 = 0x3b06000;
            goto L_1D67EE0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        *(0x3B067FB) = 1;
        x21 = 0x3b06000;
        L_1D67EE0:
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x0 = MEM64(x20);
            goto L_1D67EF4;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x0 = MEM64(x20);
        L_1D67EF4:
        if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
            x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            goto L_1D68040;
        }
        t2 = Pixelfactor.IP.Engine.EngineASX.get_CameraSpectator(MEM64(MEM64(x0 + 0xB8) + 0x10));
        if (t2 == 0) {
            x0 = t2;
            goto L_1D68040;
        }
        t3 = Pixelfactor.IP.UI.CameraSpectator.get_DisabledOrNotTargetUnit(t2);
        if ((t3 & 1) == 0) goto L_1D67F68;
        if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1D67F24;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        L_1D67F24:
        if (MEM8(x21 + 0x7FB) != 0) goto L_1D67F40;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        MEM8(x21 + 0x7FB) = 1;
        L_1D67F40:
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x0 = MEM64(x20);
            goto L_1D67F54;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x0 = MEM64(x20);
        L_1D67F54:
        if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
            x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            goto L_1D68040;
        }
        Pixelfactor.IP.Engine.EngineASX.CameraOrbitPlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
        L_1D67F68:
        if (this.ShipUI == 0) {
            x0 = this.ShipUI;
            goto L_1D68040;
        }
        t4 = UnityEngine.Behaviour.get_isActiveAndEnabled(this.ShipUI);
        if ((t4 & 1) == 0) goto L_1D67F8C;
        if (this.ShipUI == 0) {
            x0 = this.ShipUI;
            goto L_1D68040;
        }
        Pixelfactor.IP.UI.CurrentUnitUI.Refresh(this.ShipUI);
        L_1D67F8C:
        t5 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
        if (t5 == 0) {
            x0 = t5;
            goto L_1D68040;
        }
        if (MEM64(t5 + 0x438) == 0) {
            x0 = MEM64(t5 + 0x438);
            goto L_1D68040;
        }
        t6 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(MEM64(t5 + 0x438));
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x20 = (this + 0xC8);
            x21 = this.playerCurrentUnit;
            x22 = t6;
            goto L_1D67FD4;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x20 = (this + 0xC8);
        x21 = this.playerCurrentUnit;
        x22 = t6;
        L_1D67FD4:
        t7 = UnityEngine.Object.op_Inequality(x22, x21);
        if ((t7 & 1) == 0) goto L_1D68030;
        t8 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
        if (t8 == 0) {
            x0 = t8;
            goto L_1D68040;
        }
        if (MEM64(t8 + 0x438) == 0) {
            x0 = MEM64(t8 + 0x438);
            goto L_1D68040;
        }
        t9 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(MEM64(t8 + 0x438));
        this.playerCurrentUnit = t9;
        IL2CPP_WRITE_BARRIER(x20, t9);
        Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
        return;
        L_1D68030:
        return;
        L_1D68040:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D680C4 Offset: 0x1D680C4
    protected override void onMadeCurrentPanel(bool navigatedForward)
    {
        if ((*(0x3B09CB0) & 1) != 0) {
            x1 = navigatedForward;
            x19 = this;
            x20 = navigatedForward;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            goto L_1D68100;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        *(0x3B09CB0) = 1;
        x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
        L_1D68100:
        Pixelfactor.IP.UI.Screens.ScreenBase.onMadeCurrentPanel(this, (navigatedForward & 1));
        if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1D68120;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        L_1D68120:
        if (*(0x3B067FB) != 0) goto L_1D68140;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        *(0x3B067FB) = 1;
        L_1D68140:
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x0 = MEM64(x21);
            goto L_1D68154;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x0 = MEM64(x21);
        L_1D68154:
        if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
            x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            goto L_1D68180;
        }
        Pixelfactor.IP.Engine.EngineASX.CameraOrbitPlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
        Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
        return;
        L_1D68180:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D68184 Offset: 0x1D68184
    private bool ShouldShowCurrentUnitUI()
    {
        if ((*(0x3B09CB1) & 1) != 0) {
            x19 = this;
            goto L_1D681B0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B09CB1) = 1;
        L_1D681B0:
        t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
        if (t1 == 0) {
            x0 = t1;
            goto L_1D6824C;
        }
        if (MEM64(t1 + 0x438) == 0) {
            x0 = MEM64(t1 + 0x438);
            goto L_1D6824C;
        }
        t2 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(MEM64(t1 + 0x438));
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x20 = t2;
            goto L_1D681F0;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x20 = t2;
        L_1D681F0:
        t3 = UnityEngine.Object.op_Inequality(x20, 0);
        if ((t3 & 1) == 0) goto L_1D6823C;
        t4 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
        if (t4 == 0) {
            x0 = t4;
            goto L_1D6824C;
        }
        if (MEM64(t4 + 0x438) == 0) {
            x0 = MEM64(t4 + 0x438);
            goto L_1D6824C;
        }
        t5 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(MEM64(t4 + 0x438));
        if (t5 == 0) {
            x0 = t5;
            goto L_1D6824C;
        }
        t6 = Pixelfactor.IP.Engine.Unit.get_UnitType(t5);
        x0 = (t6 == 1 ? 1 : 0);
        goto L_1D68240;
        L_1D6823C:
        x0 = 0;
        L_1D68240:
        return x0;
        L_1D6824C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D68250 Offset: 0x1D68250
    private bool ShouldShowDockUI()
    {
        return 1;
    }

    // RVA: 0x1D67DDC Offset: 0x1D67DDC
    private void RefreshShipUIAvailable()
    {
        if (this.ShipUI == 0) {
            x0 = this.ShipUI;
            goto L_1D67E20;
        }
        t1 = UnityEngine.Component.get_gameObject(this.ShipUI);
        t2 = DockedScreen.ShouldShowCurrentUnitUI(this);
        if (t1 == 0) {
            x0 = t2;
            goto L_1D67E20;
        }
        UnityEngine.GameObject.SetActive(t1, (t2 & 1)); // tail call
        return;
        L_1D67E20:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D67E24 Offset: 0x1D67E24
    private void RefreshDockUIAvailable()
    {
        if (this.DockFacilitiesUI == 0) {
            x0 = this.DockFacilitiesUI;
            goto L_1D67E4C;
        }
        t1 = UnityEngine.Component.get_gameObject(this.DockFacilitiesUI);
        if (t1 == 0) {
            x0 = t1;
            goto L_1D67E4C;
        }
        UnityEngine.GameObject.SetActive(t1, 1); // tail call
        return;
        L_1D67E4C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D68258 Offset: 0x1D68258
    public void .ctor()
    {
        Pixelfactor.IP.UI.EngineScreen.ctor(this); // tail call
        return;
    }
}
