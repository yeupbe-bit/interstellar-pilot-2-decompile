// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.FleetOrders
// TypeDefIndex: 1826
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.FleetOrders
{
    public class PatrolOrder : PatrolOrderBase
    {
        // ---- Fields ----
        public bool IsLoop; // 0x5C
        public List<AIPatrolPathNode> Nodes; // 0x60

        // ---- Methods ----

        // RVA: 0x20849CC Offset: 0x20849CC
        public override FleetOrderType get_OrderType()
        {
            return 3;
        }

        // RVA: 0x20849D4 Offset: 0x20849D4
        public override int get_NodeCount()
        {
            if ((*(0x3B0B7CD) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2084A00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AIPatrolPathNode>.get_Count()));
            *(0x3B0B7CD) = 1;
            L_2084A00:
            if (this.Nodes == 0) goto L_2084A18;
            return MEM32(this.Nodes + 0x18);
            L_2084A18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2084A1C Offset: 0x2084A1C
        public override bool get_IsPathALoop()
        {
            return this.IsLoop;
        }

        // RVA: 0x2084A24 Offset: 0x2084A24
        public override IPatrolPathNode GetNodeAtIndex(int index)
        {
            if ((*(0x3B0B7CE) & 1) != 0) {
                x1 = index;
                x19 = index;
                x20 = this;
                goto L_2084A54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AIPatrolPathNode>.get_Item()));
            *(0x3B0B7CE) = 1;
            L_2084A54:
            if (this.Nodes == 0) {
                x0 = this.Nodes;
                goto L_2084A78;
            }
            return System.Collections.Generic.List<object>.get_Item(this.Nodes, index); // tail call
            L_2084A78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2084A7C Offset: 0x2084A7C
        public override string GetDescription()
        {
            if ((*(0x3B0B7CF) & 1) != 0) {
                x19 = this;
                x25 = &slot(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.PatrolOrder.<>c));
                goto L_2084B64;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Distinct<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<AIPatrolPathNode, Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<Sector, string>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Take<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Sector, string>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<AIPatrolPathNode, Sector>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Fleets.FleetOrders.PatrolOrder.<>c.<GetDescription>b__9_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Fleets.FleetOrders.PatrolOrder.<>c.<GetDescription>b__9_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.PatrolOrder.<>c));
            IL2CPP_RUNTIME_CLASS_INIT(", " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Patrol " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" + {0} more" /* string literal */);
            *(0x3B0B7CF) = 1;
            x25 = &slot(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.PatrolOrder.<>c));
            L_2084B64:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                x19 = this.Nodes;
                goto L_2084B7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            x19 = this.Nodes;
            L_2084B7C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_2084BE4;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<AIPatrolPathNode, Sector>));
                goto L_2084BA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x25);
            x20 = &slot(typeof(System.Func<AIPatrolPathNode, Sector>));
            L_2084BA0:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_2084E08;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.Fleets.FleetOrders.PatrolOrder.<>c.<GetDescription>b__9_0()));
            MEM64(MEM64(MEM64(x25) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x25) + 0xB8) + 0x8), x0);
            x20 = x0;
            L_2084BE4:
            t1 = System.Linq.Enumerable.Select<object, object>(x19, x20);
            t2 = System.Linq.Enumerable.Distinct<object>(t1);
            t3 = System.Linq.Enumerable.Any<object>(t2);
            if ((t3 & 1) == 0) goto L_2084DC0;
            System.Linq.Enumerable.Count<object>(t2);
            t4 = System.Linq.Enumerable.Take<object>(t2, 3);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x19 = t2;
                x20 = t4;
                x21 = &slot("Patrol " /* string literal */);
                x22 = &slot(", " /* string literal */);
                x26 = &slot(methodof(System.Linq.Enumerable.Count<Sector>()));
                x8 = MEM64(x25);
                goto L_2084C7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x19 = t2;
            x20 = t4;
            x21 = &slot("Patrol " /* string literal */);
            x22 = &slot(", " /* string literal */);
            x26 = &slot(methodof(System.Linq.Enumerable.Count<Sector>()));
            x8 = MEM64(x25);
            L_2084C7C:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x21 = MEM64(x21);
                x22 = MEM64(x22);
                x23 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_2084CF0;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x21 = MEM64(x21);
                x22 = MEM64(x22);
                x23 = &slot(typeof(System.Func<Sector, string>));
                goto L_2084CAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x21 = MEM64(x21);
            x22 = MEM64(x22);
            x23 = &slot(typeof(System.Func<Sector, string>));
            x8 = MEM64(x25);
            L_2084CAC:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_2084E08;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.Fleets.FleetOrders.PatrolOrder.<>c.<GetDescription>b__9_1()));
            MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x25) + 0xB8) + 0x10), x0);
            x23 = x0;
            L_2084CF0:
            t5 = System.Linq.Enumerable.Select<object, object>(x20, x23);
            t6 = System.String.Join(x22, t5);
            t7 = System.String.Concat(x21, t6);
            t8 = System.Linq.Enumerable.Count<object>(x20);
            t9 = System.Linq.Enumerable.Count<object>(x19);
            if (t8 >= t9) {
                x21 = t7;
                goto L_2084DEC;
            }
            t10 = System.Linq.Enumerable.Count<object>(x19);
            t11 = System.Linq.Enumerable.Count<object>(x20);
            local_c = (t10 - t11);
            il2cpp_helper_0xB0EA88(typeof(int));
            t12 = System.String.Format(" + {0} more" /* string literal */, x0);
            t13 = System.String.Concat(t7, t12);
            x21 = t13;
            goto L_2084DEC;
            L_2084DC0:
            if ((*(0x3B0B7D4) & 1) != 0) {
                x20 = &slot("Patrol" /* string literal */);
                goto L_2084DE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Patrol" /* string literal */);
            *(0x3B0B7D4) = 1;
            x20 = &slot("Patrol" /* string literal */);
            L_2084DE8:
            x21 = MEM64(x20);
            L_2084DEC:
            return x21;
            L_2084E08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2084E4C Offset: 0x2084E4C
        public void .ctor()
        {
            if ((*(0x3B0B7D0) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<AIPatrolPathNode>));
                goto L_2084E8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AIPatrolPathNode>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<AIPatrolPathNode>));
            *(0x3B0B7D0) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<AIPatrolPathNode>));
            L_2084E8C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2084F0C;
            System.Collections.Generic.List<object>.ctor(x0);
            this.Nodes = x0;
            IL2CPP_WRITE_BARRIER((this + 0x60), x0);
            MEM32(this + 0x24) = 0x3f000000;
            MEM32(this + 0x2C) = 0x43340000;
            MEM8(this + 0x54) = 1;
            MEM32(this + 0x58) = 1;
            MEM8(this + 0x18) = 1;
            MEM8(this + 0x20) = 1;
            MEM8(this + 0x28) = 1;
            MEM8(this + 0x34) = 1;
            MEM32(this + 0x38) = 1;
            MEM32(this + 0x48) = -1;
            MEM32(this + 0x50) = -1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_2084F0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
