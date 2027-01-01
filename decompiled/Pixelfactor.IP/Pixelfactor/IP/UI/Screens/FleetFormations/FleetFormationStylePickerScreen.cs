// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.FleetFormations
// TypeDefIndex: 761
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.FleetFormations
{
    public class FleetFormationStylePickerScreen : EngineScreen
    {
        // ---- Fields ----
        public Action<FleetFormationStylePickerScreen, FleetFormationStyle> Callback; // 0xB8
        public FleetFormationStyleList FleetFormationStyleList; // 0xC0
        public Button OkButton; // 0xC8
        public FleetFormationStyle DefaultItem; // 0xD0

        // ---- Methods ----

        // RVA: 0x1E8559C Offset: 0x1E8559C
        protected override void awake()
        {
            if ((*(0x3B0A56E) & 1) != 0) {
                x19 = this;
                goto L_1E855D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.FleetFormations.FleetFormationStylePickerScreen.OkButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0A56E) = 1;
            L_1E855D4:
            Pixelfactor.IP.UI.EngineScreen.awake(this);
            if (this.OkButton == 0) goto L_1E85638;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E85638;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.FleetFormations.FleetFormationStylePickerScreen.OkButtonClick()));
            if (MEM64(this.OkButton + 0xF8) == 0) goto L_1E85638;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.OkButton + 0xF8), x0); // tail call
            return;
            L_1E85638:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8563C Offset: 0x1E8563C
        protected override void refresh()
        {
            if ((*(0x3B0A56F) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1E8568C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<FleetFormationStyle>.set_FirstSelectedItem()));
            *(0x3B0A56F) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1E8568C:
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.FleetFormationStyleList;
                goto L_1E856AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.FleetFormationStyleList;
            L_1E856AC:
            if (*(0x3B07B16) != 0) goto L_1E856CC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1E856CC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1E856E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1E856E0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1E8577C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1E8577C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x130) == 0) goto L_1E8577C;
            if (x20 == 0) goto L_1E8577C;
            t1 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x1E8))(x20, MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x130) + 0x20), MEM64(MEM64(x20) + 0x1F0), x3, x4, x5, x6, x7);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.DefaultItem;
                goto L_1E85730;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.DefaultItem;
            L_1E85730:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1E8576C;
            if (this.FleetFormationStyleList == 0) {
                x0 = this.FleetFormationStyleList;
                goto L_1E8577C;
            }
            Pixelfactor.IP.UI.ScrollList<object>.set_FirstSelectedItem(this.FleetFormationStyleList, this.DefaultItem); // tail call
            return;
            L_1E8576C:
            return;
            L_1E8577C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E85780 Offset: 0x1E85780
        private void OkButtonClick()
        {
            if ((*(0x3B0A570) & 1) != 0) {
                x19 = this;
                goto L_1E857AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<FleetFormationStyle>.get_FirstSelectedItem()));
            *(0x3B0A570) = 1;
            L_1E857AC:
            if (this.Callback == 0) goto L_1E857F0;
            if (this.FleetFormationStyleList == 0) {
                x0 = this.FleetFormationStyleList;
                goto L_1E857FC;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.FleetFormationStyleList);
            goto MEM64(this.Callback + 0x18); // indirect jump / switch
            L_1E857F0:
            return;
            L_1E857FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E85800 Offset: 0x1E85800
        public void .ctor()
        {
            Pixelfactor.IP.UI.EngineScreen.ctor(this); // tail call
            return;
        }
    }
}
