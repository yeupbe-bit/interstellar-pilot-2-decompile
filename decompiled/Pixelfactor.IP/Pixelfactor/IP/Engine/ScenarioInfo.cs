// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1126
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class ScenarioInfo : MonoBehaviour
    {
        // ---- Fields ----
        public bool ComingSoon; // 0x18
        public int DateDay; // 0x1C
        public int DateMonth; // 0x20
        public int DateYear; // 0x24
        public int DateMinute; // 0x28
        public int DateHour; // 0x2C
        public string Description; // 0x30
        public Sector InitialScene; // 0x38
        public bool IsTutorial; // 0x40
        public string MissionLog; // 0x48
        public string Objectives; // 0x50
        public Faction PilotFaction; // 0x58
        public string PilotName; // 0x60
        public List<ScenarioInfo> Prereqs; // 0x68
        public string SectorName; // 0x70
        public bool ShowCompletionData; // 0x78
        public bool ShowCompletionDifficultyLevels; // 0x79
        public bool ShowInListWhenLocked; // 0x7A
        public bool ShowInScenarioUI; // 0x7B
        public string TargetSceneName; // 0x80
        public string Title; // 0x88
        public int UniqueId; // 0x90

        // ---- Methods ----

        // RVA: 0x1F23CA0 Offset: 0x1F23CA0
        public string GetPlayerPrefsKey()
        {
            if ((*(0x3B0ABCA) & 1) != 0) {
                x19 = this;
                x20 = &slot("scenario_{0}" /* string literal */);
                x21 = &slot(typeof(int));
                goto L_1F23CEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("scenario_{0}" /* string literal */);
            *(0x3B0ABCA) = 1;
            x20 = &slot("scenario_{0}" /* string literal */);
            x21 = &slot(typeof(int));
            L_1F23CEC:
            local_c = this.UniqueId;
            il2cpp_helper_0xB0EA88(MEM64(x21));
            t1 = System.String.Format(MEM64(x20), x0);
            return t1;
        }

        // RVA: 0x1F23D24 Offset: 0x1F23D24
        public string GetPlayerPrefsCompleteCountKey()
        {
            if ((*(0x3B0ABCB) & 1) != 0) {
                x19 = this;
                x20 = &slot("scenario_complete_count_{0}" /* string literal */);
                x21 = &slot(typeof(int));
                goto L_1F23D70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("scenario_complete_count_{0}" /* string literal */);
            *(0x3B0ABCB) = 1;
            x20 = &slot("scenario_complete_count_{0}" /* string literal */);
            x21 = &slot(typeof(int));
            L_1F23D70:
            local_c = this.UniqueId;
            il2cpp_helper_0xB0EA88(MEM64(x21));
            t1 = System.String.Format(MEM64(x20), x0);
            return t1;
        }

        // RVA: 0x1F23DA8 Offset: 0x1F23DA8
        public void SetCompleted(int completionCombatDifficultyLevel)
        {
            t1 = Pixelfactor.IP.Engine.ScenarioInfo.GetPlayerPrefsCompleteCountKey(this);
            t2 = UnityEngine.PlayerPrefs.GetInt(t1, 0);
            t3 = Pixelfactor.IP.Engine.ScenarioInfo.GetPlayerPrefsCompleteCountKey(this);
            UnityEngine.PlayerPrefs.SetInt(t3, (t2 + 1));
            t4 = Pixelfactor.IP.Engine.ScenarioInfo.GetPlayerPrefsKey(this);
            t5 = UnityEngine.PlayerPrefs.GetInt(t4, -1);
            if (t5 >= completionCombatDifficultyLevel) goto L_1F23E10;
            t6 = Pixelfactor.IP.Engine.ScenarioInfo.GetPlayerPrefsKey(this);
            UnityEngine.PlayerPrefs.SetInt(t6, completionCombatDifficultyLevel);
            L_1F23E10:
            UnityEngine.PlayerPrefs.Save(); // tail call
            return;
        }

        // RVA: 0x1F23E38 Offset: 0x1F23E38
        public int GetCompletedCount()
        {
            Pixelfactor.IP.Engine.ScenarioInfo.GetPlayerPrefsCompleteCountKey(this);
            return UnityEngine.PlayerPrefs.GetInt(x0, 0); // tail call
        }

        // RVA: 0x1F23E50 Offset: 0x1F23E50
        public bool GetIsUnlocked(out ScenarioInfo uncompletedScenario)
        {
            if ((*(0x3B0ABCC) & 1) != 0) {
                x19 = uncompletedScenario;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F23EB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ScenarioInfo>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ScenarioInfo>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ABCC) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F23EB4:
            MEM64(uncompletedScenario) = 0;
            IL2CPP_WRITE_BARRIER(uncompletedScenario, 0);
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F23ED4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F23ED4:
            if (*(0x3B07B16) != 0) goto L_1F23EF4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F23EF4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F23F08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F23F08:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F23FA4;
            if (MEM8(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x270) != 0) goto L_1F23FA8;
            if (this.Prereqs == 0) {
                x0 = this.Prereqs;
                goto L_1F23FA4;
            }
            x0 = this.Prereqs;
            x21 = 0;
            x23 = &slot(methodof(System.Collections.Generic.List<ScenarioInfo>.get_Item()));
            x24 = &slot(typeof(UnityEngine.Object));
            L_1F23F38:
            if (x21 >= MEM32(x0 + 0x18)) goto L_1F23FA8;
            t1 = System.Collections.Generic.List<object>.get_Item(x0, x21);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = t1;
                goto L_1F23F68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = t1;
            L_1F23F68:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_1F23F98;
            if (x22 == 0) {
                x0 = t2;
                goto L_1F23FA4;
            }
            t3 = Pixelfactor.IP.Engine.ScenarioInfo.GetPlayerPrefsKey(x22);
            t4 = UnityEngine.PlayerPrefs.GetInt(t3, -1);
            if (((t4 >> 31) & 1) != 0) goto L_1F23FC0;
            L_1F23F98:
            if (this.Prereqs != 0) {
                x0 = this.Prereqs;
                x21 = (x21 + 1);
                goto L_1F23F38;
            }
            x0 = this.Prereqs;
            L_1F23FA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F23FA8:
            x0 = 1;
            L_1F23FAC:
            return x0;
            L_1F23FC0:
            MEM64(uncompletedScenario) = x22;
            IL2CPP_WRITE_BARRIER(uncompletedScenario, x22);
            x0 = 0;
            goto L_1F23FAC;
        }

        // RVA: 0x1F23FFC Offset: 0x1F23FFC
        public bool GetIsUnlocked()
        {
            if ((*(0x3B0ABCD) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Debug));
                goto L_1F24040;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0ABCD) = 1;
            x20 = &slot(typeof(UnityEngine.Debug));
            L_1F24040:
            local_8 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F24054;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F24054:
            t1 = UnityEngine.Debug.get_isDebugBuild();
            if ((t1 & 1) == 0) goto L_1F240C8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F24078;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F24078:
            if (*(0x3B07B16) != 0) goto L_1F24098;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F24098:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F240AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F240AC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F240EC;
            if (MEM8(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1C8) == 0) goto L_1F240C8;
            x0 = 1;
            goto L_1F240D8;
            L_1F240C8:
            local_8 = 0;
            t2 = Pixelfactor.IP.Engine.ScenarioInfo.GetIsUnlocked(this, (sp + 8));
            x0 = t2;
            L_1F240D8:
            return (x0 & 1);
            L_1F240EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F23FD8 Offset: 0x1F23FD8
        public bool IsCompleted()
        {
            t1 = Pixelfactor.IP.Engine.ScenarioInfo.GetPlayerPrefsKey(this);
            t2 = UnityEngine.PlayerPrefs.GetInt(t1, -1);
            return ((-t2) >> 31);
        }

        // RVA: 0x1F23E20 Offset: 0x1F23E20
        public int GetCompletionDifficultyLevel()
        {
            Pixelfactor.IP.Engine.ScenarioInfo.GetPlayerPrefsKey(this);
            return UnityEngine.PlayerPrefs.GetInt(x0, -1); // tail call
        }

        // RVA: 0x1F240F0 Offset: 0x1F240F0
        public bool IsCompleted(out int completionDifficultyLevel)
        {
            t1 = Pixelfactor.IP.Engine.ScenarioInfo.GetPlayerPrefsKey(this);
            t2 = UnityEngine.PlayerPrefs.GetInt(t1, -1);
            MEM32(completionDifficultyLevel) = t2;
            return ((-t2) >> 31);
        }

        // RVA: 0x1F24120 Offset: 0x1F24120
        public DateTime GetScenarioStartDateTime()
        {
            local_8 = 0;
            System.DateTime.ctor((sp + 8), this.DateYear, this.DateMonth, this.DateDay, this.DateHour, this.DateMinute, 0);
            return 0;
        }

        // RVA: 0x1F24150 Offset: 0x1F24150
        public void .ctor()
        {
            if ((*(0x3B0ABCE) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<ScenarioInfo>));
                x21 = &slot("Unknown" /* string literal */);
                goto L_1F241A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ScenarioInfo>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ScenarioInfo>));
            IL2CPP_RUNTIME_CLASS_INIT("Unknown" /* string literal */);
            *(0x3B0ABCE) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<ScenarioInfo>));
            x21 = &slot("Unknown" /* string literal */);
            L_1F241A8:
            this.DateDay = f0;
            this.DateYear = 0x8bc;
            this.PilotName = MEM64(x21);
            IL2CPP_WRITE_BARRIER((this + 0x60), MEM64(x21));
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1F24220;
            System.Collections.Generic.List<object>.ctor(x0);
            this.Prereqs = x0;
            IL2CPP_WRITE_BARRIER((this + 0x68), x0);
            this.ShowCompletionData = 0x1010101;
            this.UniqueId = -1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1F24220:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
