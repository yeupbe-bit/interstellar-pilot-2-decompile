// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.EngineActions
// TypeDefIndex: 2070
// ============================================================================
namespace Pixelfactor.IP.Engine.EngineActions
{
    public class Action_Mission_ActivateObjective : EngineAction
    {
        // ---- Fields ----
        public MissionObjective Objective; // 0x18
        public List<MissionObjective> Objectives; // 0x20

        // ---- Methods ----

        // RVA: 0x2112750 Offset: 0x2112750
        public override ActionType get_Type()
        {
            return 0x1;
        }

        // RVA: 0x211275C Offset: 0x211275C
        protected override void validate()
        {
            if ((*(0x3B0BCF8) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21127A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Using MissionObjective is obsolete. Use Objectives instead" /* string literal */);
            *(0x3B0BCF8) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21127A8:
            Pixelfactor.IP.Engine.EngineActions.EngineAction.validate(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Objective;
                goto L_21127C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Objective;
            L_21127C8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2112814;
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Using MissionObjective is obsolete. Use Objectives instead" /* string literal */);
                goto L_21127FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Using MissionObjective is obsolete. Use Objectives instead" /* string literal */);
            L_21127FC:
            UnityEngine.Debug.LogWarning(MEM64(x20), this); // tail call
            return;
            L_2112814:
            return;
        }

        // RVA: 0x2112820 Offset: 0x2112820
        public override void Execute()
        {
            if ((*(0x3B0BCF9) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2112870;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<MissionObjective>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<MissionObjective>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BCF9) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2112870:
            Pixelfactor.IP.Engine.EngineActions.EngineAction.Execute(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.Objective;
                goto L_2112890;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.Objective;
            L_2112890:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21128B4;
            if (this.Objective == 0) {
                x0 = this.Objective;
                goto L_2112938;
            }
            Pixelfactor.IP.Engine.MissionObjectives.MissionObjective.MakeActive(this.Objective);
            L_21128B4:
            if (this.Objectives == 0) {
                x0 = this.Objectives;
                goto L_2112938;
            }
            x0 = this.Objectives;
            x20 = 0;
            x23 = &slot(methodof(System.Collections.Generic.List<MissionObjective>.get_Item()));
            L_21128C8:
            if (x20 >= MEM32(x0 + 0x18)) goto L_211293C;
            t2 = System.Collections.Generic.List<object>.get_Item(x0, x20);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t2;
                goto L_21128F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t2;
            L_21128F8:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_211292C;
            if (this.Objectives == 0) {
                x0 = this.Objectives;
                goto L_2112938;
            }
            t4 = System.Collections.Generic.List<object>.get_Item(this.Objectives, x20);
            if (t4 == 0) {
                x0 = t4;
                goto L_2112938;
            }
            Pixelfactor.IP.Engine.MissionObjectives.MissionObjective.MakeActive(t4);
            L_211292C:
            if (this.Objectives != 0) {
                x0 = this.Objectives;
                x20 = (x20 + 1);
                goto L_21128C8;
            }
            x0 = this.Objectives;
            L_2112938:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_211293C:
            return;
        }

        // RVA: 0x211294C Offset: 0x211294C
        public void .ctor()
        {
            if ((*(0x3B0BCFA) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<MissionObjective>));
                goto L_211298C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<MissionObjective>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<MissionObjective>));
            *(0x3B0BCFA) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<MissionObjective>));
            L_211298C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21129D0;
            System.Collections.Generic.List<object>.ctor(x0);
            this.Objectives = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            Pixelfactor.IP.Engine.EngineActions.EngineAction.ctor(this); // tail call
            return;
            L_21129D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
