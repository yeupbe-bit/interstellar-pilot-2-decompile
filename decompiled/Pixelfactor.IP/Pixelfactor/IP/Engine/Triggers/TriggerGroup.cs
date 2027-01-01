// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Triggers
// TypeDefIndex: 1605
// ============================================================================
namespace Pixelfactor.IP.Engine.Triggers
{
    public class TriggerGroup : MonoBehaviour
    {
        // ---- Fields ----
        public bool EvaluateDuringIntroState; // 0x18
        private EngineASX engine; // 0x20
        public float EvaluateFrequency; // 0x28
        public bool FireAndDisable; // 0x2C
        private bool hasFired; // 0x2D
        private double nextEvaluationTime; // 0x30
        private List<TriggerBase> triggers; // 0x38
        public int UniqueId; // 0x40
        private bool hasInit; // 0x44
        private int fireCount; // 0x48
        private int maxFireCount; // 0x4C
        public TriggerMaxFiredAction MaxFiredAction; // 0x50

        // ---- Methods ----

        // RVA: 0x2021C00 Offset: 0x2021C00
        public int get_MaxFireCount()
        {
            return this.maxFireCount;
        }

        // RVA: 0x2021C08 Offset: 0x2021C08
        public void set_MaxFireCount(int value)
        {
            this.maxFireCount = value;
            return;
        }

        // RVA: 0x2021C10 Offset: 0x2021C10
        public int get_FireCount()
        {
            return this.fireCount;
        }

        // RVA: 0x2021C18 Offset: 0x2021C18
        public void set_FireCount(int value)
        {
            this.fireCount = value;
            return;
        }

        // RVA: 0x2021C20 Offset: 0x2021C20
        public double get_NextEvaluationTime()
        {
            return this;
        }

        // RVA: 0x2021C28 Offset: 0x2021C28
        public void set_NextEvaluationTime(double value)
        {
            this.nextEvaluationTime = f0;
            return;
        }

        // RVA: 0x2021C30 Offset: 0x2021C30
        public void Init()
        {
            if ((*(0x3B0B4E1) & 1) != 0) {
                x19 = this;
                goto L_2021C5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0B4E1) = 1;
            L_2021C5C:
            if (this.hasInit != 0) goto L_2021CE4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2021C7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2021C7C:
            if (*(0x3B067FB) != 0) goto L_2021C9C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2021C9C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2021CB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2021CB0:
            this.engine = MEM64(MEM64(x0 + 0xB8) + 0x10);
            IL2CPP_WRITE_BARRIER((this + 0x20), MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM64((this + 0x20)) == 0) {
                x0 = MEM64((this + 0x20));
                goto L_2021CF0;
            }
            Pixelfactor.IP.Engine.EngineASX.RegisterTriggerGroup(MEM64((this + 0x20)), this);
            this.hasInit = 1;
            L_2021CE4:
            return;
            L_2021CF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2021CF4 Offset: 0x2021CF4
        public void FindAndInitTriggers()
        {
            if ((*(0x3B0B4E2) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2021D6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponents<TriggerBase>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TriggerBase>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TriggerBase>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TriggerBase>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TriggerBase>.AddRange()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TriggerBase>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TriggerBase>.GetEnumerator()));
            *(0x3B0B4E2) = 1;
            L_2021D6C:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.triggers == 0) goto L_2021E40;
            MEM32(this.triggers + 0x18) = 0;
            MEM32(this.triggers + 0x1C) = (MEM32(this.triggers + 0x1C) + 1);
            if (MEM32(this.triggers + 0x18) < 1) {
                x2 = MEM32(this.triggers + 0x18);
                x20 = this.triggers;
                x21 = &slot(methodof(UnityEngine.Component.GetComponents<TriggerBase>()));
                goto L_2021DAC;
            }
            System.Array.Clear(MEM64(this.triggers + 0x10), 0, MEM32(this.triggers + 0x18));
            x20 = this.triggers;
            x21 = &slot(methodof(UnityEngine.Component.GetComponents<TriggerBase>()));
            L_2021DAC:
            t1 = UnityEngine.Component.GetComponents<object>(this);
            if (x20 == 0) {
                x0 = t1;
                goto L_2021E40;
            }
            System.Collections.Generic.List<object>.AddRange(x20, t1);
            if (this.triggers == 0) {
                x0 = this.triggers;
                goto L_2021E40;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(this.triggers);
            x0 = t2;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<TriggerBase>.Dispose()));
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<TriggerBase>.MoveNext()));
            L_2021E00:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2021E20;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_2021E3C;
            }
            Pixelfactor.IP.Engine.Triggers.TriggerBase.Init(0);
            goto L_2021E00;
            L_2021E20:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_2021E2C:
            return;
            L_2021E3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2021E40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021E4C;
            L_2021E4C:
            if (x1 != 1) {
                x19 = x0;
                goto L_2021E88;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_2021E2C;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x19 = x0;
            L_2021E88:
            x20 = 0;
            goto L_2021E94;
            L_2021E94:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_2021EB4;
            _Unwind_Resume(x19);
            L_2021EB4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2021EC0 Offset: 0x2021EC0
        public bool get_HasFired()
        {
            return (this.fireCount > 0 ? 1 : 0);
        }

        // RVA: 0x2021ED0 Offset: 0x2021ED0
        public void Evaluate()
        {
            if ((*(0x3B0B4E3) & 1) != 0) {
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2021F30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TriggerBase>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TriggerBase>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B4E3) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2021F30:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = (this + 0x20);
                x21 = this.engine;
                goto L_2021F48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = (this + 0x20);
            x21 = this.engine;
            L_2021F48:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_2022000;
            if (MEM64(x19) == 0) {
                x0 = t1;
                goto L_20220C8;
            }
            if (MEM64(MEM64(x19) + 0x678) == 0) {
                x0 = t1;
                goto L_20220C8;
            }
            if (MEM8(MEM64(MEM64(x19) + 0x678) + 0xED) == 0) goto L_20220B4;
            if (this.hasFired == 0) {
                x8 = MEM64(x19);
                goto L_2021F84;
            }
            if (this.FireAndDisable != 0) goto L_20220B4;
            x8 = MEM64(x19);
            L_2021F84:
            if (MEM64(x8 + 0x600) < this.nextEvaluationTime) goto L_20220B4;
            if (this.triggers == 0) {
                x0 = this.triggers;
                goto L_20220C8;
            }
            x0 = this.triggers;
            x21 = 0;
            x22 = &slot(methodof(System.Collections.Generic.List<TriggerBase>.get_Item()));
            x23 = 1;
            L_2021FAC:
            if (x21 >= MEM32(x0 + 0x18)) goto L_202208C;
            t2 = System.Collections.Generic.List<object>.get_Item(x0, x21);
            if (t2 == 0) {
                x0 = t2;
                goto L_20220C8;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(t2) + 0x1A8))(t2, this.engine, MEM64(MEM64(t2) + 0x1B0), x3, x4, x5, x6, x7);
            if (this.triggers != 0) {
                x0 = this.triggers;
                x21 = (x21 + 1);
                x23 = (x23 & ((MEM8(t2 + 0x18) != 0 ? 1 : 0) ^ t3));
                goto L_2021FAC;
            }
            x0 = this.triggers;
            goto L_20220C8;
            L_2022000:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_202201C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_202201C:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20220B4;
            if (MEM32(x0 + 0xE0) != 0) goto L_2022034;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_2022034:
            if (*(0x3B067FB) != 0) goto L_2022054;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2022054:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2022068;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2022068:
            MEM64(x19) = MEM64(MEM64(x0 + 0xB8) + 0x10);
            IL2CPP_WRITE_BARRIER(x19, MEM64(MEM64(x0 + 0xB8) + 0x10)); // tail call
            return;
            L_202208C:
            if ((x23 & 1) == 0) goto L_2022098;
            Pixelfactor.IP.Engine.Triggers.TriggerGroup.OnFired(x20);
            L_2022098:
            if (MEM64(x19) == 0) goto L_20220C8;
            MEM64(x20 + 0x30) = (MEM64(MEM64(x19) + 0x600) + ((int)(MEM32(x20 + 0x28))));
            L_20220B4:
            return;
            L_20220C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20220CC Offset: 0x20220CC
        private void OnFired()
        {
            this.fireCount = (this.fireCount + 1);
            Pixelfactor.IP.Engine.Triggers.TriggerGroup.Execute(this);
            if (this.FireAndDisable == 0) {
                x19 = this;
                goto L_2022108;
            }
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2022134;
            }
            UnityEngine.GameObject.SetActive(t1, 0);
            L_2022108:
            if (this.maxFireCount < 1) goto L_2022120;
            if (this.fireCount >= this.maxFireCount) goto L_2022128;
            L_2022120:
            return;
            L_2022128:
            Pixelfactor.IP.Engine.Triggers.TriggerGroup.OnMaxFired(this); // tail call
            return;
            L_2022134:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20221A4 Offset: 0x20221A4
        private void OnMaxFired()
        {
            if ((*(0x3B0B4E4) & 1) != 0) {
                x19 = this;
                goto L_20221D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B4E4) = 1;
            L_20221D0:
            if (this.MaxFiredAction == 1) goto L_2022208;
            if (this.MaxFiredAction != 2) goto L_2022248;
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2022254;
            }
            UnityEngine.GameObject.SetActive(t1, 0); // tail call
            return;
            L_2022208:
            t2 = UnityEngine.Component.get_gameObject(this);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t2;
                goto L_2022234;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t2;
            L_2022234:
            UnityEngine.Object.Destroy(x19); // tail call
            return;
            L_2022248:
            return;
            L_2022254:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2022258 Offset: 0x2022258
        public EngineAction[] GetActions()
        {
            if ((*(0x3B0B4E5) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponents<EngineAction>()));
                goto L_202228C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponents<EngineAction>()));
            *(0x3B0B4E5) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponents<EngineAction>()));
            L_202228C:
            return UnityEngine.Component.GetComponents<object>(this); // tail call
        }

        // RVA: 0x2022138 Offset: 0x2022138
        public void Execute()
        {
            t1 = Pixelfactor.IP.Engine.Triggers.TriggerGroup.GetActions(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_20221A0;
            }
            if (MEM64(t1 + 0x18) == 0) goto L_2022190;
            if (MEM64(t1 + 0x18) < 1) goto L_2022190;
            x0 = t1;
            x19 = t1;
            x20 = 0;
            x21 = (t1 + 0x20);
            x8 = MEM64(t1 + 0x18);
            L_2022164:
            if (x20 >= x8) goto L_202219C;
            if (MEM64(x21[x20]) == 0) {
                x0 = MEM64(x21[x20]);
                goto L_20221A0;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(MEM64(x21[x20])) + 0x198))(MEM64(x21[x20]), MEM64(MEM64(MEM64(x21[x20])) + 0x1A0), x2, x3, x4, x5, x6, x7);
            if ((x20 + 1) < MEM32(x19 + 0x18)) {
                x0 = t2;
                x20 = (x20 + 1);
                x8 = MEM32(x19 + 0x18);
                goto L_2022164;
            }
            L_2022190:
            return;
            L_202219C:
            il2cpp_helper_0xB0EBC8(x0);
            L_20221A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20222A0 Offset: 0x20222A0
        private void Update()
        {
            t1 = Pixelfactor.IP.Engine.Triggers.TriggerGroup.CanEvaluate(this);
            if ((t1 & 1) == 0) goto L_20222BC;
            Pixelfactor.IP.Engine.Triggers.TriggerGroup.Evaluate(this); // tail call
            return;
            L_20222BC:
            return;
        }

        // RVA: 0x20222C4 Offset: 0x20222C4
        public bool CanEvaluate()
        {
            if ((*(0x3B0B4E6) & 1) != 0) {
                x19 = this;
                goto L_20222F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0B4E6) = 1;
            L_20222F0:
            if (this.hasInit == 0) goto L_2022388;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2022314;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2022314:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2022388;
            if (MEM32(x0 + 0xE0) != 0) goto L_202232C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_202232C:
            if (*(0x3B067FB) != 0) goto L_202234C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_202234C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2022360;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2022360:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20223A8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) goto L_20223A8;
            if (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x114) == 0) goto L_2022398;
            x0 = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x114) == 1 ? 1 : 0);
            goto L_202238C;
            L_2022388:
            x0 = 0;
            L_202238C:
            return x0;
            L_2022398:
            x0 = (this.EvaluateDuringIntroState != 0 ? 1 : 0);
            goto L_202238C;
            L_20223A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20223AC Offset: 0x20223AC
        public IEnumerable<TriggerBase> get_Triggers()
        {
            return this.triggers;
        }

        // RVA: 0x20223B4 Offset: 0x20223B4
        public void AutoNameGameObject()
        {
            t1 = UnityEngine.Component.get_gameObject(this);
            t2 = Pixelfactor.IP.Engine.Triggers.TriggerGroup.GetGameObjectName(this);
            if (t1 == 0) {
                x0 = t2;
                goto L_20223F0;
            }
            UnityEngine.Object.set_name(t1, t2); // tail call
            return;
            L_20223F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20223F4 Offset: 0x20223F4
        public string GetGameObjectName()
        {
            if ((*(0x3B0B4E7) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2022470;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Common.Triggers.ActionType));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TriggerBase>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TriggerBase>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Common.Triggers.TriggerType));
            IL2CPP_RUNTIME_CLASS_INIT("Trigger_{0}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Trigger_{0}_{1}_then_{2}" /* string literal */);
            *(0x3B0B4E7) = 1;
            L_2022470:
            if (this.triggers == 0) goto L_20225B4;
            if (MEM32(this.triggers + 0x18) < 1) {
                x22 = &slot(typeof(int));
                goto L_2022570;
            }
            t1 = Pixelfactor.IP.Engine.Triggers.TriggerGroup.GetActions(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_20225B4;
            }
            if (MEM64(t1 + 0x18) == 0) {
                x22 = &slot(typeof(int));
                goto L_2022570;
            }
            if (this.triggers == 0) {
                x0 = this.triggers;
                goto L_20225B4;
            }
            t2 = System.Collections.Generic.List<object>.get_Item(this.triggers, 0);
            local_1c = this.UniqueId;
            il2cpp_helper_0xB0EA88(typeof(int));
            if (t2 == 0) goto L_20225B4;
            t3 = INDIRECT_CALL(MEM64(MEM64(t2) + 0x178))(t2, MEM64(MEM64(t2) + 0x180), x2, x3, x4, x5, x6, x7);
            local_18 = t3;
            il2cpp_helper_0xB0EA88(typeof(Pixelfactor.IP.Common.Triggers.TriggerType));
            if (MEM32(t1 + 0x18) == 0) goto L_20225B8;
            if (MEM64(t1 + 0x20) == 0) {
                x0 = MEM64(t1 + 0x20);
                goto L_20225B4;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(MEM64(t1 + 0x20)) + 0x178))(MEM64(t1 + 0x20), MEM64(MEM64(MEM64(t1 + 0x20)) + 0x180), x2, x3, x4, x5, x6, x7);
            local_c = t4;
            il2cpp_helper_0xB0EA88(typeof(Pixelfactor.IP.Common.Triggers.ActionType));
            t5 = System.String.Format("Trigger_{0}_{1}_then_{2}" /* string literal */, x0, x0, x0);
            x0 = t5;
            goto L_20225A0;
            L_2022570:
            local_1c = MEM32(x19 + 0x40);
            il2cpp_helper_0xB0EA88(MEM64(x22));
            t6 = System.String.Format("Trigger_{0}" /* string literal */, x0);
            x0 = t6;
            L_20225A0:
            return x0;
            L_20225B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20225B8:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x20225BC Offset: 0x20225BC
        public void .ctor()
        {
            if ((*(0x3B0B4E8) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<TriggerBase>));
                goto L_20225FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TriggerBase>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<TriggerBase>));
            *(0x3B0B4E8) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<TriggerBase>));
            L_20225FC:
            this.EvaluateFrequency = 0x3f800000;
            this.FireAndDisable = 1;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_2022658;
            System.Collections.Generic.List<object>.ctor(x0);
            this.triggers = x0;
            IL2CPP_WRITE_BARRIER((this + 0x38), x0);
            this.maxFireCount = f0;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_2022658:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
