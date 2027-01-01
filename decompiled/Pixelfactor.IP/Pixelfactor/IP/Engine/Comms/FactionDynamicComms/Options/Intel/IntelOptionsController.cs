// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Intel
// TypeDefIndex: 2244
// ============================================================================
namespace Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Intel
{
    public static class IntelOptionsController
    {
        // ---- Methods ----

        // RVA: 0x213925C Offset: 0x213925C
        public static void PopulateOptions(DynamicCommsHandler commsHandler, List<ICommsStageOption> stageOptionCache)
        {
            if ((*(0x3B0BE9D) & 1) != 0) {
                x1 = stageOptionCache;
                x19 = stageOptionCache;
                x20 = commsHandler;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.Comms.CommsStageOptionGroup));
                goto L_21392F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Intel.BuySectorIntelOption));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.CommsStageOptionGroup));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ICommsStageOption>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Intel..." /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Buy sector intel" /* string literal */);
            *(0x3B0BE9D) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Comms.CommsStageOptionGroup));
            L_21392F0:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_21394F0;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = "Intel..." /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), "Intel..." /* string literal */);
            if (commsHandler == 0) goto L_21394F0;
            if (MEM64(commsHandler + 0x20) == 0) goto L_21394F0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = x0;
                x22 = MEM64(MEM64(commsHandler + 0x20) + 0x1A0);
                goto L_2139348;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = x0;
            x22 = MEM64(MEM64(commsHandler + 0x20) + 0x1A0);
            L_2139348:
            t1 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t1 & 1) == 0) goto L_21394B4;
            if (MEM64(commsHandler + 0x20) == 0) {
                x0 = t1;
                goto L_21394F0;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x22 = MEM64(MEM64(commsHandler + 0x20) + 0x1A0);
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2139380;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = MEM64(MEM64(commsHandler + 0x20) + 0x1A0);
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2139380:
            if (*(0x3B067FB) != 0) goto L_21393A0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21393A0:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_21393B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_21393B4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21394F0;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x22 == 0) {
                x0 = t2;
                goto L_21394F0;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(x22) + 0x1C8))(x22, t2, MEM64(MEM64(x22) + 0x1D0), x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) goto L_21394B4;
            t4 = Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Intel.IntelOptionsController.GetSectorsForWhileIntelCanBeBought(MEM64(commsHandler + 0x20));
            if (t4 == 0) {
                x0 = t4;
                goto L_21394F0;
            }
            if (MEM32(t4 + 0x18) < 1) goto L_21394B4;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Intel.BuySectorIntelOption));
            if (x0 == 0) goto L_21394F0;
            System.Object.ctor(x0);
            MEM64(x0 + 0x20) = "Buy sector intel" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), "Buy sector intel" /* string literal */);
            MEM64(x0 + 0x18) = x21;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), x21);
            MEM64(x0 + 0x30) = t4;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), t4);
            if (stageOptionCache == 0) goto L_21394F0;
            MEM32(stageOptionCache + 0x1C) = (MEM32(stageOptionCache + 0x1C) + 1);
            if (MEM64(stageOptionCache + 0x10) == 0) goto L_21394F0;
            if (MEM64(stageOptionCache + 0x18) >= MEM32(MEM64(stageOptionCache + 0x10) + 0x18)) {
                x20 = x0;
                x9 = methodof(System.Collections.Generic.List<ICommsStageOption>.Add());
                goto L_21394C8;
            }
            MEM32(stageOptionCache + 0x18) = (MEM64(stageOptionCache + 0x18) + 1);
            MEM64((MEM64(stageOptionCache + 0x10) + MEM64(stageOptionCache + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(stageOptionCache + 0x10) + MEM64(stageOptionCache + 0x18)) + 0x20), x0); // tail call
            return;
            L_21394B4:
            return;
            L_21394C8:
            System.Collections.Generic.List<object>.AddWithResize(stageOptionCache, x20); // tail call
            return;
            L_21394F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213BFA0 Offset: 0x213BFA0
        private static List<Sector> GetSectorsForWhileIntelCanBeBought(Faction sellingFaction)
        {
            if ((*(0x3B0BE9E) & 1) != 0) {
                x19 = sellingFaction;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Intel.IntelOptionsController.<>c__DisplayClass1_0));
                goto L_213C09C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<int>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<int>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<int>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Sector>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Intel.IntelOptionsController.<>c__DisplayClass1_0.<GetSectorsForWhileIntelCanBeBought>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Intel.IntelOptionsController.<>c__DisplayClass1_0));
            *(0x3B0BE9E) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Intel.IntelOptionsController.<>c__DisplayClass1_0));
            L_213C09C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_213C3CC;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = sellingFaction;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), sellingFaction);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<Sector>));
            if (x0 == 0) goto L_213C3CC;
            System.Collections.Generic.List<object>.ctor(x0, 10);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<Unit>));
            if (x0 == 0) {
                x19 = x0;
                goto L_213C3CC;
            }
            System.Collections.Generic.List<object>.ctor(x0, 0x20);
            if (MEM64((x0 + 0x10)) == 0) {
                x19 = x0;
                goto L_213C3CC;
            }
            if (MEM64(MEM64((x0 + 0x10)) + 0xA0) == 0) {
                x19 = x0;
                goto L_213C3CC;
            }
            if (MEM64(MEM64(MEM64((x0 + 0x10)) + 0xA0) + 0x38) == 0) {
                x0 = MEM64(MEM64(MEM64((x0 + 0x10)) + 0xA0) + 0x38);
                x19 = x0;
                goto L_213C3CC;
            }
            t1 = System.Collections.Generic.HashSet<int>.GetEnumerator(MEM64(MEM64(MEM64((x0 + 0x10)) + 0xA0) + 0x38));
            local_0 = x0;
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x19 = x0;
            x20 = 1;
            x21 = (x0 + 0x10);
            x22 = x0;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x24 = (x0 + 0x18);
            x27 = 0x3b06000;
            x28 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<int>.MoveNext()));
            L_213C18C:
            t2 = System.Collections.Generic.HashSet.Enumerator<int>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_213C380;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_213C1B0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_213C1B0:
            if (MEM8(x27 + 0x7FB) != 0) goto L_213C1C4;
            IL2CPP_RUNTIME_CLASS_INIT(x23);
            MEM8(x27 + 0x7FB) = x20;
            L_213C1C4:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_213C1D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_213C1D8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_213C3B8;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.GetSectorById(MEM64(MEM64(x0 + 0xB8) + 0x10), x25);
            if (MEM32(local_b0 + 0xE0) != 0) {
                x25 = t3;
                goto L_213C204;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x25 = t3;
            L_213C204:
            t4 = UnityEngine.Object.op_Inequality(x25, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_213C18C;
            }
            MEM32(x22 + 0x18) = 0;
            MEM32(x22 + 0x1C) = (MEM32(x22 + 0x1C) + 1);
            if (MEM32(x22 + 0x18) < 1) {
                x0 = t4;
                x2 = MEM32(x22 + 0x18);
                goto L_213C23C;
            }
            System.Array.Clear(MEM64(x22 + 0x10), 0, MEM32(x22 + 0x18));
            L_213C23C:
            if (MEM64(x21) == 0) goto L_213C3BC;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x26 = MEM64(MEM64(x21) + 0xA0);
                goto L_213C258;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x26 = MEM64(MEM64(x21) + 0xA0);
            L_213C258:
            if (MEM8(x27 + 0x7FB) != 0) goto L_213C26C;
            IL2CPP_RUNTIME_CLASS_INIT(x23);
            MEM8(x27 + 0x7FB) = x20;
            L_213C26C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_213C280;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_213C280:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_213C3C0;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x26 == 0) {
                x0 = t5;
                goto L_213C3C4;
            }
            Pixelfactor.IP.Engine.Factions.FactionIntel.GetDiscoveredUnitsInSceneWhichOtherFactionHasntNonAlloc(x26, x25, t5, x22);
            if (MEM64(x24) != 0) {
                x26 = MEM64(x24);
                goto L_213C2FC;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Unit, bool>));
            if (x0 == 0) goto L_213C3D0;
            System.Func<object, bool>.ctor(x0, x0, methodof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Intel.IntelOptionsController.<>c__DisplayClass1_0.<GetSectorsForWhileIntelCanBeBought>b__0()));
            MEM64(x24) = x0;
            IL2CPP_WRITE_BARRIER(x24, x0);
            x26 = x0;
            L_213C2FC:
            t6 = System.Linq.Enumerable.Any<object>(x22, x26);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_213C18C;
            }
            MEM32(x19 + 0x1C) = (MEM32(x19 + 0x1C) + 1);
            if (MEM64(x19 + 0x10) == 0) {
                x0 = t6;
                goto L_213C3C8;
            }
            if (MEM64(x19 + 0x18) >= MEM32(MEM64(x19 + 0x10) + 0x18)) {
                x9 = methodof(System.Collections.Generic.List<Sector>.Add());
                goto L_213C364;
            }
            MEM32(x19 + 0x18) = (MEM64(x19 + 0x18) + 1);
            MEM64((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20) = x25;
            IL2CPP_WRITE_BARRIER(((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20), x25);
            goto L_213C18C;
            L_213C364:
            System.Collections.Generic.List<object>.AddWithResize(x19, x25);
            goto L_213C18C;
            L_213C380:
            System.Collections.Generic.HashSet.Enumerator<int>.Dispose((sp + 0x20));
            L_213C394:
            return x19;
            L_213C3B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_213C3BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_213C3C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_213C3C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_213C3C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_213C3CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_213C3D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_213C424;
            L_213C424:
            if (x1 != 1) {
                x20 = x0;
                goto L_213C460;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.HashSet.Enumerator<int>.Dispose((sp + 0x20));
            if (MEM64(t7) == 0) goto L_213C394;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x20 = x0;
            L_213C460:
            x21 = 0;
            goto L_213C46C;
            L_213C46C:
            System.Collections.Generic.HashSet.Enumerator<int>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_213C48C;
            _Unwind_Resume(x20);
            L_213C48C:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }
    }
}
