// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.UniverseSelect
// TypeDefIndex: 369
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.UniverseSelect
{
    public class UniverseSelectScreen : ScreenBase
    {
        // ---- Fields ----
        public UniverseSelectList ScenarioList; // 0xA8
        public Button NextButton; // 0xB0
        public List<ScenarioInfo> AvailableScenarios; // 0xB8

        // ---- Methods ----

        // RVA: 0x2176FE8 Offset: 0x2176FE8
        public void Next()
        {
            if ((*(0x3B0C0F5) & 1) != 0) {
                x19 = this;
                goto L_217703C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ScenarioInfo>.get_FirstSelectedItem()));
            IL2CPP_RUNTIME_CLASS_INIT("Unchartered Space" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Alpha version: this feature is temporarily unavailable" /* string literal */);
            *(0x3B0C0F5) = 1;
            L_217703C:
            if (this.ScenarioList == 0) {
                x0 = this.ScenarioList;
                goto L_217715C;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ScenarioList);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ScenarioInfo>.get_FirstSelectedItem()));
                goto L_2177074;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ScenarioInfo>.get_FirstSelectedItem()));
            L_2177074:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2177114;
            if (this.ScenarioList == 0) {
                x0 = this.ScenarioList;
                goto L_217715C;
            }
            t3 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ScenarioList);
            if (t3 == 0) {
                x0 = t3;
                goto L_217715C;
            }
            t4 = System.String.op_Inequality(MEM64(t3 + 0x88), "Unchartered Space" /* string literal */);
            if (*(0x3B067FC) != 0) {
                x20 = t4;
                goto L_21770D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x20 = t4;
            L_21770D8:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_217715C;
            }
            if ((x20 & 1) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_2177124;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), "Alpha version: this feature is temporarily unavailable" /* string literal */); // tail call
            return;
            L_2177114:
            return;
            L_2177124:
            if (this.ScenarioList == 0) goto L_217715C;
            t5 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ScenarioList);
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowUniverseGameTypeScreen(MEM64(x0 + 0x58), t5, 0); // tail call
            return;
            L_217715C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2177160 Offset: 0x2177160
        protected override void awake()
        {
            if ((*(0x3B0C0F6) & 1) != 0) {
                x19 = this;
                goto L_21771C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ScenarioInfo>.add_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<ScenarioInfo>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseSelect.UniverseSelectScreen.GameTypeList_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseSelect.UniverseSelectScreen.Next()));
            *(0x3B0C0F6) = 1;
            L_21771C0:
            Pixelfactor.IP.UI.Screens.ScreenBase.awake(this);
            if (this.NextButton == 0) goto L_2177278;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_2177278;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UniverseSelect.UniverseSelectScreen.Next()));
            if (MEM64(this.NextButton + 0xF8) == 0) goto L_2177278;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.NextButton + 0xF8), x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<ScenarioInfo>));
            if (x0 == 0) goto L_2177278;
            Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UniverseSelect.UniverseSelectScreen.GameTypeList_SelectedItemChanged()));
            if (this.ScenarioList == 0) goto L_2177278;
            Pixelfactor.IP.UI.ScrollList<object>.add_SelectedItemChanged(this.ScenarioList, x0); // tail call
            return;
            L_2177278:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217727C Offset: 0x217727C
        protected override void start()
        {
            if ((*(0x3B0C0F7) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.TrimNulls<ScenarioInfo>()));
                goto L_21772B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.TrimNulls<ScenarioInfo>()));
            *(0x3B0C0F7) = 1;
            x20 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.TrimNulls<ScenarioInfo>()));
            L_21772B0:
            Pixelfactor.IP.UI.Screens.ScreenBase.start(this);
            Pixelfactor.Unity.Utils.CollectionExtensions.TrimNulls<object>(this.AvailableScenarios);
            if (this.ScenarioList == 0) {
                x0 = this.ScenarioList;
                goto L_21772E8;
            }
            goto MEM64(MEM64(this.ScenarioList) + 0x1E8); // indirect jump / switch
            L_21772E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21772EC Offset: 0x21772EC
        private void GameTypeList_SelectedItemChanged(ScrollList<ScenarioInfo> sender, ScenarioInfo oldItem, ScenarioInfo newItem)
        {
            return;
        }

        // RVA: 0x21772F0 Offset: 0x21772F0
        public void .ctor()
        {
            if ((*(0x3B0C0F8) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<ScenarioInfo>));
                goto L_2177330;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ScenarioInfo>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ScenarioInfo>));
            *(0x3B0C0F8) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<ScenarioInfo>));
            L_2177330:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2177374;
            System.Collections.Generic.List<object>.ctor(x0);
            this.AvailableScenarios = x0;
            IL2CPP_WRITE_BARRIER((this + 0xB8), x0);
            Pixelfactor.IP.UI.Screens.ScreenBase.ctor(this); // tail call
            return;
            L_2177374:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
