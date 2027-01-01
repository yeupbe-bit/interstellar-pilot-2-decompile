// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.UniverseBlueprintMap
// TypeDefIndex: 389
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.UniverseBlueprintMap
{
    public class UniverseBlueprintMapScreen : ScreenBase
    {
        // ---- Fields ----
        public UniverseBlueprintDrawer UniverseBlueprintDrawer; // 0xA8
        public CreateBlueprintSectorsSeederSettings CreateBlueprintSectorsSeederSettings; // 0xB0
        public WorldGeneratorSettings WorldGeneratorSettings; // 0xB8
        public WorldBlueprint WorldBlueprint; // 0xC0
        public Button RegenerateButton; // 0xC8
        public Func<WorldBlueprint> RegenerateCallback; // 0xD0
        public Button SetSeedValueButton; // 0xD8

        // ---- Methods ----

        // RVA: 0x2184E10 Offset: 0x2184E10
        protected override void awake()
        {
            if ((*(0x3B0C17C) & 1) != 0) {
                x19 = this;
                goto L_2184E58;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseBlueprintMap.UniverseBlueprintMapScreen.RegenerateButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseBlueprintMap.UniverseBlueprintMapScreen.SetSeedValueButtonClick()));
            *(0x3B0C17C) = 1;
            L_2184E58:
            Pixelfactor.IP.UI.Screens.ScreenBase.awake(this);
            if (this.RegenerateButton == 0) goto L_2184F08;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_2184F08;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UniverseBlueprintMap.UniverseBlueprintMapScreen.RegenerateButtonClick()));
            if (MEM64(this.RegenerateButton + 0xF8) == 0) goto L_2184F08;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.RegenerateButton + 0xF8), x0);
            if (this.SetSeedValueButton == 0) goto L_2184F08;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_2184F08;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UniverseBlueprintMap.UniverseBlueprintMapScreen.SetSeedValueButtonClick()));
            if (MEM64(this.SetSeedValueButton + 0xF8) == 0) goto L_2184F08;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.SetSeedValueButton + 0xF8), x0); // tail call
            return;
            L_2184F08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2184F0C Offset: 0x2184F0C
        private void SetSeedValueButtonClick()
        {
            if ((*(0x3B0C17D) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2184F60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.EnterNumber.EnterNumberScreen.EnterNumberConfirmedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseBlueprintMap.UniverseBlueprintMapScreen.EnterSeedValueConfirmed()));
            IL2CPP_RUNTIME_CLASS_INIT("Enter seed value" /* string literal */);
            *(0x3B0C17D) = 1;
            L_2184F60:
            if (*(0x3B067FC) != 0) goto L_2184F80;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_2184F80:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_2185024;
            if (this.WorldGeneratorSettings == 0) goto L_2185024;
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), MEM32(this.WorldGeneratorSettings + 0x28));
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.EnterNumber.EnterNumberScreen.EnterNumberConfirmedHandler));
            if (x0 == 0) goto L_2185024;
            Pixelfactor.IP.UI.Screens.EnterNumber.EnterNumberScreen.EnterNumberConfirmedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UniverseBlueprintMap.UniverseBlueprintMapScreen.EnterSeedValueConfirmed()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowLegacyEnterNumberScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), 0, x0, "Enter seed value" /* string literal */, 0);
            return;
            L_2185024:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2185028 Offset: 0x2185028
        private void UpdateSeedButtonText()
        {
            if ((*(0x3B0C17E) & 1) != 0) {
                x19 = this;
                goto L_218506C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentInChildren<Text>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("Seed: {0}" /* string literal */);
            *(0x3B0C17E) = 1;
            L_218506C:
            if (this.SetSeedValueButton == 0) {
                x0 = this.SetSeedValueButton;
                goto L_21850F0;
            }
            t1 = UnityEngine.Component.GetComponentInChildren<object>(this.SetSeedValueButton);
            if (this.WorldGeneratorSettings == 0) {
                x0 = t1;
                goto L_21850F0;
            }
            local_c = MEM32(this.WorldGeneratorSettings + 0x28);
            il2cpp_helper_0xB0EA88(typeof(int));
            t2 = System.String.Format("Seed: {0}" /* string literal */, x0);
            if (t1 == 0) {
                x0 = t2;
                goto L_21850F0;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(t1) + 0x5E8))(t1, t2, MEM64(MEM64(t1) + 0x5F0), x3, x4, x5, x6, x7);
            return;
            L_21850F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21850F4 Offset: 0x21850F4
        private void EnterSeedValueConfirmed(EnterNumberScreen sender, bool confirmed, Nullable<int> newValue)
        {
            local_8 = newValue;
            if ((*(0x3B0C17F) & 1) != 0) {
                x0 = this;
                x19 = this;
                x2 = confirmed;
                x20 = confirmed;
                x3 = newValue;
                goto L_218512C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_Value()));
            *(0x3B0C17F) = 1;
            L_218512C:
            if ((confirmed & 1) == 0) goto L_2185160;
            t1 = System.Nullable<int>.get_Value((sp + 8));
            if (this.WorldGeneratorSettings == 0) {
                x0 = t1;
                goto L_2185170;
            }
            MEM32(this.WorldGeneratorSettings + 0x28) = t1;
            Pixelfactor.IP.UI.Screens.UniverseBlueprintMap.UniverseBlueprintMapScreen.UpdateSeedButtonText(this);
            Pixelfactor.IP.UI.Screens.UniverseBlueprintMap.UniverseBlueprintMapScreen.TryRegenerate(this);
            L_2185160:
            return;
            L_2185170:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21851BC Offset: 0x21851BC
        private void RegenerateButtonClick()
        {
            t1 = UnityEngine.Random.Range(1, 0xf);
            if (this.WorldGeneratorSettings == 0) {
                x0 = t1;
                goto L_2185254;
            }
            MEM32(this.WorldGeneratorSettings + 0x28) = t1;
            if (this.UniverseBlueprintDrawer == 0) {
                x0 = t1;
                goto L_2185254;
            }
            if (*(0x3B0670E) != 0) {
                x0 = t1;
                x19 = this;
                x20 = MEM64(this.UniverseBlueprintDrawer + 0x68);
                goto L_2185214;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector2));
            *(0x3B0670E) = 1;
            x20 = MEM64(this.UniverseBlueprintDrawer + 0x68);
            L_2185214:
            if (x20 == 0) goto L_2185254;
            MEM64(x20 + 0xB0) = MEM64(MEM64(typeof(UnityEngine.Vector2) + 0xB8));
            if (this.UniverseBlueprintDrawer == 0) goto L_2185254;
            Pixelfactor.IP.UI.Extensions.ScrollRectExtensions.ResetScrollPosition(MEM64(this.UniverseBlueprintDrawer + 0x68));
            Pixelfactor.IP.UI.Screens.UniverseBlueprintMap.UniverseBlueprintMapScreen.TryRegenerate(this); // tail call
            return;
            L_2185254:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2185174 Offset: 0x2185174
        private void TryRegenerate()
        {
            if (this.RegenerateCallback == 0) goto L_21851B4;
            t1 = INDIRECT_CALL(MEM64(this.RegenerateCallback + 0x18))(MEM64(this.RegenerateCallback + 0x40), MEM64(this.RegenerateCallback + 0x28), x2, x3, x4, x5, x6, x7);
            this.WorldBlueprint = t1;
            IL2CPP_WRITE_BARRIER((this + 0xC0), t1);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
            L_21851B4:
            return;
        }

        // RVA: 0x2185258 Offset: 0x2185258
        protected override void refresh()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            if (this.UniverseBlueprintDrawer == 0) {
                x0 = this.UniverseBlueprintDrawer;
                goto L_2185298;
            }
            MEM64(this.UniverseBlueprintDrawer + 0x90) = this.CreateBlueprintSectorsSeederSettings;
            IL2CPP_WRITE_BARRIER((this.UniverseBlueprintDrawer + 0x90), this.CreateBlueprintSectorsSeederSettings);
            if (this.UniverseBlueprintDrawer == 0) {
                x0 = this.UniverseBlueprintDrawer;
                goto L_2185298;
            }
            Pixelfactor.IP.UI.Screens.UniverseBlueprint.UniverseBlueprintDrawer.PopulateSceneItems(this.UniverseBlueprintDrawer, this.WorldBlueprint);
            Pixelfactor.IP.UI.Screens.UniverseBlueprintMap.UniverseBlueprintMapScreen.UpdateSeedButtonText(this); // tail call
            return;
            L_2185298:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21852A0 Offset: 0x21852A0
        public void .ctor()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.ctor(this); // tail call
            return;
        }
    }
}
