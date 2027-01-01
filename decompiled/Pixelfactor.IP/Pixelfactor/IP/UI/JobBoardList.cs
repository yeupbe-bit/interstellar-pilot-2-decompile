// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 156
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class JobBoardList : ScrollList<MissionSpec>
    {
        // ---- Methods ----

        // RVA: 0x1E760A0 Offset: 0x1E760A0
        protected override void OnRefreshing()
        {
            if ((*(0x3B0A4BC) & 1) != 0) {
                x19 = this;
                x20 = 0x3b0a000;
                x21 = &slot(typeof(System.Collections.Generic.List<MissionSpec>));
                goto L_1E76140;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<MissionSpec>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<MissionSpec>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<MissionSpec>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<MissionSpec>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<MissionSpec>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<MissionSpec>.OnRefreshing()));
            *(0x3B0A4BC) = 1;
            x20 = 0x3b0a000;
            x21 = &slot(typeof(System.Collections.Generic.List<MissionSpec>));
            L_1E76140:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E7642C;
            System.Collections.Generic.List<object>.ctor(x0);
            t1 = Pixelfactor.IP.UI.JobBoardList.GetLocalRootUnit(this);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = x0;
                x21 = t1;
                goto L_1E76188;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = x0;
            x21 = t1;
            L_1E76188:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1E763E4;
            t3 = Pixelfactor.IP.UI.JobBoardList.GetMissionSpecs(t2, x21);
            if (t3 == 0) goto L_1E763E4;
            if (MEM16(MEM64(t3) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<MissionSpec>);
                x21 = t3;
                goto L_1E761E4;
            }
            x0 = t3;
            x1 = typeof(System.Collections.Generic.IEnumerable<MissionSpec>);
            x10 = (MEM64(MEM64(t3) + 0xB0) + 8);
            x21 = t3;
            x8 = MEM64(t3);
            x9 = MEM16(MEM64(t3) + 0x12A);
            L_1E761CC:
            if (MEM64(x10 - 0x8) == x1) goto L_1E761F4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1E761CC;
            }
            L_1E761E4:
            il2cpp_helper_0xB00148(x21);
            goto L_1E76200;
            L_1E761F4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1E76200:
            t4 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                x21 = t4;
                x24 = &slot(typeof(System.IDisposable));
                goto L_1E76430;
            }
            x0 = t4;
            x21 = t4;
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(System.IDisposable));
            x25 = &slot(typeof(System.Collections.Generic.IEnumerator<MissionSpec>));
            x26 = &slot(methodof(System.Collections.Generic.List<MissionSpec>.Add()));
            L_1E76234:
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1E76264;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_1E7624C:
            if (MEM64(x10 - 0x8) == x1) goto L_1E76274;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1E7624C;
            }
            L_1E76264:
            il2cpp_helper_0xB00148(x21);
            goto L_1E76280;
            L_1E76274:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1E76280:
            t5 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1E76380;
            }
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_1E762C0;
            }
            x0 = t5;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_1E762A8:
            if (MEM64(x10 - 0x8) == x1) goto L_1E762D0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1E762A8;
            }
            L_1E762C0:
            il2cpp_helper_0xB00148(x21);
            goto L_1E762DC;
            L_1E762D0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1E762DC:
            t6 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t6 == 0) {
                x0 = t6;
                x22 = t6;
                goto L_1E76420;
            }
            t7 = UnityEngine.Component.get_gameObject(t6);
            if (t7 == 0) {
                x0 = t7;
                x22 = t6;
                goto L_1E76424;
            }
            t8 = UnityEngine.GameObject.get_activeSelf(t7);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_1E76234;
            }
            t9 = INDIRECT_CALL(MEM64(MEM64(t6) + 0x178))(t6, MEM64(MEM64(t6) + 0x180), x2, x3, x4, x5, x6, x7);
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_1E76234;
            }
            MEM32(x20 + 0x1C) = (MEM32(x20 + 0x1C) + 1);
            if (MEM64(x20 + 0x10) == 0) {
                x0 = t9;
                x22 = t6;
                goto L_1E76428;
            }
            if (MEM64(x20 + 0x18) >= MEM32(MEM64(x20 + 0x10) + 0x18)) {
                x22 = t6;
                x9 = MEM64(x26);
                goto L_1E76364;
            }
            MEM32(x20 + 0x18) = (MEM64(x20 + 0x18) + 1);
            MEM64((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x20) = t6;
            IL2CPP_WRITE_BARRIER(((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x20), t6);
            goto L_1E76234;
            L_1E76364:
            System.Collections.Generic.List<object>.AddWithResize(x20, x22);
            goto L_1E76234;
            L_1E76380:
            x22 = 0;
            L_1E76384:
            if (x21 == 0) goto L_1E763E0;
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_1E763B8;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_1E763A0:
            if (MEM64(x10 - 0x8) == x1) goto L_1E763C8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1E763A0;
            }
            L_1E763B8:
            il2cpp_helper_0xB00148(x21);
            goto L_1E763D4;
            L_1E763C8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1E763D4:
            t10 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1E763E0:
            if (x22 != 0) goto L_1E76434;
            L_1E763E4:
            t11 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1E8))(this, x20, MEM64(MEM64(this) + 0x1F0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.ScrollList<object>.OnRefreshing(this); // tail call
            return;
            L_1E76420:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E76424:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E76428:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E7642C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E76430:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E76434:
            il2cpp_helper_0xAF5570(x22);
            goto L_1E76460;
            L_1E76460:
            if (x1 != 1) {
                x23 = x0;
                goto L_1E76480;
            }
            t12 = __cxa_begin_catch(x0);
            t13 = __cxa_end_catch(t12);
            x0 = t13;
            x22 = MEM64(t12);
            goto L_1E76384;
            L_1E76480:
            if (x21 == 0) {
                x22 = 0;
                goto L_1E764E0;
            }
            x22 = 0;
            L_1E76488:
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_1E764B8;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_1E764A0:
            if (MEM64(x10 - 0x8) == x1) goto L_1E764C8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1E764A0;
            }
            L_1E764B8:
            il2cpp_helper_0xB00148(x21);
            goto L_1E764D4;
            L_1E764C8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1E764D4:
            t14 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1E764E0:
            if (x22 != 0) goto L_1E764EC;
            _Unwind_Resume(x23);
            L_1E764EC:
            il2cpp_helper_0xAF5570(x22);
            if (x21 != 0) {
                x23 = x0;
                goto L_1E76488;
            }
            x23 = x0;
            goto L_1E764E0;
        }

        // RVA: 0x1E765D4 Offset: 0x1E765D4
        private IEnumerable<MissionSpec> GetMissionSpecs(Unit unit)
        {
            if ((*(0x3B0A4BD) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E76660;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderBy<MissionSpec, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<MissionSpec>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<MissionSpec, int>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<MissionSpec, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.JobBoardList.<>c.<GetMissionSpecs>b__1_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.JobBoardList.<>c.<GetMissionSpecs>b__1_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.JobBoardList.<>c));
            *(0x3B0A4BD) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E76660:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1E76670;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1E76670:
            if (*(0x3B067FB) != 0) goto L_1E76690;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E76690:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1E766A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1E766A4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E7681C;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.GetJobsAtUnit(MEM64(MEM64(x0 + 0xB8) + 0x10), unit);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E7680C;
            }
            if (MEM32(typeof(Pixelfactor.IP.UI.JobBoardList.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.JobBoardList.<>c);
                x19 = t1;
                x22 = &slot(typeof(Pixelfactor.IP.UI.JobBoardList.<>c));
                goto L_1E766E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.JobBoardList.<>c));
            x0 = typeof(Pixelfactor.IP.UI.JobBoardList.<>c);
            x19 = t1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.JobBoardList.<>c));
            L_1E766E0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1E76748;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<MissionSpec, bool>));
                goto L_1E76704;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            x20 = &slot(typeof(System.Func<MissionSpec, bool>));
            L_1E76704:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1E7681C;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.JobBoardList.<>c.<GetMissionSpecs>b__1_0()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x8), x0);
            x20 = x0;
            L_1E76748:
            t2 = System.Linq.Enumerable.Where<object>(x19, x20);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = t2;
                x8 = MEM64(x22);
                goto L_1E7677C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = t2;
            x8 = MEM64(x22);
            L_1E7677C:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x20 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_1E767E8;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<MissionSpec, int>));
                goto L_1E767A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x20 = &slot(typeof(System.Func<MissionSpec, int>));
            x8 = MEM64(x22);
            L_1E767A4:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1E7681C;
            System.Func<object, int>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.JobBoardList.<>c.<GetMissionSpecs>b__1_1()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x10), x0);
            x20 = x0;
            L_1E767E8:
            return System.Linq.Enumerable.OrderBy<object, int>(x19, x20); // tail call
            L_1E7680C:
            return x0;
            L_1E7681C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E76504 Offset: 0x1E76504
        private Unit GetLocalRootUnit()
        {
            if ((*(0x3B0A4BE) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E76544;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<MissionSpec>.get_Engine()));
            *(0x3B0A4BE) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E76544:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this + 0x50);
                goto L_1E76558;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this + 0x50);
            L_1E76558:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E765C0;
            if (MEM64(this + 0x50) == 0) {
                x0 = MEM64(this + 0x50);
                goto L_1E765D0;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_PlayerRootUnit(MEM64(this + 0x50));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t2;
                goto L_1E76594;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t2;
            L_1E76594:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1E765C0;
            if (MEM64(this + 0x50) == 0) {
                x0 = MEM64(this + 0x50);
                goto L_1E765D0;
            }
            return Pixelfactor.IP.Engine.EngineASX.get_PlayerRootUnit(MEM64(this + 0x50)); // tail call
            L_1E765C0:
            return 0;
            L_1E765D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E76820 Offset: 0x1E76820
        public void .ctor()
        {
            if ((*(0x3B0A4BF) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<MissionSpec>));
                goto L_1E76860;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<MissionSpec>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<MissionSpec>));
            *(0x3B0A4BF) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<MissionSpec>));
            L_1E76860:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<MissionSpec>..ctor()));
                goto L_1E76878;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<MissionSpec>..ctor()));
            L_1E76878:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
        }
    }
}
