// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Test
// TypeDefIndex: 447
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Test
{
    public class GodModeIntelOptions : MonoBehaviour
    {
        // ---- Fields ----
        public Button DiscoverEverythingButton; // 0x18
        public Button ClearIntelButton; // 0x20
        public TargetFactionOptions TargetFactionOptions; // 0x28
        public CanvasGroup IntelOptionsCanvasGroup; // 0x30

        // ---- Methods ----

        // RVA: 0x219D860 Offset: 0x219D860
        private void Awake()
        {
            if ((*(0x3B0C260) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_219D8C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.GodModeIntelOptions.ClearIntelButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.GodModeIntelOptions.DiscoverEverythingButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.GodModeIntelOptions.TargetFactionOptions_OptionChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.OptionChangedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0C260) = 1;
            L_219D8C0:
            if (this.DiscoverEverythingButton == 0) goto L_219D9A4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_219D9A4;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.GodModeIntelOptions.DiscoverEverythingButtonClick()));
            if (MEM64(this.DiscoverEverythingButton + 0xF8) == 0) goto L_219D9A4;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.DiscoverEverythingButton + 0xF8), x0);
            if (this.ClearIntelButton == 0) goto L_219D9A4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_219D9A4;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.GodModeIntelOptions.ClearIntelButtonClick()));
            if (MEM64(this.ClearIntelButton + 0xF8) == 0) goto L_219D9A4;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ClearIntelButton + 0xF8), x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.OptionChangedHandler));
            if (x0 == 0) goto L_219D9A4;
            Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.OptionChangedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.GodModeIntelOptions.TargetFactionOptions_OptionChanged()));
            if (this.TargetFactionOptions == 0) goto L_219D9A4;
            Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.add_OptionChanged(this.TargetFactionOptions, x0); // tail call
            return;
            L_219D9A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x219D9A8 Offset: 0x219D9A8
        private void OnEnable()
        {
            if (this.TargetFactionOptions == 0) {
                x0 = this.TargetFactionOptions;
                goto L_219D9BC;
            }
            Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.Refresh(this.TargetFactionOptions); // tail call
            return;
            L_219D9BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x219D9C0 Offset: 0x219D9C0
        public void Refresh()
        {
            if (this.TargetFactionOptions == 0) {
                x0 = this.TargetFactionOptions;
                goto L_219D9D4;
            }
            Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.Refresh(this.TargetFactionOptions); // tail call
            return;
            L_219D9D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x219D9D8 Offset: 0x219D9D8
        private void TargetFactionOptions_OptionChanged(TargetFactionOptions sender)
        {
            if ((*(0x3B0C261) & 1) != 0) {
                x0 = this;
                x1 = sender;
                x19 = this;
                x20 = sender;
                goto L_219DA08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C261) = 1;
            L_219DA08:
            if (sender == 0) goto L_219DA70;
            t1 = Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.get_Ownership(sender);
            t2 = Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.GetTargetFaction(sender, t1);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = this.IntelOptionsCanvasGroup;
                x20 = t2;
                goto L_219DA44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = this.IntelOptionsCanvasGroup;
            x20 = t2;
            L_219DA44:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if (x19 == 0) {
                x0 = t3;
                goto L_219DA70;
            }
            UnityEngine.CanvasGroup.set_interactable(x19, (t3 & 1)); // tail call
            return;
            L_219DA70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x219DA74 Offset: 0x219DA74
        private void DiscoverEverythingButtonClick()
        {
            if (this.TargetFactionOptions == 0) {
                x0 = this;
                goto L_219DAA0;
            }
            t1 = Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.get_Ownership(this.TargetFactionOptions);
            t2 = Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.GetTargetFaction(this.TargetFactionOptions, t1);
            Pixelfactor.IP.UI.Screens.Test.GodModeIntelOptions.DiscoverEverythingFor(t2, t2); // tail call
            return;
            L_219DAA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x219DAA4 Offset: 0x219DAA4
        private void DiscoverEverythingFor(Faction targetFaction)
        {
            if ((*(0x3B0C262) & 1) != 0) {
                x1 = targetFaction;
                x19 = targetFaction;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_219DAFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Target faction is required" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("All objects added to intel database of " /* string literal */);
            *(0x3B0C262) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_219DAFC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_219DB0C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_219DB0C:
            t1 = UnityEngine.Object.op_Equality(targetFaction, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_219DB54;
            }
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = &slot("Target faction is required" /* string literal */);
                goto L_219DB40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = &slot("Target faction is required" /* string literal */);
            L_219DB40:
            UnityEngine.Debug.LogError(MEM64(x19)); // tail call
            return;
            L_219DB54:
            if (x19 == 0) goto L_219DC00;
            if (MEM64(x19 + 0xA0) == 0) {
                x0 = MEM64(x19 + 0xA0);
                goto L_219DC00;
            }
            Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverEverything(MEM64(x19 + 0xA0));
            Pixelfactor.IP.Engine.Factions.Faction.InvalidateTraderTargets(x19);
            if (*(0x3B067FC) != 0) {
                x21 = &slot("All objects added to intel database of " /* string literal */);
                goto L_219DB9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x21 = &slot("All objects added to intel database of " /* string literal */);
            L_219DB9C:
            t2 = Pixelfactor.IP.Engine.Factions.Faction.GetLongNameElseShort(x19);
            t3 = System.String.Concat(MEM64(x21), t2);
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = t3;
                goto L_219DC00;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), t3, 1, 0, 3, 0, 0x202); // tail call
            return;
            L_219DC00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x219DC04 Offset: 0x219DC04
        private void ClearIntelButtonClick()
        {
            if (this.TargetFactionOptions == 0) {
                x0 = this;
                goto L_219DC2C;
            }
            t1 = Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.get_Ownership(this.TargetFactionOptions);
            Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.GetTargetFaction(this.TargetFactionOptions, t1);
            Pixelfactor.IP.UI.Screens.Test.GodModeIntelOptions.ClearIntel(x0); // tail call
            return;
            L_219DC2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x219DC30 Offset: 0x219DC30
        private static void ClearIntel(Faction targetFaction)
        {
            if ((*(0x3B0C263) & 1) != 0) {
                x19 = targetFaction;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_219DC98;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Target faction is required" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" removed" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("All intel for " /* string literal */);
            *(0x3B0C263) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_219DC98:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_219DCA8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_219DCA8:
            t1 = UnityEngine.Object.op_Equality(targetFaction, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_219DCF4;
            }
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = &slot("Target faction is required" /* string literal */);
                goto L_219DCDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = &slot("Target faction is required" /* string literal */);
            L_219DCDC:
            UnityEngine.Debug.LogError(MEM64(x19)); // tail call
            return;
            L_219DCF4:
            if (x19 == 0) goto L_219DDB0;
            if (MEM64(x19 + 0xA0) == 0) {
                x0 = MEM64(x19 + 0xA0);
                goto L_219DDB0;
            }
            Pixelfactor.IP.Engine.Factions.FactionIntel.Clear(MEM64(x19 + 0xA0));
            Pixelfactor.IP.Engine.Factions.Faction.InvalidateTraderTargets(x19);
            if (*(0x3B067FC) != 0) {
                x21 = &slot("All intel for " /* string literal */);
                x22 = &slot(" removed" /* string literal */);
                goto L_219DD44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x21 = &slot("All intel for " /* string literal */);
            x22 = &slot(" removed" /* string literal */);
            L_219DD44:
            t2 = Pixelfactor.IP.Engine.Factions.Faction.GetLongNameElseShort(x19);
            t3 = System.String.Concat(MEM64(x21), t2, MEM64(x22));
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = t3;
                goto L_219DDB0;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), t3, 1, 0, 3, 0, 0x202); // tail call
            return;
            L_219DDB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x219DDB4 Offset: 0x219DDB4
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
