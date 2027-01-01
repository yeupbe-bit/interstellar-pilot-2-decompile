// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Test
// TypeDefIndex: 425
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Test
{
    public class CargoOptions : MonoBehaviour
    {
        // ---- Fields ----
        public TargetUnitOptions TargetUnitOptions; // 0x18
        public Button ChangeCargoButton; // 0x20
        public Button RemoveCargoButton; // 0x28
        public CanvasGroup OptionsCanvasGroup; // 0x30

        // ---- Methods ----

        // RVA: 0x21923D0 Offset: 0x21923D0
        private void Awake()
        {
            if ((*(0x3B0C203) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2192448;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.CargoOptions.ChangeCargoButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.CargoOptions.RemoveCargoButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.CargoOptions.TargetUnitOptions_OptionChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.CargoOptions.TargetUnitOptions_SetupSectorMap()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.OptionChangedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.SetupSectorMapHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0C203) = 1;
            L_2192448:
            if (this.ChangeCargoButton == 0) goto L_219256C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_219256C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.CargoOptions.ChangeCargoButtonClick()));
            if (MEM64(this.ChangeCargoButton + 0xF8) == 0) goto L_219256C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ChangeCargoButton + 0xF8), x0);
            if (this.RemoveCargoButton == 0) goto L_219256C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_219256C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.CargoOptions.RemoveCargoButtonClick()));
            if (MEM64(this.RemoveCargoButton + 0xF8) == 0) goto L_219256C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.RemoveCargoButton + 0xF8), x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.SetupSectorMapHandler));
            if (x0 == 0) goto L_219256C;
            Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.SetupSectorMapHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.CargoOptions.TargetUnitOptions_SetupSectorMap()));
            if (this.TargetUnitOptions == 0) goto L_219256C;
            Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.add_SetupSectorMap(this.TargetUnitOptions, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.OptionChangedHandler));
            if (x0 == 0) goto L_219256C;
            Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.OptionChangedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.CargoOptions.TargetUnitOptions_OptionChanged()));
            if (this.TargetUnitOptions == 0) goto L_219256C;
            Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.add_OptionChanged(this.TargetUnitOptions, x0); // tail call
            return;
            L_219256C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21928BC Offset: 0x21928BC
        private void OnEnable()
        {
        }

        // RVA: 0x2192970 Offset: 0x2192970
        private void TargetUnitOptions_OptionChanged(TargetUnitOptions sender)
        {
            Pixelfactor.IP.UI.Screens.Test.CargoOptions.Refresh(this); // tail call
            return;
        }

        // RVA: 0x2192974 Offset: 0x2192974
        private void TargetUnitOptions_SetupSectorMap(TargetUnitOptions sender, SectorMapScreen sectorMap)
        {
            if ((*(0x3B0C204) & 1) != 0) {
                x0 = this;
                x1 = sender;
                x19 = sectorMap;
                x2 = sectorMap;
                goto L_21929D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SectorMapSelectionItem, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.CargoOptions.<>c.<TargetUnitOptions_SetupSectorMap>b__7_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.CargoOptions.<>c.<TargetUnitOptions_SetupSectorMap>b__7_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.CargoOptions.<>c));
            *(0x3B0C204) = 1;
            L_21929D4:
            if (sectorMap == 0) goto L_2192B24;
            if (MEM64(sectorMap + 0xB8) == 0) goto L_2192B24;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Test.CargoOptions.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.Test.CargoOptions.<>c);
                x20 = MEM64(MEM64(sectorMap + 0xB8) + 0x58);
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.CargoOptions.<>c));
                goto L_2192A00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Test.CargoOptions.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.Test.CargoOptions.<>c);
            x20 = MEM64(MEM64(sectorMap + 0xB8) + 0x58);
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.CargoOptions.<>c));
            L_2192A00:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_2192A68;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<Unit, bool>));
                goto L_2192A24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<Unit, bool>));
            L_2192A24:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2192B24;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Test.CargoOptions.<>c.<TargetUnitOptions_SetupSectorMap>b__7_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_2192A68:
            if (x20 == 0) goto L_2192B24;
            MEM64(x20 + 0xD0) = x21;
            IL2CPP_WRITE_BARRIER((x20 + 0xD0), x21);
            if (MEM64(sectorMap + 0xB8) == 0) goto L_2192B24;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                x19 = MEM64(MEM64(sectorMap + 0xB8) + 0x58);
                goto L_2192A9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            x19 = MEM64(MEM64(sectorMap + 0xB8) + 0x58);
            L_2192A9C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2192B04;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<SectorMapSelectionItem, bool>));
                goto L_2192AC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x20 = &slot(typeof(System.Func<SectorMapSelectionItem, bool>));
            L_2192AC0:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_2192B24;
            System.Func<SectorMapSelectionItem, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Test.CargoOptions.<>c.<TargetUnitOptions_SetupSectorMap>b__7_1()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x10), x0);
            x20 = x0;
            L_2192B04:
            if (x19 == 0) goto L_2192B24;
            MEM64(x19 + 0xE0) = x20;
            IL2CPP_WRITE_BARRIER((x19 + 0xE0), x20); // tail call
            return;
            L_2192B24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21928C0 Offset: 0x21928C0
        private void Refresh()
        {
            if ((*(0x3B0C205) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21928F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C205) = 1;
            L_21928F0:
            if (this.TargetUnitOptions == 0) goto L_219296C;
            t1 = Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.get_TargetUnitType(this.TargetUnitOptions);
            t2 = Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.GetTargetUnit(this.TargetUnitOptions, t1);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.OptionsCanvasGroup;
                x21 = t2;
                goto L_2192930;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.OptionsCanvasGroup;
            x21 = t2;
            L_2192930:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if (x20 == 0) {
                x0 = t3;
                goto L_219296C;
            }
            UnityEngine.CanvasGroup.set_interactable(x20, (t3 & 1));
            if (this.TargetUnitOptions == 0) {
                x0 = this.TargetUnitOptions;
                goto L_219296C;
            }
            Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.Refresh(this.TargetUnitOptions); // tail call
            return;
            L_219296C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2192D9C Offset: 0x2192D9C
        private void Update()
        {
            if ((*(0x3B0C206) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2192DD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C206) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2192DD0:
            t1 = Pixelfactor.IP.UI.Screens.Test.CargoOptions.GetTargetCargoBayComponent(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.ChangeCargoButton;
                x21 = t1;
                goto L_2192DF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.ChangeCargoButton;
            x21 = t1;
            L_2192DF4:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if (x20 == 0) {
                x0 = t2;
                goto L_2192E74;
            }
            UnityEngine.UI.Selectable.set_interactable(x20, (t2 & 1));
            t3 = Pixelfactor.IP.UI.Screens.Test.CargoOptions.GetTargetCargoBayComponent(this);
            t4 = UnityEngine.Object.op_Inequality(t3, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                x20 = this.RemoveCargoButton;
                goto L_2192E54;
            }
            t5 = Pixelfactor.IP.UI.Screens.Test.CargoOptions.GetTargetCargoBayComponent(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_2192E74;
            }
            t6 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_IsEmpty(t5);
            if (this.RemoveCargoButton != 0) {
                x20 = this.RemoveCargoButton;
                x8 = (t6 ^ 1);
                goto L_2192E5C;
            }
            x0 = t6;
            goto L_2192E74;
            L_2192E54:
            if (x20 == 0) goto L_2192E74;
            x8 = 0;
            L_2192E5C:
            UnityEngine.UI.Selectable.set_interactable(x20, (x8 & 1)); // tail call
            return;
            L_2192E74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2192F20 Offset: 0x2192F20
        private void RemoveCargoButtonClick()
        {
            if ((*(0x3B0C207) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2192F6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("The target does not have a cargo bay" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Cargo was removed" /* string literal */);
            *(0x3B0C207) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2192F6C:
            t1 = Pixelfactor.IP.UI.Screens.Test.CargoOptions.GetTargetCargoBayComponent(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t1;
                goto L_2192F8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t1;
            L_2192F8C:
            t2 = UnityEngine.Object.op_Equality(x19, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2192FEC;
            }
            if (*(0x3B067FC) != 0) goto L_2192FC0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_2192FC0:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_2193064;
            }
            x8 = &slot("The target does not have a cargo bay" /* string literal */);
            goto L_2193044;
            L_2192FEC:
            if (x19 == 0) goto L_2193064;
            Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.RemoveAllCargo(x19);
            if (*(0x3B067FC) != 0) goto L_219301C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_219301C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_2193064;
            }
            x8 = &slot("Cargo was removed" /* string literal */);
            L_2193044:
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), MEM64(x8), 1, 0, 3, 0, 0x202); // tail call
            return;
            L_2193064:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2193068 Offset: 0x2193068
        private void ChangeCargoButtonClick()
        {
            if ((*(0x3B0C208) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21930A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("The target does not have a cargo bay" /* string literal */);
            *(0x3B0C208) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21930A8:
            t1 = Pixelfactor.IP.UI.Screens.Test.CargoOptions.GetTargetCargoBayComponent(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t1;
                goto L_21930C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t1;
            L_21930C8:
            t2 = UnityEngine.Object.op_Equality(x19, 0);
            if (*(0x3B067FC) != 0) {
                x20 = t2;
                goto L_21930FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x20 = t2;
            L_21930FC:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_2193178;
            }
            if ((x20 & 1) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_2193148;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), "The target does not have a cargo bay" /* string literal */, 1, 0, 1, 0, 0x202); // tail call
            return;
            L_2193148:
            if (x19 == 0) goto L_2193178;
            t3 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_Unit(x19);
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowChangeUnitCargoScreen(MEM64(x0 + 0x58), t3, 0); // tail call
            return;
            L_2193178:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2192E78 Offset: 0x2192E78
        private CargoBayComponent GetTargetCargoBayComponent()
        {
            if ((*(0x3B0C209) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2192EA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C209) = 1;
            L_2192EA4:
            if (this.TargetUnitOptions == 0) goto L_2192F1C;
            t1 = Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.get_TargetUnitType(this.TargetUnitOptions);
            t2 = Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.GetTargetUnit(this.TargetUnitOptions, t1);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t2;
                goto L_2192EE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t2;
            L_2192EE0:
            t3 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t3 & 1) == 0) goto L_2192F0C;
            if (x19 == 0) {
                x0 = t3;
                goto L_2192F1C;
            }
            return Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(x19); // tail call
            L_2192F0C:
            return 0;
            L_2192F1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x219317C Offset: 0x219317C
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
