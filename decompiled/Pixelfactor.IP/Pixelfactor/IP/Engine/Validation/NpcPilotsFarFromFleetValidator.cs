// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Validation
// TypeDefIndex: 1602
// ============================================================================
namespace Pixelfactor.IP.Engine.Validation
{
    public static class NpcPilotsFarFromFleetValidator
    {
        // ---- Methods ----

        // RVA: 0x201FEA0 Offset: 0x201FEA0
        public static void Validate()
        {
            if ((*(0x3B0B4DC) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_202005C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.NpcPilot.AIControllerCombatMode));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Average<UnitComponentHolder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Max<UnitComponentHolder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Min<UnitComponentHolder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<UnitComponentHolder, string>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Common.FleetState));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<UnitComponentHolder, string>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<UnitComponentHolder, float>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(object[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(float));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Validation.NpcPilotsFarFromFleetValidator.<>c.<Validate>b__0_3()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Validation.NpcPilotsFarFromFleetValidator.<>c__DisplayClass0_0));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Validation.NpcPilotsFarFromFleetValidator.<>c__DisplayClass0_1.<Validate>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Validation.NpcPilotsFarFromFleetValidator.<>c__DisplayClass0_1.<Validate>b__1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Validation.NpcPilotsFarFromFleetValidator.<>c__DisplayClass0_1.<Validate>b__2()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Validation.NpcPilotsFarFromFleetValidator.<>c__DisplayClass0_1));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Validation.NpcPilotsFarFromFleetValidator.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("Ship {0} is far away from fleet {1}. Distance: {2:N0}. Fleet state: {3} Ship combat mode: {4}. Min ship distance from fleet: {5} Max: {6} average: {7}. Ships: {8}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(", " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Ship is not in the same sector as fleet {0}. Fleet sector: {1}. Ship sector: {2} Fleet state: {3}. Fleet gate entered: {4}. Fleet gate target sector: {5}" /* string literal */);
            *(0x3B0B4DC) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_202005C:
            local_58 = 0;
            local_60 = 0;
            local_50 = 0;
            local_38 = 0;
            local_40 = 0;
            local_30 = 0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_202007C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_202007C:
            if (*(0x3B067FB) != 0) goto L_202009C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_202009C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_20200B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_20200B0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2021254;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2E0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2E0);
                goto L_2021254;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2E0));
            local_50 = local_18;
            local_60 = local_28;
            f14 = *(0x2B42908);
            x0 = t1;
            x19 = &slot(typeof(float));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            x27 = &slot(typeof(Pixelfactor.IP.Engine.Validation.NpcPilotsFarFromFleetValidator.<>c__DisplayClass0_1));
            x28 = &slot(typeof(UnityEngine.Object));
            L_2020118:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x50));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20211D0;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Validation.NpcPilotsFarFromFleetValidator.<>c__DisplayClass0_0));
            if (x0 == 0) goto L_2021240;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = local_28;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), local_28);
            if (MEM64((x0 + 0x10)) == 0) {
                x21 = (x0 + 0x10);
                goto L_2021244;
            }
            if (MEM64(MEM64((x0 + 0x10)) + 0x128) == 0) {
                x0 = MEM64(MEM64((x0 + 0x10)) + 0x128);
                x21 = (x0 + 0x10);
                goto L_2021248;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64((x0 + 0x10)) + 0x128));
            local_30 = local_18;
            local_40 = local_28;
            x0 = t3;
            x20 = x0;
            x21 = (x0 + 0x10);
            L_2020194:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2020C0C;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x27));
            if (x0 == 0) goto L_2020C34;
            System.Object.ctor(x0);
            MEM64(x0 + 0x18) = x20;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), x20);
            MEM64(x0 + 0x10) = local_28;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), local_28);
            if (MEM64((x0 + 0x10)) == 0) {
                x21 = (x0 + 0x10);
                goto L_2020C2C;
            }
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x21 = (x0 + 0x10);
                x22 = (x0 + 0x18);
                x23 = x0;
                x24 = MEM64(MEM64((x0 + 0x10)) + 0x188);
                goto L_2020204;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x21 = (x0 + 0x10);
            x22 = (x0 + 0x18);
            x23 = x0;
            x24 = MEM64(MEM64((x0 + 0x10)) + 0x188);
            L_2020204:
            t5 = UnityEngine.Object.op_Equality(x24, 0);
            if ((t5 & 1) != 0) {
                x0 = t5;
                goto L_2020194;
            }
            if (MEM64(x21) == 0) {
                x0 = t5;
                goto L_2020C44;
            }
            if (MEM64(MEM64(x21) + 0x188) == 0) {
                x0 = t5;
                goto L_2020C3C;
            }
            if (MEM8(MEM64(MEM64(x21) + 0x188) + 0x30) == 0) {
                x0 = t5;
                goto L_2020194;
            }
            if (MEM64(x22) == 0) {
                x0 = t5;
                goto L_2020C4C;
            }
            if (MEM64(MEM64(x22) + 0x10) == 0) {
                x0 = t5;
                goto L_2020C54;
            }
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x24 = MEM64(MEM64(MEM64(x21) + 0x188) + 0x20);
                x25 = MEM64(MEM64(MEM64(x22) + 0x10) + 0x20);
                goto L_2020258;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x24 = MEM64(MEM64(MEM64(x21) + 0x188) + 0x20);
            x25 = MEM64(MEM64(MEM64(x22) + 0x10) + 0x20);
            L_2020258:
            t6 = UnityEngine.Object.op_Inequality(x24, x25);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_20205DC;
            }
            if (MEM64(x22) == 0) {
                x0 = t6;
                goto L_2020CC4;
            }
            if (MEM64(MEM64(x22) + 0x10) == 0) {
                x0 = t6;
                goto L_2020C74;
            }
            if (MEM32(MEM64(MEM64(x22) + 0x10) + 0x130) != 3) goto L_20202B0;
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x24 = MEM64(MEM64(MEM64(x22) + 0x10) + 0x140);
                goto L_202029C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x24 = MEM64(MEM64(MEM64(x22) + 0x10) + 0x140);
            L_202029C:
            t7 = UnityEngine.Object.op_Equality(x24, 0);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_202052C;
            }
            L_20202B0:
            il2cpp_helper_0xB0E9F0(typeof(object[]));
            if (MEM64(x22) == 0) goto L_2020D1C;
            if (x0 == 0) goto L_2020CBC;
            if (MEM64(MEM64(x22) + 0x10) == 0) {
                x23 = x0;
                x24 = MEM64(MEM64(x22) + 0x10);
                goto L_20202F0;
            }
            il2cpp_helper_0xB0EA84(MEM64(MEM64(x22) + 0x10));
            if (x0 == 0) goto L_2020DF4;
            x23 = x0;
            x24 = MEM64(MEM64(x22) + 0x10);
            L_20202F0:
            if (MEM32(x23 + 0x18) == 0) goto L_2020CCC;
            MEM64(x23 + 0x20) = x24;
            IL2CPP_WRITE_BARRIER((x23 + 0x20), x24);
            if (MEM64(x22) == 0) goto L_2020CD4;
            if (MEM64(MEM64(x22) + 0x10) == 0) goto L_2020D04;
            if (MEM64(MEM64(MEM64(x22) + 0x10) + 0x20) == 0) {
                x24 = MEM64(MEM64(MEM64(x22) + 0x10) + 0x20);
                goto L_2020334;
            }
            il2cpp_helper_0xB0EA84(MEM64(MEM64(MEM64(x22) + 0x10) + 0x20));
            if (x0 == 0) goto L_2020ED4;
            x24 = MEM64(MEM64(MEM64(x22) + 0x10) + 0x20);
            L_2020334:
            if (MEM32(x23 + 0x18) <= 1) goto L_2020CFC;
            MEM64(x23 + 0x28) = x24;
            IL2CPP_WRITE_BARRIER((x23 + 0x28), x24);
            if (MEM64(x21) == 0) goto L_2020C94;
            if (MEM64(MEM64(x21) + 0x188) == 0) goto L_2020CB4;
            if (MEM64(MEM64(MEM64(x21) + 0x188) + 0x20) == 0) {
                x24 = MEM64(MEM64(MEM64(x21) + 0x188) + 0x20);
                goto L_202037C;
            }
            il2cpp_helper_0xB0EA84(MEM64(MEM64(MEM64(x21) + 0x188) + 0x20));
            if (x0 == 0) goto L_2020F44;
            x24 = MEM64(MEM64(MEM64(x21) + 0x188) + 0x20);
            L_202037C:
            if (MEM32(x23 + 0x18) <= 2) goto L_2020CDC;
            MEM64(x23 + 0x30) = x24;
            IL2CPP_WRITE_BARRIER((x23 + 0x30), x24);
            if (MEM64(x22) == 0) goto L_2020D14;
            if (MEM64(MEM64(x22) + 0x10) == 0) goto L_2020C7C;
            local_18 = MEM32(MEM64(MEM64(x22) + 0x10) + 0x130);
            il2cpp_helper_0xB0EA88(typeof(Pixelfactor.IP.Common.FleetState));
            if (x0 == 0) {
                x24 = x0;
                goto L_20203E0;
            }
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) goto L_2020E0C;
            x24 = x0;
            L_20203E0:
            if (MEM32(x23 + 0x18) <= 3) goto L_2020C84;
            MEM64(x23 + 0x38) = x24;
            IL2CPP_WRITE_BARRIER((x23 + 0x38), x24);
            if (MEM64(x22) == 0) goto L_2020CF4;
            if (MEM64(MEM64(x22) + 0x10) == 0) goto L_2020C5C;
            if (MEM64(MEM64(MEM64(x22) + 0x10) + 0x140) == 0) {
                x24 = MEM64(MEM64(MEM64(x22) + 0x10) + 0x140);
                goto L_2020428;
            }
            il2cpp_helper_0xB0EA84(MEM64(MEM64(MEM64(x22) + 0x10) + 0x140));
            if (x0 == 0) goto L_2020F0C;
            x24 = MEM64(MEM64(MEM64(x22) + 0x10) + 0x140);
            L_2020428:
            if (MEM32(x23 + 0x18) <= 4) goto L_2020C64;
            MEM64(x23 + 0x40) = x24;
            IL2CPP_WRITE_BARRIER((x23 + 0x40), x24);
            if (MEM64(x22) == 0) goto L_2020CEC;
            if (MEM64(MEM64(x22) + 0x10) == 0) goto L_2020CAC;
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x24 = MEM64(MEM64(MEM64(x22) + 0x10) + 0x140);
                goto L_2020468;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x24 = MEM64(MEM64(MEM64(x22) + 0x10) + 0x140);
            L_2020468:
            t8 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t8 & 1) == 0) {
                x0 = t8;
                x24 = "Ship is not in the same sector as fleet {0}. Fleet sector: {1}. Ship sector: {2} Fleet state: {3}. Fleet gate entered: {4}. Fleet gate target sector: {5}" /* string literal */;
                goto L_20204C0;
            }
            if (MEM64(x22) == 0) {
                x0 = t8;
                goto L_2020EF4;
            }
            if (MEM64(MEM64(x22) + 0x10) == 0) {
                x0 = t8;
                goto L_2020E44;
            }
            if (MEM64(MEM64(MEM64(x22) + 0x10) + 0x140) == 0) {
                x0 = t8;
                goto L_2020E8C;
            }
            if (MEM64(MEM64(MEM64(MEM64(x22) + 0x10) + 0x140) + 0x18) == 0) {
                x0 = t8;
                x22 = MEM64(MEM64(MEM64(MEM64(x22) + 0x10) + 0x140) + 0x18);
                x24 = "Ship is not in the same sector as fleet {0}. Fleet sector: {1}. Ship sector: {2} Fleet state: {3}. Fleet gate entered: {4}. Fleet gate target sector: {5}" /* string literal */;
                goto L_20204C4;
            }
            il2cpp_helper_0xB0EA84(MEM64(MEM64(MEM64(MEM64(x22) + 0x10) + 0x140) + 0x18));
            if (x0 != 0) {
                x22 = MEM64(MEM64(MEM64(MEM64(x22) + 0x10) + 0x140) + 0x18);
                x24 = "Ship is not in the same sector as fleet {0}. Fleet sector: {1}. Ship sector: {2} Fleet state: {3}. Fleet gate entered: {4}. Fleet gate target sector: {5}" /* string literal */;
                goto L_20204C4;
            }
            goto L_2020F24;
            L_20204C0:
            x22 = 0;
            L_20204C4:
            if (MEM32(x23 + 0x18) <= 5) goto L_2020CA4;
            MEM64(x23 + 0x48) = x22;
            IL2CPP_WRITE_BARRIER((x23 + 0x48), x22);
            t9 = System.String.Format(x24, x23);
            if (MEM64(x21) == 0) {
                x0 = t9;
                goto L_2020D0C;
            }
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x21 = MEM64(MEM64(x21) + 0x188);
                x22 = t9;
                goto L_2020518;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x21 = MEM64(MEM64(x21) + 0x188);
            x22 = t9;
            L_2020518:
            UnityEngine.Debug.LogWarning(x22, x21);
            goto L_2020194;
            L_202052C:
            if (MEM64(x22) == 0) goto L_2020F74;
            if (MEM64(MEM64(x22) + 0x10) == 0) goto L_2020D94;
            if (MEM64(MEM64(MEM64(x22) + 0x10) + 0x140) == 0) {
                x0 = MEM64(MEM64(MEM64(x22) + 0x10) + 0x140);
                goto L_2020D6C;
            }
            t10 = Pixelfactor.IP.Engine.Wormhole.get_Sector(MEM64(MEM64(MEM64(x22) + 0x10) + 0x140));
            if (MEM64(x21) == 0) {
                x0 = t10;
                goto L_2020DA4;
            }
            if (MEM64(MEM64(x21) + 0x188) == 0) {
                x0 = t10;
                goto L_2020D34;
            }
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x24 = t10;
                x25 = MEM64(MEM64(MEM64(x21) + 0x188) + 0x20);
                goto L_2020574;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x24 = t10;
            x25 = MEM64(MEM64(MEM64(x21) + 0x188) + 0x20);
            L_2020574:
            t11 = UnityEngine.Object.op_Inequality(x24, x25);
            if ((t11 & 1) == 0) {
                x0 = t11;
                goto L_20205DC;
            }
            if (MEM64(x21) == 0) {
                x0 = t11;
                goto L_2020D24;
            }
            if (MEM64(MEM64(x21) + 0x188) == 0) {
                x0 = t11;
                goto L_2020EB4;
            }
            if (MEM64(x22) == 0) {
                x0 = t11;
                goto L_2020DD4;
            }
            if (MEM64(MEM64(x22) + 0x10) == 0) {
                x0 = t11;
                goto L_2020EEC;
            }
            if (MEM64(MEM64(MEM64(x22) + 0x10) + 0x140) == 0) {
                x0 = t11;
                goto L_2020F54;
            }
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x24 = MEM64(MEM64(MEM64(x21) + 0x188) + 0x20);
                x25 = MEM64(MEM64(MEM64(MEM64(x22) + 0x10) + 0x140) + 0x18);
                goto L_20205C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x24 = MEM64(MEM64(MEM64(x21) + 0x188) + 0x20);
            x25 = MEM64(MEM64(MEM64(MEM64(x22) + 0x10) + 0x140) + 0x18);
            L_20205C8:
            t12 = UnityEngine.Object.op_Inequality(x24, x25);
            if ((t12 & 1) != 0) goto L_20202B0;
            x0 = t12;
            L_20205DC:
            if (MEM64(x21) == 0) goto L_2020C8C;
            if (MEM64(MEM64(x21) + 0x188) == 0) goto L_2020CE4;
            if (MEM64(x22) == 0) goto L_2020C9C;
            if (MEM64(MEM64(x22) + 0x10) == 0) goto L_2020C6C;
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x24 = MEM64(MEM64(MEM64(x21) + 0x188) + 0x20);
                x25 = MEM64(MEM64(MEM64(x22) + 0x10) + 0x20);
                goto L_2020614;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x24 = MEM64(MEM64(MEM64(x21) + 0x188) + 0x20);
            x25 = MEM64(MEM64(MEM64(x22) + 0x10) + 0x20);
            L_2020614:
            t13 = UnityEngine.Object.op_Equality(x24, x25);
            if ((t13 & 1) == 0) {
                x0 = t13;
                goto L_2020194;
            }
            if (MEM64(x21) == 0) {
                x0 = t13;
                goto L_2020D2C;
            }
            if (MEM64(MEM64(x21) + 0x188) == 0) {
                x0 = MEM64(MEM64(x21) + 0x188);
                goto L_2020EBC;
            }
            t14 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x21) + 0x188)) + 0x1B8))(MEM64(MEM64(x21) + 0x188), MEM64(MEM64(MEM64(MEM64(x21) + 0x188)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM64(x22) == 0) {
                x0 = t14;
                goto L_2020F04;
            }
            if (MEM64(MEM64(x22) + 0x10) == 0) {
                x0 = MEM64(MEM64(x22) + 0x10);
                goto L_2020DCC;
            }
            t15 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x22) + 0x10)) + 0x1B8))(MEM64(MEM64(x22) + 0x10), MEM64(MEM64(MEM64(MEM64(x22) + 0x10)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (*(0x3B06710) != 0) {
                f10 = f2;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f8 = f0;
                f9 = f1;
                goto L_202069C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06710) = 1;
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f8 = f0;
            f9 = f1;
            L_202069C:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x0 = typeof(System.Math);
                goto L_20206B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_20206B4:
            if (sqrt((((f10 - f13) * (f10 - f13)) + (((f8 - f11) * (f8 - f11)) + ((f9 - f12) * (f9 - f12))))) <= f14) goto L_2020194;
            if (MEM64(x22) == 0) goto L_2020EE4;
            if (MEM64(MEM64(x22) + 0x10) == 0) goto L_2020D9C;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<UnitComponentHolder, float>));
            if (x0 == 0) goto L_2020DDC;
            System.Func<object, float>.ctor(x0, x23, methodof(Pixelfactor.IP.Engine.Validation.NpcPilotsFarFromFleetValidator.<>c__DisplayClass0_1.<Validate>b__0()));
            t16 = System.Linq.Enumerable.Min<object>(MEM64(MEM64(MEM64(x22) + 0x10) + 0x128), x0);
            if (MEM64(x22) == 0) goto L_2020F7C;
            if (MEM64(MEM64(x22) + 0x10) == 0) goto L_2020D54;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<UnitComponentHolder, float>));
            if (x0 == 0) goto L_2020D5C;
            System.Func<object, float>.ctor(x0, x23, methodof(Pixelfactor.IP.Engine.Validation.NpcPilotsFarFromFleetValidator.<>c__DisplayClass0_1.<Validate>b__1()));
            t17 = System.Linq.Enumerable.Max<object>(MEM64(MEM64(MEM64(x22) + 0x10) + 0x128), x0);
            if (MEM64(x22) == 0) goto L_2020E84;
            if (MEM64(MEM64(x22) + 0x10) == 0) goto L_2020DC4;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<UnitComponentHolder, float>));
            if (x0 == 0) goto L_2020E94;
            System.Func<object, float>.ctor(x0, x23, methodof(Pixelfactor.IP.Engine.Validation.NpcPilotsFarFromFleetValidator.<>c__DisplayClass0_1.<Validate>b__2()));
            t18 = System.Linq.Enumerable.Average<object>(MEM64(MEM64(MEM64(x22) + 0x10) + 0x128), x0);
            if (MEM64(x22) == 0) goto L_2020E1C;
            if (MEM64(MEM64(x22) + 0x10) == 0) goto L_2020F6C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.Validation.NpcPilotsFarFromFleetValidator.<>c) + 0xE0) != 0) {
                f10 = t18;
                f11 = sqrt((((f10 - f13) * (f10 - f13)) + (((f8 - f11) * (f8 - f11)) + ((f9 - f12) * (f9 - f12)))));
                f8 = t16;
                f9 = t17;
                x0 = typeof(Pixelfactor.IP.Engine.Validation.NpcPilotsFarFromFleetValidator.<>c);
                x23 = MEM64(MEM64(MEM64(x22) + 0x10) + 0x128);
                goto L_2020844;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Validation.NpcPilotsFarFromFleetValidator.<>c));
            f10 = t18;
            f11 = sqrt((((f10 - f13) * (f10 - f13)) + (((f8 - f11) * (f8 - f11)) + ((f9 - f12) * (f9 - f12)))));
            f8 = t16;
            f9 = t17;
            x0 = typeof(Pixelfactor.IP.Engine.Validation.NpcPilotsFarFromFleetValidator.<>c);
            x23 = MEM64(MEM64(MEM64(x22) + 0x10) + 0x128);
            L_2020844:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x24 = ", " /* string literal */;
                x25 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_20208D4;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x24 = ", " /* string literal */;
                goto L_2020874;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = typeof(Pixelfactor.IP.Engine.Validation.NpcPilotsFarFromFleetValidator.<>c);
            x24 = ", " /* string literal */;
            L_2020874:
            il2cpp_helper_0xB0EBB0(typeof(System.Func<UnitComponentHolder, string>));
            if (x0 == 0) goto L_2020D8C;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.Validation.NpcPilotsFarFromFleetValidator.<>c.<Validate>b__0_3()));
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.Validation.NpcPilotsFarFromFleetValidator.<>c) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(typeof(Pixelfactor.IP.Engine.Validation.NpcPilotsFarFromFleetValidator.<>c) + 0xB8) + 0x8), x0);
            x25 = x0;
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            L_20208D4:
            t19 = System.Linq.Enumerable.Select<object, object>(x23, x25);
            t20 = System.String.Join(x24, t19);
            il2cpp_helper_0xB0E9F0(typeof(object[]));
            if (MEM64(x21) == 0) goto L_2020F34;
            if (x0 == 0) goto L_2020D4C;
            if (MEM64(MEM64(x21) + 0x188) == 0) {
                x23 = x0;
                x24 = t20;
                x25 = MEM64(MEM64(x21) + 0x188);
                goto L_2020940;
            }
            il2cpp_helper_0xB0EA84(MEM64(MEM64(x21) + 0x188));
            if (x0 == 0) goto L_2020E4C;
            x23 = x0;
            x24 = t20;
            x25 = MEM64(MEM64(x21) + 0x188);
            L_2020940:
            if (MEM32(x23 + 0x18) == 0) goto L_2020D3C;
            MEM64(x23 + 0x20) = x25;
            IL2CPP_WRITE_BARRIER((x23 + 0x20), x25);
            if (MEM64(x22) == 0) goto L_2020E5C;
            if (MEM64(MEM64(x22) + 0x10) == 0) {
                x25 = MEM64(MEM64(x22) + 0x10);
                goto L_202097C;
            }
            il2cpp_helper_0xB0EA84(MEM64(MEM64(x22) + 0x10));
            if (x0 == 0) goto L_2020DB4;
            x25 = MEM64(MEM64(x22) + 0x10);
            L_202097C:
            if (MEM32(x23 + 0x18) <= 1) goto L_2020E04;
            MEM64(x23 + 0x28) = x25;
            IL2CPP_WRITE_BARRIER((x23 + 0x28), x25);
            local_18 = f11;
            il2cpp_helper_0xB0EA88(MEM64(x19));
            if (x0 == 0) {
                x25 = x0;
                goto L_20209C4;
            }
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) goto L_2020E9C;
            x25 = x0;
            L_20209C4:
            if (MEM32(x23 + 0x18) <= 2) goto L_2020E64;
            MEM64(x23 + 0x30) = x25;
            IL2CPP_WRITE_BARRIER((x23 + 0x30), x25);
            if (MEM64(x22) == 0) goto L_2020EFC;
            if (MEM64(MEM64(x22) + 0x10) == 0) goto L_2020EAC;
            local_7c = MEM32(MEM64(MEM64(x22) + 0x10) + 0x130);
            il2cpp_helper_0xB0EA88(typeof(Pixelfactor.IP.Common.FleetState));
            if (x0 == 0) {
                x22 = x0;
                goto L_2020A28;
            }
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) goto L_2020F5C;
            x22 = x0;
            L_2020A28:
            if (MEM32(x23 + 0x18) <= 3) goto L_2020D74;
            MEM64(x23 + 0x38) = x22;
            IL2CPP_WRITE_BARRIER((x23 + 0x38), x22);
            if (MEM64(x21) == 0) {
                x0 = MEM64(x21);
                goto L_2020DAC;
            }
            t21 = Pixelfactor.IP.Engine.UnitComponentHolder.get_PilotNpc(MEM64(x21));
            if (t21 == 0) {
                x0 = t21;
                goto L_2020F1C;
            }
            local_78 = MEM32(t21 + 0xB8);
            il2cpp_helper_0xB0EA88(typeof(Pixelfactor.IP.Engine.NpcPilot.AIControllerCombatMode));
            if (x0 == 0) {
                x22 = x0;
                goto L_2020A90;
            }
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) goto L_2020E6C;
            x22 = x0;
            L_2020A90:
            if (MEM32(x23 + 0x18) <= 4) goto L_2020D44;
            MEM64(x23 + 0x40) = x22;
            IL2CPP_WRITE_BARRIER((x23 + 0x40), x22);
            local_14 = f8;
            il2cpp_helper_0xB0EA88(MEM64(x19));
            if (x0 == 0) {
                x22 = x0;
                goto L_2020AD8;
            }
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) goto L_2020DE4;
            x22 = x0;
            L_2020AD8:
            if (MEM32(x23 + 0x18) <= 5) goto L_2020F3C;
            MEM64(x23 + 0x48) = x22;
            IL2CPP_WRITE_BARRIER((x23 + 0x48), x22);
            local_10 = f9;
            il2cpp_helper_0xB0EA88(MEM64(x19));
            if (x0 == 0) {
                x22 = x0;
                goto L_2020B20;
            }
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) goto L_2020E34;
            x22 = x0;
            L_2020B20:
            if (MEM32(x23 + 0x18) <= 6) goto L_2020D64;
            MEM64(x23 + 0x50) = x22;
            IL2CPP_WRITE_BARRIER((x23 + 0x50), x22);
            local_c = f10;
            il2cpp_helper_0xB0EA88(MEM64(x19));
            if (x0 == 0) {
                x22 = x0;
                goto L_2020B68;
            }
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) goto L_2020E24;
            x22 = x0;
            L_2020B68:
            if (MEM32(x23 + 0x18) <= 7) goto L_2020D84;
            MEM64(x23 + 0x58) = x22;
            IL2CPP_WRITE_BARRIER((x23 + 0x58), x22);
            if (x24 == 0) goto L_2020B9C;
            il2cpp_helper_0xB0EA84(x24);
            if (x0 == 0) goto L_2020EC4;
            L_2020B9C:
            if (MEM32(x23 + 0x18) <= 8) goto L_2020E7C;
            MEM64(x23 + 0x60) = x24;
            IL2CPP_WRITE_BARRIER((x23 + 0x60), x24);
            t22 = System.String.Format("Ship {0} is far away from fleet {1}. Distance: {2:N0}. Fleet state: {3} Ship combat mode: {4}. Min ship distance from fleet: {5} Max: {6} average: {7}. Ships: {8}" /* string literal */, x23);
            if (MEM64(x21) == 0) {
                x0 = t22;
                goto L_2020D7C;
            }
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x21 = MEM64(MEM64(x21) + 0x188);
                x22 = t22;
                goto L_2020BF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x21 = MEM64(MEM64(x21) + 0x188);
            x22 = t22;
            L_2020BF8:
            UnityEngine.Debug.LogWarning(x22, x21);
            goto L_2020194;
            L_2020C0C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (0 == 0) {
                x21 = 0;
                goto L_2020118;
            }
            x21 = 0;
            goto L_202124C;
            L_2020C2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020C34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020C3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020C44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020C4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020C54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020C5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020C64:
            il2cpp_helper_0xB0EBC8(x0);
            goto L_2021240;
            L_2020C6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020C74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020C7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020C84:
            il2cpp_helper_0xB0EBC8(x0);
            goto L_2021240;
            L_2020C8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020C94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020C9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020CA4:
            il2cpp_helper_0xB0EBC8(x0);
            goto L_2021240;
            L_2020CAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020CB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020CBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020CC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020CCC:
            il2cpp_helper_0xB0EBC8(x0);
            goto L_2021240;
            L_2020CD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020CDC:
            il2cpp_helper_0xB0EBC8(x0);
            goto L_2021240;
            L_2020CE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020CEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020CF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020CFC:
            il2cpp_helper_0xB0EBC8(x0);
            goto L_2021240;
            L_2020D04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020D0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020D14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020D1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020D24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020D2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020D34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020D3C:
            il2cpp_helper_0xB0EBC8(x0);
            goto L_2021240;
            L_2020D44:
            il2cpp_helper_0xB0EBC8(x0);
            goto L_2021240;
            L_2020D4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020D54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020D5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020D64:
            il2cpp_helper_0xB0EBC8(x0);
            goto L_2021240;
            L_2020D6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020D74:
            il2cpp_helper_0xB0EBC8(x0);
            goto L_2021240;
            L_2020D7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020D84:
            il2cpp_helper_0xB0EBC8(x0);
            goto L_2021240;
            L_2020D8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020D94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020D9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020DA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020DAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020DB4:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            goto L_2021240;
            L_2020DC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020DCC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020DD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020DDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020DE4:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            goto L_2021240;
            L_2020DF4:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            goto L_2021240;
            L_2020E04:
            il2cpp_helper_0xB0EBC8(x0);
            goto L_2021240;
            L_2020E0C:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            goto L_2021240;
            L_2020E1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020E24:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            goto L_2021240;
            L_2020E34:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            goto L_2021240;
            L_2020E44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020E4C:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            goto L_2021240;
            L_2020E5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020E64:
            il2cpp_helper_0xB0EBC8(x0);
            goto L_2021240;
            L_2020E6C:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            goto L_2021240;
            L_2020E7C:
            il2cpp_helper_0xB0EBC8(x0);
            goto L_2021240;
            L_2020E84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020E8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020E94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020E9C:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            goto L_2021240;
            L_2020EAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020EB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020EBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020EC4:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            goto L_2021240;
            L_2020ED4:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            goto L_2021240;
            L_2020EE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020EEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020EF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020EFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020F04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020F0C:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            goto L_2021240;
            L_2020F1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020F24:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            goto L_2021240;
            L_2020F34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020F3C:
            il2cpp_helper_0xB0EBC8(x0);
            goto L_2021240;
            L_2020F44:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            goto L_2021240;
            L_2020F54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020F5C:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            goto L_2021240;
            L_2020F6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020F74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_2020F7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021240;
            L_20211D0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            L_20211E4:
            return;
            L_2021240:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2021244:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2021248:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_202124C:
            il2cpp_helper_0xAF5570(x21);
            L_2021254:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2021284;
            L_2021284:
            if (x1 != 1) {
                x19 = x0;
                goto L_20212C4;
            }
            t23 = __cxa_begin_catch(x0);
            t24 = __cxa_end_catch(t23);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (MEM64(t23) == 0) goto L_20211E4;
            il2cpp_helper_0xAF5570(MEM64(t23));
            x19 = x0;
            L_20212C4:
            x20 = 0;
            goto L_20212D0;
            L_20212D0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (x20 != 0) goto L_20212F0;
            _Unwind_Resume(x19);
            L_20212F0:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }
    }
}
