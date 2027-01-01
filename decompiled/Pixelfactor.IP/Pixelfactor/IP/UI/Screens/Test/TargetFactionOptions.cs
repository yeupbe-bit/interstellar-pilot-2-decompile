// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Test
// TypeDefIndex: 471
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Test
{
    public class TargetFactionOptions : MonoBehaviour
    {
        // ---- Fields ----
        public Button PickFactionButton; // 0x18
        private TargetFactionOptions.OptionChangedHandler OptionChanged; // 0x20
        public bool AllowBandits; // 0x28
        public bool AllowAbandoned; // 0x29
        public bool AllowCurrentTarget; // 0x2A
        public bool AllowPick; // 0x2B
        public TextMeshProUGUI Label; // 0x30
        public TextMeshProUGUI TargetFactionLabel; // 0x38
        private Faction <CustomFactionTarget>k__BackingField; // 0x40
        public Toggle SpawnOwnershipPlayerToggle; // 0x48
        public Toggle SpawnOwnershipBanditsToggle; // 0x50
        public Toggle SpawnOwnershipAbandonedToggle; // 0x58
        public Toggle SpawnOwnershipCurrentTargetToggle; // 0x60
        public Toggle SpawnOwnershipPickToggle; // 0x68

        // ---- Methods ----

        // RVA: 0x2195840 Offset: 0x2195840
        public void add_OptionChanged(TargetFactionOptions.OptionChangedHandler value)
        {
            if ((*(0x3B0C2A4) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_2195874;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.OptionChangedHandler));
            *(0x3B0C2A4) = 1;
            L_2195874:
            x20 = (this + 0x20);
            x21 = this.OptionChanged;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.OptionChangedHandler));
            L_2195880:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_21958A8;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_21958D4;
            }
            x8 = t1;
            L_21958A8:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_2195880;
            }
            return;
            L_21958D4:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x21A62B0 Offset: 0x21A62B0
        public void remove_OptionChanged(TargetFactionOptions.OptionChangedHandler value)
        {
            if ((*(0x3B0C2A5) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_21A62E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.OptionChangedHandler));
            *(0x3B0C2A5) = 1;
            L_21A62E4:
            x20 = (this + 0x20);
            x21 = this.OptionChanged;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.OptionChangedHandler));
            L_21A62F0:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_21A6318;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_21A6344;
            }
            x8 = t1;
            L_21A6318:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_21A62F0;
            }
            return;
            L_21A6344:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x21A634C Offset: 0x21A634C
        public Faction get_CustomFactionTarget()
        {
            return this.<CustomFactionTarget>k__BackingField;
        }

        // RVA: 0x21A6354 Offset: 0x21A6354
        public void set_CustomFactionTarget(Faction value)
        {
            this.<CustomFactionTarget>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x40), value); // tail call
            return;
        }

        // RVA: 0x21A635C Offset: 0x21A635C
        private void Awake()
        {
            if ((*(0x3B0C2A6) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.<>c__DisplayClass15_0));
                goto L_21A6404;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<Faction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Faction>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Faction, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.<>c.<Awake>b__15_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.<>c__DisplayClass15_0.<Awake>b__1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.<>c__DisplayClass15_0));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.<>c));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0C2A6) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.<>c__DisplayClass15_0));
            L_21A6404:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21A6624;
            System.Object.ctor(x0);
            MEM64(x0 + 0x18) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), this);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = x0;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21A6444;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = x0;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21A6444:
            if (*(0x3B067FB) != 0) goto L_21A6464;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21A6464:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21A6478;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21A6478:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21A6624;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.<>c);
                x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458);
                x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.<>c));
                goto L_21A64A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.<>c);
            x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458);
            x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.<>c));
            L_21A64A4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x22 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_21A650C;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x22 = &slot(typeof(System.Func<Faction, bool>));
                goto L_21A64C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x24);
            x22 = &slot(typeof(System.Func<Faction, bool>));
            L_21A64C8:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_21A6624;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.<>c.<Awake>b__15_0()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x8), x0);
            x22 = x0;
            L_21A650C:
            t1 = System.Linq.Enumerable.Where<object>(x21, x22);
            t2 = System.Linq.Enumerable.ToList<object>(t1);
            MEM64(x20 + 0x10) = t2;
            IL2CPP_WRITE_BARRIER((x20 + 0x10), t2);
            if (this.AllowPick == 0) goto L_21A6568;
            if (MEM64((x20 + 0x10)) == 0) goto L_21A6624;
            x21 = (MEM32(MEM64((x20 + 0x10)) + 0x18) > 0 ? 1 : 0);
            goto L_21A656C;
            L_21A6568:
            x21 = 0;
            L_21A656C:
            if (this.SpawnOwnershipPickToggle == 0) {
                x0 = this.SpawnOwnershipPickToggle;
                goto L_21A6624;
            }
            t3 = UnityEngine.Component.get_gameObject(this.SpawnOwnershipPickToggle);
            if (t3 == 0) {
                x0 = t3;
                goto L_21A6624;
            }
            UnityEngine.GameObject.SetActive(t3, x21);
            if (this.PickFactionButton == 0) {
                x0 = this.PickFactionButton;
                goto L_21A6624;
            }
            t4 = UnityEngine.Component.get_gameObject(this.PickFactionButton);
            if (t4 == 0) {
                x0 = t4;
                goto L_21A6624;
            }
            UnityEngine.GameObject.SetActive(t4, x21);
            if (x21 == 0) goto L_21A6610;
            if (this.PickFactionButton == 0) goto L_21A6624;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21A6624;
            UnityEngine.Events.UnityAction.ctor(x0, x20, methodof(Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.<>c__DisplayClass15_0.<Awake>b__1()));
            if (MEM64(this.PickFactionButton + 0xF8) == 0) goto L_21A6624;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.PickFactionButton + 0xF8), x0); // tail call
            return;
            L_21A6610:
            return;
            L_21A6624:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A3C54 Offset: 0x21A3C54
        public SpawnOwnership get_Ownership()
        {
            if (this.SpawnOwnershipAbandonedToggle == 0) {
                x0 = this;
                goto L_21A3CD8;
            }
            if (MEM8(this.SpawnOwnershipAbandonedToggle + 0x118) == 0) goto L_21A3C70;
            x0 = 2;
            goto L_21A3CD0;
            L_21A3C70:
            if (MEM64(x0 + 0x48) == 0) goto L_21A3CD8;
            if (MEM8(MEM64(x0 + 0x48) + 0x118) == 0) goto L_21A3C88;
            x0 = 1;
            goto L_21A3CD0;
            L_21A3C88:
            if (MEM64(x0 + 0x60) == 0) goto L_21A3CD8;
            if (MEM8(MEM64(x0 + 0x60) + 0x118) == 0) goto L_21A3CA0;
            x0 = 4;
            goto L_21A3CD0;
            L_21A3CA0:
            if (MEM64(x0 + 0x50) == 0) goto L_21A3CD8;
            if (MEM8(MEM64(x0 + 0x50) + 0x118) == 0) goto L_21A3CB8;
            x0 = 3;
            goto L_21A3CD0;
            L_21A3CB8:
            if (MEM64(x0 + 0x68) == 0) goto L_21A3CD8;
            x0 = (MEM8(MEM64(x0 + 0x68) + 0x118) == 0 ? 0 : 5);
            L_21A3CD0:
            return x0;
            L_21A3CD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A6630 Offset: 0x21A6630
        public string get_LabelText()
        {
            if (this.Label == 0) {
                x0 = this.Label;
                goto L_21A6650;
            }
            goto MEM64(MEM64(this.Label) + 0x548); // indirect jump / switch
            L_21A6650:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A6654 Offset: 0x21A6654
        public void set_LabelText(string value)
        {
            if (this.Label == 0) {
                x0 = this.Label;
                x1 = value;
                goto L_21A6674;
            }
            goto MEM64(MEM64(this.Label) + 0x558); // indirect jump / switch
            L_21A6674:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2195DCC Offset: 0x2195DCC
        public void Refresh()
        {
            if ((*(0x3B0C2A7) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2195DFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C2A7) = 1;
            L_2195DFC:
            if (this.AllowCurrentTarget == 0) goto L_2195E10;
            t1 = Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.get_ShouldShowTargetFactionOption(x0);
            x20 = t1;
            goto L_2195E14;
            L_2195E10:
            x20 = 0;
            L_2195E14:
            if (this.SpawnOwnershipCurrentTargetToggle == 0) {
                x0 = this.SpawnOwnershipCurrentTargetToggle;
                goto L_2195F98;
            }
            t2 = UnityEngine.Component.get_gameObject(this.SpawnOwnershipCurrentTargetToggle);
            if (t2 == 0) {
                x0 = t2;
                goto L_2195F98;
            }
            UnityEngine.GameObject.SetActive(t2, (x20 & 1));
            if (this.SpawnOwnershipBanditsToggle == 0) {
                x0 = this.SpawnOwnershipBanditsToggle;
                goto L_2195F98;
            }
            t3 = UnityEngine.Component.get_gameObject(this.SpawnOwnershipBanditsToggle);
            if (t3 == 0) {
                x0 = t3;
                goto L_2195F98;
            }
            UnityEngine.GameObject.SetActive(t3, this.AllowBandits);
            if (this.SpawnOwnershipAbandonedToggle == 0) {
                x0 = this.SpawnOwnershipAbandonedToggle;
                goto L_2195F98;
            }
            t4 = UnityEngine.Component.get_gameObject(this.SpawnOwnershipAbandonedToggle);
            if (t4 == 0) {
                x0 = t4;
                goto L_2195F98;
            }
            UnityEngine.GameObject.SetActive(t4, this.AllowAbandoned);
            Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.RefreshTargetFactionLabel(this, 1);
            if ((x20 & 1) == 0) goto L_2195F2C;
            t5 = Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.GetTargetFactionLabelText(this, 4, 1);
            Pixelfactor.IP.UI.ToggleExtensions.SetText(this.SpawnOwnershipCurrentTargetToggle, t5);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = this.SpawnOwnershipCurrentTargetToggle;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2195EC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = this.SpawnOwnershipCurrentTargetToggle;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2195EC4:
            if (*(0x3B067FB) != 0) goto L_2195EE4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2195EE4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2195EF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2195EF8:
            t6 = Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.GetTargetFaction(this, 4);
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = t6;
                goto L_2195F98;
            }
            Pixelfactor.IP.Engine.EngineASX.GetFactionHostilityColorForPlayerTarget(MEM64(MEM64(x0 + 0xB8) + 0x10), t6);
            Pixelfactor.IP.UI.SelectableExtensions.SetTextColor(x20, 0);
            L_2195F2C:
            t7 = Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.GetTargetFactionLabelText(this, 1, 1);
            Pixelfactor.IP.UI.ToggleExtensions.SetText(this.SpawnOwnershipPlayerToggle, t7);
            Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.SetupToggle(this, this.SpawnOwnershipAbandonedToggle);
            Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.SetupToggle(this, this.SpawnOwnershipPlayerToggle);
            Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.SetupToggle(this, this.SpawnOwnershipCurrentTargetToggle);
            Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.SetupToggle(this, this.SpawnOwnershipBanditsToggle);
            Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.SetupToggle(this, this.SpawnOwnershipPickToggle); // tail call
            return;
            L_2195F98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A6D10 Offset: 0x21A6D10
        private void SetupToggle(Toggle toggle)
        {
            if ((*(0x3B0C2A8) & 1) != 0) {
                x0 = this;
                x1 = toggle;
                x19 = this;
                x20 = toggle;
                goto L_21A6D58;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.<SetupToggle>b__27_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<bool>.AddListener()));
            *(0x3B0C2A8) = 1;
            L_21A6D58:
            if (toggle == 0) goto L_21A6DB4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_21A6DB4;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.<SetupToggle>b__27_0()));
            if (MEM64(toggle + 0x110) == 0) goto L_21A6DB4;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(toggle + 0x110), x0); // tail call
            return;
            L_21A6DB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A6DB8 Offset: 0x21A6DB8
        private void RaiseOptionChanged()
        {
            if (this.OptionChanged == 0) goto L_21A6DD4;
            goto MEM64(this.OptionChanged + 0x18); // indirect jump / switch
            L_21A6DD4:
            return;
        }

        // RVA: 0x21A6DD8 Offset: 0x21A6DD8
        private void FactionPickerItemPicked(FactionPickerScreen factionPickerScreen, List<Faction> factions)
        {
            if ((*(0x3B0C2A9) & 1) != 0) {
                x1 = factionPickerScreen;
                x19 = this;
                x2 = factions;
                x20 = factionPickerScreen;
                x21 = factions;
                goto L_21A6E1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<Faction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigator.IsScreenOfTypeInNavigationStack<GodModeScreen>()));
            *(0x3B0C2A9) = 1;
            L_21A6E1C:
            local_8 = 0;
            if (this.SpawnOwnershipPickToggle == 0) {
                x0 = this.SpawnOwnershipPickToggle;
                goto L_21A6F3C;
            }
            UnityEngine.UI.Toggle.set_isOn(this.SpawnOwnershipPickToggle, 1);
            t1 = System.Linq.Enumerable.FirstOrDefault<object>(factions);
            this.<CustomFactionTarget>k__BackingField = t1;
            IL2CPP_WRITE_BARRIER((this + 0x40), t1);
            if (factionPickerScreen == 0) goto L_21A6F3C;
            t2 = Pixelfactor.IP.UI.Screens.ScreenBase.get_IsCurrentScreen(factionPickerScreen);
            if ((t2 & 1) == 0) goto L_21A6F04;
            if (*(0x3B067FC) != 0) {
                x0 = t2;
                x20 = 0x3b06000;
                goto L_21A6E8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x20 = 0x3b06000;
            L_21A6E8C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21A6F3C;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                goto L_21A6F3C;
            }
            t3 = Pixelfactor.IP.UI.Screens.ScreenNavigator.IsScreenOfTypeInNavigationStack<object>(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), (sp + 8));
            if ((t3 & 1) == 0) goto L_21A6F04;
            if (MEM8(x20 + 0x7FC) != 0) {
                x0 = t3;
                x21 = &slot(typeof(Pixelfactor.IP.UI.UIController));
                goto L_21A6EE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            MEM8(x20 + 0x7FC) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.UIController));
            L_21A6EE0:
            if (MEM64(MEM64(MEM64(x21) + 0xB8)) == 0) goto L_21A6F3C;
            if (MEM64(MEM64(MEM64(MEM64(x21) + 0xB8)) + 0x58) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(x21) + 0xB8)) + 0x58);
                goto L_21A6F3C;
            }
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateBackTo(MEM64(MEM64(MEM64(MEM64(x21) + 0xB8)) + 0x58), 0);
            L_21A6F04:
            Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.RefreshTargetFactionLabel(this, 1);
            if (this.OptionChanged == 0) goto L_21A6F2C;
            t4 = INDIRECT_CALL(MEM64(this.OptionChanged + 0x18))(MEM64(this.OptionChanged + 0x40), this, MEM64(this.OptionChanged + 0x28), x3, x4, x5, x6, x7);
            L_21A6F2C:
            return;
            L_21A6F3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A6810 Offset: 0x21A6810
        private void RefreshTargetFactionLabel(bool shortName = True)
        {
            if ((*(0x3B0C2AA) & 1) != 0) {
                x1 = shortName;
                x19 = this;
                x20 = shortName;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21A684C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C2AA) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21A684C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.TargetFactionLabel;
                goto L_21A6860;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.TargetFactionLabel;
            L_21A6860:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_21A68DC;
            t2 = Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.get_Ownership(this);
            t3 = Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.GetTargetFactionLabelText(this, t2, (shortName & 1));
            if (this.TargetFactionLabel == 0) {
                x0 = t3;
                goto L_21A68EC;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(this.TargetFactionLabel) + 0x558))(this.TargetFactionLabel, t3, MEM64(MEM64(this.TargetFactionLabel) + 0x560), x3, x4, x5, x6, x7);
            t5 = Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.GetTargetFactionLabelColor(this);
            if (this.TargetFactionLabel == 0) {
                x0 = t5;
                goto L_21A68EC;
            }
            goto MEM64(MEM64(this.TargetFactionLabel) + 0x2A8); // indirect jump / switch
            L_21A68DC:
            return;
            L_21A68EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A6F6C Offset: 0x21A6F6C
        private Color GetTargetFactionLabelColor()
        {
            if ((*(0x3B0C2AB) & 1) != 0) {
                x20 = this;
                goto L_21A6F98;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C2AB) = 1;
            L_21A6F98:
            t1 = Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.get_Ownership(this);
            if ((t1 - 1) > 4) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21A7030;
            }
            goto (0x21a6fcc + MEM8(0x2b45419[(t1 - 1)])); // indirect jump / switch
            L_21A7030:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_21A7040;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_21A7040:
            if (*(0x3B067FB) != 0) goto L_21A7060;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21A7060:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21A7074;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21A7074:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21A7200;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_AttitudeNeutralColor(MEM64(MEM64(x0 + 0xB8) + 0x10));
            x0 = t2;
            goto L_21A71F4;
            L_21A71F4:
            return x0;
            L_21A7200:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A6F40 Offset: 0x21A6F40
        private string GetTargetFactionLabelText(bool shortName = True)
        {
            t1 = Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.get_Ownership(this);
            return Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.GetTargetFactionLabelText(this, t1, (shortName & 1)); // tail call
        }

        // RVA: 0x21A68F0 Offset: 0x21A68F0
        private string GetTargetFactionLabelText(SpawnOwnership spawnOwnership, bool shortName = True)
        {
            if ((*(0x3B0C2AC) & 1) != 0) {
                x21 = spawnOwnership;
                x8 = *(0x3B0C2AC);
                goto L_21A695C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Abandoned" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Bandits" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[None]" /* string literal */);
            *(0x3B0C2AC) = 1;
            x8 = 1;
            L_21A695C:
            if ((spawnOwnership - 1) > 4) {
                x23 = &slot("[None]" /* string literal */);
                goto L_21A6BC8;
            }
            goto (0x21a699c + MEM8(0x2b45414[(spawnOwnership - 1)])); // indirect jump / switch
            L_21A6BC8:
            return MEM64(x23);
        }

        // RVA: 0x21A6678 Offset: 0x21A6678
        public bool get_ShouldShowTargetFactionOption()
        {
            if ((*(0x3B0C2AD) & 1) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21A66B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C2AD) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21A66B8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_21A66C8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_21A66C8:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_21A66E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_21A66E8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21A66FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21A66FC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21A680C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_21A680C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_21A672C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
            x23 = &slot(typeof(UnityEngine.Object));
            L_21A672C:
            t1 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t1 & 1) == 0) goto L_21A67F8;
            if (x19 == 0) {
                x0 = t1;
                goto L_21A680C;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(x19 + 0xA8);
                goto L_21A6758;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(x19 + 0xA8);
            L_21A6758:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21A67F8;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(x19 + 0xA8);
                goto L_21A6780;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(x19 + 0xA8);
            L_21A6780:
            if (MEM8(x22 + 0x7FB) != 0) goto L_21A679C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_21A679C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21A67B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21A67B0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21A680C;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t3;
                goto L_21A67DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t3;
            L_21A67DC:
            return UnityEngine.Object.op_Inequality(x19, x20); // tail call
            L_21A67F8:
            return 0;
            L_21A680C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A17AC Offset: 0x21A17AC
        public Faction GetOrCreateTargetFaction()
        {
            t1 = Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.get_Ownership(this);
            return Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.GetOrCreateTargetFaction(this, t1); // tail call
        }

        // RVA: 0x21A7204 Offset: 0x21A7204
        public Faction GetOrCreateTargetFaction(SpawnOwnership spawnOwnership)
        {
            if ((*(0x3B0C2AE) & 1) != 0) {
                x1 = spawnOwnership;
                x19 = spawnOwnership;
                x8 = *(0x3B0C2AE);
                goto L_21A7244;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C2AE) = 1;
            x8 = 1;
            L_21A7244:
            if ((spawnOwnership - 1) > 4) goto L_21A75AC;
            goto (0x21a7280 + MEM8(0x2b4541e[(spawnOwnership - 1)])); // indirect jump / switch
            L_21A75AC:
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            x0 = &slot("Internal error: Unknown spawn ownership type" /* string literal */);
            x19 = x0;
            goto L_21A7614;
            L_21A7614:
            il2cpp_helper_0xB0E95C(x0);
            System.Exception.ctor(x19, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.GetOrCreateTargetFaction()));
            il2cpp_helper_0xB0EA70(x19);
        }

        // RVA: 0x2195B8C Offset: 0x2195B8C
        public Faction GetTargetFaction()
        {
            t1 = Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.get_Ownership(this);
            return Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.GetTargetFaction(this, t1); // tail call
        }

        // RVA: 0x21A6BE4 Offset: 0x21A6BE4
        public Faction GetTargetFaction(SpawnOwnership spawnOwnership)
        {
            if ((*(0x3B0C2AF) & 1) != 0) {
                x1 = spawnOwnership;
                x19 = spawnOwnership;
                x20 = this;
                goto L_21A6C14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C2AF) = 1;
            L_21A6C14:
            if (spawnOwnership == 5) goto L_21A6CF4;
            if (spawnOwnership == 4) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21A6C94;
            }
            if (spawnOwnership != 1) goto L_21A6CFC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21A6C44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21A6C44:
            if (*(0x3B067FB) != 0) goto L_21A6C64;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21A6C64:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21A6C78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21A6C78:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21A6D0C;
            }
            return Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10)); // tail call
            L_21A6C94:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21A6CA4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21A6CA4:
            if (*(0x3B067FB) != 0) goto L_21A6CC4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21A6CC4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21A6CD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21A6CD8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21A6D0C;
            }
            return Pixelfactor.IP.Engine.EngineASX.get_HudTargetFaction(MEM64(MEM64(x0 + 0xB8) + 0x10)); // tail call
            L_21A6CF4:
            x0 = MEM64(x20 + 0x40);
            goto L_21A6D00;
            L_21A6CFC:
            x0 = 0;
            L_21A6D00:
            return x0;
            L_21A6D0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A7640 Offset: 0x21A7640
        public void .ctor()
        {
            this.AllowBandits = 0x1010101;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x21A7650 Offset: 0x21A7650
        private void <SetupToggle>b__27_0(bool value)
        {
            if ((value & 1) == 0) goto L_21A76A4;
            this.<CustomFactionTarget>k__BackingField = 0;
            IL2CPP_WRITE_BARRIER((this + 0x40), 0);
            if (MEM64((this + 0x40) - 0x20) == 0) {
                x19 = this;
                goto L_21A7690;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64((this + 0x40) - 0x20) + 0x18))(MEM64(MEM64((this + 0x40) - 0x20) + 0x40), this, MEM64(MEM64((this + 0x40) - 0x20) + 0x28), x3, x4, x5, x6, x7);
            L_21A7690:
            Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.RefreshTargetFactionLabel(this, 1); // tail call
            return;
            L_21A76A4:
            return;
        }
    }
}
