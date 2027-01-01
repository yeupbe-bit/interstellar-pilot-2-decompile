// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1285
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class AIPatrolPath : MonoBehaviour
    {
        // ---- Fields ----
        private EngineASX engine; // 0x18
        public bool IsLoop; // 0x20
        private List<AIPatrolPathNodeBehaviour> nodes; // 0x28
        private Sector sector; // 0x30
        private int uniqueId; // 0x38

        // ---- Methods ----

        // RVA: 0x1F74FB4 Offset: 0x1F74FB4
        public int get_UniqueId()
        {
            return this.uniqueId;
        }

        // RVA: 0x1F74FBC Offset: 0x1F74FBC
        public void set_UniqueId(int value)
        {
            this.uniqueId = value;
            return;
        }

        // RVA: 0x1F74FC4 Offset: 0x1F74FC4
        public int get_NodeCount()
        {
            if ((*(0x3B0AF2B) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F74FF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AIPatrolPathNodeBehaviour>.get_Count()));
            *(0x3B0AF2B) = 1;
            L_1F74FF0:
            if (this.nodes == 0) goto L_1F75008;
            return MEM32(this.nodes + 0x18);
            L_1F75008:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F7500C Offset: 0x1F7500C
        public EngineASX get_Engine()
        {
            return this.engine;
        }

        // RVA: 0x1F75014 Offset: 0x1F75014
        private void set_Engine(EngineASX value)
        {
            if ((*(0x3B0AF2C) & 1) != 0) {
                x1 = value;
                x19 = this;
                x21 = value;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F75050;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF2C) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F75050:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = (this + 0x18);
                x22 = this.engine;
                goto L_1F75068;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = (this + 0x18);
            x22 = this.engine;
            L_1F75068:
            t1 = UnityEngine.Object.op_Inequality(x22, value);
            if ((t1 & 1) == 0) goto L_1F7512C;
            MEM64(x20) = value;
            IL2CPP_WRITE_BARRIER(x20, value);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(x20);
                goto L_1F750A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(x20);
            L_1F750A0:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_1F750C8;
            if (x22 == 0) {
                x0 = t2;
                goto L_1F7513C;
            }
            Pixelfactor.IP.Engine.EngineASX.DeregisterPath(x22, this);
            L_1F750C8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x20);
                goto L_1F750DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x20);
            L_1F750DC:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_1F7512C;
            if (((this.uniqueId >> 31) & 1) == 0) goto L_1F7510C;
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1F7513C;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.GetUniquePatrolPathId(MEM64(x20));
            this.uniqueId = t4;
            L_1F7510C:
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1F7513C;
            }
            Pixelfactor.IP.Engine.EngineASX.RegisterPath(MEM64(x20), this); // tail call
            return;
            L_1F7512C:
            return;
            L_1F7513C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F75140 Offset: 0x1F75140
        public Sector get_Sector()
        {
            return this.sector;
        }

        // RVA: 0x1F75148 Offset: 0x1F75148
        public void set_Sector(Sector value)
        {
            this.sector = value;
            IL2CPP_WRITE_BARRIER((this + 0x30), value); // tail call
            return;
        }

        // RVA: 0x1F75150 Offset: 0x1F75150
        public void FindNodes()
        {
            if ((*(0x3B0AF2D) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F75200;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<AIPatrolPathNodeBehaviour>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderBy<AIPatrolPathNodeBehaviour, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<AIPatrolPathNodeBehaviour>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<AIPatrolPathNodeBehaviour>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<AIPatrolPathNodeBehaviour>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<AIPatrolPathNodeBehaviour, int>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AIPatrolPathNodeBehaviour>.AddRange()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AIPatrolPathNodeBehaviour>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AIPatrolPathNodeBehaviour>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.AIPatrolPath.<>c.<FindNodes>b__16_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AIPatrolPath.<>c));
            *(0x3B0AF2D) = 1;
            L_1F75200:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.nodes == 0) goto L_1F7538C;
            MEM32(this.nodes + 0x18) = 0;
            MEM32(this.nodes + 0x1C) = (MEM32(this.nodes + 0x1C) + 1);
            if (MEM32(this.nodes + 0x18) < 1) {
                x2 = MEM32(this.nodes + 0x18);
                x20 = this.nodes;
                x21 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<AIPatrolPathNodeBehaviour>()));
                x24 = &slot(typeof(Pixelfactor.IP.Engine.AIPatrolPath.<>c));
                goto L_1F75248;
            }
            System.Array.Clear(MEM64(this.nodes + 0x10), 0, MEM32(this.nodes + 0x18));
            x20 = this.nodes;
            x21 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<AIPatrolPathNodeBehaviour>()));
            x24 = &slot(typeof(Pixelfactor.IP.Engine.AIPatrolPath.<>c));
            L_1F75248:
            t1 = UnityEngine.Component.GetComponentsInChildren<object>(this);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = t1;
                x8 = MEM64(x24);
                goto L_1F75270;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = t1;
            x8 = MEM64(x24);
            L_1F75270:
            if (MEM64(MEM64(x8 + 0xB8) + 0x8) != 0) {
                x22 = MEM64(MEM64(x8 + 0xB8) + 0x8);
                goto L_1F752DC;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x22 = &slot(typeof(System.Func<AIPatrolPathNodeBehaviour, int>));
                goto L_1F75298;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x22 = &slot(typeof(System.Func<AIPatrolPathNodeBehaviour, int>));
            x8 = MEM64(x24);
            L_1F75298:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1F7538C;
            System.Func<object, int>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.AIPatrolPath.<>c.<FindNodes>b__16_0()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x8), x0);
            x22 = x0;
            L_1F752DC:
            t2 = System.Linq.Enumerable.OrderBy<object, int>(x21, x22);
            if (x20 == 0) {
                x0 = t2;
                goto L_1F7538C;
            }
            System.Collections.Generic.List<object>.AddRange(x20, t2);
            if (this.nodes == 0) {
                x0 = this.nodes;
                goto L_1F7538C;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(this.nodes);
            x0 = t3;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<AIPatrolPathNodeBehaviour>.MoveNext()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<AIPatrolPathNodeBehaviour>.Dispose()));
            L_1F7533C:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F75364;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_1F75388;
            }
            *(0x20) = this;
            IL2CPP_WRITE_BARRIER(0x20, this);
            goto L_1F7533C;
            L_1F75364:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F75370:
            return;
            L_1F75388:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F7538C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F75398;
            L_1F75398:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F753CC;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t5) == 0) goto L_1F75370;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_1F753CC:
            x20 = 0;
            goto L_1F753D8;
            L_1F753D8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1F753F0;
            _Unwind_Resume(x19);
            L_1F753F0:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F753FC Offset: 0x1F753FC
        public void Init()
        {
            if ((*(0x3B0AF2E) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F7544C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<Sector>()));
            *(0x3B0AF2E) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F7544C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F7545C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F7545C:
            if (*(0x3B067FB) != 0) goto L_1F7547C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F7547C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F75498;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F75498:
            Pixelfactor.IP.Engine.AIPatrolPath.set_Engine(this, MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0x30);
                x21 = this.sector;
                goto L_1F754C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0x30);
            x21 = this.sector;
            L_1F754C0:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) == 0) goto L_1F75500;
            t2 = UnityEngine.Component.get_gameObject(this);
            t3 = Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<object>(t2);
            this.sector = t3;
            IL2CPP_WRITE_BARRIER(x20, t3);
            L_1F75500:
            Pixelfactor.IP.Engine.AIPatrolPath.FindNodes(this); // tail call
            return;
        }

        // RVA: 0x1F75514 Offset: 0x1F75514
        public AIPatrolPathNodeBehaviour GetNodeAtIndex(int index)
        {
            if ((*(0x3B0AF2F) & 1) != 0) {
                x1 = index;
                x19 = index;
                x20 = this;
                goto L_1F75544;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AIPatrolPathNodeBehaviour>.get_Item()));
            *(0x3B0AF2F) = 1;
            L_1F75544:
            if (this.nodes == 0) {
                x0 = this.nodes;
                goto L_1F75568;
            }
            return System.Collections.Generic.List<object>.get_Item(this.nodes, index); // tail call
            L_1F75568:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F7556C Offset: 0x1F7556C
        public IEnumerable<AIPatrolPathNodeBehaviour> get_Nodes()
        {
            return this.nodes;
        }

        // RVA: 0x1F75574 Offset: 0x1F75574
        public void .ctor()
        {
            if ((*(0x3B0AF30) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<AIPatrolPathNodeBehaviour>));
                goto L_1F755B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AIPatrolPathNodeBehaviour>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<AIPatrolPathNodeBehaviour>));
            *(0x3B0AF30) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<AIPatrolPathNodeBehaviour>));
            L_1F755B4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F75600;
            System.Collections.Generic.List<object>.ctor(x0);
            this.nodes = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            this.uniqueId = -1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1F75600:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
