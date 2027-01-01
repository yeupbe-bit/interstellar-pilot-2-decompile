// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Comms
// TypeDefIndex: 2207
// ============================================================================
namespace Pixelfactor.IP.Engine.Comms
{
    public static class CommsHelper
    {
        // ---- Fields ----
        public static string DefaultDismissText; // 0x0

        // ---- Methods ----

        // RVA: 0x2134EE8 Offset: 0x2134EE8
        public static bool TryGetCommsHandlerFromUnit(Unit unit, out ICommsHandler commsHandler)
        {
            if ((*(0x3B0BE50) & 1) != 0) {
                x19 = commsHandler;
                x20 = unit;
                goto L_2134F7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.CommsHelper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Person>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Person>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Person>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Person>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Person>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BE50) = 1;
            L_2134F7C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            MEM64(commsHandler) = 0;
            IL2CPP_WRITE_BARRIER(commsHandler, 0);
            if (unit == 0) goto L_21351AC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(unit + 0x88);
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_2134FB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(unit + 0x88);
            x24 = &slot(typeof(UnityEngine.Object));
            L_2134FB4:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_2135188;
            }
            if (MEM64(unit + 0xE0) == 0) {
                x0 = MEM64(unit + 0xE0);
                goto L_21351AC;
            }
            t2 = Pixelfactor.IP.Engine.UnitClass.get_IsTurret(MEM64(unit + 0xE0));
            if ((t2 & 1) != 0) {
                x0 = t2;
                goto L_2135188;
            }
            if (MEM64(unit + 0x88) == 0) {
                x0 = t2;
                goto L_21351AC;
            }
            if (MEM64(MEM64(unit + 0x88) + 0xE0) == 0) {
                x0 = MEM64(MEM64(unit + 0x88) + 0xE0);
                goto L_21351AC;
            }
            if (MEM32(MEM64(MEM64(unit + 0x88) + 0xE0) + 0x18) < 1) {
                x25 = &slot(typeof(Pixelfactor.IP.Engine.Comms.CommsHelper));
                goto L_21350D8;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(unit + 0x88) + 0xE0));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t3;
            x25 = &slot(typeof(Pixelfactor.IP.Engine.Comms.CommsHelper));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<Person>.Dispose()));
            x27 = &slot(methodof(System.Collections.Generic.List.Enumerator<Person>.MoveNext()));
            L_2135034:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_21350CC;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_2135058;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_2135058:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_2135034;
            }
            if (x21 == 0) {
                x0 = t5;
                goto L_21351B0;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = MEM64(x21 + 0x88);
                x23 = MEM64(unit + 0xA8);
                goto L_2135088;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = MEM64(x21 + 0x88);
            x23 = MEM64(unit + 0xA8);
            L_2135088:
            t6 = UnityEngine.Object.op_Equality(x22, x23);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_2135034;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_21350AC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_21350AC:
            t7 = Pixelfactor.IP.Engine.Comms.CommsHelper.TryGetCommsHandlerFromPerson(x21, commsHandler);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            x21 = t7;
            goto L_213518C;
            L_21350CC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_21350D8:
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_21350F0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_21350F0:
            t8 = Pixelfactor.IP.Engine.UnitExtensions.IsMajorStation(unit);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_2135188;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(unit + 0xA8);
                goto L_2135114;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(unit + 0xA8);
            L_2135114:
            t9 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_2135188;
            }
            if (MEM64(unit + 0xA8) == 0) {
                x0 = t9;
                goto L_21351AC;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(MEM64(unit + 0xA8) + 0x88);
                goto L_2135144;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(MEM64(unit + 0xA8) + 0x88);
            L_2135144:
            t10 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_2135188;
            }
            if (MEM64(unit + 0xA8) == 0) {
                x0 = t10;
                goto L_21351AC;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = MEM64(MEM64(unit + 0xA8) + 0x88);
                goto L_2135174;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = MEM64(MEM64(unit + 0xA8) + 0x88);
            L_2135174:
            t11 = Pixelfactor.IP.Engine.Comms.CommsHelper.TryGetCommsHandlerFromPerson(x20, commsHandler);
            x0 = t11;
            x21 = t11;
            goto L_213518C;
            L_2135188:
            x21 = 0;
            L_213518C:
            return (x21 & 1);
            L_21351AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21351B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21351D0;
            L_21351D0:
            if (x1 != 1) {
                x21 = x0;
                goto L_2135204;
            }
            t12 = __cxa_begin_catch(x0);
            t13 = __cxa_end_catch(t12);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t12) == 0) goto L_21350D8;
            il2cpp_helper_0xAF5570(MEM64(t12));
            x21 = x0;
            L_2135204:
            x22 = 0;
            goto L_2135210;
            L_2135210:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x22 != 0) goto L_2135228;
            _Unwind_Resume(x21);
            L_2135228:
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2135234 Offset: 0x2135234
        public static bool TryGetCommsHandlerFromPerson(Person pilot, out ICommsHandler commsHandler)
        {
            if ((*(0x3B0BE51) & 1) != 0) {
                x19 = commsHandler;
                x20 = pilot;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2135288;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.CommsHelper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BE51) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2135288:
            MEM64(commsHandler) = 0;
            IL2CPP_WRITE_BARRIER(commsHandler, 0);
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_21352A8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_21352A8:
            t1 = UnityEngine.Object.op_Inequality(pilot, 0);
            if ((t1 & 1) == 0) goto L_2135350;
            if (MEM32(typeof(Pixelfactor.IP.Engine.Comms.CommsHelper) + 0xE0) != 0) goto L_21352D4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Comms.CommsHelper));
            L_21352D4:
            t2 = Pixelfactor.IP.Engine.Comms.CommsHelper.TryGetManualCommsHandlerFromPerson(pilot, commsHandler);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21352EC;
            }
            L_21352E4:
            x0 = 1;
            goto L_2135354;
            L_21352EC:
            if (pilot == 0) goto L_2135468;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(pilot + 0x88);
                goto L_2135304;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(pilot + 0x88);
            L_2135304:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_2135350;
            if (MEM64(pilot + 0x88) == 0) {
                x0 = t3;
                goto L_2135468;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(MEM64(pilot + 0x88) + 0x1A0);
                goto L_2135334;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(MEM64(pilot + 0x88) + 0x1A0);
            L_2135334:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_2135350;
            if (MEM8(pilot + 0xC0) == 0) {
                x0 = t4;
                goto L_2135364;
            }
            L_2135350:
            x0 = 0;
            L_2135354:
            return x0;
            L_2135364:
            if (MEM64(pilot + 0x88) == 0) goto L_2135468;
            if (MEM64(MEM64(pilot + 0x88) + 0x1A0) == 0) {
                x0 = MEM64(MEM64(pilot + 0x88) + 0x1A0);
                goto L_2135468;
            }
            t5 = Pixelfactor.IP.Engine.Factions.FactionAIBase.GetCommsHandlerForPilot(MEM64(MEM64(pilot + 0x88) + 0x1A0), pilot);
            MEM64(commsHandler) = t5;
            IL2CPP_WRITE_BARRIER(commsHandler, t5);
            if (MEM64(commsHandler) == 0) goto L_2135350;
            if (MEM16(MEM64(MEM64(commsHandler)) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler);
                x20 = MEM64(commsHandler);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler));
                goto L_21353D0;
            }
            x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler);
            x10 = (MEM64(MEM64(MEM64(commsHandler)) + 0xB0) + 8);
            x20 = MEM64(commsHandler);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler));
            x8 = MEM64(MEM64(commsHandler));
            x9 = MEM16(MEM64(MEM64(commsHandler)) + 0x12A);
            L_21353B8:
            if (MEM64(x10 - 0x8) == x1) goto L_21353E0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21353B8;
            }
            L_21353D0:
            il2cpp_helper_0xB00148(x20);
            goto L_21353F0;
            L_21353E0:
            x0 = ((x8 + (MEM32(x10) + 5)) + 0x138);
            L_21353F0:
            t6 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t6 & 1) == 0) goto L_2135350;
            if (MEM64(commsHandler) == 0) {
                x0 = t6;
                goto L_2135468;
            }
            if (MEM16(MEM64(MEM64(commsHandler)) + 0x12A) == 0) {
                x1 = MEM64(x21);
                x19 = MEM64(commsHandler);
                goto L_2135438;
            }
            x0 = t6;
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(MEM64(commsHandler)) + 0xB0) + 8);
            x19 = MEM64(commsHandler);
            x8 = MEM64(MEM64(commsHandler));
            x9 = MEM16(MEM64(MEM64(commsHandler)) + 0x12A);
            L_2135420:
            if (MEM64(x10 - 0x8) == x1) goto L_2135448;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2135420;
            }
            L_2135438:
            il2cpp_helper_0xB00148(x19);
            goto L_2135454;
            L_2135448:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2135454:
            t7 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t7 != 0) goto L_21352E4;
            goto L_2135350;
            L_2135468:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213546C Offset: 0x213546C
        public static bool TryGetManualCommsHandlerFromPerson(Person person, out ICommsHandler commsHandler)
        {
            if ((*(0x3B0BE52) & 1) != 0) {
                x19 = commsHandler;
                x20 = person;
                goto L_21354A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BE52) = 1;
            L_21354A4:
            MEM64(commsHandler) = 0;
            IL2CPP_WRITE_BARRIER(commsHandler, 0);
            if (person == 0) goto L_2135568;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(person + 0x60);
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_21354D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(person + 0x60);
            x24 = &slot(typeof(UnityEngine.Object));
            L_21354D4:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_2135550;
            if (x21 == 0) {
                x0 = t1;
                goto L_2135568;
            }
            if (MEM8(x21 + 0x18) == 0) goto L_2135550;
            if (MEM64(x21 + 0x28) == 0) goto L_2135550;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = (x21 + 0x30);
                x23 = MEM64(x21 + 0x30);
                goto L_2135514;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = (x21 + 0x30);
            x23 = MEM64(x21 + 0x30);
            L_2135514:
            t2 = UnityEngine.Object.op_Inequality(x23, person);
            if ((t2 & 1) == 0) goto L_2135538;
            MEM64(x22) = person;
            IL2CPP_WRITE_BARRIER(x22, person);
            L_2135538:
            MEM64(commsHandler) = x21;
            IL2CPP_WRITE_BARRIER(commsHandler, x21);
            x0 = 1;
            goto L_2135554;
            L_2135550:
            x0 = 0;
            L_2135554:
            return x0;
            L_2135568:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213556C Offset: 0x213556C
        public static string FormatMessageWithCreditsCost(string msg, int cost)
        {
            if ((*(0x3B0BE53) & 1) != 0) {
                x1 = cost;
                x19 = msg;
                x20 = cost;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
                goto L_21355B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT("{0} [Pay {1} credits]" /* string literal */);
            *(0x3B0BE53) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            L_21355B4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = &slot("{0} [Pay {1} credits]" /* string literal */);
                goto L_21355CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = &slot("{0} [Pay {1} credits]" /* string literal */);
            L_21355CC:
            t1 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCredits(cost, 0);
            return System.String.Format(MEM64(x21), msg, t1); // tail call
        }

        // RVA: 0x2135600 Offset: 0x2135600
        public static void OpenCommsWithHandler(ICommsHandler commsHandler, Faction requestorFaction)
        {
            if ((*(0x3B0BE54) & 1) != 0) {
                x0 = commsHandler;
                x1 = requestorFaction;
                x19 = commsHandler;
                x20 = requestorFaction;
                goto L_213564C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BE54) = 1;
            L_213564C:
            if (commsHandler == 0) goto L_2135904;
            if (MEM16(MEM64(commsHandler) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler);
                x21 = &slot(typeof(UnityEngine.Object));
                x22 = &slot(typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler));
                goto L_2135690;
            }
            x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler);
            x10 = (MEM64(MEM64(commsHandler) + 0xB0) + 8);
            x21 = &slot(typeof(UnityEngine.Object));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler));
            x8 = MEM64(commsHandler);
            x9 = MEM16(MEM64(commsHandler) + 0x12A);
            L_2135678:
            if (MEM64(x10 - 0x8) == x1) goto L_21356A0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2135678;
            }
            L_2135690:
            il2cpp_helper_0xB00148(commsHandler);
            goto L_21356B0;
            L_21356A0:
            x0 = ((x8 + (MEM32(x10) + 3)) + 0x138);
            L_21356B0:
            t1 = INDIRECT_CALL(MEM64(x0))(commsHandler, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = t1;
                goto L_21356D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = t1;
            L_21356D4:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_2135754;
            if (MEM16(MEM64(commsHandler) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_2135718;
            }
            x0 = t2;
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(commsHandler) + 0xB0) + 8);
            x8 = MEM64(commsHandler);
            x9 = MEM16(MEM64(commsHandler) + 0x12A);
            L_2135700:
            if (MEM64(x10 - 0x8) == x1) goto L_2135728;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2135700;
            }
            L_2135718:
            il2cpp_helper_0xB00148(commsHandler);
            goto L_2135738;
            L_2135728:
            x0 = ((x8 + (MEM32(x10) + 3)) + 0x138);
            L_2135738:
            t3 = INDIRECT_CALL(MEM64(x0))(commsHandler, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t3 == 0) {
                x0 = t3;
                goto L_2135904;
            }
            Pixelfactor.IP.Engine.Factions.Faction.GetOrCreateAttitude(t3, requestorFaction);
            L_2135754:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_213576C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_213576C:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_213578C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_213578C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21357A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21357A0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2135904;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM16(MEM64(commsHandler) + 0x12A) == 0) {
                x1 = MEM64(x22);
                x20 = t4;
                goto L_21357E8;
            }
            x0 = t4;
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(commsHandler) + 0xB0) + 8);
            x20 = t4;
            x8 = MEM64(commsHandler);
            x9 = MEM16(MEM64(commsHandler) + 0x12A);
            L_21357D0:
            if (MEM64(x10 - 0x8) == x1) goto L_21357F8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21357D0;
            }
            L_21357E8:
            il2cpp_helper_0xB00148(commsHandler);
            goto L_2135808;
            L_21357F8:
            x0 = ((x8 + (MEM32(x10) + 3)) + 0x138);
            L_2135808:
            t5 = INDIRECT_CALL(MEM64(x0))(commsHandler, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x20 == 0) {
                x0 = t5;
                goto L_2135904;
            }
            Pixelfactor.IP.Engine.Factions.Faction.SyncNeutrality(x20, t5);
            if (MEM16(MEM64(commsHandler) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_2135858;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(commsHandler) + 0xB0) + 8);
            x8 = MEM64(commsHandler);
            x9 = MEM16(MEM64(commsHandler) + 0x12A);
            L_2135840:
            if (MEM64(x10 - 0x8) == x1) goto L_2135868;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2135840;
            }
            L_2135858:
            il2cpp_helper_0xB00148(commsHandler);
            goto L_2135874;
            L_2135868:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2135874:
            t6 = INDIRECT_CALL(MEM64(x0))(commsHandler, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t6 == 0) goto L_21358F4;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t6;
                goto L_2135898;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t6;
            L_2135898:
            if (MEM8(x23 + 0x7FB) != 0) goto L_21358B4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_21358B4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21358C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21358C8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2135904;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x428) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x428);
                goto L_2135904;
            }
            Pixelfactor.IP.Engine.DialogController.ChangeStage(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x428), x19); // tail call
            return;
            L_21358F4:
            return;
            L_2135904:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2135908 Offset: 0x2135908
        private static void .cctor()
        {
            if ((*(0x3B0BE55) & 1) != 0) {
                x19 = &slot("Nevermind" /* string literal */);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.Comms.CommsHelper));
                goto L_213594C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.CommsHelper));
            IL2CPP_RUNTIME_CLASS_INIT("Nevermind" /* string literal */);
            *(0x3B0BE55) = 1;
            x19 = &slot("Nevermind" /* string literal */);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.Comms.CommsHelper));
            L_213594C:
            MEM64(MEM64(MEM64(x20) + 0xB8)) = MEM64(x19);
            IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), MEM64(x19)); // tail call
            return;
        }
    }
}
