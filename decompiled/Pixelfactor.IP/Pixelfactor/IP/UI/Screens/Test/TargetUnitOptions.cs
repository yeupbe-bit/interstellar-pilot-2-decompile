// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Test
// TypeDefIndex: 475
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Test
{
    public class TargetUnitOptions : MonoBehaviour
    {
        // ---- Fields ----
        public Button PickUnitButton; // 0x18
        public Button PickFromUniverseButton; // 0x20
        private TargetUnitOptions.OptionChangedHandler OptionChanged; // 0x28
        public bool AllowCurrentTarget; // 0x30
        public bool AllowPick; // 0x31
        public bool AllowPickFromUniverse; // 0x32
        public TextMeshProUGUI Label; // 0x38
        public TextMeshProUGUI TargetUnitLabel; // 0x40
        private Unit <CustomUnitTarget>k__BackingField; // 0x48
        private TargetUnitOptions.SetupSectorMapHandler SetupSectorMap; // 0x50
        public Toggle PlayerUnitToggle; // 0x58
        public Toggle CurrentTargetToggle; // 0x60
        public Toggle PickUnitToggle; // 0x68

        // ---- Methods ----

        // RVA: 0x2192820 Offset: 0x2192820
        public void add_OptionChanged(TargetUnitOptions.OptionChangedHandler value)
        {
            if ((*(0x3B0C2B4) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_2192854;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.OptionChangedHandler));
            *(0x3B0C2B4) = 1;
            L_2192854:
            x20 = (this + 0x28);
            x21 = this.OptionChanged;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.OptionChangedHandler));
            L_2192860:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_2192888;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_21928B4;
            }
            x8 = t1;
            L_2192888:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_2192860;
            }
            return;
            L_21928B4:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x21A7A08 Offset: 0x21A7A08
        public void remove_OptionChanged(TargetUnitOptions.OptionChangedHandler value)
        {
            if ((*(0x3B0C2B5) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_21A7A3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.OptionChangedHandler));
            *(0x3B0C2B5) = 1;
            L_21A7A3C:
            x20 = (this + 0x28);
            x21 = this.OptionChanged;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.OptionChangedHandler));
            L_21A7A48:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_21A7A70;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_21A7A9C;
            }
            x8 = t1;
            L_21A7A70:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_21A7A48;
            }
            return;
            L_21A7A9C:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x21A7AA4 Offset: 0x21A7AA4
        public Unit get_CustomUnitTarget()
        {
            return this.<CustomUnitTarget>k__BackingField;
        }

        // RVA: 0x21A7AAC Offset: 0x21A7AAC
        public void set_CustomUnitTarget(Unit value)
        {
            this.<CustomUnitTarget>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x48), value); // tail call
            return;
        }

        // RVA: 0x219267C Offset: 0x219267C
        public void add_SetupSectorMap(TargetUnitOptions.SetupSectorMapHandler value)
        {
            if ((*(0x3B0C2B6) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_21926B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.SetupSectorMapHandler));
            *(0x3B0C2B6) = 1;
            L_21926B0:
            x20 = (this + 0x50);
            x21 = this.SetupSectorMap;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.SetupSectorMapHandler));
            L_21926BC:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_21926E4;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_2192710;
            }
            x8 = t1;
            L_21926E4:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_21926BC;
            }
            return;
            L_2192710:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x21A7AB4 Offset: 0x21A7AB4
        public void remove_SetupSectorMap(TargetUnitOptions.SetupSectorMapHandler value)
        {
            if ((*(0x3B0C2B7) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_21A7AE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.SetupSectorMapHandler));
            *(0x3B0C2B7) = 1;
            L_21A7AE8:
            x20 = (this + 0x50);
            x21 = this.SetupSectorMap;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.SetupSectorMapHandler));
            L_21A7AF4:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_21A7B1C;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_21A7B48;
            }
            x8 = t1;
            L_21A7B1C:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_21A7AF4;
            }
            return;
            L_21A7B48:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x21A7B50 Offset: 0x21A7B50
        private void Awake()
        {
            if ((*(0x3B0C2B8) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21A7B98;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.<Awake>b__22_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.<Awake>b__22_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0C2B8) = 1;
            L_21A7B98:
            if (this.PickUnitButton == 0) goto L_21A7C60;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21A7C60;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.<Awake>b__22_0()));
            if (MEM64(this.PickUnitButton + 0xF8) == 0) goto L_21A7C60;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.PickUnitButton + 0xF8), x0);
            if (this.PickFromUniverseButton == 0) goto L_21A7C60;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21A7C60;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.<Awake>b__22_1()));
            if (MEM64(this.PickFromUniverseButton + 0xF8) == 0) goto L_21A7C60;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.PickFromUniverseButton + 0xF8), x0);
            Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.SetupToggle(this, this.PlayerUnitToggle);
            Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.SetupToggle(this, this.CurrentTargetToggle);
            Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.SetupToggle(this, this.PickUnitToggle); // tail call
            return;
            L_21A7C60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A7D0C Offset: 0x21A7D0C
        private void ShowUniverseMap()
        {
            if ((*(0x3B0C2B9) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21A7D44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<UniverseMapScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.<ShowUniverseMap>b__23_0()));
            *(0x3B0C2B9) = 1;
            L_21A7D44:
            if (*(0x3B067FC) != 0) goto L_21A7D64;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21A7D64:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21A7DCC;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<UniverseMapScreen>));
            if (x0 == 0) goto L_21A7DCC;
            System.Action<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.<ShowUniverseMap>b__23_0()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCustomUniverseMapScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), x0, 0); // tail call
            return;
            L_21A7DCC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A7DD0 Offset: 0x21A7DD0
        private void ShowSectorMap(Sector selectedSector)
        {
            if ((*(0x3B0C2BA) & 1) != 0) {
                x0 = this;
                x1 = selectedSector;
                x19 = selectedSector;
                x20 = this;
                goto L_21A7E10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<SectorMapScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.<ShowSectorMap>b__24_0()));
            *(0x3B0C2BA) = 1;
            L_21A7E10:
            if (*(0x3B067FC) != 0) goto L_21A7E30;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21A7E30:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21A7E9C;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<SectorMapScreen>));
            if (x0 == 0) goto L_21A7E9C;
            System.Action<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.<ShowSectorMap>b__24_0()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowSectorMapScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), selectedSector, x0); // tail call
            return;
            L_21A7E9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A7EA0 Offset: 0x21A7EA0
        private void SectorMapItemPicked(SectorMapForm sender, SectorMapSelectionItem selected)
        {
            if ((*(0x3B0C2BB) & 1) != 0) {
                x19 = this;
                x2 = selected;
                x20 = selected;
                goto L_21A7ED4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigator.IsScreenOfTypeInNavigationStack<GodModeScreen>()));
            *(0x3B0C2BB) = 1;
            L_21A7ED4:
            local_8 = 0;
            this.<CustomUnitTarget>k__BackingField = MEM64(selected);
            IL2CPP_WRITE_BARRIER((this + 0x48), MEM64(selected));
            if (MEM64((this + 0x48) + 0x20) == 0) {
                x0 = MEM64((this + 0x48) + 0x20);
                goto L_21A7FE4;
            }
            UnityEngine.UI.Toggle.SetIsOnWithoutNotify(MEM64((this + 0x48) + 0x20), 1);
            if (*(0x3B067FC) != 0) {
                x20 = 0x3b06000;
                goto L_21A7F20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x20 = 0x3b06000;
            L_21A7F20:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21A7FE4;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                goto L_21A7FE4;
            }
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigator.IsScreenOfTypeInNavigationStack<object>(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), (sp + 8));
            if ((t1 & 1) == 0) goto L_21A7FAC;
            if (0 == 0) {
                x0 = 0;
                goto L_21A7FE4;
            }
            t2 = Pixelfactor.IP.UI.Screens.ScreenBase.get_IsCurrentScreen(0);
            if ((t2 & 1) != 0) goto L_21A7FAC;
            if (MEM8(x20 + 0x7FC) != 0) {
                x0 = t2;
                x21 = &slot(typeof(Pixelfactor.IP.UI.UIController));
                goto L_21A7F88;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            MEM8(x20 + 0x7FC) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.UIController));
            L_21A7F88:
            if (MEM64(MEM64(MEM64(x21) + 0xB8)) == 0) goto L_21A7FE4;
            if (MEM64(MEM64(MEM64(MEM64(x21) + 0xB8)) + 0x58) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(x21) + 0xB8)) + 0x58);
                goto L_21A7FE4;
            }
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateBackTo(MEM64(MEM64(MEM64(MEM64(x21) + 0xB8)) + 0x58), 0);
            L_21A7FAC:
            Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.RefreshTargetUnitLabel(this, 1);
            if (this.OptionChanged == 0) goto L_21A7FD4;
            t3 = INDIRECT_CALL(MEM64(this.OptionChanged + 0x18))(MEM64(this.OptionChanged + 0x40), this, MEM64(this.OptionChanged + 0x28), x3, x4, x5, x6, x7);
            L_21A7FD4:
            return;
            L_21A7FE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A80E8 Offset: 0x21A80E8
        public TargetUnitType get_TargetUnitType()
        {
            if (this.PlayerUnitToggle == 0) {
                x0 = this;
                goto L_21A813C;
            }
            if (MEM8(this.PlayerUnitToggle + 0x118) == 0) goto L_21A8104;
            x0 = 1;
            goto L_21A8134;
            L_21A8104:
            if (MEM64(x0 + 0x60) == 0) goto L_21A813C;
            if (MEM8(MEM64(x0 + 0x60) + 0x118) == 0) goto L_21A811C;
            x0 = 2;
            goto L_21A8134;
            L_21A811C:
            if (MEM64(x0 + 0x68) == 0) goto L_21A813C;
            x0 = (MEM8(MEM64(x0 + 0x68) + 0x118) == 0 ? 0 : 3);
            L_21A8134:
            return x0;
            L_21A813C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A8140 Offset: 0x21A8140
        public string get_LabelText()
        {
            if (this.Label == 0) {
                x0 = this.Label;
                goto L_21A8160;
            }
            goto MEM64(MEM64(this.Label) + 0x548); // indirect jump / switch
            L_21A8160:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A8164 Offset: 0x21A8164
        public void set_LabelText(string value)
        {
            if (this.Label == 0) {
                x0 = this.Label;
                x1 = value;
                goto L_21A8184;
            }
            goto MEM64(MEM64(this.Label) + 0x558); // indirect jump / switch
            L_21A8184:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2192B44 Offset: 0x2192B44
        public void Refresh()
        {
            if ((*(0x3B0C2BC) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2192B88;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C2BC) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2192B88:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0x48);
                x21 = this.<CustomUnitTarget>k__BackingField;
                goto L_2192BA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0x48);
            x21 = this.<CustomUnitTarget>k__BackingField;
            L_2192BA0:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_2192BD4;
            if (MEM64(x20) == 0) {
                x0 = t1;
                goto L_2192D98;
            }
            if (MEM8(MEM64(x20) + 0x30) != 0) goto L_2192BD4;
            MEM64(x20) = 0;
            IL2CPP_WRITE_BARRIER(x20, 0);
            L_2192BD4:
            if (this.PickUnitToggle == 0) {
                x0 = this.PickUnitToggle;
                goto L_2192D98;
            }
            t2 = UnityEngine.Component.get_gameObject(this.PickUnitToggle);
            if (t2 == 0) {
                x0 = t2;
                goto L_2192D98;
            }
            UnityEngine.GameObject.SetActive(t2, this.AllowPick);
            if (this.PickUnitButton == 0) {
                x0 = this.PickUnitButton;
                goto L_2192D98;
            }
            t3 = UnityEngine.Component.get_gameObject(this.PickUnitButton);
            if (t3 == 0) {
                x0 = t3;
                goto L_2192D98;
            }
            UnityEngine.GameObject.SetActive(t3, this.AllowPick);
            if (this.AllowCurrentTarget == 0) goto L_2192C28;
            t4 = Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.get_ShouldShowTargetUnitOption(x0);
            x20 = t4;
            goto L_2192C2C;
            L_2192C28:
            x20 = 0;
            L_2192C2C:
            if (this.CurrentTargetToggle == 0) {
                x0 = this.CurrentTargetToggle;
                goto L_2192D98;
            }
            t5 = UnityEngine.Component.get_gameObject(this.CurrentTargetToggle);
            if (t5 == 0) {
                x0 = t5;
                goto L_2192D98;
            }
            UnityEngine.GameObject.SetActive(t5, (x20 & 1));
            Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.RefreshTargetUnitLabel(this, 1);
            if ((x20 & 1) == 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x23 = 0x3b06000;
                goto L_2192D04;
            }
            t6 = Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.GetTargetUnitLabelText(this, 2, 1);
            Pixelfactor.IP.UI.ToggleExtensions.SetText(this.CurrentTargetToggle, t6);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = this.CurrentTargetToggle;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x23 = 0x3b06000;
                goto L_2192CA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = this.CurrentTargetToggle;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x23 = 0x3b06000;
            L_2192CA0:
            if (MEM8(x23 + 0x7FB) != 0) goto L_2192CBC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_2192CBC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2192CD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2192CD0:
            t7 = Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.GetTargetUnit(this, 2);
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = t7;
                goto L_2192D98;
            }
            Pixelfactor.IP.Engine.EngineASX.GetFactionHostilityColorForPlayerTarget(MEM64(MEM64(x0 + 0xB8) + 0x10), t7);
            Pixelfactor.IP.UI.SelectableExtensions.SetTextColor(x20, 0);
            L_2192D04:
            t8 = Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.GetTargetUnitLabelText(this, 1, 1);
            Pixelfactor.IP.UI.ToggleExtensions.SetText(this.PlayerUnitToggle, t8);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = this.PlayerUnitToggle;
                goto L_2192D3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = this.PlayerUnitToggle;
            L_2192D3C:
            if (MEM8(x23 + 0x7FB) != 0) goto L_2192D58;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_2192D58:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2192D6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2192D6C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2192D98;
            }
            Pixelfactor.IP.Engine.EngineASX.GetFactionHostilityColorForPlayerCurrentUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            Pixelfactor.IP.UI.SelectableExtensions.SetTextColor(x19, 0); // tail call
            return;
            L_2192D98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A7C64 Offset: 0x21A7C64
        private void SetupToggle(Toggle toggle)
        {
            if ((*(0x3B0C2BD) & 1) != 0) {
                x0 = this;
                x1 = toggle;
                x19 = this;
                x20 = toggle;
                goto L_21A7CAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.<SetupToggle>b__32_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<bool>.AddListener()));
            *(0x3B0C2BD) = 1;
            L_21A7CAC:
            if (toggle == 0) goto L_21A7D08;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_21A7D08;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.<SetupToggle>b__32_0()));
            if (MEM64(toggle + 0x110) == 0) goto L_21A7D08;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(toggle + 0x110), x0); // tail call
            return;
            L_21A7D08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A80C8 Offset: 0x21A80C8
        private void RaiseOptionChanged()
        {
            if (this.OptionChanged == 0) goto L_21A80E4;
            goto MEM64(this.OptionChanged + 0x18); // indirect jump / switch
            L_21A80E4:
            return;
        }

        // RVA: 0x21A7FE8 Offset: 0x21A7FE8
        private void RefreshTargetUnitLabel(bool shortName = True)
        {
            il2cpp_helper_0x21AC6D8(this); // tail call
            return;
        }

        // RVA: 0x21A8730 Offset: 0x21A8730
        private Color GetTargetUnitLabelColor()
        {
            if ((*(0x3B0C2BF) & 1) != 0) {
                x20 = this;
                goto L_21A875C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C2BF) = 1;
            L_21A875C:
            t1 = Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.get_TargetUnitType(this);
            if (t1 == 3) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21A882C;
            }
            if (t1 == 2) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21A87E4;
            }
            if (t1 != 1) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21A8884;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21A8794;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21A8794:
            if (*(0x3B067FB) != 0) goto L_21A87B4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21A87B4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21A87C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21A87C8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21A8950;
            }
            return Pixelfactor.IP.Engine.EngineASX.GetFactionHostilityColorForPlayerCurrentUnit(MEM64(MEM64(x0 + 0xB8) + 0x10)); // tail call
            L_21A87E4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_21A87F4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_21A87F4:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_21A8814;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_21A8814:
            if (MEM32(MEM64(x19) + 0xE0) == 0) {
                x0 = MEM64(x19);
                goto L_21A88E4;
            }
            x0 = MEM64(x19);
            x20 = MEM64(MEM64(MEM64(x19) + 0xB8) + 0x10);
            goto L_21A8910;
            L_21A882C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_21A883C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_21A883C:
            if (*(0x3B067FB) != 0) goto L_21A885C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21A885C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21A8870;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21A8870:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21A8950;
            }
            goto L_21A8940;
            L_21A8884:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_21A8894;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_21A8894:
            if (*(0x3B067FB) != 0) goto L_21A88B4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21A88B4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21A88C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21A88C8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21A8950;
            }
            return Pixelfactor.IP.Engine.EngineASX.get_AttitudeNeutralColor(MEM64(MEM64(x0 + 0xB8) + 0x10)); // tail call
            L_21A88E4:
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            if (MEM8(x21 + 0x7FB) != 0) {
                x0 = MEM64(x19);
                x20 = MEM64(MEM64(MEM64(x19) + 0xB8) + 0x10);
                goto L_21A8910;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x21 + 0x7FB) = 1;
            x0 = MEM64(x19);
            x20 = MEM64(MEM64(MEM64(x19) + 0xB8) + 0x10);
            L_21A8910:
            if (MEM32(x0 + 0xE0) != 0) goto L_21A8920;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_21A8920:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21A8950;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_HudTarget(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x20 == 0) {
                x0 = t2;
                goto L_21A8950;
            }
            L_21A8940:
            return Pixelfactor.IP.Engine.EngineASX.GetFactionHostilityColorForPlayerTarget(x20, t2); // tail call
            L_21A8950:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A8704 Offset: 0x21A8704
        private string GetTargetUnitLabelText(bool shortName = True)
        {
            t1 = Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.get_TargetUnitType(this);
            return Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.GetTargetUnitLabelText(this, t1, (shortName & 1)); // tail call
        }

        // RVA: 0x21A82FC Offset: 0x21A82FC
        private string GetTargetUnitLabelText(TargetUnitType targetUnitType, bool shortName = True)
        {
            if ((*(0x3B0C2C0) & 1) != 0) {
                x1 = targetUnitType;
                x19 = shortName;
                x2 = shortName;
                x20 = this;
                x21 = targetUnitType;
                goto L_21A835C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("[None]" /* string literal */);
            *(0x3B0C2C0) = 1;
            L_21A835C:
            if (targetUnitType == 3) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                x24 = &slot("[None]" /* string literal */);
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_21A8560;
            }
            if (targetUnitType == 2) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x24 = &slot("[None]" /* string literal */);
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_21A8470;
            }
            if (targetUnitType != 1) {
                x24 = &slot("[None]" /* string literal */);
                goto L_21A85BC;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x24 = &slot("[None]" /* string literal */);
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_21A83A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x24 = &slot("[None]" /* string literal */);
            x25 = &slot(typeof(UnityEngine.Object));
            L_21A83A4:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_21A83C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_21A83C4:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_21A83D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_21A83D8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21A85D4;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = t1;
                goto L_21A8404;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = t1;
            L_21A8404:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21A85BC;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_21A8428;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_21A8428:
            if (MEM8(x21 + 0x7FB) != 0) goto L_21A8444;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_21A8444:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_21A8458;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_21A8458:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21A85D4;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            x0 = t3;
            goto L_21A8548;
            L_21A8470:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_21A8480;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_21A8480:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_21A84A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_21A84A0:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_21A84B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_21A84B4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21A85D4;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_HudTarget(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = t4;
                goto L_21A84E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = t4;
            L_21A84E0:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_21A85BC;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_21A8504;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_21A8504:
            if (MEM8(x21 + 0x7FB) != 0) goto L_21A8520;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_21A8520:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_21A8534;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_21A8534:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21A85D4;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_HudTarget(MEM64(MEM64(x0 + 0xB8) + 0x10));
            x0 = t6;
            L_21A8548:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = x0;
                goto L_21A859C;
            }
            x0 = MEM64(x22);
            x20 = x0;
            goto L_21A8598;
            L_21A8560:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x48);
                goto L_21A8574;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = MEM64(x20 + 0x48);
            L_21A8574:
            t7 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t7 & 1) == 0) goto L_21A85BC;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(x20 + 0x48);
                goto L_21A859C;
            }
            x0 = MEM64(x22);
            x20 = MEM64(x20 + 0x48);
            L_21A8598:
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_21A859C:
            return Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(x20, (shortName & 1)); // tail call
            L_21A85BC:
            return MEM64(x24);
            L_21A85D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A8188 Offset: 0x21A8188
        public bool get_ShouldShowTargetUnitOption()
        {
            if ((*(0x3B0C2C1) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21A81C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C2C1) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21A81C8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21A81D8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21A81D8:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_21A81F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_21A81F8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21A820C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21A820C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21A82F8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_21A82F8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21A823C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
            x22 = &slot(typeof(UnityEngine.Object));
            L_21A823C:
            t1 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t1 & 1) == 0) goto L_21A82E4;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21A8260;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21A8260:
            if (MEM8(x21 + 0x7FB) != 0) goto L_21A827C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_21A827C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21A8290;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21A8290:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21A82F8;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t2;
                goto L_21A82BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t2;
            L_21A82BC:
            t3 = UnityEngine.Object.op_Inequality(x19, x20);
            if ((t3 & 1) == 0) goto L_21A82E4;
            if (x19 == 0) {
                x0 = t3;
                goto L_21A82F8;
            }
            x0 = (MEM8(x19 + 0x30) != 0 ? 1 : 0);
            goto L_21A82E8;
            L_21A82E4:
            x0 = 0;
            L_21A82E8:
            return x0;
            L_21A82F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2192B28 Offset: 0x2192B28
        public Unit GetTargetUnit()
        {
            t1 = Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.get_TargetUnitType(this);
            return Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.GetTargetUnit(this, t1); // tail call
        }

        // RVA: 0x21A85D8 Offset: 0x21A85D8
        public Unit GetTargetUnit(TargetUnitType targetUnitType)
        {
            if ((*(0x3B0C2C2) & 1) != 0) {
                x1 = targetUnitType;
                x19 = targetUnitType;
                x20 = this;
                goto L_21A8608;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C2C2) = 1;
            L_21A8608:
            if (targetUnitType == 3) goto L_21A86E8;
            if (targetUnitType == 2) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21A8688;
            }
            if (targetUnitType != 1) goto L_21A86F0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21A8638;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21A8638:
            if (*(0x3B067FB) != 0) goto L_21A8658;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21A8658:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21A866C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21A866C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21A8700;
            }
            return Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10)); // tail call
            L_21A8688:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21A8698;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21A8698:
            if (*(0x3B067FB) != 0) goto L_21A86B8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21A86B8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21A86CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21A86CC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21A8700;
            }
            return Pixelfactor.IP.Engine.EngineASX.get_HudTarget(MEM64(MEM64(x0 + 0xB8) + 0x10)); // tail call
            L_21A86E8:
            x0 = MEM64(x20 + 0x48);
            goto L_21A86F4;
            L_21A86F0:
            x0 = 0;
            L_21A86F4:
            return x0;
            L_21A8700:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A8954 Offset: 0x21A8954
        public void .ctor()
        {
            this.AllowCurrentTarget = 0x101;
            this.AllowPickFromUniverse = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x21A896C Offset: 0x21A896C
        private void <Awake>b__22_0()
        {
            if ((*(0x3B0C2C3) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21A89B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C2C3) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21A89B0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_21A89C0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_21A89C0:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_21A89E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_21A89E0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21A89F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21A89F4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21A8AB8;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalPlayerSectorOrActive(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                goto L_21A8A28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            L_21A8A28:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21A8AA8;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_21A8A4C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_21A8A4C:
            if (MEM8(x22 + 0x7FB) != 0) goto L_21A8A68;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_21A8A68:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21A8A7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21A8A7C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21A8AB8;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalPlayerSectorOrActive(MEM64(MEM64(x0 + 0xB8) + 0x10));
            Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.ShowSectorMap(this, t3); // tail call
            return;
            L_21A8AA8:
            return;
            L_21A8AB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A8ABC Offset: 0x21A8ABC
        private void <Awake>b__22_1()
        {
            if ((*(0x3B0C2C4) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21A8AFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C2C4) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21A8AFC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21A8B0C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21A8B0C:
            if (*(0x3B067FB) != 0) goto L_21A8B2C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21A8B2C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21A8B40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21A8B40:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21A8BA4;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalPlayerSectorOrActive(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                goto L_21A8B74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            L_21A8B74:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21A8B98;
            Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.ShowUniverseMap(this); // tail call
            return;
            L_21A8B98:
            return;
            L_21A8BA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A8BA8 Offset: 0x21A8BA8
        private void <ShowUniverseMap>b__23_0(UniverseMapScreen screen)
        {
            if ((*(0x3B0C2C5) & 1) != 0) {
                x0 = this;
                x1 = screen;
                x19 = screen;
                x20 = this;
                goto L_21A8BF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<UniverseMapScreen, Sector>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.<ShowUniverseMap>b__23_1()));
            IL2CPP_RUNTIME_CLASS_INIT("Select sector..." /* string literal */);
            *(0x3B0C2C5) = 1;
            L_21A8BF4:
            if (screen == 0) goto L_21A8C8C;
            MEM8(screen + 0xB2) = 1;
            MEM64(screen + 0x108) = 0;
            IL2CPP_WRITE_BARRIER((screen + 0x108), 0);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.RestrictNavigationAway(screen);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.set_Title(screen, "Select sector..." /* string literal */);
            MEM16(screen + 0x158) = 0x101;
            MEM8(screen + 0x118) = 0;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<UniverseMapScreen, Sector>));
            if (x0 == 0) goto L_21A8C8C;
            System.Action<object, object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.<ShowUniverseMap>b__23_1()));
            MEM64(screen + 0x120) = x0;
            IL2CPP_WRITE_BARRIER((screen + 0x120), x0); // tail call
            return;
            L_21A8C8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A8C90 Offset: 0x21A8C90
        private void <ShowUniverseMap>b__23_1(UniverseMapScreen sender, Sector selectedSector)
        {
            if ((*(0x3B0C2C6) & 1) != 0) {
                x1 = sender;
                x19 = selectedSector;
                x2 = selectedSector;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21A8CCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C2C6) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_21A8CCC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_21A8CDC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_21A8CDC:
            t1 = UnityEngine.Object.op_Inequality(selectedSector, 0);
            if ((t1 & 1) == 0) goto L_21A8D08;
            Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.ShowSectorMap(this, selectedSector); // tail call
            return;
            L_21A8D08:
            return;
        }

        // RVA: 0x21A8D18 Offset: 0x21A8D18
        private void <ShowSectorMap>b__24_0(SectorMapScreen sectorMap)
        {
            if ((*(0x3B0C2C7) & 1) != 0) {
                x0 = this;
                x1 = sectorMap;
                x19 = sectorMap;
                x20 = this;
                goto L_21A8D8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<SectorMapForm, SectorMapSelectionItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SectorMapSelectionItem, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.SectorMapItemPicked()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.<>c.<ShowSectorMap>b__24_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("Select unit..." /* string literal */);
            *(0x3B0C2C7) = 1;
            L_21A8D8C:
            if (sectorMap == 0) goto L_21A8EF8;
            if (MEM64(sectorMap + 0xB8) == 0) {
                x0 = MEM64(sectorMap + 0xB8);
                goto L_21A8EF8;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapForm.set_Title(MEM64(sectorMap + 0xB8), "Select unit..." /* string literal */);
            if (MEM64(sectorMap + 0xB8) == 0) goto L_21A8EF8;
            MEM8(MEM64(sectorMap + 0xB8) + 0x68) = 1;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<SectorMapForm, SectorMapSelectionItem>));
            if (x0 == 0) goto L_21A8EF8;
            System.Action<object, SectorMapSelectionItem>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.SectorMapItemPicked()));
            MEM64(MEM64(sectorMap + 0xB8) + 0x70) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(sectorMap + 0xB8) + 0x70), x0);
            if (MEM64(sectorMap + 0xB8) == 0) goto L_21A8EF8;
            if (MEM64(MEM64(sectorMap + 0xB8) + 0x58) == 0) goto L_21A8EF8;
            MEM8(MEM64(MEM64(sectorMap + 0xB8) + 0x58) + 0x18) = 1;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.<>c);
                x21 = MEM64(MEM64(sectorMap + 0xB8) + 0x58);
                x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.<>c));
                goto L_21A8E30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.<>c);
            x21 = MEM64(MEM64(sectorMap + 0xB8) + 0x58);
            x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.<>c));
            L_21A8E30:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x22 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_21A8E98;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x22 = &slot(typeof(System.Func<SectorMapSelectionItem, bool>));
                goto L_21A8E54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x24);
            x22 = &slot(typeof(System.Func<SectorMapSelectionItem, bool>));
            L_21A8E54:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_21A8EF8;
            System.Func<SectorMapSelectionItem, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.<>c.<ShowSectorMap>b__24_1()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x8), x0);
            x22 = x0;
            L_21A8E98:
            MEM64(x21 + 0xE0) = x22;
            IL2CPP_WRITE_BARRIER((x21 + 0xE0), x22);
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapScreen.RestrictNavigationAway(sectorMap);
            if (this.SetupSectorMap == 0) goto L_21A8EE4;
            goto MEM64(this.SetupSectorMap + 0x18); // indirect jump / switch
            L_21A8EE4:
            return;
            L_21A8EF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A8EFC Offset: 0x21A8EFC
        private void <SetupToggle>b__32_0(bool value)
        {
            if ((value & 1) == 0) goto L_21A8F50;
            this.<CustomUnitTarget>k__BackingField = 0;
            IL2CPP_WRITE_BARRIER((this + 0x48), 0);
            if (MEM64((this + 0x48) - 0x20) == 0) {
                x19 = this;
                goto L_21A8F3C;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64((this + 0x48) - 0x20) + 0x18))(MEM64(MEM64((this + 0x48) - 0x20) + 0x40), this, MEM64(MEM64((this + 0x48) - 0x20) + 0x28), x3, x4, x5, x6, x7);
            L_21A8F3C:
            Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.RefreshTargetUnitLabel(this, 1); // tail call
            return;
            L_21A8F50:
            return;
        }
    }
}
