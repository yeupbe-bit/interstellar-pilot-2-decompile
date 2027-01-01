// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.MissionObjectives
// TypeDefIndex: 1767
// ============================================================================
namespace Pixelfactor.IP.Engine.MissionObjectives
{
    public class MissionObjective : MonoBehaviour
    {
        // ---- Fields ----
        public int UniqueId; // 0x18
        public string Description; // 0x20
        public bool IsOptional; // 0x28
        public int Order; // 0x2C
        public string Title; // 0x30
        private List<SectorTarget> relatedSceneTargets; // 0x38
        private EngineASX engine; // 0x40
        public bool IsComplete; // 0x48
        private Mission mission; // 0x50
        private int objectiveIndex; // 0x58
        public bool ShowInJournal; // 0x5C
        public bool Success; // 0x5D
        private bool hasInit; // 0x5E

        // ---- Methods ----

        // RVA: 0x2076B84 Offset: 0x2076B84
        public EngineASX get_Engine()
        {
            return this.engine;
        }

        // RVA: 0x2076B8C Offset: 0x2076B8C
        public Mission get_Mission()
        {
            return this.mission;
        }

        // RVA: 0x2076B94 Offset: 0x2076B94
        public int get_ObjectiveIndex()
        {
            return this.objectiveIndex;
        }

        // RVA: 0x2076B9C Offset: 0x2076B9C
        public void Init(Mission mission)
        {
            if ((*(0x3B0B72A) & 1) != 0) {
                x1 = mission;
                x19 = this;
                x20 = mission;
                goto L_2076BDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<MissionObjective>.IndexOf()));
            *(0x3B0B72A) = 1;
            L_2076BDC:
            if (this.hasInit == 0) goto L_2076BF4;
            return;
            L_2076BF4:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2076C0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2076C0C:
            if (*(0x3B067FB) != 0) goto L_2076C2C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2076C2C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2076C40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2076C40:
            this.engine = MEM64(MEM64(x0 + 0xB8) + 0x10);
            IL2CPP_WRITE_BARRIER((this + 0x40), MEM64(MEM64(x0 + 0xB8) + 0x10));
            this.mission = mission;
            IL2CPP_WRITE_BARRIER((this + 0x50), mission);
            if (MEM64((this + 0x50)) == 0) goto L_2076CD0;
            if (MEM64(MEM64((this + 0x50)) + 0x60) == 0) {
                x0 = MEM64(MEM64((this + 0x50)) + 0x60);
                goto L_2076CD0;
            }
            t1 = System.Collections.Generic.List<object>.IndexOf(MEM64(MEM64((this + 0x50)) + 0x60), this);
            this.objectiveIndex = t1;
            if (((this.UniqueId >> 31) & 1) == 0) {
                x21 = (this + 0x40);
                goto L_2076CB0;
            }
            if (MEM64((this + 0x40)) == 0) {
                x0 = MEM64((this + 0x40));
                goto L_2076CD0;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.GetUniqueMissionObjectiveId(MEM64((this + 0x40)));
            this.UniqueId = t2;
            x21 = (this + 0x40);
            L_2076CB0:
            if (MEM64(x21) == 0) {
                x0 = MEM64(x21);
                goto L_2076CD0;
            }
            Pixelfactor.IP.Engine.EngineASX.RegisterMissionObjective(MEM64(x21), this); // tail call
            return;
            L_2076CD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2076CD4 Offset: 0x2076CD4
        public void Complete(bool success)
        {
            if ((*(0x3B0B72B) & 1) != 0) {
                x1 = success;
                x19 = this;
                x20 = success;
                goto L_2076D04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<Mission>()));
            *(0x3B0B72B) = 1;
            L_2076D04:
            if (this.IsComplete == 0) goto L_2076D18;
            return;
            L_2076D18:
            this.IsComplete = 1;
            Pixelfactor.IP.Engine.MissionObjectives.MissionObjective.MakeActive(this);
            this.Success = (success & 1);
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2076D84;
            }
            UnityEngine.GameObject.SetActive(t1, 0);
            t2 = UnityEngine.Component.get_gameObject(this);
            t3 = Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<object>(t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_2076D84;
            }
            Pixelfactor.IP.Engine.Mission.OnObjectiveComplete(t3, this, this.Success); // tail call
            return;
            L_2076D84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2076D88 Offset: 0x2076D88
        public void MakeActive()
        {
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2076DE0;
            }
            t2 = UnityEngine.GameObject.get_activeSelf(t1);
            if ((t2 & 1) != 0) {
                x19 = this;
                goto L_2076DB8;
            }
            if (this.IsComplete != 0) goto L_2076DB8;
            Pixelfactor.IP.Engine.MissionObjectives.MissionObjective.OnNewActiveIncompleteObjective(this);
            L_2076DB8:
            this.ShowInJournal = 1;
            t3 = UnityEngine.Component.get_gameObject(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_2076DE0;
            }
            UnityEngine.GameObject.SetActive(t3, 1); // tail call
            return;
            L_2076DE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2076DE4 Offset: 0x2076DE4
        private void OnNewActiveIncompleteObjective()
        {
            if ((*(0x3B0B72C) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2076E2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.DocKMenuRequestData));
            IL2CPP_RUNTIME_CLASS_INIT(" \"{0}\"" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("New Objective" /* string literal */);
            *(0x3B0B72C) = 1;
            L_2076E2C:
            if (this.mission == 0) goto L_2076F4C;
            if (MEM8(this.mission + 0x18) == 0) goto L_2076F3C;
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_2076F4C;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t1 == 0) {
                x0 = t1;
                goto L_2076F4C;
            }
            if (MEM8(t1 + 0x4E1) == 0) goto L_2076F3C;
            t2 = System.String.IsNullOrEmpty(this.Title);
            if ((t2 & 1) != 0) {
                x0 = t2;
                x20 = "New Objective" /* string literal */;
                goto L_2076EA0;
            }
            t3 = System.String.Format(" \"{0}\"" /* string literal */, this.Title);
            t4 = System.String.Concat("New Objective" /* string literal */, t3);
            x0 = t4;
            x20 = t4;
            L_2076EA0:
            if (*(0x3B067FC) != 0) goto L_2076EC0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_2076EC0:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_2076F4C;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.DocKMenuRequestData));
            if (x0 == 0) goto L_2076F4C;
            Pixelfactor.IP.Engine.DocKMenuRequestData.ctor(x0);
            MEM32(x0 + 0x10) = 1;
            MEM64(x0 + 0x18) = this.mission;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), this.mission);
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60) == 0) goto L_2076F4C;
            Pixelfactor.IP.UI.HudQuickMsg.AddMessage(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60), x20, x0, 0); // tail call
            return;
            L_2076F3C:
            return;
            L_2076F4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2076F50 Offset: 0x2076F50
        public List<SectorTarget> get_RelatedSceneTargets()
        {
            return this.relatedSceneTargets;
        }

        // RVA: 0x2076F58 Offset: 0x2076F58
        public void SafeDestroy()
        {
            if ((*(0x3B0B72D) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2076F8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B72D) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2076F8C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.engine;
                goto L_2076FA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.engine;
            L_2076FA0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2076FD0;
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_2076FDC;
            }
            Pixelfactor.IP.Engine.EngineASX.DeregisterMissionObjective(this.engine, this);
            this.UniqueId = -1;
            L_2076FD0:
            return;
            L_2076FDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2076FE0 Offset: 0x2076FE0
        public void AutoNameGameObject()
        {
            if ((*(0x3B0B72E) & 1) != 0) {
                x19 = this;
                x20 = &slot("MissionObjective_{0}" /* string literal */);
                x21 = &slot(typeof(int));
                goto L_207702C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("MissionObjective_{0}" /* string literal */);
            *(0x3B0B72E) = 1;
            x20 = &slot("MissionObjective_{0}" /* string literal */);
            x21 = &slot(typeof(int));
            L_207702C:
            local_c = this.UniqueId;
            il2cpp_helper_0xB0EA88(MEM64(x21));
            t1 = System.String.Format(MEM64(x20), x0);
            UnityEngine.Object.set_name(this, t1);
            return;
        }

        // RVA: 0x2077074 Offset: 0x2077074
        public void .ctor()
        {
            if ((*(0x3B0B72F) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<SectorTarget>));
                goto L_20770B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorTarget>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<SectorTarget>));
            *(0x3B0B72F) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<SectorTarget>));
            L_20770B4:
            this.UniqueId = -1;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_207710C;
            System.Collections.Generic.List<object>.ctor(x0);
            this.relatedSceneTargets = x0;
            IL2CPP_WRITE_BARRIER((this + 0x38), x0);
            this.objectiveIndex = -1;
            this.ShowInJournal = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_207710C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
