// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.EngineActions
// TypeDefIndex: 2068
// ============================================================================
namespace Pixelfactor.IP.Engine.EngineActions
{
    public class Action_Misc_ActivateGameObject : EngineAction
    {
        // ---- Fields ----
        public bool Active; // 0x18
        public GameObject Target; // 0x20

        // ---- Methods ----

        // RVA: 0x21122B0 Offset: 0x21122B0
        public override ActionType get_Type()
        {
            return 0x1;
        }

        // RVA: 0x21122BC Offset: 0x21122BC
        public override void Execute()
        {
            if ((*(0x3B0BCF4) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21122FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BCF4) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21122FC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.Target;
                goto L_2112310;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.Target;
            L_2112310:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2112390;
            if (this.Target == 0) {
                x0 = this.Target;
                goto L_21123AC;
            }
            UnityEngine.GameObject.SetActive(this.Target, this.Active);
            if (this.Target == 0) {
                x0 = this.Target;
                goto L_21123AC;
            }
            t2 = UnityEngine.GameObject.GetComponent<object>(this.Target);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t2;
                goto L_2112368;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t2;
            L_2112368:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_2112398;
            if (x20 == 0) {
                x0 = t3;
                goto L_21123AC;
            }
            Pixelfactor.IP.Engine.Unit.RefreshIsValidAndNotDestroyed(x20);
            goto L_2112398;
            L_2112390:
            Pixelfactor.IP.Engine.EngineActions.Action_Misc_ActivateGameObject.NullTargetErr(this);
            L_2112398:
            Pixelfactor.IP.Engine.EngineActions.EngineAction.Execute(this); // tail call
            return;
            L_21123AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2112450 Offset: 0x2112450
        protected override void validate()
        {
            if ((*(0x3B0BCF5) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21124AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(": This action should no longer be used as it cannot be persisted" /* string literal */);
            *(0x3B0BCF5) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21124AC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21124BC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21124BC:
            if (*(0x3B067FB) != 0) goto L_21124DC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21124DC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21124F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21124F0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21125BC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_21125BC;
            }
            t1 = Pixelfactor.IP.Engine.WorldBase.get_Permissions(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            if (t1 == 0) {
                x0 = t1;
                goto L_21125BC;
            }
            if (MEM8(t1 + 0x27) == 0) {
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2112570;
            }
            t2 = UnityEngine.Object.get_name(this);
            t3 = System.String.Concat(t2, ": This action should no longer be used as it cannot be persisted" /* string literal */);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = t3;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2112560;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = t3;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2112560:
            UnityEngine.Debug.LogError(x20, this);
            L_2112570:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.Target;
                goto L_2112584;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.Target;
            L_2112584:
            t4 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t4 & 1) == 0) goto L_21125AC;
            Pixelfactor.IP.Engine.EngineActions.Action_Misc_ActivateGameObject.NullTargetErr(this); // tail call
            return;
            L_21125AC:
            return;
            L_21125BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21123B0 Offset: 0x21123B0
        private void NullTargetErr()
        {
            if ((*(0x3B0BCF6) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Debug));
                x21 = &slot("{0}: Target is null. Is target game object persistent?" /* string literal */);
                goto L_21123FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: Target is null. Is target game object persistent?" /* string literal */);
            *(0x3B0BCF6) = 1;
            x20 = &slot(typeof(UnityEngine.Debug));
            x21 = &slot("{0}: Target is null. Is target game object persistent?" /* string literal */);
            L_21123FC:
            t1 = UnityEngine.Component.get_gameObject(this);
            t2 = System.String.Format(MEM64(x21), t1);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t2;
                goto L_2112434;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t2;
            L_2112434:
            UnityEngine.Debug.LogError(x20, this); // tail call
            return;
        }

        // RVA: 0x21125C0 Offset: 0x21125C0
        public void .ctor()
        {
            this.Active = 1;
            Pixelfactor.IP.Engine.EngineActions.EngineAction.ctor(this); // tail call
            return;
        }
    }
}
