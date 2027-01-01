// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1293
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class FleetRecentAttacksLog : MonoBehaviour
    {
        // ---- Fields ----
        private Dictionary<ulong, FleetRecentAttacksLog.FleetRecentAttackDetail> recentAttacksByUnit; // 0x18
        private Dictionary<int, FleetRecentAttacksLog.FleetRecentAttackDetail> mostRecentAttacks; // 0x20
        public float RecentAttackTime; // 0x28

        // ---- Methods ----

        // RVA: 0x1FA4440 Offset: 0x1FA4440
        public void Clear()
        {
            if ((*(0x3B0B12B) & 1) != 0) {
                x19 = this;
                goto L_1FA4478;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<ulong, FleetRecentAttacksLog.FleetRecentAttackDetail>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FleetRecentAttacksLog.FleetRecentAttackDetail>.Clear()));
            *(0x3B0B12B) = 1;
            L_1FA4478:
            if (this.recentAttacksByUnit == 0) {
                x0 = this.recentAttacksByUnit;
                goto L_1FA44B0;
            }
            System.Collections.Generic.Dictionary<ulong, object>.Clear(this.recentAttacksByUnit);
            if (this.mostRecentAttacks == 0) {
                x0 = this.mostRecentAttacks;
                goto L_1FA44B0;
            }
            System.Collections.Generic.Dictionary<int, object>.Clear(this.mostRecentAttacks); // tail call
            return;
            L_1FA44B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA44B4 Offset: 0x1FA44B4
        public void LogAttack(Unit inflictor, Fleet receiver)
        {
            if ((*(0x3B0B12C) & 1) != 0) {
                x1 = inflictor;
                x19 = inflictor;
                x2 = receiver;
                x20 = receiver;
                x21 = this;
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_1FA4544;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<ulong, FleetRecentAttacksLog.FleetRecentAttackDetail>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FleetRecentAttacksLog.FleetRecentAttackDetail>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FleetRecentAttacksLog.FleetRecentAttackDetail>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<ulong, FleetRecentAttacksLog.FleetRecentAttackDetail>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FleetRecentAttacksLog.FleetRecentAttackDetail));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Helper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B12C) = 1;
            x24 = &slot(typeof(UnityEngine.Object));
            L_1FA4544:
            local_0 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1FA4558;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1FA4558:
            t1 = UnityEngine.Object.op_Inequality(inflictor, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                x25 = &slot(typeof(Pixelfactor.IP.Engine.FleetRecentAttacksLog.FleetRecentAttackDetail));
                goto L_1FA4648;
            }
            local_0 = 0;
            if (receiver == 0) {
                x0 = t1;
                goto L_1FA4730;
            }
            if (inflictor == 0) {
                x0 = t1;
                goto L_1FA4730;
            }
            if (MEM32(typeof(Pixelfactor.IP.Helper) + 0xE0) != 0) {
                x22 = MEM32(receiver + 0x198);
                x23 = MEM32(inflictor + 0xD8);
                x25 = &slot(typeof(Pixelfactor.IP.Engine.FleetRecentAttacksLog.FleetRecentAttackDetail));
                goto L_1FA45A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Helper));
            x22 = MEM32(receiver + 0x198);
            x23 = MEM32(inflictor + 0xD8);
            x25 = &slot(typeof(Pixelfactor.IP.Engine.FleetRecentAttacksLog.FleetRecentAttackDetail));
            L_1FA45A0:
            t2 = Pixelfactor.IP.Helper.OrderedPairId(x22, x23);
            if (this.recentAttacksByUnit == 0) {
                x0 = t2;
                goto L_1FA4730;
            }
            t3 = System.Collections.Generic.Dictionary<ulong, object>.TryGetValue(this.recentAttacksByUnit, t2, sp);
            if ((t3 & 1) != 0) goto L_1FA4630;
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_1FA4730;
            System.Object.ctor(x0);
            local_0 = x0;
            MEM64(x0 + 0x18) = receiver;
            MEM32((x0 + 0x18) - 0x8) = MEM32(inflictor + 0xD8);
            IL2CPP_WRITE_BARRIER((x0 + 0x18), receiver);
            if (this.recentAttacksByUnit == 0) {
                x0 = this.recentAttacksByUnit;
                goto L_1FA4730;
            }
            System.Collections.Generic.Dictionary<ulong, object>.Add(this.recentAttacksByUnit, t2, x0);
            L_1FA4630:
            t4 = UnityEngine.Time.get_time();
            if (t2 == 0) goto L_1FA4730;
            MEM32(t2 + 0x20) = t4;
            goto L_1FA464C;
            L_1FA4648:
            if (receiver == 0) goto L_1FA4730;
            L_1FA464C:
            if (this.mostRecentAttacks == 0) {
                x0 = this.mostRecentAttacks;
                goto L_1FA4730;
            }
            t5 = System.Collections.Generic.Dictionary<int, object>.TryGetValue(this.mostRecentAttacks, MEM32(receiver + 0x198), (sp + 8));
            if ((t5 & 1) != 0) goto L_1FA46AC;
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_1FA4730;
            System.Object.ctor(x0);
            local_8 = x0;
            if (this.mostRecentAttacks == 0) {
                x0 = this.mostRecentAttacks;
                goto L_1FA4730;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.mostRecentAttacks, MEM32(receiver + 0x198), x0);
            L_1FA46AC:
            t6 = UnityEngine.Time.get_time();
            if (this == 0) goto L_1FA4730;
            this.mostRecentAttacks = t6;
            if (x0 == 0) goto L_1FA4730;
            MEM64(x0 + 0x18) = receiver;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), receiver);
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1FA46E8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1FA46E8:
            t7 = UnityEngine.Object.op_Inequality(inflictor, 0);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1FA470C;
            }
            if (inflictor == 0) {
                x0 = t7;
                goto L_1FA4730;
            }
            if (receiver != 0) {
                x8 = MEM32(inflictor + 0xD8);
                goto L_1FA4714;
            }
            x0 = t7;
            goto L_1FA4730;
            L_1FA470C:
            if (receiver == 0) goto L_1FA4730;
            x8 = -1;
            L_1FA4714:
            MEM32(receiver + 0x10) = x8;
            return;
            L_1FA4730:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA473C Offset: 0x1FA473C
        public bool FleetRecentlyAttacked(Fleet receiver, float maxTime)
        {
            if ((*(0x3B0B12D) & 1) != 0) {
                f8 = f0;
                x0 = this;
                x1 = receiver;
                x19 = receiver;
                x2 = maxTime;
                x20 = this;
                goto L_1FA4774;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FleetRecentAttacksLog.FleetRecentAttackDetail>.TryGetValue()));
            *(0x3B0B12D) = 1;
            f8 = f0;
            L_1FA4774:
            local_8 = 0;
            if (receiver == 0) goto L_1FA47D8;
            if (this.mostRecentAttacks == 0) {
                x0 = this.mostRecentAttacks;
                goto L_1FA47D8;
            }
            t1 = System.Collections.Generic.Dictionary<int, object>.TryGetValue(this.mostRecentAttacks, MEM32(receiver + 0x198), (sp + 8));
            if ((t1 & 1) == 0) goto L_1FA47C4;
            t2 = UnityEngine.Time.get_time();
            if (0 == 0) goto L_1FA47D8;
            x0 = ((t2 - *(0x20)) < 0 ? 1 : 0);
            goto L_1FA47C8;
            L_1FA47C4:
            x0 = 0;
            L_1FA47C8:
            return x0;
            L_1FA47D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA47DC Offset: 0x1FA47DC
        public bool FleetRecentlyAttackedBy(Unit inflictor, Fleet receiver)
        {
            if ((*(0x3B0B12E) & 1) != 0) {
                x0 = this;
                x1 = inflictor;
                x19 = this;
                x2 = receiver;
                x20 = inflictor;
                x21 = receiver;
                goto L_1FA4820;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<ulong, FleetRecentAttacksLog.FleetRecentAttackDetail>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Helper));
            *(0x3B0B12E) = 1;
            L_1FA4820:
            local_8 = 0;
            if (receiver == 0) goto L_1FA48C0;
            if (inflictor == 0) goto L_1FA48C0;
            if (MEM32(typeof(Pixelfactor.IP.Helper) + 0xE0) != 0) {
                x20 = MEM32(inflictor + 0xD8);
                x21 = MEM32(receiver + 0x198);
                goto L_1FA484C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Helper));
            x20 = MEM32(inflictor + 0xD8);
            x21 = MEM32(receiver + 0x198);
            L_1FA484C:
            t1 = Pixelfactor.IP.Helper.OrderedPairId(x21, x20);
            if (this.recentAttacksByUnit == 0) {
                x0 = t1;
                goto L_1FA48C0;
            }
            t2 = System.Collections.Generic.Dictionary<ulong, object>.TryGetValue(this.recentAttacksByUnit, t1, (sp + 8));
            if ((t2 & 1) == 0) goto L_1FA48AC;
            t3 = UnityEngine.Time.get_time();
            if (0 == 0) goto L_1FA48C0;
            x0 = ((t3 - *(0x20)) < 0 ? 1 : 0);
            goto L_1FA48B0;
            L_1FA48AC:
            x0 = 0;
            L_1FA48B0:
            return x0;
            L_1FA48C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA48C4 Offset: 0x1FA48C4
        public Nullable<float> GetRecentTimeOfAttack(Unit inflictor, Fleet receiver)
        {
            if ((*(0x3B0B12F) & 1) != 0) {
                x0 = this;
                x1 = inflictor;
                x19 = this;
                x2 = receiver;
                x20 = inflictor;
                x21 = receiver;
                goto L_1FA4918;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<ulong, FleetRecentAttacksLog.FleetRecentAttackDetail>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Helper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            *(0x3B0B12F) = 1;
            L_1FA4918:
            local_8 = 0;
            if (receiver == 0) goto L_1FA49C4;
            if (inflictor == 0) goto L_1FA49C4;
            if (MEM32(typeof(Pixelfactor.IP.Helper) + 0xE0) != 0) {
                x20 = MEM32(inflictor + 0xD8);
                x21 = MEM32(receiver + 0x198);
                goto L_1FA4944;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Helper));
            x20 = MEM32(inflictor + 0xD8);
            x21 = MEM32(receiver + 0x198);
            L_1FA4944:
            t1 = Pixelfactor.IP.Helper.OrderedPairId(x21, x20);
            if (this.recentAttacksByUnit == 0) {
                x0 = t1;
                goto L_1FA49C4;
            }
            t2 = System.Collections.Generic.Dictionary<ulong, object>.TryGetValue(this.recentAttacksByUnit, t1, (sp + 8));
            if ((t2 & 1) == 0) goto L_1FA49A8;
            if (0 == 0) {
                x0 = t2;
                goto L_1FA49C4;
            }
            local_18 = 0;
            System.Nullable<float>.ctor((sp + 0x18), methodof(System.Nullable<float>..ctor()));
            x0 = 0;
            goto L_1FA49B0;
            L_1FA49A8:
            local_18 = 0;
            x0 = 0;
            L_1FA49B0:
            return x0;
            L_1FA49C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA49C8 Offset: 0x1FA49C8
        public void .ctor()
        {
            if ((*(0x3B0B130) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.Dictionary<ulong, FleetRecentAttacksLog.FleetRecentAttackDetail>));
                goto L_1FA4A20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FleetRecentAttacksLog.FleetRecentAttackDetail>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<ulong, FleetRecentAttacksLog.FleetRecentAttackDetail>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, FleetRecentAttacksLog.FleetRecentAttackDetail>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<ulong, FleetRecentAttacksLog.FleetRecentAttackDetail>));
            *(0x3B0B130) = 1;
            x21 = &slot(typeof(System.Collections.Generic.Dictionary<ulong, FleetRecentAttacksLog.FleetRecentAttackDetail>));
            L_1FA4A20:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FA4AA4;
            System.Collections.Generic.Dictionary<ulong, object>.ctor(x0);
            this.recentAttacksByUnit = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, FleetRecentAttacksLog.FleetRecentAttackDetail>));
            if (x0 == 0) goto L_1FA4AA4;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0);
            this.mostRecentAttacks = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            this.RecentAttackTime = 0x41a00000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1FA4AA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
