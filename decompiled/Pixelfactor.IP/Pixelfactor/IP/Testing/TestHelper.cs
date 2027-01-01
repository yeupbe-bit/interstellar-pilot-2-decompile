// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Testing
// TypeDefIndex: 950
// ============================================================================
namespace Pixelfactor.IP.Testing
{
    public static class TestHelper
    {
        // ---- Methods ----

        // RVA: 0x1EC0F14 Offset: 0x1EC0F14
        public static void DeclareWarWithTargetUnitTwoWay()
        {
            if ((*(0x3B0A826) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EC0F50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A826) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EC0F50:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1EC0F60;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1EC0F60:
            if (*(0x3B067FB) != 0) goto L_1EC0F80;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EC0F80:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1EC0F9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1EC0F9C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EC0FB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            L_1EC0FB8:
            t1 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t1 & 1) == 0) goto L_1EC10CC;
            if (x19 == 0) {
                x0 = t1;
                goto L_1EC10D8;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(x19);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t2;
                goto L_1EC0FF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t2;
            L_1EC0FF4:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1EC10CC;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(x19 + 0x480);
                goto L_1EC101C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(x19 + 0x480);
            L_1EC101C:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1EC10CC;
            if (MEM64(x19 + 0x480) == 0) {
                x0 = t4;
                goto L_1EC10D8;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x19 + 0x480) + 0x178);
                goto L_1EC104C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(x19 + 0x480) + 0x178);
            L_1EC104C:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_1EC10CC;
            if (MEM64(x19 + 0x480) == 0) {
                x0 = t5;
                goto L_1EC10D8;
            }
            if (MEM64(MEM64(x19 + 0x480) + 0x178) == 0) {
                x0 = t5;
                goto L_1EC10D8;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x19 + 0x480) + 0x178) + 0xA8);
                goto L_1EC1084;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(MEM64(x19 + 0x480) + 0x178) + 0xA8);
            L_1EC1084:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) goto L_1EC10CC;
            t7 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(x19);
            if (MEM64(x19 + 0x480) == 0) {
                x0 = t7;
                goto L_1EC10D8;
            }
            if (MEM64(MEM64(x19 + 0x480) + 0x178) == 0) {
                x0 = t7;
                goto L_1EC10D8;
            }
            if (t7 == 0) {
                x0 = t7;
                goto L_1EC10D8;
            }
            Pixelfactor.IP.Engine.Factions.Faction.SetAsHostileToTwoWay(t7, MEM64(MEM64(MEM64(x19 + 0x480) + 0x178) + 0xA8)); // tail call
            return;
            L_1EC10CC:
            return;
            L_1EC10D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EC10DC Offset: 0x1EC10DC
        public static void UnstableWormholes_RepointAll()
        {
            if ((*(0x3B0A827) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EC1178;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            *(0x3B0A827) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EC1178:
            local_58 = 0;
            local_60 = 0;
            local_50 = 0;
            local_38 = 0;
            local_40 = 0;
            local_30 = 0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1EC119C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1EC119C:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EC132C;
            if (MEM32(x0 + 0xE0) != 0) goto L_1EC11B4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_1EC11B4:
            if (*(0x3B067FB) != 0) {
                x20 = 0x3b06000;
                goto L_1EC11D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x20 = 0x3b06000;
            L_1EC11D4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1EC11E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1EC11E8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EC1370;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_1EC1370;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            local_50 = local_18;
            local_60 = local_28;
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            x23 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            x24 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            L_1EC1248:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x50));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1EC1320;
            }
            if (local_28 == 0) {
                x0 = local_28;
                goto L_1EC1364;
            }
            t3 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(local_28, 8);
            if (t3 == 0) {
                x0 = t3;
                goto L_1EC1248;
            }
            t4 = System.Collections.Generic.HashSet<object>.GetEnumerator(t3);
            local_30 = local_18;
            local_40 = local_28;
            x0 = t4;
            L_1EC128C:
            t5 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1EC12C0;
            }
            if (local_28 == 0) {
                x0 = t5;
                goto L_1EC12E8;
            }
            if (MEM64(local_28 + 0xB8) == 0) {
                x0 = t5;
                goto L_1EC12F0;
            }
            if (MEM8(MEM64(local_28 + 0xB8) + 0x30) == 0) {
                x0 = t5;
                goto L_1EC128C;
            }
            Pixelfactor.IP.Testing.TestHelper.RepointWormhole(local_28);
            goto L_1EC128C;
            L_1EC12C0:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x30));
            if (0 != 0) {
                x19 = 0;
                goto L_1EC1368;
            }
            if (3 == 3) {
                x19 = 0;
                goto L_1EC1248;
            }
            if (3 == 0) {
                x19 = 0;
                goto L_1EC1248;
            }
            goto L_1EC1320;
            L_1EC12E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1EC1364;
            L_1EC12F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1EC1364;
            L_1EC1320:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            L_1EC132C:
            return;
            L_1EC1364:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EC1368:
            il2cpp_helper_0xAF5570(x19);
            L_1EC1370:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1EC1390;
            L_1EC1390:
            local_8 = x1;
            local_10 = x0;
            if (x1 != 1) goto L_1EC13C8;
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (MEM64(t6) == 0) goto L_1EC132C;
            il2cpp_helper_0xAF5570(MEM64(t6));
            L_1EC13C8:
            x19 = 0;
            goto L_1EC13D4;
            L_1EC13D4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (x19 != 0) goto L_1EC13EC;
            _Unwind_Resume(x0);
            L_1EC13EC:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1EC13F8 Offset: 0x1EC13F8
        private static void RepointWormhole(Unit wormhole)
        {
            if (wormhole == 0) {
                x0 = wormhole;
                goto L_1EC1428;
            }
            if (MEM64(wormhole + 0xB8) == 0) {
                x0 = MEM64(wormhole + 0xB8);
                goto L_1EC1428;
            }
            Pixelfactor.IP.Engine.Wormhole.RandomizeTargetAndSetNextChangeTime(MEM64(wormhole + 0xB8));
            if (MEM64(wormhole + 0xB8) == 0) {
                x0 = MEM64(wormhole + 0xB8);
                goto L_1EC1428;
            }
            Pixelfactor.IP.Engine.Wormhole.RemoveAllFactionIntelOfWormholeEntry(MEM64(wormhole + 0xB8)); // tail call
            return;
            L_1EC1428:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EC142C Offset: 0x1EC142C
        public static void UnstableWormholes_RepointOne()
        {
            if ((*(0x3B0A828) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EC14CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            *(0x3B0A828) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EC14CC:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1EC14F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1EC14F0:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EC1690;
            if (MEM32(x0 + 0xE0) != 0) goto L_1EC1508;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_1EC1508:
            if (*(0x3B067FB) != 0) goto L_1EC1528;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EC1528:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1EC153C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1EC153C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EC16D8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_1EC16D8;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            L_1EC159C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1EC1684;
            }
            if (local_18 == 0) {
                x0 = local_18;
                goto L_1EC16CC;
            }
            t3 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(local_18, 8);
            if (t3 == 0) {
                x0 = t3;
                goto L_1EC159C;
            }
            t4 = System.Collections.Generic.HashSet<object>.GetEnumerator(t3);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t4;
            L_1EC15E0:
            t5 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1EC161C;
            }
            if (local_18 == 0) {
                x0 = t5;
                goto L_1EC1644;
            }
            if (MEM64(local_18 + 0xB8) == 0) {
                x0 = t5;
                goto L_1EC164C;
            }
            if (MEM8(MEM64(local_18 + 0xB8) + 0x30) == 0) {
                x0 = t5;
                goto L_1EC15E0;
            }
            Pixelfactor.IP.Testing.TestHelper.RepointWormhole(local_18);
            x21 = 0;
            x26 = 2;
            goto L_1EC1624;
            L_1EC161C:
            x21 = 0;
            x26 = 3;
            L_1EC1624:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_1EC16D0;
            if (x26 == 3) goto L_1EC159C;
            if (x26 == 0) goto L_1EC159C;
            goto L_1EC1684;
            L_1EC1644:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1EC16CC;
            L_1EC164C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1EC16CC;
            L_1EC1684:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_1EC1690:
            return;
            L_1EC16CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EC16D0:
            il2cpp_helper_0xAF5570(x21);
            L_1EC16D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1EC16FC;
            L_1EC16FC:
            if (x1 != 1) {
                x26 = x0;
                goto L_1EC1734;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t6) == 0) goto L_1EC1690;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x26 = x0;
            L_1EC1734:
            x19 = 0;
            goto L_1EC1740;
            L_1EC1740:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x19 != 0) goto L_1EC1758;
            _Unwind_Resume(x26);
            L_1EC1758:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1EC1764 Offset: 0x1EC1764
        public static void PeaceWithCurrentTargetTwoWay()
        {
            if ((*(0x3B0A829) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EC17A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A829) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EC17A0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1EC17B0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1EC17B0:
            if (*(0x3B067FB) != 0) goto L_1EC17D0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EC17D0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1EC17EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1EC17EC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EC1808;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            L_1EC1808:
            t1 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t1 & 1) == 0) goto L_1EC191C;
            if (x19 == 0) {
                x0 = t1;
                goto L_1EC1928;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(x19);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t2;
                goto L_1EC1844;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t2;
            L_1EC1844:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1EC191C;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(x19 + 0x480);
                goto L_1EC186C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(x19 + 0x480);
            L_1EC186C:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1EC191C;
            if (MEM64(x19 + 0x480) == 0) {
                x0 = t4;
                goto L_1EC1928;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x19 + 0x480) + 0x178);
                goto L_1EC189C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(x19 + 0x480) + 0x178);
            L_1EC189C:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_1EC191C;
            if (MEM64(x19 + 0x480) == 0) {
                x0 = t5;
                goto L_1EC1928;
            }
            if (MEM64(MEM64(x19 + 0x480) + 0x178) == 0) {
                x0 = t5;
                goto L_1EC1928;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x19 + 0x480) + 0x178) + 0xA8);
                goto L_1EC18D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(MEM64(x19 + 0x480) + 0x178) + 0xA8);
            L_1EC18D4:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) goto L_1EC191C;
            t7 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(x19);
            if (MEM64(x19 + 0x480) == 0) {
                x0 = t7;
                goto L_1EC1928;
            }
            if (MEM64(MEM64(x19 + 0x480) + 0x178) == 0) {
                x0 = t7;
                goto L_1EC1928;
            }
            if (t7 == 0) {
                x0 = t7;
                goto L_1EC1928;
            }
            Pixelfactor.IP.Engine.Factions.Faction.SetAsPeaceTwoWay(t7, MEM64(MEM64(MEM64(x19 + 0x480) + 0x178) + 0xA8)); // tail call
            return;
            L_1EC191C:
            return;
            L_1EC1928:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EC192C Offset: 0x1EC192C
        public static void MakeCurrentTargetFactionNeutralOpinion()
        {
        }

        // RVA: 0x1EC1B18 Offset: 0x1EC1B18
        public static void MakeCurrentTargetFactionFriendlyOpinion()
        {
            Pixelfactor.IP.Testing.TestHelper.MakeCurrentTargetOpinionValue(x0); // tail call
            return;
        }

        // RVA: 0x1EC1B20 Offset: 0x1EC1B20
        public static void MakeCurrentTargetFactionUnfriendlyOpinion()
        {
            Pixelfactor.IP.Testing.TestHelper.MakeCurrentTargetOpinionValue(x0); // tail call
            return;
        }

        // RVA: 0x1EC1934 Offset: 0x1EC1934
        public static void MakeCurrentTargetOpinionValue(float opinion)
        {
            if ((*(0x3B0A82A) & 1) != 0) {
                f8 = f0;
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EC1978;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A82A) = 1;
            f8 = f0;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EC1978:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1EC1988;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1EC1988:
            if (*(0x3B067FB) != 0) goto L_1EC19A8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EC19A8:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1EC19C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1EC19C4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EC19E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            L_1EC19E0:
            t1 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t1 & 1) == 0) goto L_1EC1B04;
            if (x19 == 0) {
                x0 = t1;
                goto L_1EC1B14;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(x19);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t2;
                goto L_1EC1A1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t2;
            L_1EC1A1C:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1EC1B04;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(x19 + 0x480);
                goto L_1EC1A44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(x19 + 0x480);
            L_1EC1A44:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1EC1B04;
            if (MEM64(x19 + 0x480) == 0) {
                x0 = t4;
                goto L_1EC1B14;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x19 + 0x480) + 0x178);
                goto L_1EC1A74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(x19 + 0x480) + 0x178);
            L_1EC1A74:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_1EC1B04;
            if (MEM64(x19 + 0x480) == 0) {
                x0 = t5;
                goto L_1EC1B14;
            }
            if (MEM64(MEM64(x19 + 0x480) + 0x178) == 0) {
                x0 = t5;
                goto L_1EC1B14;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x19 + 0x480) + 0x178) + 0xA8);
                goto L_1EC1AAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(MEM64(x19 + 0x480) + 0x178) + 0xA8);
            L_1EC1AAC:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) goto L_1EC1B04;
            if (MEM64(x19 + 0x480) == 0) {
                x0 = t6;
                goto L_1EC1B14;
            }
            if (MEM64(MEM64(x19 + 0x480) + 0x178) == 0) {
                x0 = t6;
                goto L_1EC1B14;
            }
            t7 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(x19);
            if (MEM64(MEM64(MEM64(x19 + 0x480) + 0x178) + 0xA8) == 0) {
                x0 = t7;
                goto L_1EC1B14;
            }
            Pixelfactor.IP.Engine.Factions.Faction.SetOpinionWith(MEM64(MEM64(MEM64(x19 + 0x480) + 0x178) + 0xA8), t7, 0); // tail call
            return;
            L_1EC1B04:
            return;
            L_1EC1B14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EC1B28 Offset: 0x1EC1B28
        public static void SetWorstOpinionWithCurrentTarget()
        {
        }

        // RVA: 0x1EC1B30 Offset: 0x1EC1B30
        public static void SetOpinionWithCurrentTarget(float opinion)
        {
            if ((*(0x3B0A82B) & 1) != 0) {
                f8 = f0;
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EC1B74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A82B) = 1;
            f8 = f0;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EC1B74:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1EC1B84;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1EC1B84:
            if (*(0x3B067FB) != 0) goto L_1EC1BA4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EC1BA4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1EC1BC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1EC1BC0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EC1BDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            L_1EC1BDC:
            t1 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t1 & 1) == 0) goto L_1EC1CF8;
            if (x19 == 0) {
                x0 = t1;
                goto L_1EC1D08;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(x19);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t2;
                goto L_1EC1C18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t2;
            L_1EC1C18:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1EC1CF8;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(x19 + 0x480);
                goto L_1EC1C40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(x19 + 0x480);
            L_1EC1C40:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1EC1CF8;
            if (MEM64(x19 + 0x480) == 0) {
                x0 = t4;
                goto L_1EC1D08;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x19 + 0x480) + 0x178);
                goto L_1EC1C70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(x19 + 0x480) + 0x178);
            L_1EC1C70:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_1EC1CF8;
            if (MEM64(x19 + 0x480) == 0) {
                x0 = t5;
                goto L_1EC1D08;
            }
            if (MEM64(MEM64(x19 + 0x480) + 0x178) == 0) {
                x0 = t5;
                goto L_1EC1D08;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x19 + 0x480) + 0x178) + 0xA8);
                goto L_1EC1CA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(MEM64(x19 + 0x480) + 0x178) + 0xA8);
            L_1EC1CA8:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) goto L_1EC1CF8;
            t7 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(x19);
            if (MEM64(x19 + 0x480) == 0) {
                x0 = t7;
                goto L_1EC1D08;
            }
            if (MEM64(MEM64(x19 + 0x480) + 0x178) == 0) {
                x0 = t7;
                goto L_1EC1D08;
            }
            if (t7 == 0) {
                x0 = t7;
                goto L_1EC1D08;
            }
            Pixelfactor.IP.Engine.Factions.Faction.SetOpinionWithTwoWay(t7, MEM64(MEM64(MEM64(x19 + 0x480) + 0x178) + 0xA8), 0); // tail call
            return;
            L_1EC1CF8:
            return;
            L_1EC1D08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EC1D0C Offset: 0x1EC1D0C
        public static void KillPlayerUnit()
        {
            if ((*(0x3B0A82C) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EC1D4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A82C) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EC1D4C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1EC1D5C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1EC1D5C:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_1EC1D7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_1EC1D7C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1EC1D98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x22 = &slot(typeof(UnityEngine.Object));
            L_1EC1D98:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EC1DB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            L_1EC1DB4:
            t1 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t1 & 1) == 0) goto L_1EC1F40;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1EC1DD8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1EC1DD8:
            if (MEM8(x21 + 0x7FB) != 0) goto L_1EC1DF4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_1EC1DF4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EC1E08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EC1E08:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EC1F50;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
                goto L_1EC1E28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
            L_1EC1E28:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_1EC1F40;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1EC1E4C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1EC1E4C:
            if (MEM8(x21 + 0x7FB) != 0) goto L_1EC1E68;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_1EC1E68:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EC1E7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EC1E7C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EC1F50;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) goto L_1EC1F50;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48) == 0) goto L_1EC1F50;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48) + 0x68);
                goto L_1EC1EAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48) + 0x68);
            L_1EC1EAC:
            t3 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t3 & 1) == 0) goto L_1EC1F40;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1EC1ED0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1EC1ED0:
            if (MEM8(x21 + 0x7FB) != 0) goto L_1EC1EEC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_1EC1EEC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EC1F00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EC1F00:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EC1F50;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) goto L_1EC1F50;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48) == 0) goto L_1EC1F50;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48) + 0x68) == 0) goto L_1EC1F50;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48) + 0x68) + 0x90) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48) + 0x68) + 0x90);
                goto L_1EC1F50;
            }
            return Pixelfactor.IP.Engine.DestructableUnit.KillAnonymously(MEM64(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48) + 0x68) + 0x90)); // tail call
            L_1EC1F40:
            return;
            L_1EC1F50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EC1F54 Offset: 0x1EC1F54
        public static void SetCredits(int credits)
        {
            if ((*(0x3B0A82D) & 1) != 0) {
                x19 = credits;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EC1F94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A82D) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EC1F94:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1EC1FA4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1EC1FA4:
            if (*(0x3B067FB) != 0) goto L_1EC1FC4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EC1FC4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1EC1FE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1EC1FE0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EC1FFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            L_1EC1FFC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1EC2088;
            if (x20 == 0) {
                x0 = t1;
                goto L_1EC2094;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x4B0);
                goto L_1EC2028;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(x20 + 0x4B0);
            L_1EC2028:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1EC2088;
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(x20);
            if (t3 == 0) {
                x0 = t3;
                goto L_1EC2094;
            }
            if (((credits - MEM32(t3 + 0x160)) >= (-MEM32(t3 + 0x160)) ? (credits - MEM32(t3 + 0x160)) : -MEM32(t3 + 0x160)) == 0) goto L_1EC2088;
            Pixelfactor.IP.Engine.EngineASX.AddCreditsToPlayerFactionWithMsg(x20, ((credits - MEM32(t3 + 0x160)) >= (-MEM32(t3 + 0x160)) ? (credits - MEM32(t3 + 0x160)) : -MEM32(t3 + 0x160)), 6, 0, 0, 0); // tail call
            return;
            L_1EC2088:
            return;
            L_1EC2094:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EC2098 Offset: 0x1EC2098
        public static void KillPlayerRootUnit()
        {
            if ((*(0x3B0A82E) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EC20D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A82E) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EC20D8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1EC20E8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1EC20E8:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_1EC2108;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_1EC2108:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1EC2124;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x22 = &slot(typeof(UnityEngine.Object));
            L_1EC2124:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EC2140;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            L_1EC2140:
            t1 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t1 & 1) == 0) goto L_1EC22CC;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1EC2164;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1EC2164:
            if (MEM8(x21 + 0x7FB) != 0) goto L_1EC2180;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_1EC2180:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EC2194;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EC2194:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EC22DC;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_PlayerRootUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = t2;
                goto L_1EC21C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = t2;
            L_1EC21C0:
            t3 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t3 & 1) == 0) goto L_1EC22CC;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1EC21E4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1EC21E4:
            if (MEM8(x21 + 0x7FB) != 0) goto L_1EC2200;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_1EC2200:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EC2214;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EC2214:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EC22DC;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_PlayerRootUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t4 == 0) {
                x0 = t4;
                goto L_1EC22DC;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = MEM64(t4 + 0x90);
                goto L_1EC2244;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = MEM64(t4 + 0x90);
            L_1EC2244:
            t5 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t5 & 1) == 0) goto L_1EC22CC;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1EC2268;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1EC2268:
            if (MEM8(x21 + 0x7FB) != 0) goto L_1EC2284;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_1EC2284:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EC2298;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EC2298:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EC22DC;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_PlayerRootUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t6 == 0) {
                x0 = t6;
                goto L_1EC22DC;
            }
            if (MEM64(t6 + 0x90) == 0) {
                x0 = MEM64(t6 + 0x90);
                goto L_1EC22DC;
            }
            return Pixelfactor.IP.Engine.DestructableUnit.KillAnonymously(MEM64(t6 + 0x90)); // tail call
            L_1EC22CC:
            return;
            L_1EC22DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EC22E0 Offset: 0x1EC22E0
        public static void KillPlayerPerson()
        {
            if ((*(0x3B0A82F) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EC2320;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A82F) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EC2320:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1EC2330;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1EC2330:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_1EC2350;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_1EC2350:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1EC236C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x22 = &slot(typeof(UnityEngine.Object));
            L_1EC236C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EC2388;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            L_1EC2388:
            t1 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t1 & 1) == 0) goto L_1EC2480;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1EC23AC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1EC23AC:
            if (MEM8(x21 + 0x7FB) != 0) goto L_1EC23C8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_1EC23C8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EC23DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EC23DC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EC2490;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
                goto L_1EC23FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
            L_1EC23FC:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_1EC2480;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1EC2420;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1EC2420:
            if (MEM8(x21 + 0x7FB) != 0) goto L_1EC243C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_1EC243C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EC2450;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EC2450:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EC2490;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) goto L_1EC2490;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48);
                goto L_1EC2490;
            }
            return Pixelfactor.IP.Engine.Person.TryKill(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48)); // tail call
            L_1EC2480:
            return;
            L_1EC2490:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EC2494 Offset: 0x1EC2494
        public static void KillAllHostiles(Faction localFaction, Faction damagerFaction)
        {
            if ((*(0x3B0A830) & 1) != 0) {
                x1 = damagerFaction;
                x19 = damagerFaction;
                x20 = localFaction;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EC2504;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            *(0x3B0A830) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EC2504:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1EC251C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1EC251C:
            if (*(0x3B067FB) != 0) goto L_1EC253C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EC253C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EC2550;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EC2550:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EC25CC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_1EC25CC;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            L_1EC2588:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1EC25AC;
            }
            t3 = Pixelfactor.IP.Testing.TestHelper.KillSectorHostilesAsFaction(localFaction, damagerFaction, 0);
            x0 = t3;
            goto L_1EC2588;
            L_1EC25AC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1EC25B8:
            return;
            L_1EC25CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EC25D4:
            if (x1 != 1) {
                x20 = x0;
                goto L_1EC2608;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_1EC25B8;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x20 = x0;
            L_1EC2608:
            x19 = 0;
            goto L_1EC2614;
            L_1EC2614:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x19 != 0) goto L_1EC262C;
            _Unwind_Resume(x20);
            L_1EC262C:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1EC27F8 Offset: 0x1EC27F8
        public static int KillActiveSectorHostiles(Faction localFaction, Faction damagerFaction)
        {
            if ((*(0x3B0A831) & 1) != 0) {
                x1 = damagerFaction;
                x19 = damagerFaction;
                x20 = localFaction;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EC2844;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A831) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EC2844:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1EC2854;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1EC2854:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_1EC2874;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_1EC2874:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_1EC2890;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            x24 = &slot(typeof(UnityEngine.Object));
            L_1EC2890:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EC28AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            L_1EC28AC:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1EC2A20;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1EC28D0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1EC28D0:
            if (MEM8(x23 + 0x7FB) != 0) goto L_1EC28EC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_1EC28EC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1EC2900;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1EC2900:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EC2A38;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = t2;
                goto L_1EC292C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = t2;
            L_1EC292C:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_1EC2A20;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1EC2950;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1EC2950:
            if (MEM8(x23 + 0x7FB) != 0) goto L_1EC296C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_1EC296C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1EC2980;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1EC2980:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EC2A38;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                goto L_1EC29A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
            L_1EC29A0:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_1EC2A20;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1EC29C4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1EC29C4:
            if (MEM8(x23 + 0x7FB) != 0) goto L_1EC29E0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_1EC29E0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1EC29F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1EC29F4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EC2A38;
            return Pixelfactor.IP.Testing.TestHelper.KillSectorHostilesAsFaction(localFaction, damagerFaction, MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8)); // tail call
            L_1EC2A20:
            return 0;
            L_1EC2A38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EC2A3C Offset: 0x1EC2A3C
        public static IEnumerable<Unit> GetSectorHostiles(Faction localFaction, Sector sector)
        {
            if ((*(0x3B0A832) & 1) != 0) {
                x1 = sector;
                x19 = sector;
                x20 = localFaction;
                x22 = &slot(typeof(Pixelfactor.IP.Testing.TestHelper.<GetSectorHostiles>d__17));
                goto L_1EC2A78;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Testing.TestHelper.<GetSectorHostiles>d__17));
            *(0x3B0A832) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Testing.TestHelper.<GetSectorHostiles>d__17));
            L_1EC2A78:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1EC2AD8;
            System.Object.ctor(x0);
            MEM32(x0 + 0x10) = -2;
            t1 = System.Environment.get_CurrentManagedThreadId();
            MEM32(x0 + 0x20) = t1;
            MEM64(x0 + 0x40) = localFaction;
            IL2CPP_WRITE_BARRIER((x0 + 0x40), localFaction);
            MEM64(x0 + 0x30) = sector;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), sector);
            return x0;
            L_1EC2AD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EC2638 Offset: 0x1EC2638
        private static int KillSectorHostilesAsFaction(Faction localFaction, Faction damagerFaction, Sector sector)
        {
            if ((*(0x3B0A833) & 1) != 0) {
                x19 = damagerFaction;
                x2 = sector;
                x20 = localFaction;
                x21 = sector;
                x22 = &slot(methodof(System.Linq.Enumerable.ToList<Unit>()));
                x23 = &slot(metadata(Field$<PrivateImplementationDetails>.F5C26B880E1711334A1DA469A5652FD7E7D219EC077A79C3A17FDEBFB9D3647A));
                x24 = &slot(typeof(Pixelfactor.IP.Engine.UnitType[]));
                goto L_1EC26D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(metadata(Field$<PrivateImplementationDetails>.F5C26B880E1711334A1DA469A5652FD7E7D219EC077A79C3A17FDEBFB9D3647A));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitType[]));
            *(0x3B0A833) = 1;
            x22 = &slot(methodof(System.Linq.Enumerable.ToList<Unit>()));
            x23 = &slot(metadata(Field$<PrivateImplementationDetails>.F5C26B880E1711334A1DA469A5652FD7E7D219EC077A79C3A17FDEBFB9D3647A));
            x24 = &slot(typeof(Pixelfactor.IP.Engine.UnitType[]));
            L_1EC26D8:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            il2cpp_helper_0xB0E9F0(MEM64(x24));
            System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(x0, MEM64(x23));
            t1 = Pixelfactor.IP.Testing.TestHelper.GetSectorHostiles(localFaction, sector);
            t2 = System.Linq.Enumerable.ToList<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1EC278C;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(t2);
            x0 = t3;
            x21 = 0;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            L_1EC2738:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1EC2764;
            }
            t5 = Pixelfactor.IP.Testing.TestHelper.KillUnitIfHostile(0, localFaction, damagerFaction);
            x0 = t5;
            x21 = (x21 + (t5 & 1));
            goto L_1EC2738;
            L_1EC2764:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1EC2770:
            return x21;
            L_1EC278C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EC2794:
            if (x1 != 1) {
                x20 = x0;
                goto L_1EC27C8;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t6) == 0) goto L_1EC2770;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x20 = x0;
            L_1EC27C8:
            x19 = 0;
            goto L_1EC27D4;
            L_1EC27D4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x19 != 0) goto L_1EC27EC;
            _Unwind_Resume(x20);
            L_1EC27EC:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1EC2BEC Offset: 0x1EC2BEC
        public static void KillNonPlayerCivilianUnitsAsPlayer(Faction localFaction)
        {
            if ((*(0x3B0A834) & 1) != 0) {
                x19 = localFaction;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EC2C54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            *(0x3B0A834) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EC2C54:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1EC2C6C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1EC2C6C:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_1EC2C8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_1EC2C8C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EC2CA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EC2CA0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EC2D14;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_1EC2D14;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            L_1EC2CD8:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1EC2CF8;
            }
            Pixelfactor.IP.Testing.TestHelper.KillSectorNonPlayerCivilianUnitsAsPlayer(localFaction, 0);
            goto L_1EC2CD8;
            L_1EC2CF8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1EC2D04:
            return;
            L_1EC2D14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EC2D1C:
            if (x1 != 1) {
                x20 = x0;
                goto L_1EC2D50;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_1EC2D04;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x20 = x0;
            L_1EC2D50:
            x19 = 0;
            goto L_1EC2D5C;
            L_1EC2D5C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x19 != 0) goto L_1EC2D74;
            _Unwind_Resume(x20);
            L_1EC2D74:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1EC3024 Offset: 0x1EC3024
        public static void KillCurrentSectorNonPlayerCivilianUnitsAsPlayer(Faction localFaction)
        {
            if ((*(0x3B0A835) & 1) != 0) {
                x19 = localFaction;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EC3058;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A835) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EC3058:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1EC3068;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1EC3068:
            if (*(0x3B067FB) != 0) goto L_1EC3088;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EC3088:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EC309C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EC309C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EC30BC;
            Pixelfactor.IP.Testing.TestHelper.KillSectorNonPlayerCivilianUnitsAsPlayer(localFaction, MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8)); // tail call
            return;
            L_1EC30BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EC2D80 Offset: 0x1EC2D80
        private static void KillSectorNonPlayerCivilianUnitsAsPlayer(Faction localFaction, Sector sector)
        {
            if ((*(0x3B0A836) & 1) != 0) {
                x19 = sector;
                x20 = localFaction;
                x21 = &slot(metadata(Field$<PrivateImplementationDetails>.F5C26B880E1711334A1DA469A5652FD7E7D219EC077A79C3A17FDEBFB9D3647A));
                x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitType[]));
                goto L_1EC2E34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(metadata(Field$<PrivateImplementationDetails>.F5C26B880E1711334A1DA469A5652FD7E7D219EC077A79C3A17FDEBFB9D3647A));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitType[]));
            *(0x3B0A836) = 1;
            x21 = &slot(metadata(Field$<PrivateImplementationDetails>.F5C26B880E1711334A1DA469A5652FD7E7D219EC077A79C3A17FDEBFB9D3647A));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitType[]));
            L_1EC2E34:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            il2cpp_helper_0xB0E9F0(MEM64(x22));
            System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(x0, MEM64(x21));
            if (x0 == 0) goto L_1EC2FE8;
            if (MEM64(x0 + 0x18) < 1) goto L_1EC2FC8;
            x21 = x0;
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            x25 = 0;
            x26 = &slot(methodof(System.Linq.Enumerable.ToList<Unit>()));
            x27 = &slot(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            x8 = (MEM64(x0 + 0x18) & 0xffffffff);
            L_1EC2E98:
            if (x25 >= x8) goto L_1EC2FEC;
            if (sector == 0) goto L_1EC2FE8;
            t1 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(sector, MEM32((x21 + x25) + 0x20));
            if (t1 == 0) {
                x0 = t1;
                goto L_1EC2F60;
            }
            if (MEM32(t1 + 0x20) < 1) {
                x0 = t1;
                goto L_1EC2F60;
            }
            t2 = System.Linq.Enumerable.ToList<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1EC2FE8;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(t2);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t3;
            L_1EC2EF0:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1EC2F54;
            }
            if (x22 == 0) {
                x0 = t4;
                goto L_1EC2F74;
            }
            if (MEM32(local_b0 + 0xE0) != 0) {
                x23 = MEM64(x22 + 0xA8);
                goto L_1EC2F1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x23 = MEM64(x22 + 0xA8);
            L_1EC2F1C:
            t5 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1EC2EF0;
            }
            if (MEM64(x22 + 0xA8) == 0) {
                x0 = MEM64(x22 + 0xA8);
                goto L_1EC2F7C;
            }
            t6 = Pixelfactor.IP.Engine.Factions.Faction.get_IsCivilianFromFactionType(MEM64(x22 + 0xA8));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1EC2EF0;
            }
            Pixelfactor.IP.Testing.TestHelper.KillUnitIfNotPlayerOwned(x22, localFaction);
            goto L_1EC2EF0;
            L_1EC2F54:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1EC2F60:
            if ((x25 + 1) < MEM32(x21 + 0x18)) {
                x25 = (x25 + 1);
                x8 = MEM32(x21 + 0x18);
                goto L_1EC2E98;
            }
            goto L_1EC2FC8;
            L_1EC2F74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1EC2FE8;
            L_1EC2F7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1EC2FE8;
            L_1EC2FC8:
            return;
            L_1EC2FE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EC2FEC:
            il2cpp_helper_0xB0EBC8(x0);
            x19 = x0;
            x22 = 0;
            goto L_1EC3000;
            L_1EC3000:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x22 != 0) goto L_1EC3018;
            _Unwind_Resume(x19);
            L_1EC3018:
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1EC320C Offset: 0x1EC320C
        public static void KillCurrentSectorNonPlayerUnits(Faction localFaction)
        {
            if ((*(0x3B0A837) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EC32AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(metadata(Field$<PrivateImplementationDetails>.F5C26B880E1711334A1DA469A5652FD7E7D219EC077A79C3A17FDEBFB9D3647A));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitType[]));
            *(0x3B0A837) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EC32AC:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1EC32C4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1EC32C4:
            if (*(0x3B067FB) != 0) goto L_1EC32E4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EC32E4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1EC32F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1EC32F8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EC3450;
            il2cpp_helper_0xB0E9F0(typeof(Pixelfactor.IP.Engine.UnitType[]));
            System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(x0, metadata(Field$<PrivateImplementationDetails>.F5C26B880E1711334A1DA469A5652FD7E7D219EC077A79C3A17FDEBFB9D3647A));
            if (x0 == 0) goto L_1EC3450;
            if (MEM64(x0 + 0x18) < 1) goto L_1EC3434;
            x19 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
            x20 = x0;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            x23 = 0;
            x24 = &slot(methodof(System.Linq.Enumerable.ToList<Unit>()));
            x25 = &slot(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            x8 = (MEM64(x0 + 0x18) & 0xffffffff);
            L_1EC336C:
            if (x23 >= x8) goto L_1EC3454;
            if (x19 == 0) goto L_1EC3450;
            t1 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(x19, MEM32((x20 + x23) + 0x20));
            if (t1 == 0) {
                x0 = t1;
                goto L_1EC33F0;
            }
            if (MEM32(t1 + 0x20) < 1) {
                x0 = t1;
                goto L_1EC33F0;
            }
            t2 = System.Linq.Enumerable.ToList<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1EC3450;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(t2);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t3;
            L_1EC33C4:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1EC33E4;
            }
            Pixelfactor.IP.Testing.TestHelper.KillUnitIfNotPlayerOwned(local_18, 0);
            goto L_1EC33C4;
            L_1EC33E4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1EC33F0:
            if ((x23 + 1) < MEM32(x20 + 0x18)) {
                x23 = (x23 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_1EC336C;
            }
            goto L_1EC3434;
            L_1EC3434:
            return;
            L_1EC3450:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EC3454:
            il2cpp_helper_0xB0EBC8(x0);
            x19 = x0;
            x21 = 0;
            goto L_1EC3468;
            L_1EC3468:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_1EC3480;
            _Unwind_Resume(x19);
            L_1EC3480:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1EC30C0 Offset: 0x1EC30C0
        private static void KillUnitIfNotPlayerOwned(Unit unit, Faction attackerFaction)
        {
            if ((*(0x3B0A838) & 1) != 0) {
                x0 = unit;
                x1 = attackerFaction;
                x19 = attackerFaction;
                x20 = unit;
                goto L_1EC3104;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A838) = 1;
            L_1EC3104:
            if (unit == 0) goto L_1EC3208;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(unit + 0x90);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1EC3124;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(unit + 0x90);
            x22 = &slot(typeof(UnityEngine.Object));
            L_1EC3124:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1EC31F4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = MEM64(unit + 0xA8);
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EC3154;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = MEM64(unit + 0xA8);
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EC3154:
            if (*(0x3B067FB) != 0) goto L_1EC3174;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EC3174:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1EC3188;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1EC3188:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EC3208;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = t2;
                goto L_1EC31B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = t2;
            L_1EC31B4:
            t3 = UnityEngine.Object.op_Inequality(x21, x22);
            if ((t3 & 1) == 0) goto L_1EC31F4;
            if (MEM64(unit + 0x90) == 0) {
                x0 = MEM64(unit + 0x90);
                goto L_1EC3208;
            }
            return Pixelfactor.IP.Engine.DestructableUnit.KillUnitAndChildren(MEM64(unit + 0x90), 0, attackerFaction, 0); // tail call
            L_1EC31F4:
            return;
            L_1EC3208:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EC2B10 Offset: 0x1EC2B10
        private static bool KillUnitIfHostile(Unit unit, Faction localFaction, Faction damagerFaction)
        {
            if ((*(0x3B0A839) & 1) != 0) {
                x0 = unit;
                x1 = localFaction;
                x19 = damagerFaction;
                x2 = damagerFaction;
                x20 = unit;
                x21 = localFaction;
                goto L_1EC2B54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<KilledUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A839) = 1;
            L_1EC2B54:
            if (unit == 0) goto L_1EC2BE8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = MEM64(unit + 0x90);
                goto L_1EC2B74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = MEM64(unit + 0x90);
            L_1EC2B74:
            t1 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t1 & 1) == 0) goto L_1EC2BD4;
            t2 = Pixelfactor.IP.Engine.Unit.IsHostileToOrAlwaysHostileToTwoWay(unit, localFaction);
            if ((t2 & 1) == 0) goto L_1EC2BD4;
            if (MEM64(unit + 0x90) == 0) {
                x0 = MEM64(unit + 0x90);
                goto L_1EC2BE8;
            }
            t3 = Pixelfactor.IP.Engine.DestructableUnit.KillUnitAsFaction(MEM64(unit + 0x90), damagerFaction);
            if (t3 == 0) {
                x0 = t3;
                goto L_1EC2BE8;
            }
            t4 = System.Linq.Enumerable.Any<KilledUnit>(MEM64(t3 + 0x28));
            if ((t4 & 1) == 0) goto L_1EC2BD4;
            x0 = 1;
            goto L_1EC2BD8;
            L_1EC2BD4:
            x0 = 0;
            L_1EC2BD8:
            return x0;
            L_1EC2BE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EC348C Offset: 0x1EC348C
        private static Unit GetCurrentHudTarget()
        {
            if ((*(0x3B0A83A) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EC34CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A83A) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EC34CC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1EC34DC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1EC34DC:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_1EC34FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_1EC34FC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1EC3518;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x22 = &slot(typeof(UnityEngine.Object));
            L_1EC3518:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EC3534;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            L_1EC3534:
            t1 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_1EC36A8;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1EC3560;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1EC3560:
            if (MEM8(x21 + 0x7FB) != 0) goto L_1EC357C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_1EC357C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EC3590;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EC3590:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EC36B8;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480);
                goto L_1EC35B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480);
            L_1EC35B0:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) {
                x0 = 0;
                goto L_1EC36A8;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1EC35DC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1EC35DC:
            if (MEM8(x21 + 0x7FB) != 0) goto L_1EC35F8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_1EC35F8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EC360C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EC360C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EC36B8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_1EC36B8;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
                goto L_1EC3634;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
            L_1EC3634:
            t3 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t3 & 1) == 0) {
                x0 = 0;
                goto L_1EC36A8;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1EC3660;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1EC3660:
            if (MEM8(x21 + 0x7FB) != 0) goto L_1EC367C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_1EC367C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EC3690;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EC3690:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EC36B8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_1EC36B8;
            x0 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
            L_1EC36A8:
            return x0;
            L_1EC36B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EC36BC Offset: 0x1EC36BC
        private static DestructableUnit GetTargetDestructableUnit()
        {
            if ((*(0x3B0A83B) & 1) != 0) {
                x19 = &slot(typeof(UnityEngine.Object));
                goto L_1EC36EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A83B) = 1;
            x19 = &slot(typeof(UnityEngine.Object));
            L_1EC36EC:
            t1 = Pixelfactor.IP.Testing.TestHelper.GetCurrentHudTarget();
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x19 = t1;
                goto L_1EC3708;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x19 = t1;
            L_1EC3708:
            t2 = UnityEngine.Object.op_Implicit(x19);
            if ((t2 & 1) == 0) {
                x0 = 0;
                goto L_1EC3728;
            }
            if (x19 == 0) {
                x0 = 0;
                goto L_1EC3734;
            }
            x0 = MEM64(x19 + 0x90);
            L_1EC3728:
            return x0;
            L_1EC3734:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EC3738 Offset: 0x1EC3738
        public static void KillCurrentTargetAsPlayer()
        {
            if ((*(0x3B0A83C) & 1) != 0) {
                x19 = &slot(typeof(UnityEngine.Object));
                goto L_1EC3768;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A83C) = 1;
            x19 = &slot(typeof(UnityEngine.Object));
            L_1EC3768:
            t1 = Pixelfactor.IP.Testing.TestHelper.GetTargetDestructableUnit();
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x19 = t1;
                goto L_1EC3784;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x19 = t1;
            L_1EC3784:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_1EC37B0;
            if (x19 == 0) {
                x0 = t2;
                goto L_1EC37BC;
            }
            Pixelfactor.IP.Engine.DestructableUnit.KillUnitAsPlayer(x19); // tail call
            return;
            L_1EC37B0:
            return;
            L_1EC37BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EC37C0 Offset: 0x1EC37C0
        public static void KillCurrentTarget()
        {
            if ((*(0x3B0A83D) & 1) != 0) {
                x19 = &slot(typeof(UnityEngine.Object));
                goto L_1EC37F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A83D) = 1;
            x19 = &slot(typeof(UnityEngine.Object));
            L_1EC37F0:
            t1 = Pixelfactor.IP.Testing.TestHelper.GetTargetDestructableUnit();
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x19 = t1;
                goto L_1EC380C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x19 = t1;
            L_1EC380C:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_1EC3838;
            if (x19 == 0) {
                x0 = t2;
                goto L_1EC3844;
            }
            return Pixelfactor.IP.Engine.DestructableUnit.KillAnonymously(x19); // tail call
            L_1EC3838:
            return;
            L_1EC3844:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EC3848 Offset: 0x1EC3848
        public static void KillCurrentTargetWithDamage()
        {
            if ((*(0x3B0A83E) & 1) != 0) {
                x19 = &slot(typeof(UnityEngine.Object));
                goto L_1EC3890;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.DamageType));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A83E) = 1;
            x19 = &slot(typeof(UnityEngine.Object));
            L_1EC3890:
            t1 = Pixelfactor.IP.Testing.TestHelper.GetTargetDestructableUnit();
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x19 = t1;
                goto L_1EC38AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x19 = t1;
            L_1EC38AC:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_1EC3954;
            if (*(0x3B0666F) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.DamageType));
                goto L_1EC38E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.DamageType));
            L_1EC38E8:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1EC396C;
            Pixelfactor.IP.Engine.DamageType.ctor(x0);
            MEM32(x0 + 0x10) = 0x4974;
            if (x19 == 0) goto L_1EC396C;
            Pixelfactor.IP.Engine.DestructableUnit.ApplyDamage(x19, 0, 0, 0, x0, 0);
            L_1EC3954:
            return;
            L_1EC396C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EC3970 Offset: 0x1EC3970
        public static void ForceWinScenario()
        {
            if ((*(0x3B0A83F) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EC39AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A83F) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EC39AC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1EC39BC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1EC39BC:
            if (*(0x3B067FB) != 0) goto L_1EC39DC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EC39DC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1EC39F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            x20 = &slot(typeof(UnityEngine.Object));
            L_1EC39F8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EC3A14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            L_1EC3A14:
            t1 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t1 & 1) == 0) goto L_1EC3A6C;
            if (x19 == 0) {
                x0 = t1;
                goto L_1EC3A78;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(x19 + 0x678);
                goto L_1EC3A40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(x19 + 0x678);
            L_1EC3A40:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1EC3A6C;
            if (MEM64(x19 + 0x678) == 0) {
                x0 = MEM64(x19 + 0x678);
                goto L_1EC3A78;
            }
            Pixelfactor.IP.Engine.WorldBase.ForceWin(MEM64(x19 + 0x678)); // tail call
            return;
            L_1EC3A6C:
            return;
            L_1EC3A78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EC3A7C Offset: 0x1EC3A7C
        public static void ForceFailScenario()
        {
            if ((*(0x3B0A840) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EC3AB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A840) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EC3AB8:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1EC3AC8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1EC3AC8:
            if (*(0x3B067FB) != 0) goto L_1EC3AE8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EC3AE8:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1EC3B04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            x20 = &slot(typeof(UnityEngine.Object));
            L_1EC3B04:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EC3B20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            L_1EC3B20:
            t1 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t1 & 1) == 0) goto L_1EC3B78;
            if (x19 == 0) {
                x0 = t1;
                goto L_1EC3B84;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(x19 + 0x678);
                goto L_1EC3B4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(x19 + 0x678);
            L_1EC3B4C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1EC3B78;
            if (MEM64(x19 + 0x678) == 0) {
                x0 = MEM64(x19 + 0x678);
                goto L_1EC3B84;
            }
            Pixelfactor.IP.Engine.WorldBase.ForceFail(MEM64(x19 + 0x678)); // tail call
            return;
            L_1EC3B78:
            return;
            L_1EC3B84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EC3B88 Offset: 0x1EC3B88
        public static void DockWithCurrenTarget()
        {
            if ((*(0x3B0A841) & 1) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EC3BC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A841) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EC3BC8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1EC3BD8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1EC3BD8:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_1EC3BF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_1EC3BF8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1EC3C14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            x20 = &slot(typeof(UnityEngine.Object));
            L_1EC3C14:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EC3C30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            L_1EC3C30:
            t1 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t1 & 1) == 0) goto L_1EC3E24;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1EC3C54;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1EC3C54:
            if (MEM8(x22 + 0x7FB) != 0) goto L_1EC3C70;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_1EC3C70:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EC3C84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EC3C84:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EC3E34;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_IsPlayerPilot(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if ((t2 & 1) == 0) goto L_1EC3E24;
            t3 = Pixelfactor.IP.Testing.TestHelper.GetCurrentHudTarget();
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t3;
                goto L_1EC3CB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t3;
            L_1EC3CB8:
            t4 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t4 & 1) == 0) goto L_1EC3E24;
            if (x19 == 0) {
                x0 = t4;
                goto L_1EC3E34;
            }
            t5 = Pixelfactor.IP.Engine.Unit.get_UnitType(x19);
            if (t5 != 8) goto L_1EC3D9C;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = MEM64(x19 + 0xB8);
                goto L_1EC3CF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = MEM64(x19 + 0xB8);
            L_1EC3CF8:
            t6 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t6 & 1) == 0) goto L_1EC3E24;
            if (x19 == 0) {
                x0 = t6;
                goto L_1EC3E34;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(x19 + 0x18);
                goto L_1EC3D24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(x19 + 0x18);
            L_1EC3D24:
            t7 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t7 & 1) == 0) goto L_1EC3E24;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1EC3D48;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1EC3D48:
            if (MEM8(x22 + 0x7FB) != 0) goto L_1EC3D64;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_1EC3D64:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EC3D78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EC3D78:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EC3E34;
            }
            return Pixelfactor.IP.Engine.EngineASX.TryEnterWormhole(MEM64(MEM64(x0 + 0xB8) + 0x10), x19); // tail call
            L_1EC3D9C:
            t8 = Pixelfactor.IP.Engine.Unit.get_IsDockable(x19);
            if ((t8 & 1) == 0) goto L_1EC3E24;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1EC3DBC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1EC3DBC:
            if (MEM8(x22 + 0x7FB) != 0) goto L_1EC3DD8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_1EC3DD8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EC3DEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EC3DEC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EC3E34;
            }
            t9 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t9 == 0) {
                x0 = t9;
                goto L_1EC3E34;
            }
            if (MEM64(t9 + 0x88) == 0) {
                x0 = MEM64(t9 + 0x88);
                goto L_1EC3E34;
            }
            return Pixelfactor.IP.Engine.UnitComponentHolder.TryDockInUnit(MEM64(t9 + 0x88), x19); // tail call
            L_1EC3E24:
            return;
            L_1EC3E34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
