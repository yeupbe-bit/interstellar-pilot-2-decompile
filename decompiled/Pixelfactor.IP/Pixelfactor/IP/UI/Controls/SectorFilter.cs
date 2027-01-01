// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Controls
// TypeDefIndex: 929
// ============================================================================
namespace Pixelfactor.IP.UI.Controls
{
    public class SectorFilter : MonoBehaviour
    {
        // ---- Fields ----
        public Sector Sector; // 0x18
        public Button SectorFilterButton; // 0x20
        public Button ClearSectorFilterButton; // 0x28
        private SectorFilter.SectorFilterChangedHandler Changed; // 0x30

        // ---- Methods ----

        // RVA: 0x1EBB908 Offset: 0x1EBB908
        public void add_Changed(SectorFilter.SectorFilterChangedHandler value)
        {
            if ((*(0x3B0A7E2) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1EBB93C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Controls.SectorFilter.SectorFilterChangedHandler));
            *(0x3B0A7E2) = 1;
            L_1EBB93C:
            x20 = (this + 0x30);
            x21 = this.Changed;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Controls.SectorFilter.SectorFilterChangedHandler));
            L_1EBB948:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1EBB970;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1EBB99C;
            }
            x8 = t1;
            L_1EBB970:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1EBB948;
            }
            return;
            L_1EBB99C:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1EBB9A4 Offset: 0x1EBB9A4
        public void remove_Changed(SectorFilter.SectorFilterChangedHandler value)
        {
            if ((*(0x3B0A7E3) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1EBB9D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Controls.SectorFilter.SectorFilterChangedHandler));
            *(0x3B0A7E3) = 1;
            L_1EBB9D8:
            x20 = (this + 0x30);
            x21 = this.Changed;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Controls.SectorFilter.SectorFilterChangedHandler));
            L_1EBB9E4:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1EBBA0C;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1EBBA38;
            }
            x8 = t1;
            L_1EBBA0C:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1EBB9E4;
            }
            return;
            L_1EBBA38:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1EBBA40 Offset: 0x1EBBA40
        private void Awake()
        {
            if ((*(0x3B0A7E4) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1EBBA88;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Controls.SectorFilter.ClearSectorFilterButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Controls.SectorFilter.SectorFilterButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0A7E4) = 1;
            L_1EBBA88:
            if (this.SectorFilterButton == 0) goto L_1EBBB2C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1EBBB2C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Controls.SectorFilter.SectorFilterButtonClick()));
            if (MEM64(this.SectorFilterButton + 0xF8) == 0) goto L_1EBBB2C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.SectorFilterButton + 0xF8), x0);
            if (this.ClearSectorFilterButton == 0) goto L_1EBBB2C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1EBBB2C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Controls.SectorFilter.ClearSectorFilterButtonClick()));
            if (MEM64(this.ClearSectorFilterButton + 0xF8) == 0) goto L_1EBBB2C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ClearSectorFilterButton + 0xF8), x0); // tail call
            return;
            L_1EBBB2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBBB30 Offset: 0x1EBBB30
        public void SetSector(Sector sector)
        {
            this.Sector = sector;
            IL2CPP_WRITE_BARRIER((this + 0x18), sector);
        }

        // RVA: 0x1EBBB4C Offset: 0x1EBBB4C
        public void Refresh()
        {
            if ((*(0x3B0A7E5) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1EBBB8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("[All]" /* string literal */);
            *(0x3B0A7E5) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1EBBB8C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.Sector;
                goto L_1EBBBA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.Sector;
            L_1EBBBA0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x8 = this.SectorFilterButton;
                goto L_1EBBBC8;
            }
            if (this.Sector == 0) {
                x0 = t1;
                goto L_1EBBC34;
            }
            x8 = this.SectorFilterButton;
            x9 = (this.Sector + 0xb0);
            goto L_1EBBBD0;
            L_1EBBBC8:
            x9 = &slot("[All]" /* string literal */);
            L_1EBBBD0:
            Pixelfactor.IP.UI.Extensions.ButtonExtensions.SetText(x8, MEM64(x9));
            if (this.ClearSectorFilterButton == 0) {
                x0 = this.ClearSectorFilterButton;
                goto L_1EBBC34;
            }
            t2 = UnityEngine.Component.get_gameObject(this.ClearSectorFilterButton);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t2;
                x20 = this.Sector;
                goto L_1EBBC08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t2;
            x20 = this.Sector;
            L_1EBBC08:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if (x19 == 0) {
                x0 = t3;
                goto L_1EBBC34;
            }
            UnityEngine.GameObject.SetActive(x19, (t3 & 1)); // tail call
            return;
            L_1EBBC34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBBC38 Offset: 0x1EBBC38
        private void SectorFilterButtonClick()
        {
            if ((*(0x3B0A7E6) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1EBBC80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<UniverseMapScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Controls.SectorFilter.<SectorFilterButtonClick>b__10_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Controls.SectorFilter.<SectorFilterButtonClick>b__10_1()));
            *(0x3B0A7E6) = 1;
            L_1EBBC80:
            if (*(0x3B067FC) != 0) goto L_1EBBCA0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1EBBCA0:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1EBBD34;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<UniverseMapScreen>));
            if (x0 == 0) goto L_1EBBD34;
            System.Action<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Controls.SectorFilter.<SectorFilterButtonClick>b__10_0()));
            il2cpp_helper_0xB0EBB0(typeof(System.Action<UniverseMapScreen>));
            if (x0 == 0) goto L_1EBBD34;
            System.Action<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Controls.SectorFilter.<SectorFilterButtonClick>b__10_1()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCustomUniverseMapScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), x0, x0); // tail call
            return;
            L_1EBBD34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBBD38 Offset: 0x1EBBD38
        private void SectorFilterSectorSelected(UniverseMapScreen universeMapScreen, Sector sector)
        {
            if (universeMapScreen == 0) {
                x0 = this;
                x1 = universeMapScreen;
                x2 = sector;
                goto L_1EBBDA0;
            }
            Pixelfactor.IP.UI.Screens.ScreenBase.NavigateBack(universeMapScreen);
            this.Sector = sector;
            IL2CPP_WRITE_BARRIER((this + 0x18), sector);
            Pixelfactor.IP.UI.Controls.SectorFilter.Refresh(this);
            if (this.Changed == 0) goto L_1EBBD94;
            goto MEM64(this.Changed + 0x18); // indirect jump / switch
            L_1EBBD94:
            return;
            L_1EBBDA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBBDC4 Offset: 0x1EBBDC4
        private void ClearSectorFilterButtonClick()
        {
            if ((*(0x3B0A7E7) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1EBBDFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A7E7) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1EBBDFC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0x18);
                x21 = this.Sector;
                goto L_1EBBE14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0x18);
            x21 = this.Sector;
            L_1EBBE14:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1EBBE68;
            this.Sector = 0;
            IL2CPP_WRITE_BARRIER(x20, 0);
            Pixelfactor.IP.UI.Controls.SectorFilter.Refresh(this);
            if (this.Changed == 0) goto L_1EBBE68;
            goto MEM64(this.Changed + 0x18); // indirect jump / switch
            L_1EBBE68:
            return;
        }

        // RVA: 0x1EBBDA4 Offset: 0x1EBBDA4
        private void RaiseSectorChanged()
        {
            if (this.Changed == 0) goto L_1EBBDC0;
            goto MEM64(this.Changed + 0x18); // indirect jump / switch
            L_1EBBDC0:
            return;
        }

        // RVA: 0x1EBBE78 Offset: 0x1EBBE78
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x1EBBE80 Offset: 0x1EBBE80
        private void <SectorFilterButtonClick>b__10_0(UniverseMapScreen screen)
        {
            if ((*(0x3B0A7E8) & 1) != 0) {
                x0 = this;
                x1 = screen;
                x19 = screen;
                x20 = this;
                goto L_1EBBEC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<UniverseMapScreen, Sector>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Controls.SectorFilter.SectorFilterSectorSelected()));
            IL2CPP_RUNTIME_CLASS_INIT("Select sector to filter on..." /* string literal */);
            *(0x3B0A7E8) = 1;
            L_1EBBEC8:
            if (screen == 0) goto L_1EBBF54;
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.set_Title(screen, "Select sector to filter on..." /* string literal */);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.RestrictNavigationAway(screen);
            MEM16(screen + 0x158) = 0x101;
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.SelectSector(screen, this.Sector);
            MEM8(screen + 0x118) = 0;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<UniverseMapScreen, Sector>));
            if (x0 == 0) goto L_1EBBF54;
            System.Action<object, object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Controls.SectorFilter.SectorFilterSectorSelected()));
            MEM64(screen + 0x120) = x0;
            IL2CPP_WRITE_BARRIER((screen + 0x120), x0); // tail call
            return;
            L_1EBBF54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBBF58 Offset: 0x1EBBF58
        private void <SectorFilterButtonClick>b__10_1(UniverseMapScreen screen)
        {
            if ((*(0x3B0A7E9) & 1) != 0) {
                x1 = screen;
                x19 = screen;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1EBBFA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A7E9) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1EBBFA0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0x18);
                x21 = this.Sector;
                goto L_1EBBFB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0x18);
            x21 = this.Sector;
            L_1EBBFB4:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1EBBFD0;
            if (screen != 0) goto L_1EBC030;
            x0 = t1;
            goto L_1EBC04C;
            L_1EBBFD0:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EBBFE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EBBFE8:
            if (*(0x3B067FB) != 0) goto L_1EBC008;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EBC008:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EBC01C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EBC01C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EBC04C;
            if (screen == 0) goto L_1EBC04C;
            x20 = (MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2c8);
            L_1EBC030:
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.CenterOnSector(screen, MEM64(x20)); // tail call
            return;
            L_1EBC04C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
