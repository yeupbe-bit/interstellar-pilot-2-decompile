// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 162
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class LoadGameItemUI : ScrollListItem<EngineSaveGameHeader>
    {
        // ---- Fields ----
        public TextMeshProUGUI DateLabel; // 0x38
        public TextMeshProUGUI ScenarioNameLabel; // 0x40
        public Graphic DisabledIndicator; // 0x48
        public Graphic IsAutoSaveGraphic; // 0x50
        public Graphic PermadeathGraphic; // 0x58

        // ---- Methods ----

        // RVA: 0x1F86AA4 Offset: 0x1F86AA4
        public override void Refresh()
        {
            if ((*(0x3B0AFD9) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<EngineSaveGameHeader>.Refresh()));
                goto L_1F86B50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<EngineSaveGameHeader>.Refresh()));
            IL2CPP_RUNTIME_CLASS_INIT("dd-MMM-yyyy H:mm" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" scenario is no longer valid" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0} (Day {1:N0})" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Unknown scenario id: " /* string literal */);
            *(0x3B0AFD9) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<EngineSaveGameHeader>.Refresh()));
            L_1F86B50:
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this);
            if (MEM64(this + 0x18) == 0) goto L_1F86DF0;
            if (this.IsAutoSaveGraphic == 0) {
                x0 = this.IsAutoSaveGraphic;
                goto L_1F86E08;
            }
            UnityEngine.Behaviour.set_enabled(this.IsAutoSaveGraphic, MEM8(MEM64(this + 0x18) + 0x34));
            if (MEM64(this + 0x18) == 0) goto L_1F86E08;
            t1 = System.DateTime.ToString((MEM64(this + 0x18) + 0x70), "dd-MMM-yyyy H:mm" /* string literal */);
            if (this.DateLabel == 0) {
                x0 = t1;
                goto L_1F86E08;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.DateLabel) + 0x558))(this.DateLabel, t1, MEM64(MEM64(this.DateLabel) + 0x560), x3, x4, x5, x6, x7);
            if (MEM64(this + 0x18) == 0) {
                x0 = t2;
                goto L_1F86E08;
            }
            if (this.PermadeathGraphic == 0) {
                x0 = this.PermadeathGraphic;
                goto L_1F86E08;
            }
            UnityEngine.Behaviour.set_enabled(this.PermadeathGraphic, MEM8(MEM64(this + 0x18) + 0x78));
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F86BEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F86BEC:
            if (*(0x3B067FB) != 0) goto L_1F86C0C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F86C0C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F86C20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F86C20:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F86E08;
            if (MEM64(this + 0x18) == 0) goto L_1F86E08;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x718) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x718);
                goto L_1F86E08;
            }
            t3 = Pixelfactor.IP.Engine.DateAndTimeUtils.GetGameWorldDay(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x718), 0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = t3;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F86C68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = t3;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F86C68:
            if (*(0x3B07B16) != 0) goto L_1F86C88;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F86C88:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F86C9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F86C9C:
            if (MEM64(this + 0x18) == 0) goto L_1F86E08;
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F86E08;
            }
            t4 = Pixelfactor.IP.Engine.GameController.GetScenarioInfoById(MEM64(MEM64(x0 + 0xB8) + 0x8), MEM32(MEM64(this + 0x18) + 0x60));
            if (MEM64(this + 0x18) == 0) {
                x0 = t4;
                goto L_1F86E08;
            }
            t5 = Pixelfactor.IP.UI.LoadGameItemUI.GetActualTitle(MEM64(MEM64(this + 0x18) + 0x90), t4);
            local_c = x20;
            il2cpp_helper_0xB0EA88(typeof(int));
            t6 = System.String.Format("{0} (Day {1:N0})" /* string literal */, t5, x0);
            if (this.ScenarioNameLabel == 0) {
                x0 = t6;
                goto L_1F86E08;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(this.ScenarioNameLabel) + 0x558))(this.ScenarioNameLabel, t6, MEM64(MEM64(this.ScenarioNameLabel) + 0x560), x3, x4, x5, x6, x7);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t4;
                goto L_1F86D48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t4;
            L_1F86D48:
            t8 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t8 & 1) == 0) goto L_1F86DC4;
            if (MEM64(this + 0x18) == 0) {
                x0 = t8;
                goto L_1F86E08;
            }
            t9 = System.Int32.ToString((MEM64(this + 0x18) + 0x60));
            t10 = System.String.Concat("Unknown scenario id: " /* string literal */, t9, " scenario is no longer valid" /* string literal */);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = t10;
                goto L_1F86DB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = t10;
            L_1F86DB8:
            UnityEngine.Debug.LogError(x20);
            L_1F86DC4:
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_1F86E08;
            }
            t11 = Pixelfactor.IP.Engine.EngineSaveGameHeader.get_CanBeLoaded(MEM64(this + 0x18));
            if (this.DisabledIndicator == 0) {
                x0 = t11;
                goto L_1F86E08;
            }
            UnityEngine.Behaviour.set_enabled(this.DisabledIndicator, ((-t11) & 1));
            L_1F86DF0:
            return;
            L_1F86E08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F86E0C Offset: 0x1F86E0C
        public static string GetActualTitle(string scenarioTitle, ScenarioInfo scenarioInfo)
        {
            if ((*(0x3B0AFDA) & 1) != 0) {
                x19 = scenarioInfo;
                x20 = scenarioTitle;
                goto L_1F86E48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Unknown scenario" /* string literal */);
            *(0x3B0AFDA) = 1;
            L_1F86E48:
            t1 = System.String.IsNullOrWhiteSpace(scenarioTitle);
            if ((t1 & 1) == 0) goto L_1F86E9C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) goto L_1F86E70;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            L_1F86E70:
            t2 = UnityEngine.Object.op_Inequality(scenarioInfo, 0);
            if ((t2 & 1) == 0) goto L_1F86E90;
            if (scenarioInfo == 0) {
                x0 = t2;
                goto L_1F86EAC;
            }
            x20 = MEM64(scenarioInfo + 0x88);
            goto L_1F86E9C;
            L_1F86E90:
            x20 = "Unknown scenario" /* string literal */;
            L_1F86E9C:
            return x20;
            L_1F86EAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F86EB0 Offset: 0x1F86EB0
        public void .ctor()
        {
            if ((*(0x3B0AFDB) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<EngineSaveGameHeader>..ctor()));
                goto L_1F86EE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<EngineSaveGameHeader>..ctor()));
            *(0x3B0AFDB) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<EngineSaveGameHeader>..ctor()));
            L_1F86EE4:
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }
    }
}
