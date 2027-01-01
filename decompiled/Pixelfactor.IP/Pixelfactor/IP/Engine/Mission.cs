// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1317
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class Mission : MonoBehaviour, IUnique
    {
        // ---- Fields ----
        public bool BroadcastMessages; // 0x18
        public bool IsPrimary; // 0x19
        public string Title; // 0x20
        public float CompletionOpinionChange; // 0x28
        private bool completionSuccess; // 0x2C
        public MissionStage CurrentStage; // 0x30
        private EngineASX engine; // 0x38
        public Faction MissionGiverFaction; // 0x40
        private Faction ownerFaction; // 0x48
        public float FailureOpinionChange; // 0x50
        private bool isFinished; // 0x54
        public int MissionRewardCredits; // 0x58
        public int MissionProfitCredits; // 0x5C
        public List<MissionObjective> Objectives; // 0x60
        public List<MissionStage> Stages; // 0x68
        public bool ShowInJournal; // 0x70
        private double startTime; // 0x78
        private float lastChangedStateTime; // 0x80
        private int uniqueId; // 0x84
        private static HashSet<int> addedUnitsFromObjectives; // 0x0

        // ---- Methods ----

        // RVA: 0x1FA9408 Offset: 0x1FA9408
        public virtual MissionType get_MissionType()
        {
            return 0;
        }

        // RVA: 0x1FA9410 Offset: 0x1FA9410
        public bool get_DynamicMission()
        {
            t1 = INDIRECT_CALL(MEM64(this.addedUnitsFromObjectives + 0x198))(this, MEM64(this.addedUnitsFromObjectives + 0x1A0), x2, x3, x4, x5, x6, x7);
            return (t1 != 0 ? 1 : 0);
        }

        // RVA: 0x1FA9430 Offset: 0x1FA9430
        public EngineASX get_Engine()
        {
            return this.engine;
        }

        // RVA: 0x1FA9438 Offset: 0x1FA9438
        private void set_Engine(EngineASX value)
        {
            if ((*(0x3B0B164) & 1) != 0) {
                x1 = value;
                x19 = this;
                x21 = value;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1FA9474;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B164) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1FA9474:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = (this + 0x38);
                x22 = this.engine;
                goto L_1FA948C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = (this + 0x38);
            x22 = this.engine;
            L_1FA948C:
            t1 = UnityEngine.Object.op_Inequality(x22, value);
            if ((t1 & 1) == 0) goto L_1FA9550;
            MEM64(x20) = value;
            IL2CPP_WRITE_BARRIER(x20, value);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(x20);
                goto L_1FA94C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(x20);
            L_1FA94C4:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_1FA94EC;
            if (x22 == 0) {
                x0 = t2;
                goto L_1FA9560;
            }
            Pixelfactor.IP.Engine.EngineASX.DeregisterMission(x22, this);
            L_1FA94EC:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x20);
                goto L_1FA9500;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x20);
            L_1FA9500:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_1FA9550;
            if (((this.uniqueId >> 31) & 1) == 0) goto L_1FA9530;
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1FA9560;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.GetUniqueMissionId(MEM64(x20));
            this.uniqueId = t4;
            L_1FA9530:
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1FA9560;
            }
            Pixelfactor.IP.Engine.EngineASX.RegisterMission(MEM64(x20), this); // tail call
            return;
            L_1FA9550:
            return;
            L_1FA9560:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA9564 Offset: 0x1FA9564
        public virtual bool get_ManualCompletionEnabled()
        {
            return 0;
        }

        // RVA: 0x1FA956C Offset: 0x1FA956C
        public bool get_IsFinished()
        {
            return this.isFinished;
        }

        // RVA: 0x1FA9574 Offset: 0x1FA9574
        public void set_IsFinished(bool value)
        {
            this.isFinished = (value & 1);
            return;
        }

        // RVA: 0x1FA9580 Offset: 0x1FA9580
        public double get_StartTime()
        {
            return this;
        }

        // RVA: 0x1FA9588 Offset: 0x1FA9588
        public void set_StartTime(double value)
        {
            this.startTime = f0;
            return;
        }

        // RVA: 0x1FA9590 Offset: 0x1FA9590
        public bool get_CompletionSuccess()
        {
            return this.completionSuccess;
        }

        // RVA: 0x1FA9598 Offset: 0x1FA9598
        public void set_CompletionSuccess(bool value)
        {
            this.completionSuccess = (value & 1);
            return;
        }

        // RVA: 0x1FA95A4 Offset: 0x1FA95A4
        public WorldBase get_World()
        {
            if ((*(0x3B0B165) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1FA95D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B165) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1FA95D8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.engine;
                goto L_1FA95EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.engine;
            L_1FA95EC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_1FA9614;
            }
            if (this.engine == 0) {
                x0 = 0;
                goto L_1FA9620;
            }
            x0 = MEM64(this.engine + 0x678);
            L_1FA9614:
            return x0;
            L_1FA9620:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA9624 Offset: 0x1FA9624
        public int get_UniqueId()
        {
            return this.uniqueId;
        }

        // RVA: 0x1FA962C Offset: 0x1FA962C
        public void set_UniqueId(int value)
        {
            this.uniqueId = value;
            return;
        }

        // RVA: 0x1FA9634 Offset: 0x1FA9634
        public virtual bool get_AllowAbortMission()
        {
            t1 = INDIRECT_CALL(MEM64(this.addedUnitsFromObjectives + 0x198))(this, MEM64(this.addedUnitsFromObjectives + 0x1A0), x2, x3, x4, x5, x6, x7);
            return (t1 != 0 ? 1 : 0);
        }

        // RVA: 0x1FA9654 Offset: 0x1FA9654
        public void Init()
        {
            if ((*(0x3B0B166) & 1) != 0) {
                x19 = this;
                goto L_1FA96A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<MissionObjective>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<MissionStage>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<MissionStage>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<MissionObjective>));
            *(0x3B0B166) = 1;
            L_1FA96A4:
            Pixelfactor.IP.Engine.Mission.FindEngine(this);
            if (this.Objectives != 0) goto L_1FA96F0;
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<MissionObjective>));
            if (x0 == 0) goto L_1FA974C;
            System.Collections.Generic.List<object>.ctor(x0);
            MEM64((this + 0x60)) = x0;
            IL2CPP_WRITE_BARRIER((this + 0x60), x0);
            L_1FA96F0:
            if (this.Stages != 0) goto L_1FA9734;
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<MissionStage>));
            if (x0 == 0) goto L_1FA974C;
            System.Collections.Generic.List<object>.ctor(x0);
            MEM64((this + 0x68)) = x0;
            IL2CPP_WRITE_BARRIER((this + 0x68), x0);
            L_1FA9734:
            goto MEM64(this.addedUnitsFromObjectives + 0x1C8); // indirect jump / switch
            L_1FA974C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA97E0 Offset: 0x1FA97E0
        public void RecordStartTime()
        {
            if (this.engine == 0) {
                x0 = this;
                goto L_1FA97FC;
            }
            this.startTime = MEM64(this.engine + 0x600);
            return;
            L_1FA97FC:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x1FA9800 Offset: 0x1FA9800
        public void InitObjectives()
        {
            if ((*(0x3B0B167) & 1) != 0) {
                x19 = this;
                goto L_1FA9880;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<MissionObjective>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<MissionObjective>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<MissionObjective>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<MissionObjective>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: Mission contains a null objective" /* string literal */);
            *(0x3B0B167) = 1;
            L_1FA9880:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.Objectives == 0) {
                x0 = this.Objectives;
                goto L_1FA998C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.Objectives);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<MissionObjective>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<MissionObjective>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            x24 = &slot("{0}: Mission contains a null objective" /* string literal */);
            x25 = &slot(typeof(UnityEngine.Debug));
            L_1FA98DC:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FA9964;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = 0x3b0b000;
                goto L_1FA9900;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = 0x3b0b000;
            L_1FA9900:
            t3 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FA994C;
            }
            t4 = System.String.Format(MEM64(x24), this);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = t4;
                goto L_1FA9938;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = t4;
            L_1FA9938:
            UnityEngine.Debug.LogError(x20, this);
            goto L_1FA98DC;
            L_1FA994C:
            if (x20 == 0) goto L_1FA9988;
            Pixelfactor.IP.Engine.MissionObjectives.MissionObjective.Init(x20, this);
            goto L_1FA98DC;
            L_1FA9964:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1FA9970:
            return;
            L_1FA9988:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FA998C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FA99A4;
            L_1FA99A4:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FA99D8;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) == 0) goto L_1FA9970;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_1FA99D8:
            x20 = 0;
            goto L_1FA99E4;
            L_1FA99E4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1FA99FC;
            _Unwind_Resume(x19);
            L_1FA99FC:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FA9A08 Offset: 0x1FA9A08
        protected virtual void OnInit()
        {
            return;
        }

        // RVA: 0x1FA9750 Offset: 0x1FA9750
        public void FindEngine()
        {
            if ((*(0x3B0B168) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FA9784;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0B168) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FA9784:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FA9794;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FA9794:
            if (*(0x3B067FB) != 0) goto L_1FA97B4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FA97B4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FA97C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FA97C8:
            Pixelfactor.IP.Engine.Mission.set_Engine(this, MEM64(MEM64(x0 + 0xB8) + 0x10)); // tail call
            return;
        }

        // RVA: 0x1FA9A0C Offset: 0x1FA9A0C
        public void UpdateObjectiveState()
        {
            if ((*(0x3B0B169) & 1) != 0) {
                x19 = this;
                goto L_1FA9A48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<MissionObjective>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<MissionObjective>.get_Item()));
            *(0x3B0B169) = 1;
            L_1FA9A48:
            if (this.isFinished != 0) goto L_1FA9AE4;
            t1 = Pixelfactor.IP.Engine.Mission.get_World(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FA9ABC;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(t1) + 0x1A8))(t1, this, MEM64(MEM64(t1) + 0x1B0), x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) goto L_1FA9AE4;
            if (this.Objectives == 0) {
                x0 = this.Objectives;
                goto L_1FA9ABC;
            }
            x0 = this.Objectives;
            x20 = 0;
            x21 = 0;
            x22 = &slot(methodof(System.Collections.Generic.List<MissionObjective>.get_Item()));
            L_1FA9A88:
            if (x20 >= MEM32(x0 + 0x18)) goto L_1FA9AC0;
            t3 = System.Collections.Generic.List<object>.get_Item(x0, x20);
            if (t3 == 0) {
                x0 = t3;
                goto L_1FA9ABC;
            }
            if (this.Objectives != 0) {
                x0 = this.Objectives;
                x20 = (x20 + 1);
                x21 = (x21 + (MEM8(t3 + 0x48) ^ 1));
                goto L_1FA9A88;
            }
            x0 = this.Objectives;
            x21 = (x21 + (MEM8(t3 + 0x48) ^ 1));
            L_1FA9ABC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FA9AC0:
            if (x21 != 0) goto L_1FA9AE4;
            if (this.isFinished != 0) goto L_1FA9AE4;
            Pixelfactor.IP.Engine.Mission.Finish(this, 1); // tail call
            return;
            L_1FA9AE4:
            return;
        }

        // RVA: 0x1FA9E88 Offset: 0x1FA9E88
        public void OnObjectiveComplete(MissionObjective objective, bool success)
        {
            t1 = UnityEngine.Time.get_time();
            this.lastChangedStateTime = t1;
            t2 = Pixelfactor.IP.Engine.Mission.get_World(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_1FA9EFC;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(t2) + 0x1B8))(t2, this, objective, (success & 1), MEM64(MEM64(t2) + 0x1C0), x5, x6, x7);
            if ((success & 1) != 0) goto L_1FA9EDC;
            if (objective == 0) {
                x0 = t3;
                goto L_1FA9EFC;
            }
            if (MEM8(objective + 0x28) == 0) {
                x19 = this;
                goto L_1FA9EE8;
            }
            L_1FA9EDC:
            return;
            L_1FA9EE8:
            Pixelfactor.IP.Engine.Mission.Finish(this, 0); // tail call
            return;
            L_1FA9EFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA9F1C Offset: 0x1FA9F1C
        public void ForceAccomplished()
        {
            Pixelfactor.IP.Engine.Mission.Finish(this, 1); // tail call
            return;
        }

        // RVA: 0x1FA9F24 Offset: 0x1FA9F24
        public void ForceFailed()
        {
            Pixelfactor.IP.Engine.Mission.Finish(this, 0); // tail call
            return;
        }

        // RVA: 0x1FA9AF4 Offset: 0x1FA9AF4
        public void Finish(bool accomplished)
        {
            if ((*(0x3B0B16A) & 1) != 0) {
                x19 = this;
                x20 = (accomplished & 1);
                goto L_1FA9B48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<DialogBase>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B16A) = 1;
            x20 = (accomplished & 1);
            L_1FA9B48:
            t1 = INDIRECT_CALL(MEM64(this.addedUnitsFromObjectives + 0x1D8))(this, x20, MEM64(this.addedUnitsFromObjectives + 0x1E0), x3, x4, x5, x6, x7);
            t2 = UnityEngine.Time.get_time();
            this.lastChangedStateTime = t2;
            this.completionSuccess = x20;
            this.isFinished = 1;
            t3 = UnityEngine.Component.get_gameObject(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1FA9E84;
            }
            UnityEngine.GameObject.SetActive(t3, 0);
            t4 = Pixelfactor.IP.Engine.Mission.get_World(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_1FA9E84;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(t4) + 0x1C8))(t4, this, this.completionSuccess, MEM64(MEM64(t4) + 0x1D0), x4, x5, x6, x7);
            t6 = UnityEngine.Component.GetComponentsInChildren<object>(this, 1);
            if (t6 == 0) {
                x0 = t6;
                goto L_1FA9E84;
            }
            if (MEM32(t6 + 0x18) < 1) goto L_1FA9BF8;
            x0 = t6;
            x10 = (t6 + 0x20);
            x8 = MEM32(t6 + 0x18);
            x9 = 0;
            L_1FA9BE0:
            if (MEM64(x10[x9]) == 0) goto L_1FA9E84;
            MEM8(MEM64(x10[x9]) + 0x18) = 0;
            if ((x9 + 1) < x8) {
                x9 = (x9 + 1);
                goto L_1FA9BE0;
            }
            L_1FA9BF8:
            t7 = Pixelfactor.IP.Engine.Mission.IsGuidanceActive(this);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1FA9C20;
            }
            if (this.engine == 0) {
                x0 = t7;
                goto L_1FA9E84;
            }
            if (MEM64(this.engine + 0x4B0) == 0) {
                x0 = MEM64(this.engine + 0x4B0);
                goto L_1FA9E84;
            }
            Pixelfactor.IP.Engine.GamePlayer.set_ActiveMission(MEM64(this.engine + 0x4B0), 0);
            L_1FA9C20:
            if (this.completionSuccess == 0) goto L_1FA9DFC;
            if (this.CompletionOpinionChange == 0) goto L_1FA9C68;
            if (this.engine == 0) goto L_1FA9E84;
            if (MEM64(this.engine + 0x4B0) == 0) {
                x0 = MEM64(this.engine + 0x4B0);
                goto L_1FA9E84;
            }
            t8 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(this.engine + 0x4B0));
            if (this.MissionGiverFaction == 0) {
                x0 = t8;
                goto L_1FA9E84;
            }
            Pixelfactor.IP.Engine.Factions.Faction.ChangeOpinion(this.MissionGiverFaction, t8, 0);
            L_1FA9C68:
            t9 = INDIRECT_CALL(MEM64(this.addedUnitsFromObjectives + 0x198))(this, MEM64(this.addedUnitsFromObjectives + 0x1A0), x2, x3, x4, x5, x6, x7);
            if (t9 == 0) goto L_1FA9E3C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = MEM32(this[(this.MissionProfitCredits >= 0 ? 0x5c : 0x58)]);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FA9CAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = MEM32(this[(this.MissionProfitCredits >= 0 ? 0x5c : 0x58)]);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FA9CAC:
            if (*(0x3B07B16) != 0) goto L_1FA9CCC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1FA9CCC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FA9CE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FA9CE0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FA9E84;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FA9E84;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) == 0) goto L_1FA9E84;
            if (*(0x3B0729D) != 0) {
                f8 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0xE4);
                f9 = (float)(x20);
                goto L_1FA9D24;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0729D) = 1;
            f8 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0xE4);
            f9 = (float)(x20);
            L_1FA9D24:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f8 = (f8 * f9);
                goto L_1FA9D40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f8 = (f8 * f9);
            L_1FA9D40:
            if ((((int)(f8)) == 0x7f800000 ? -0x80000000 : x9) < 1) goto L_1FA9E3C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = (((int)(f8)) == 0x7f800000 ? -0x80000000 : x9);
                x21 = this.MissionGiverFaction;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FA9D80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = (((int)(f8)) == 0x7f800000 ? -0x80000000 : x9);
            x21 = this.MissionGiverFaction;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FA9D80:
            if (*(0x3B067FB) != 0) goto L_1FA9DA0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FA9DA0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1FA9DB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1FA9DB4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FA9E84;
            }
            t10 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x21 == 0) {
                x0 = t10;
                goto L_1FA9E84;
            }
            local_0 = 0;
            local_8 = 0;
            local_10 = 0;
            Pixelfactor.IP.Engine.Factions.Faction.ApplyTransaction(x21, x20, 8, t10, 0, 0, 0, 0);
            goto L_1FA9E3C;
            L_1FA9DFC:
            if (this.FailureOpinionChange == 0) goto L_1FA9E3C;
            if (this.engine == 0) goto L_1FA9E84;
            if (MEM64(this.engine + 0x4B0) == 0) {
                x0 = MEM64(this.engine + 0x4B0);
                goto L_1FA9E84;
            }
            t11 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(this.engine + 0x4B0));
            if (this.MissionGiverFaction == 0) {
                x0 = t11;
                goto L_1FA9E84;
            }
            Pixelfactor.IP.Engine.Factions.Faction.ChangeOpinion(this.MissionGiverFaction, t11, 0);
            L_1FA9E3C:
            t12 = INDIRECT_CALL(MEM64(this.addedUnitsFromObjectives + 0x198))(this, MEM64(this.addedUnitsFromObjectives + 0x1A0), x2, x3, x4, x5, x6, x7);
            if (t12 == 0) goto L_1FA9E6C;
            Pixelfactor.IP.Engine.Mission.CleanDestroy(this); // tail call
            return;
            L_1FA9E6C:
            return;
            L_1FA9E84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FAA16C Offset: 0x1FAA16C
        protected virtual void OnFinishing(bool accomplished)
        {
            return;
        }

        // RVA: 0x1FAA170 Offset: 0x1FAA170
        public virtual bool CanPlayerManualComplete()
        {
            return 0;
        }

        // RVA: 0x1FAA178 Offset: 0x1FAA178
        public virtual void ManualComplete()
        {
            Pixelfactor.IP.Engine.Mission.Finish(this, 1); // tail call
            return;
        }

        // RVA: 0x1FAA180 Offset: 0x1FAA180
        public void ChangeStage(MissionStage stage)
        {
            if ((*(0x3B0B16B) & 1) != 0) {
                x19 = this;
                x22 = stage;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1FAA1BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B16B) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1FAA1BC:
            MEM64((this + 0x30)) = stage;
            IL2CPP_WRITE_BARRIER((this + 0x30), stage);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = (this + 0x30);
                x21 = this.CurrentStage;
                goto L_1FAA1E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = (this + 0x30);
            x21 = this.CurrentStage;
            L_1FAA1E4:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1FAA218;
            if (x21 == 0) {
                x0 = t1;
                goto L_1FAA2C8;
            }
            t2 = UnityEngine.Component.get_gameObject(x21);
            if (t2 == 0) {
                x0 = t2;
                goto L_1FAA2C8;
            }
            UnityEngine.GameObject.SetActive(t2, 0);
            L_1FAA218:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x20);
                goto L_1FAA22C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x20);
            L_1FAA22C:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_1FAA2B8;
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1FAA2C8;
            }
            t4 = UnityEngine.Component.get_gameObject(MEM64(x20));
            if (t4 == 0) {
                x0 = t4;
                goto L_1FAA2C8;
            }
            UnityEngine.GameObject.SetActive(t4, 1);
            if (MEM64(x20) == 0) goto L_1FAA2C8;
            if (MEM8(MEM64(x20) + 0x18) == 0) goto L_1FAA2B8;
            if (this.isFinished != 0) goto L_1FAA2B8;
            t5 = Pixelfactor.IP.Engine.Mission.get_World(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_1FAA2C8;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(t5) + 0x1A8))(t5, this, MEM64(MEM64(t5) + 0x1B0), x3, x4, x5, x6, x7);
            if ((t6 & 1) == 0) goto L_1FAA2B8;
            if (MEM64(x20) == 0) {
                x0 = t6;
                goto L_1FAA2C8;
            }
            Pixelfactor.IP.Engine.Mission.Finish(this, MEM8(MEM64(x20) + 0x28)); // tail call
            return;
            L_1FAA2B8:
            return;
            L_1FAA2C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FAA2CC Offset: 0x1FAA2CC
        public void MakeActive()
        {
            if ((*(0x3B0B16C) & 1) != 0) {
                x19 = this;
                goto L_1FAA32C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.DocKMenuRequestData));
            IL2CPP_RUNTIME_CLASS_INIT("Trying to activate a mission that is already active" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" \"{0}\"" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Mission Started" /* string literal */);
            *(0x3B0B16C) = 1;
            L_1FAA32C:
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FAA4E4;
            }
            t2 = UnityEngine.GameObject.get_activeSelf(t1);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FAA384;
            }
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Trying to activate a mission that is already active" /* string literal */);
                goto L_1FAA368;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Trying to activate a mission that is already active" /* string literal */);
            L_1FAA368:
            UnityEngine.Debug.LogWarning(MEM64(x20), this); // tail call
            return;
            L_1FAA384:
            if (this.engine == 0) goto L_1FAA4E4;
            this.startTime = MEM64(this.engine + 0x600);
            this.ShowInJournal = 1;
            t3 = UnityEngine.Component.get_gameObject(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1FAA4E4;
            }
            UnityEngine.GameObject.SetActive(t3, 1);
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1FAA4E4;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t4 == 0) {
                x0 = t4;
                goto L_1FAA4E4;
            }
            if (MEM8(t4 + 0x4E0) == 0) goto L_1FAA4D4;
            if (this.BroadcastMessages == 0) goto L_1FAA4D4;
            t5 = INDIRECT_CALL(MEM64(this.addedUnitsFromObjectives + 0x208))(this, MEM64(this.addedUnitsFromObjectives + 0x210), x2, x3, x4, x5, x6, x7);
            t6 = System.String.IsNullOrEmpty(t5);
            if ((t6 & 1) != 0) {
                x0 = t6;
                x20 = "Mission Started" /* string literal */;
                goto L_1FAA438;
            }
            t7 = System.String.Format(" \"{0}\"" /* string literal */, t5);
            t8 = System.String.Concat("Mission Started" /* string literal */, t7);
            x0 = t8;
            x20 = t8;
            L_1FAA438:
            if (*(0x3B067FC) != 0) goto L_1FAA458;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1FAA458:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1FAA4E4;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.DocKMenuRequestData));
            if (x0 == 0) goto L_1FAA4E4;
            Pixelfactor.IP.Engine.DocKMenuRequestData.ctor(x0);
            MEM64(x0 + 0x18) = this;
            MEM32((x0 + 0x18) - 0x8) = 1;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), this);
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60) == 0) goto L_1FAA4E4;
            Pixelfactor.IP.UI.HudQuickMsg.AddMessage(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60), x20, x0, 0); // tail call
            return;
            L_1FAA4D4:
            return;
            L_1FAA4E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FAA4E8 Offset: 0x1FAA4E8
        public virtual string CalculateTitle()
        {
            return this.Title;
        }

        // RVA: 0x1FAA4F0 Offset: 0x1FAA4F0
        public virtual void AddWaypointsToList(List<PlayerWaypoint> waypoints)
        {
        }

        // RVA: 0x1FAA4F4 Offset: 0x1FAA4F4
        private void AddWaypointsFromObjectives(List<PlayerWaypoint> waypoints)
        {
            if ((*(0x3B0B16D) & 1) != 0) {
                x1 = waypoints;
                x19 = waypoints;
                x20 = this;
                x21 = 0x3b0b000;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.Mission));
                goto L_1FAA580;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<MissionObjective>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<MissionObjective>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<MissionObjective>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<MissionObjective>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Mission));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B16D) = 1;
            x21 = 0x3b0b000;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Mission));
            L_1FAA580:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1FAA59C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1FAA59C:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_1FAA6A8;
            }
            System.Collections.Generic.HashSet<int>.Clear(MEM64(MEM64(x0 + 0xB8)));
            if (this.Objectives == 0) {
                x0 = this.Objectives;
                goto L_1FAA6A8;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.Objectives);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<MissionObjective>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<MissionObjective>.MoveNext()));
            x24 = &slot(typeof(UnityEngine.Object));
            L_1FAA5FC:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FAA67C;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1FAA620;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1FAA620:
            t3 = UnityEngine.Object.op_Inequality(this, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FAA5FC;
            }
            if (this == 0) {
                x0 = t3;
                goto L_1FAA6A0;
            }
            if (this.ownerFaction != 0) {
                x0 = t3;
                goto L_1FAA5FC;
            }
            t4 = UnityEngine.Component.get_gameObject(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_1FAA6A4;
            }
            t5 = UnityEngine.GameObject.get_activeSelf(t4);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1FAA5FC;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1FAA66C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1FAA66C:
            Pixelfactor.IP.Engine.Mission.AddWaypointsFromObjective(waypoints, this);
            goto L_1FAA5FC;
            L_1FAA67C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1FAA688:
            return;
            L_1FAA6A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FAA6A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FAA6A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FAA6C8;
            L_1FAA6C8:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FAA6FC;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) == 0) goto L_1FAA688;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x19 = x0;
            L_1FAA6FC:
            x20 = 0;
            goto L_1FAA708;
            L_1FAA708:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1FAA720;
            _Unwind_Resume(x19);
            L_1FAA720:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FAA72C Offset: 0x1FAA72C
        private static void AddWaypointsFromObjective(List<PlayerWaypoint> waypoints, MissionObjective objective)
        {
            if ((*(0x3B0B16E) & 1) != 0) {
                x0 = waypoints;
                x1 = objective;
                x19 = waypoints;
                x20 = objective;
                x21 = 0x3b0b000;
                goto L_1FAA800;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorTarget>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorTarget>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorTarget>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PlayerWaypoint>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorTarget>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Mission));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B16E) = 1;
            x21 = 0x3b0b000;
            L_1FAA800:
            local_f8 = 0;
            local_100 = 0;
            local_f0 = 0;
            local_e0 = 0;
            local_a8 = 0;
            local_b0 = 0;
            local_a0 = 0;
            local_90 = 0;
            local_60 = 0;
            local_c0 = f0;
            local_c8 = f0;
            local_70 = f0;
            local_78 = f0;
            local_40 = f0;
            local_48 = f0;
            if (objective == 0) goto L_1FAAE40;
            if (MEM64(objective + 0x38) == 0) {
                x0 = MEM64(objective + 0x38);
                goto L_1FAAE40;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(objective + 0x38));
            local_f0 = local_1a0;
            local_100 = local_1b0;
            x0 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorTarget>.MoveNext()));
            x25 = &slot(typeof(UnityEngine.Object));
            x26 = &slot(typeof(Pixelfactor.IP.Engine.Mission));
            x27 = &slot(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            x28 = &slot(methodof(System.Collections.Generic.List<PlayerWaypoint>.Add()));
            L_1FAA894:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0xf0));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FAADB0;
            }
            if (objective == 0) {
                x0 = t2;
                goto L_1FAAE18;
            }
            t3 = Pixelfactor.IP.Engine.SectorTarget.GetTargetSector(objective);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t3;
                goto L_1FAA8CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t3;
            L_1FAA8CC:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1FAA894;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = MEM64(objective + 0x40);
                goto L_1FAA8F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = MEM64(objective + 0x40);
            L_1FAA8F4:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) goto L_1FAA9E4;
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_1FAA91C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_1FAA91C:
            if (MEM64(objective + 0x40) == 0) goto L_1FAAE1C;
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_1FAAE20;
            }
            t6 = System.Collections.Generic.HashSet<int>.Contains(MEM64(MEM64(x0 + 0xB8)), MEM32(MEM64(objective + 0x40) + 0xD8));
            if ((t6 & 1) != 0) {
                x0 = t6;
                goto L_1FAA894;
            }
            if (MEM64(objective + 0x40) == 0) {
                x0 = t6;
                goto L_1FAAE30;
            }
            if (MEM8(MEM64(objective + 0x40) + 0x30) == 0) {
                x0 = t6;
                goto L_1FAA894;
            }
            t7 = Pixelfactor.IP.Engine.PlayerWaypoint.FromUnit(MEM64(objective + 0x40));
            local_c0 = local_140;
            local_c8 = local_148;
            local_e0 = local_160;
            local_10 = local_140;
            local_18 = local_148;
            local_30 = local_160;
            if (waypoints == 0) {
                x0 = t7;
                goto L_1FAAE44;
            }
            local_110 = local_140;
            local_118 = local_148;
            local_130 = local_160;
            MEM32(waypoints + 0x1C) = (MEM32(waypoints + 0x1C) + 1);
            if (MEM64(waypoints + 0x10) == 0) {
                x0 = t7;
                goto L_1FAAE48;
            }
            if (MEM64(waypoints + 0x18) >= MEM32(MEM64(waypoints + 0x10) + 0x18)) {
                x10 = MEM64(x28);
                goto L_1FAACCC;
            }
            MEM32(waypoints + 0x18) = (MEM64(waypoints + 0x18) + 1);
            MEM64((MEM64(waypoints + 0x10) + (MEM64(waypoints + 0x18) * 0x28)) + 0x40) = local_160;
            MEM64((MEM64(waypoints + 0x10) + (MEM64(waypoints + 0x18) * 0x28)) + 0x20) = local_140;
            MEM64((MEM64(waypoints + 0x10) + (MEM64(waypoints + 0x18) * 0x28)) + 0x28) = local_148;
            IL2CPP_WRITE_BARRIER(((MEM64(waypoints + 0x10) + (MEM64(waypoints + 0x18) * 0x28)) + 0x28), 0);
            goto L_1FAACF4;
            L_1FAA9E4:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = MEM64(objective + 0x38);
                goto L_1FAA9F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = MEM64(objective + 0x38);
            L_1FAA9F8:
            t8 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t8 & 1) == 0) goto L_1FAABF0;
            if (MEM64(objective + 0x38) == 0) {
                x0 = t8;
                goto L_1FAAE2C;
            }
            if (MEM64(MEM64(objective + 0x38) + 0x120) == 0) {
                x0 = MEM64(MEM64(objective + 0x38) + 0x120);
                goto L_1FAAE34;
            }
            t9 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(objective + 0x38) + 0x120));
            local_a0 = local_140;
            local_b0 = local_150;
            x0 = t9;
            L_1FAAA40:
            t10 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0xa0));
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_1FAABCC;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_1FAAA64;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1FAAA64:
            t11 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t11 & 1) == 0) {
                x0 = t11;
                goto L_1FAAA40;
            }
            if (x21 == 0) {
                x0 = t11;
                goto L_1FAAD2C;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = MEM64(x21 + 0x18);
                goto L_1FAAA90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = MEM64(x21 + 0x18);
            L_1FAAA90:
            t12 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t12 & 1) == 0) {
                x0 = t12;
                goto L_1FAAA40;
            }
            if (x21 == 0) {
                x0 = t12;
                goto L_1FAAD34;
            }
            if (MEM8(x21 + 0x30) == 0) {
                x0 = t12;
                goto L_1FAAA40;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_1FAAAC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_1FAAAC4:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_1FAAD3C;
            }
            t13 = System.Collections.Generic.HashSet<int>.Contains(MEM64(MEM64(x0 + 0xB8)), MEM32(x21 + 0xD8));
            if ((t13 & 1) != 0) {
                x0 = t13;
                goto L_1FAAA40;
            }
            t14 = Pixelfactor.IP.Engine.PlayerWaypoint.FromUnit(x21);
            local_70 = local_140;
            local_78 = local_148;
            local_90 = local_160;
            local_140 = local_140;
            local_148 = local_148;
            local_160 = local_160;
            if (waypoints == 0) {
                x0 = t14;
                goto L_1FAAD44;
            }
            local_170 = local_140;
            local_178 = local_148;
            local_190 = local_160;
            MEM32(waypoints + 0x1C) = (MEM32(waypoints + 0x1C) + 1);
            if (MEM64(waypoints + 0x10) == 0) {
                x0 = t14;
                goto L_1FAAD4C;
            }
            if (MEM64(waypoints + 0x18) >= MEM32(MEM64(waypoints + 0x10) + 0x18)) {
                x10 = MEM64(x28);
                goto L_1FAAB74;
            }
            MEM32(waypoints + 0x18) = (MEM64(waypoints + 0x18) + 1);
            MEM64((MEM64(waypoints + 0x10) + (MEM64(waypoints + 0x18) * 0x28)) + 0x40) = local_160;
            MEM64((MEM64(waypoints + 0x10) + (MEM64(waypoints + 0x18) * 0x28)) + 0x20) = local_140;
            MEM64((MEM64(waypoints + 0x10) + (MEM64(waypoints + 0x18) * 0x28)) + 0x28) = local_148;
            IL2CPP_WRITE_BARRIER(((MEM64(waypoints + 0x10) + (MEM64(waypoints + 0x18) * 0x28)) + 0x28), 0);
            goto L_1FAAB9C;
            L_1FAAB74:
            local_1a0 = local_140;
            local_1a8 = local_148;
            local_1c0 = local_160;
            System.Collections.Generic.List<PlayerWaypoint>.AddWithResize(waypoints, (sp + 0x1a0));
            L_1FAAB9C:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_1FAABB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_1FAABB0:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_1FAAD54;
            }
            t15 = System.Collections.Generic.HashSet<int>.Add(MEM64(MEM64(x0 + 0xB8)), MEM32(x21 + 0xD8));
            x0 = t15;
            goto L_1FAAA40;
            L_1FAABCC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0xa0));
            if (0 != 0) {
                x21 = 0;
                goto L_1FAAE38;
            }
            if (2 != 0) {
                x21 = 0;
                goto L_1FAA894;
            }
            L_1FAABF0:
            t16 = Pixelfactor.IP.Engine.SectorTarget.GetTargetSector(objective);
            Pixelfactor.IP.Engine.SectorTarget.GetTargetSectorPosition(objective);
            t17 = Pixelfactor.IP.Engine.PlayerWaypoint.FromSectorPosition(t16, 0);
            local_40 = local_140;
            local_48 = local_148;
            local_60 = local_160;
            local_10 = local_140;
            local_18 = local_148;
            local_30 = local_160;
            if (waypoints == 0) {
                x0 = t17;
                x21 = t16;
                goto L_1FAAE24;
            }
            local_110 = local_140;
            local_118 = local_148;
            local_130 = local_160;
            MEM32(waypoints + 0x1C) = (MEM32(waypoints + 0x1C) + 1);
            if (MEM64(waypoints + 0x10) == 0) {
                x0 = t17;
                x21 = t16;
                goto L_1FAAE28;
            }
            if (MEM64(waypoints + 0x18) >= MEM32(MEM64(waypoints + 0x10) + 0x18)) {
                x10 = MEM64(x28);
                x21 = t16;
                goto L_1FAACA0;
            }
            MEM32(waypoints + 0x18) = (MEM64(waypoints + 0x18) + 1);
            MEM64((MEM64(waypoints + 0x10) + (MEM64(waypoints + 0x18) * 0x28)) + 0x40) = local_160;
            MEM64((MEM64(waypoints + 0x10) + (MEM64(waypoints + 0x18) * 0x28)) + 0x20) = local_140;
            MEM64((MEM64(waypoints + 0x10) + (MEM64(waypoints + 0x18) * 0x28)) + 0x28) = local_148;
            IL2CPP_WRITE_BARRIER(((MEM64(waypoints + 0x10) + (MEM64(waypoints + 0x18) * 0x28)) + 0x28), 0);
            x21 = t16;
            goto L_1FAA894;
            L_1FAACA0:
            local_140 = local_140;
            local_148 = local_148;
            local_160 = local_160;
            System.Collections.Generic.List<PlayerWaypoint>.AddWithResize(waypoints, (sp + 0x140));
            goto L_1FAA894;
            L_1FAACCC:
            local_140 = local_140;
            local_148 = local_148;
            local_160 = local_160;
            System.Collections.Generic.List<PlayerWaypoint>.AddWithResize(waypoints, (sp + 0x140));
            L_1FAACF4:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_1FAAD08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_1FAAD08:
            if (MEM64(objective + 0x40) == 0) goto L_1FAAE4C;
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_1FAAE50;
            }
            t18 = System.Collections.Generic.HashSet<int>.Add(MEM64(MEM64(x0 + 0xB8)), MEM32(MEM64(objective + 0x40) + 0xD8));
            x0 = t18;
            goto L_1FAA894;
            L_1FAAD2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FAAE18;
            L_1FAAD34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FAAE18;
            L_1FAAD3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FAAE1C;
            L_1FAAD44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FAAE24;
            L_1FAAD4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FAAE24;
            L_1FAAD54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FAAE24;
            L_1FAADB0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0xf0));
            L_1FAADC4:
            return;
            L_1FAAE18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FAAE1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FAAE20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FAAE24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FAAE28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FAAE2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FAAE30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FAAE34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FAAE38:
            il2cpp_helper_0xAF5570(x21);
            L_1FAAE40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FAAE44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FAAE48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FAAE4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FAAE50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FAAED0;
            L_1FAAED0:
            if (x1 != 1) goto L_1FAAF04;
            t19 = __cxa_begin_catch(x0);
            t20 = __cxa_end_catch(t19);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0xf0));
            if (MEM64(t19) == 0) goto L_1FAADC4;
            il2cpp_helper_0xAF5570(MEM64(t19));
            L_1FAAF04:
            x19 = 0;
            x20 = x0;
            goto L_1FAAF14;
            L_1FAAF14:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0xf0));
            if (x19 != 0) goto L_1FAAF34;
            _Unwind_Resume(x20);
            L_1FAAF34:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FA9F2C Offset: 0x1FA9F2C
        public bool IsGuidanceActive()
        {
            if ((*(0x3B0B16F) & 1) != 0) {
                x19 = this;
                goto L_1FA9F58;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B16F) = 1;
            L_1FA9F58:
            t1 = INDIRECT_CALL(MEM64(this.addedUnitsFromObjectives + 0x268))(this, MEM64(this.addedUnitsFromObjectives + 0x270), x2, x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) goto L_1FA9FB4;
            if (this.engine == 0) {
                x0 = t1;
                goto L_1FA9FC4;
            }
            if (MEM64(this.engine + 0x4B0) == 0) {
                x0 = t1;
                goto L_1FA9FC4;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this.engine + 0x4B0) + 0x20);
                goto L_1FA9F9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(this.engine + 0x4B0) + 0x20);
            L_1FA9F9C:
            return UnityEngine.Object.op_Equality(x20, this); // tail call
            L_1FA9FB4:
            return 0;
            L_1FA9FC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FAAF40 Offset: 0x1FAAF40
        public void MakeActiveMission()
        {
            if (this.engine == 0) {
                x0 = this;
                goto L_1FAAF64;
            }
            if (MEM64(this.engine + 0x4B0) == 0) {
                x0 = MEM64(this.engine + 0x4B0);
                x1 = this;
                goto L_1FAAF64;
            }
            Pixelfactor.IP.Engine.GamePlayer.set_ActiveMission(MEM64(this.engine + 0x4B0), this); // tail call
            return;
            L_1FAAF64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FAAF68 Offset: 0x1FAAF68
        public virtual void GetMissionOptions(List<MissionOption> options)
        {
            return;
        }

        // RVA: 0x1FAAF6C Offset: 0x1FAAF6C
        public virtual string GetMissionObjectiveText(MissionObjective objective)
        {
            if (objective == 0) {
                x0 = this;
                x1 = objective;
                goto L_1FAAFA0;
            }
            t1 = System.String.IsNullOrEmpty(MEM64(objective + 0x20));
            return MEM64(objective[((t1 & 1) != 0 ? 0x30 : 0x20)]);
            L_1FAAFA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FAAFA4 Offset: 0x1FAAFA4
        public void AbortMission()
        {
            if ((*(0x3B0B170) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1FAAFF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B170) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1FAAFF8:
            Pixelfactor.IP.Engine.Mission.Finish(this, 0);
            t1 = INDIRECT_CALL(MEM64(this.addedUnitsFromObjectives + 0x258))(this, MEM64(this.addedUnitsFromObjectives + 0x260), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.MissionGiverFaction;
                goto L_1FAB02C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.MissionGiverFaction;
            L_1FAB02C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1FAB148;
            if (this.CompletionOpinionChange == 0) goto L_1FAB148;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = this.MissionGiverFaction;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FAB068;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = this.MissionGiverFaction;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FAB068:
            if (*(0x3B067FB) != 0) goto L_1FAB088;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FAB088:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FAB09C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FAB09C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FAB15C;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f8 = this.CompletionOpinionChange;
                x19 = t3;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FAB0D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f8 = this.CompletionOpinionChange;
            x19 = t3;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FAB0D4:
            if (*(0x3B07B16) != 0) goto L_1FAB0F4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1FAB0F4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FAB108;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FAB108:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FAB15C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FAB15C;
            if (x20 == 0) goto L_1FAB15C;
            Pixelfactor.IP.Engine.Factions.Faction.ChangeOpinion(x20, x19, 0); // tail call
            return;
            L_1FAB148:
            return;
            L_1FAB15C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FAB160 Offset: 0x1FAB160
        protected virtual void update()
        {
            return;
        }

        // RVA: 0x1FAB164 Offset: 0x1FAB164
        protected virtual void OnAbortedMission()
        {
            return;
        }

        // RVA: 0x1FAB168 Offset: 0x1FAB168
        private void OnDestroy()
        {
            Pixelfactor.IP.Engine.Mission.set_Engine(this, 0); // tail call
            return;
        }

        // RVA: 0x1FAB170 Offset: 0x1FAB170
        private void Update()
        {
            if ((*(0x3B0B171) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FAB1A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0B171) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FAB1A4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FAB1B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FAB1B8:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FAB1D0;
            t1 = Pixelfactor.IP.Engine.Mission.AbortIfInvalid(this);
            if ((t1 & 1) == 0) goto L_1FAB1DC;
            L_1FAB1D0:
            return;
            L_1FAB1DC:
            goto MEM64(this.addedUnitsFromObjectives + 0x248); // indirect jump / switch
        }

        // RVA: 0x1FA9F00 Offset: 0x1FA9F00
        public void RegisterStateChange()
        {
            t1 = UnityEngine.Time.get_time();
            this.lastChangedStateTime = t1;
            return;
        }

        // RVA: 0x1FAB238 Offset: 0x1FAB238
        public float get_LastChangedStateTime()
        {
            return this;
        }

        // RVA: 0x1FA9FC8 Offset: 0x1FA9FC8
        public void CleanDestroy()
        {
            if ((*(0x3B0B172) & 1) != 0) {
                x19 = this;
                goto L_1FAA02C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<MissionObjective>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<MissionObjective>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<MissionObjective>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<MissionObjective>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B172) = 1;
            L_1FAA02C:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.Objectives == 0) {
                x0 = this.Objectives;
                goto L_1FAA0EC;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.Objectives);
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<MissionObjective>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<MissionObjective>.MoveNext()));
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FAA068:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FAA08C;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_1FAA0E8;
            }
            Pixelfactor.IP.Engine.MissionObjectives.MissionObjective.SafeDestroy(0);
            goto L_1FAA068;
            L_1FAA08C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1FAA098:
            Pixelfactor.IP.Engine.Mission.set_Engine(this, 0);
            t3 = UnityEngine.Component.get_gameObject(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = t3;
                goto L_1FAA0C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = t3;
            L_1FAA0C8:
            UnityEngine.Object.Destroy(x19);
            return;
            L_1FAA0E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FAA0EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FAA0F8;
            L_1FAA0F8:
            if (x1 != 1) {
                x20 = x0;
                goto L_1FAA134;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_1FAA098;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x20 = x0;
            L_1FAA134:
            x21 = 0;
            goto L_1FAA140;
            L_1FAA140:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x21 != 0) goto L_1FAA160;
            _Unwind_Resume(x20);
            L_1FAA160:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FAB1F8 Offset: 0x1FAB1F8
        public bool AbortIfInvalid()
        {
            if (this.isFinished != 0) goto L_1FAB21C;
            t1 = INDIRECT_CALL(MEM64(this.addedUnitsFromObjectives + 0x268))(this, MEM64(this.addedUnitsFromObjectives + 0x270), x2, x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) {
                x19 = this;
                goto L_1FAB224;
            }
            L_1FAB21C:
            x0 = 0;
            goto L_1FAB230;
            L_1FAB224:
            Pixelfactor.IP.Engine.Mission.AbortMission(this);
            x0 = 1;
            L_1FAB230:
            return x0;
        }

        // RVA: 0x1FAB240 Offset: 0x1FAB240
        public virtual bool get_IsValid()
        {
            if ((*(0x3B0B173) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1FAB274;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B173) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1FAB274:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = this.engine;
                goto L_1FAB288;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = this.engine;
            L_1FAB288:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
        }

        // RVA: 0x1FAB2A0 Offset: 0x1FAB2A0
        public Faction get_OwnerFaction()
        {
            return this.ownerFaction;
        }

        // RVA: 0x1FAB2A8 Offset: 0x1FAB2A8
        public void set_OwnerFaction(Faction value)
        {
            this.ownerFaction = value;
            IL2CPP_WRITE_BARRIER((this + 0x48), value); // tail call
            return;
        }

        // RVA: 0x1FAB2B0 Offset: 0x1FAB2B0
        public void AutoNameGameObject()
        {
            if ((*(0x3B0B174) & 1) != 0) {
                x19 = this;
                x20 = &slot("Mission_{0}" /* string literal */);
                x21 = &slot(typeof(int));
                goto L_1FAB2FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("Mission_{0}" /* string literal */);
            *(0x3B0B174) = 1;
            x20 = &slot("Mission_{0}" /* string literal */);
            x21 = &slot(typeof(int));
            L_1FAB2FC:
            local_c = this.uniqueId;
            il2cpp_helper_0xB0EA88(MEM64(x21));
            t1 = System.String.Format(MEM64(x20), x0);
            UnityEngine.Object.set_name(this, t1);
            return;
        }

        // RVA: 0x1FAB344 Offset: 0x1FAB344
        public void .ctor()
        {
            if ((*(0x3B0B175) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<MissionObjective>));
                goto L_1FAB39C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<MissionObjective>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<MissionStage>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<MissionStage>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<MissionObjective>));
            *(0x3B0B175) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<MissionObjective>));
            L_1FAB39C:
            this.BroadcastMessages = 1;
            this.MissionProfitCredits = -1;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1FAB438;
            System.Collections.Generic.List<object>.ctor(x0);
            this.Objectives = x0;
            IL2CPP_WRITE_BARRIER((this + 0x60), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<MissionStage>));
            if (x0 == 0) goto L_1FAB438;
            System.Collections.Generic.List<object>.ctor(x0);
            this.Stages = x0;
            IL2CPP_WRITE_BARRIER((this + 0x68), x0);
            this.ShowInJournal = 1;
            this.uniqueId = -1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1FAB438:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FAB43C Offset: 0x1FAB43C
        private static void .cctor()
        {
            if ((*(0x3B0B176) & 1) != 0) {
                x20 = &slot(typeof(System.Collections.Generic.HashSet<int>));
                goto L_1FAB484;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.HashSet<int>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Mission));
            *(0x3B0B176) = 1;
            x20 = &slot(typeof(System.Collections.Generic.HashSet<int>));
            L_1FAB484:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1FAB4D4;
            System.Collections.Generic.HashSet<int>.ctor(x0, 8);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.Mission) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.Engine.Mission) + 0xB8), x0); // tail call
            return;
            L_1FAB4D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
