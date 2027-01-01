// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1062
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public static class BountyHelper
    {
        // ---- Methods ----

        // RVA: 0x1F08894 Offset: 0x1F08894
        public static bool IsBountyPlacedOnUnitPilot(Unit unit)
        {
            if ((*(0x3B0AAD7) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_1F088CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AAD7) = 1;
            L_1F088CC:
            if (unit == 0) goto L_1F089B4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(unit + 0x88);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F088EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(unit + 0x88);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F088EC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F089A4;
            if (MEM64(unit + 0x88) == 0) {
                x0 = t1;
                goto L_1F089B4;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(unit + 0x88) + 0x140);
                goto L_1F0891C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(unit + 0x88) + 0x140);
            L_1F0891C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F089A4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F08948;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F08948:
            if (*(0x3B067FB) != 0) goto L_1F08968;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F08968:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F0897C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F0897C:
            if (MEM64(unit + 0x88) == 0) goto L_1F089B4;
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F089B4;
            }
            return Pixelfactor.IP.Engine.EngineASX.HasPersonGotBounty(MEM64(MEM64(x0 + 0xB8) + 0x10), MEM64(MEM64(unit + 0x88) + 0x140)); // tail call
            L_1F089A4:
            return 0;
            L_1F089B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F089B8 Offset: 0x1F089B8
        public static void RemoveBountiesPlacedByFactionOnPerson(Faction placingFaction, Person person)
        {
            if ((*(0x3B0AAD8) & 1) != 0) {
                x1 = person;
                x19 = &slot(typeof(System.Collections.Generic.List<FactionBountyItem>));
                x20 = placingFaction;
                x22 = person;
                goto L_1F08AAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionBountyItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionBountyItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionBountyItem>.Remove()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionBountyItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionBountyItem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<FactionBountyItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AAD8) = 1;
            x19 = &slot(typeof(System.Collections.Generic.List<FactionBountyItem>));
            L_1F08AAC:
            local_58 = 0;
            local_60 = 0;
            local_50 = 0;
            local_38 = 0;
            local_40 = 0;
            local_30 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_1F08E6C;
            System.Collections.Generic.List<object>.ctor(x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = x0;
                x28 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F08AF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = x0;
            x28 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F08AF4:
            if (local_b7fb != 0) goto L_1F08B14;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            local_b7fb = 1;
            L_1F08B14:
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x0 = MEM64(x28);
                goto L_1F08B28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x0 = MEM64(x28);
            L_1F08B28:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F08E6C;
            }
            local_10 = person;
            t1 = Pixelfactor.IP.Engine.EngineASX.GetBountiesOnPerson(MEM64(MEM64(x0 + 0xB8) + 0x10), person);
            if (t1 == 0) {
                x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.Dispose()));
                x25 = &slot(methodof(System.Collections.Generic.List<FactionBountyItem>.GetEnumerator()));
                x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.MoveNext()));
                x27 = &slot(typeof(UnityEngine.Object));
                goto L_1F08C44;
            }
            if (MEM32(t1 + 0x18) < 1) {
                x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.Dispose()));
                x25 = &slot(methodof(System.Collections.Generic.List<FactionBountyItem>.GetEnumerator()));
                x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.MoveNext()));
                x27 = &slot(typeof(UnityEngine.Object));
                goto L_1F08C44;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(t1);
            local_50 = local_18;
            local_60 = local_28;
            x0 = t2;
            x21 = &slot(methodof(System.Collections.Generic.List<FactionBountyItem>.Add()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.Dispose()));
            x25 = &slot(methodof(System.Collections.Generic.List<FactionBountyItem>.GetEnumerator()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.MoveNext()));
            x27 = &slot(typeof(UnityEngine.Object));
            L_1F08B98:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x50));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F08C38;
            }
            if (person == 0) {
                x0 = t3;
                goto L_1F08B98;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x23 = MEM64(person + 0x10);
                goto L_1F08BC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x23 = MEM64(person + 0x10);
            L_1F08BC4:
            t4 = UnityEngine.Object.op_Equality(x23, placingFaction);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F08B98;
            }
            MEM32(x19 + 0x1C) = (MEM32(x19 + 0x1C) + 1);
            if (MEM64(x19 + 0x10) == 0) {
                x0 = t4;
                goto L_1F08E70;
            }
            if (MEM64(x19 + 0x18) >= MEM32(MEM64(x19 + 0x10) + 0x18)) {
                x9 = MEM64(x21);
                goto L_1F08C1C;
            }
            MEM32(x19 + 0x18) = (MEM64(x19 + 0x18) + 1);
            MEM64((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20) = person;
            IL2CPP_WRITE_BARRIER(((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20), person);
            goto L_1F08B98;
            L_1F08C1C:
            System.Collections.Generic.List<object>.AddWithResize(x19, person);
            goto L_1F08B98;
            L_1F08C38:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            L_1F08C44:
            if (MEM32(MEM64(x28) + 0xE0) != 0) goto L_1F08C54;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            L_1F08C54:
            if (1 != 0) goto L_1F08C70;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            local_b7fb = 1;
            L_1F08C70:
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x0 = MEM64(x28);
                goto L_1F08C84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x0 = MEM64(x28);
            L_1F08C84:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                x1 = person;
                goto L_1F08E6C;
            }
            Pixelfactor.IP.Engine.EngineASX.RemoveBountiesOnPersonPlacedByFaction(MEM64(MEM64(x0 + 0xB8) + 0x10), person, placingFaction);
            if (1 != 0) goto L_1F08CBC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            local_b7fb = 1;
            L_1F08CBC:
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x0 = MEM64(x28);
                goto L_1F08CD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x0 = MEM64(x28);
            L_1F08CD0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F08E6C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458);
                goto L_1F08E6C;
            }
            t5 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458));
            local_30 = local_18;
            local_40 = local_28;
            x0 = t5;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x28 = &slot(methodof(System.Collections.Generic.List<FactionBountyItem>.Remove()));
            L_1F08D20:
            t6 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1F08E14;
            }
            if (x21 == 0) {
                x0 = t6;
                goto L_1F08E60;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x20 = MEM64(x21 + 0x108);
                goto L_1F08D4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x20 = MEM64(x21 + 0x108);
            L_1F08D4C:
            t7 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1F08D20;
            }
            t8 = System.Collections.Generic.List<object>.GetEnumerator(x19);
            local_50 = local_18;
            local_60 = local_28;
            x0 = t8;
            L_1F08D80:
            t9 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x50));
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_1F08DB0;
            }
            if (MEM64(x21 + 0x108) == 0) {
                x0 = t9;
                goto L_1F08DD8;
            }
            if (MEM64(MEM64(x21 + 0x108) + 0x28) == 0) {
                x0 = MEM64(MEM64(x21 + 0x108) + 0x28);
                goto L_1F08DE0;
            }
            t10 = System.Collections.Generic.List<object>.Remove(MEM64(MEM64(x21 + 0x108) + 0x28), local_28);
            x0 = t10;
            goto L_1F08D80;
            L_1F08DB0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (0 != 0) {
                x20 = 5;
                x21 = 0;
                goto L_1F08E64;
            }
            if (5 == 5) {
                x20 = 5;
                goto L_1F08D20;
            }
            if (5 == 0) {
                x20 = 5;
                goto L_1F08D20;
            }
            goto L_1F08E14;
            L_1F08DD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F08E60;
            L_1F08DE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F08E60;
            L_1F08E14:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            L_1F08E20:
            return;
            L_1F08E60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F08E64:
            il2cpp_helper_0xAF5570(x21);
            L_1F08E6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F08E70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F08EA4;
            L_1F08EA4:
            local_8 = x0;
            if (x1 != 1) goto L_1F08ED8;
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (MEM64(t11) == 0) goto L_1F08C44;
            il2cpp_helper_0xAF5570(MEM64(t11));
            L_1F08ED8:
            x22 = 0;
            goto L_1F08EE4;
            L_1F08EE4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (x22 == 0) goto L_1F08F54;
            il2cpp_helper_0xAF5570(x22);
            L_1F08F00:
            local_8 = x0;
            if (x1 != 1) goto L_1F08F38;
            t13 = __cxa_begin_catch(x0);
            t14 = __cxa_end_catch(t13);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (MEM64(t13) == 0) goto L_1F08E20;
            il2cpp_helper_0xAF5570(MEM64(t13));
            L_1F08F38:
            x19 = 0;
            goto L_1F08F44;
            L_1F08F44:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (x19 != 0) goto L_1F08F5C;
            L_1F08F54:
            _Unwind_Resume(x0);
            L_1F08F5C:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F08F68 Offset: 0x1F08F68
        public static void RemoveBountiesPlacedByFaction(Faction faction)
        {
            if ((*(0x3B0AAD9) & 1) != 0) {
                x19 = faction;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F08FE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AAD9) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F08FE4:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F08FFC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F08FFC:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_1F0901C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_1F0901C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F09030;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F09030:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F09104;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458);
                goto L_1F09104;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F09080:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F090D8;
            }
            if (x24 == 0) {
                x0 = t2;
                goto L_1F090FC;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(x24 + 0x108);
                goto L_1F090AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(x24 + 0x108);
            L_1F090AC:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F09080;
            }
            if (MEM64(x24 + 0x108) == 0) {
                x0 = MEM64(x24 + 0x108);
                goto L_1F09100;
            }
            Pixelfactor.IP.Engine.Factions.Bounty.FactionBountyBoard.RemoveBountyPlacedByFaction(MEM64(x24 + 0x108), faction);
            goto L_1F09080;
            L_1F090D8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F090E4:
            return;
            L_1F090FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F09100:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F09104:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F0911C;
            L_1F0911C:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F09150;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t4) == 0) goto L_1F090E4;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x19 = x0;
            L_1F09150:
            x20 = 0;
            goto L_1F0915C;
            L_1F0915C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1F09174;
            _Unwind_Resume(x19);
            L_1F09174:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F09180 Offset: 0x1F09180
        public static void ReleaseBountiesOnFaction(Faction faction)
        {
            if ((*(0x3B0AADA) & 1) != 0) {
                x0 = faction;
                x19 = faction;
                x20 = 0x3b0a000;
                goto L_1F091E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Person>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AADA) = 1;
            x20 = 0x3b0a000;
            L_1F091E4:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (faction == 0) goto L_1F09288;
            if (MEM64(faction + 0x208) == 0) {
                x0 = MEM64(faction + 0x208);
                goto L_1F09288;
            }
            t1 = System.Collections.Generic.HashSet<object>.GetEnumerator(MEM64(faction + 0x208));
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.MoveNext()));
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F09224:
            t2 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F09268;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F09248;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F09248:
            t3 = UnityEngine.Object.op_Inequality(faction, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F09224;
            }
            Pixelfactor.IP.Engine.BountyHelper.ReleaseBountiesOnPerson(faction);
            goto L_1F09224;
            L_1F09268:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            L_1F09274:
            return;
            L_1F09288:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F09298;
            L_1F09298:
            if (x1 != 1) {
                x19 = x0;
                x21 = x20;
                goto L_1F092D0;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_1F09274;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x19 = x0;
            x21 = x20;
            L_1F092D0:
            x20 = 0;
            goto L_1F092DC;
            L_1F092DC:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1F092F4;
            _Unwind_Resume(x19);
            L_1F092F4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F09300 Offset: 0x1F09300
        public static void ReleaseBountiesOnPerson(Person person)
        {
            if ((*(0x3B0AADB) & 1) != 0) {
                x0 = person;
                x19 = person;
                goto L_1F09354;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionBountyItem>.GetEnumerator()));
            *(0x3B0AADB) = 1;
            L_1F09354:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (person == 0) goto L_1F093E8;
            if (MEM64(person + 0x80) == 0) {
                x0 = MEM64(person + 0x80);
                goto L_1F093E8;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.GetBountiesOnPerson(MEM64(person + 0x80), person);
            if (t1 == 0) goto L_1F093D8;
            t2 = System.Collections.Generic.List<object>.GetEnumerator(t1);
            x0 = t2;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.MoveNext()));
            L_1F0939C:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F093B8;
            }
            Pixelfactor.IP.Engine.BountyHelper.ReleaseItemInternal(0);
            goto L_1F0939C;
            L_1F093B8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F093C4:
            if (MEM64(person + 0x80) == 0) {
                x0 = MEM64(person + 0x80);
                goto L_1F093E8;
            }
            Pixelfactor.IP.Engine.EngineASX.RemoveBountiesOnPersonInternal(MEM64(person + 0x80), person);
            L_1F093D8:
            return;
            L_1F093E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F093F0:
            if (x1 != 1) {
                x21 = x0;
                goto L_1F0942C;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_1F093C4;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x21 = x0;
            L_1F0942C:
            x20 = 0;
            goto L_1F09438;
            L_1F09438:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1F09458;
            _Unwind_Resume(x21);
            L_1F09458:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F09464 Offset: 0x1F09464
        private static void ReleaseItemInternal(FactionBountyItem item)
        {
            if ((*(0x3B0AADC) & 1) != 0) {
                x0 = item;
                x19 = item;
                goto L_1F094D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AADC) = 1;
            L_1F094D8:
            local_38 = 0;
            local_40 = 0;
            local_30 = 0;
            if (item == 0) goto L_1F09664;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(item + 0x10);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F09500;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(item + 0x10);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F09500:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F09644;
            if (MEM32(item + 0x20) < 1) {
                x1 = MEM32(item + 0x20);
                goto L_1F0954C;
            }
            if (MEM64(item + 0x10) == 0) {
                x0 = MEM64(item + 0x10);
                x1 = MEM32(item + 0x20);
                goto L_1F09664;
            }
            local_0 = 0;
            local_8 = 0;
            local_10 = 0;
            Pixelfactor.IP.Engine.Factions.Faction.ApplyTransaction(MEM64(item + 0x10), MEM32(item + 0x20), 11, 0, 0, 0, 0, 0);
            L_1F0954C:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F09564;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F09564:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_1F09584;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_1F09584:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F09598;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F09598:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F09664;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458);
                goto L_1F09664;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458));
            local_30 = local_18;
            local_40 = local_28;
            x0 = t2;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            L_1F095E0:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F09638;
            }
            if (x24 == 0) {
                x0 = t3;
                goto L_1F0965C;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(x24 + 0x108);
                goto L_1F0960C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(x24 + 0x108);
            L_1F0960C:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F095E0;
            }
            if (MEM64(x24 + 0x108) == 0) {
                x0 = MEM64(x24 + 0x108);
                goto L_1F09660;
            }
            t5 = Pixelfactor.IP.Engine.Factions.Bounty.FactionBountyBoard.RemoveBounty(MEM64(x24 + 0x108), item);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1F095E0;
            }
            x0 = t5;
            L_1F09638:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            L_1F09644:
            return;
            L_1F0965C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F09660:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F09664:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F0967C;
            L_1F0967C:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F096B0;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (MEM64(t6) == 0) goto L_1F09644;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x19 = x0;
            L_1F096B0:
            x20 = 0;
            goto L_1F096BC;
            L_1F096BC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (x20 != 0) goto L_1F096D4;
            _Unwind_Resume(x19);
            L_1F096D4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F096E0 Offset: 0x1F096E0
        public static int GetTotalBountyPlacedOnFaction(Faction targetFaction)
        {
            if ((*(0x3B0AADD) & 1) != 0) {
                x0 = targetFaction;
                x19 = targetFaction;
                goto L_1F09788;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<FactionBountyItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Person>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionBountyItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionBountyItem>.get_Count()));
            *(0x3B0AADD) = 1;
            L_1F09788:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (targetFaction == 0) goto L_1F09934;
            if (MEM64(targetFaction + 0x208) == 0) {
                x0 = MEM64(targetFaction + 0x208);
                goto L_1F09934;
            }
            t1 = System.Collections.Generic.HashSet<object>.GetEnumerator(MEM64(targetFaction + 0x208));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t1;
            x19 = 0;
            x22 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.MoveNext()));
            x25 = &slot(methodof(System.Linq.Enumerable.ToList<FactionBountyItem>()));
            x26 = &slot(methodof(System.Collections.Generic.List<FactionBountyItem>.GetEnumerator()));
            x27 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.MoveNext()));
            L_1F097FC:
            t2 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F098E0;
            }
            if (local_18 == 0) {
                x0 = t2;
                x1 = local_18;
                goto L_1F0992C;
            }
            if (MEM64(local_18 + 0x80) == 0) {
                x0 = MEM64(local_18 + 0x80);
                x1 = local_18;
                goto L_1F09930;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.GetBountiesOnPerson(MEM64(local_18 + 0x80), local_18);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F097FC;
            }
            if (MEM32(t3 + 0x18) < 1) {
                x0 = t3;
                goto L_1F097FC;
            }
            t4 = System.Linq.Enumerable.ToList<object>(t3);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F09938;
            }
            t5 = System.Collections.Generic.List<object>.GetEnumerator(t4);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t5;
            L_1F0985C:
            t6 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1F09890;
            }
            if (0x3b0a000 == 0) {
                x0 = t6;
                goto L_1F098A8;
            }
            t7 = Pixelfactor.IP.Engine.Factions.Bounty.FactionBountyItem.get_IsValid(0x3b0a000);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1F0985C;
            }
            x0 = t7;
            x19 = (*(0x3B0A020) + x19);
            goto L_1F0985C;
            L_1F09890:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (0 == 0) {
                x21 = 0;
                goto L_1F097FC;
            }
            x21 = 0;
            goto L_1F0993C;
            L_1F098A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F09934;
            L_1F098E0:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x40));
            L_1F098EC:
            return x19;
            L_1F0992C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F09930:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F09934:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F09938:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0993C:
            il2cpp_helper_0xAF5570(x21);
            goto L_1F09970;
            L_1F09970:
            if (x1 != 1) {
                x20 = x0;
                goto L_1F099A4;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t8) == 0) goto L_1F098EC;
            il2cpp_helper_0xAF5570(MEM64(t8));
            x20 = x0;
            L_1F099A4:
            x21 = 0;
            goto L_1F099B0;
            L_1F099B0:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x40));
            if (x21 != 0) goto L_1F099C8;
            _Unwind_Resume(x20);
            L_1F099C8:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F099D4 Offset: 0x1F099D4
        public static int GetTotalBountyPlacedOnFactionByFaction(Faction targetFaction, Faction placingFaction)
        {
            if ((*(0x3B0AADE) & 1) != 0) {
                x0 = targetFaction;
                x1 = placingFaction;
                x19 = targetFaction;
                x20 = placingFaction;
                x21 = 0x3b0a000;
                goto L_1F09A90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<FactionBountyItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Person>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionBountyItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionBountyItem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AADE) = 1;
            x21 = 0x3b0a000;
            L_1F09A90:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (targetFaction == 0) goto L_1F09C78;
            if (MEM64(targetFaction + 0x208) == 0) {
                x0 = MEM64(targetFaction + 0x208);
                goto L_1F09C78;
            }
            t1 = System.Collections.Generic.HashSet<object>.GetEnumerator(MEM64(targetFaction + 0x208));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t1;
            x19 = 0;
            x23 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.Dispose()));
            x25 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.MoveNext()));
            x26 = &slot(methodof(System.Linq.Enumerable.ToList<FactionBountyItem>()));
            x27 = &slot(methodof(System.Collections.Generic.List<FactionBountyItem>.GetEnumerator()));
            x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.MoveNext()));
            L_1F09B0C:
            t2 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F09C20;
            }
            if (local_18 == 0) {
                x0 = t2;
                x1 = local_18;
                goto L_1F09C70;
            }
            if (MEM64(local_18 + 0x80) == 0) {
                x0 = MEM64(local_18 + 0x80);
                x1 = local_18;
                goto L_1F09C74;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.GetBountiesOnPerson(MEM64(local_18 + 0x80), local_18);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F09B0C;
            }
            if (MEM32(t3 + 0x18) < 1) {
                x0 = t3;
                goto L_1F09B0C;
            }
            t4 = System.Linq.Enumerable.ToList<object>(t3);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F09C7C;
            }
            t5 = System.Collections.Generic.List<object>.GetEnumerator(t4);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t5;
            L_1F09B6C:
            t6 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1F09BC8;
            }
            if (x21 == 0) {
                x0 = t6;
                goto L_1F09BE0;
            }
            if (MEM32(local_b0 + 0xE0) != 0) {
                x22 = MEM64(x21 + 0x10);
                goto L_1F09B98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x22 = MEM64(x21 + 0x10);
            L_1F09B98:
            t7 = UnityEngine.Object.op_Equality(x22, placingFaction);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1F09B6C;
            }
            t8 = Pixelfactor.IP.Engine.Factions.Bounty.FactionBountyItem.get_IsValid(x21);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_1F09B6C;
            }
            x0 = t8;
            x19 = (MEM32(x21 + 0x20) + x19);
            goto L_1F09B6C;
            L_1F09BC8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (0 == 0) {
                x21 = 0;
                goto L_1F09B0C;
            }
            x21 = 0;
            goto L_1F09C80;
            L_1F09BE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F09C78;
            L_1F09C20:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x40));
            L_1F09C2C:
            return x19;
            L_1F09C70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F09C74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F09C78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F09C7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F09C80:
            il2cpp_helper_0xAF5570(x21);
            goto L_1F09CB4;
            L_1F09CB4:
            if (x1 != 1) {
                x22 = x0;
                goto L_1F09CE8;
            }
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t9) == 0) goto L_1F09C2C;
            il2cpp_helper_0xAF5570(MEM64(t9));
            x22 = x0;
            L_1F09CE8:
            x20 = 0;
            goto L_1F09CF4;
            L_1F09CF4:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x40));
            if (x20 != 0) goto L_1F09D0C;
            _Unwind_Resume(x22);
            L_1F09D0C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F09D18 Offset: 0x1F09D18
        public static int GetTotalBountyPlacedOnPersonByFaction(Person person, Faction faction)
        {
            if ((*(0x3B0AADF) & 1) != 0) {
                x0 = person;
                x1 = faction;
                x19 = person;
                x20 = faction;
                goto L_1F09D9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<FactionBountyItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionBountyItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionBountyItem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AADF) = 1;
            L_1F09D9C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (person == 0) goto L_1F09EB0;
            if (MEM64(person + 0x80) == 0) {
                x0 = MEM64(person + 0x80);
                goto L_1F09EB0;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.GetBountiesOnPerson(MEM64(person + 0x80), person);
            if (t1 == 0) goto L_1F09E7C;
            if (MEM32(t1 + 0x18) < 1) goto L_1F09E7C;
            t2 = System.Linq.Enumerable.ToList<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F09EB0;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(t2);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t3;
            x19 = 0;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.MoveNext()));
            x25 = &slot(typeof(UnityEngine.Object));
            L_1F09E20:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F09E84;
            }
            if (0x3b0a000 == 0) {
                x0 = t4;
                goto L_1F09EAC;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = 0x3b0a000;
                x22 = *(0x3B0A010);
                goto L_1F09E4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = 0x3b0a000;
            x22 = *(0x3B0A010);
            L_1F09E4C:
            t5 = UnityEngine.Object.op_Equality(x22, faction);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1F09E20;
            }
            t6 = Pixelfactor.IP.Engine.Factions.Bounty.FactionBountyItem.get_IsValid(x21);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1F09E20;
            }
            x0 = t6;
            x19 = (MEM32(x21 + 0x20) + x19);
            goto L_1F09E20;
            L_1F09E7C:
            x19 = 0;
            goto L_1F09E90;
            L_1F09E84:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F09E90:
            return x19;
            L_1F09EAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F09EB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F09EC4;
            L_1F09EC4:
            if (x1 != 1) {
                x20 = x0;
                goto L_1F09EF8;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t7) == 0) goto L_1F09E90;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x20 = x0;
            L_1F09EF8:
            x21 = 0;
            goto L_1F09F04;
            L_1F09F04:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_1F09F1C;
            _Unwind_Resume(x20);
            L_1F09F1C:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F09F28 Offset: 0x1F09F28
        public static void ReleaseBountiesOnPersonPlacedByFaction(Person person, Faction faction)
        {
            if ((*(0x3B0AAE0) & 1) != 0) {
                x0 = person;
                x1 = faction;
                x19 = faction;
                x20 = person;
                goto L_1F09FA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<FactionBountyItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionBountyItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AAE0) = 1;
            L_1F09FA0:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (person == 0) goto L_1F0A090;
            if (MEM64(person + 0x80) == 0) {
                x0 = MEM64(person + 0x80);
                goto L_1F0A090;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.GetBountiesOnPerson(MEM64(person + 0x80), person);
            if (t1 == 0) goto L_1F0A05C;
            t2 = System.Linq.Enumerable.ToList<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F0A090;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(t2);
            x0 = t3;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.MoveNext()));
            x25 = &slot(typeof(UnityEngine.Object));
            L_1F0A004:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F0A050;
            }
            if (0x3b0a000 == 0) {
                x0 = t4;
                goto L_1F0A08C;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = 0x3b0a000;
                x22 = *(0x3B0A010);
                goto L_1F0A030;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = 0x3b0a000;
            x22 = *(0x3B0A010);
            L_1F0A030:
            t5 = UnityEngine.Object.op_Equality(x22, faction);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1F0A004;
            }
            Pixelfactor.IP.Engine.BountyHelper.ReleaseItemInternal(x21);
            goto L_1F0A004;
            L_1F0A050:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F0A05C:
            if (MEM64(person + 0x80) == 0) {
                x0 = MEM64(person + 0x80);
                goto L_1F0A090;
            }
            Pixelfactor.IP.Engine.EngineASX.RemoveBountiesOnPersonPlacedByFaction(MEM64(person + 0x80), person, faction);
            return;
            L_1F0A08C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0A090:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F0A0A4;
            L_1F0A0A4:
            if (x1 != 1) {
                x21 = x0;
                goto L_1F0A0D8;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t6) == 0) goto L_1F0A05C;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x21 = x0;
            L_1F0A0D8:
            x22 = 0;
            goto L_1F0A0E4;
            L_1F0A0E4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x22 != 0) goto L_1F0A0FC;
            _Unwind_Resume(x21);
            L_1F0A0FC:
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F0A108 Offset: 0x1F0A108
        public static void GrantBounties(Person killedPerson, Faction killingFaction)
        {
            if ((*(0x3B0AAE1) & 1) != 0) {
                x0 = killedPerson;
                x1 = killingFaction;
                x19 = killingFaction;
                x22 = killedPerson;
                goto L_1F0A1A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<FactionBountyItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionBountyItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionBountyItem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AAE1) = 1;
            L_1F0A1A0:
            local_38 = 0;
            local_40 = 0;
            local_30 = 0;
            if (killedPerson == 0) goto L_1F0A4A8;
            if (MEM64(killedPerson + 0x80) == 0) goto L_1F0A4A8;
            t1 = Pixelfactor.IP.Engine.EngineASX.GetBountiesOnPerson(MEM64(killedPerson + 0x80), killedPerson);
            if (t1 == 0) goto L_1F0A488;
            if (MEM32(t1 + 0x18) == 0) goto L_1F0A488;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(killedPerson + 0x80);
                x23 = t1;
                x24 = MEM64(killedPerson + 0x68);
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_1F0A1F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(killedPerson + 0x80);
            x23 = t1;
            x24 = MEM64(killedPerson + 0x68);
            x25 = &slot(typeof(UnityEngine.Object));
            L_1F0A1F0:
            t2 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t2 & 1) == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x26 = 0x3b06000;
                goto L_1F0A2C4;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x26 = 0x3b06000;
                goto L_1F0A220;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x26 = 0x3b06000;
            L_1F0A220:
            if (MEM8(x26 + 0x7FB) != 0) goto L_1F0A23C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x26 + 0x7FB) = 1;
            L_1F0A23C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F0A250;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F0A250:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F0A4A8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x590) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x590);
                goto L_1F0A4A8;
            }
            t3 = Pixelfactor.IP.Engine.UnitRecentAttacksLog.GetFactionWithMostDamageToUnit(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x590), x24);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x24 = t3;
                goto L_1F0A288;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x24 = t3;
            L_1F0A288:
            t4 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t4 & 1) == 0) goto L_1F0A2C4;
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_1F0A2AC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1F0A2AC:
            t5 = UnityEngine.Object.op_Inequality(x24, killingFaction);
            x19 = ((t5 & 1) != 0 ? x24 : killingFaction);
            L_1F0A2C4:
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_1F0A2D4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1F0A2D4:
            t6 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t6 & 1) == 0) goto L_1F0A310;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = MEM64(killedPerson + 0x88);
                goto L_1F0A2FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = MEM64(killedPerson + 0x88);
            L_1F0A2FC:
            t7 = UnityEngine.Object.op_Equality(x19, x22);
            if ((t7 & 1) != 0) goto L_1F0A488;
            L_1F0A310:
            t8 = System.Linq.Enumerable.ToList<object>(x23);
            if (t8 == 0) {
                x0 = t8;
                goto L_1F0A4A8;
            }
            t9 = System.Collections.Generic.List<object>.GetEnumerator(t8);
            local_30 = local_18;
            local_40 = local_28;
            x0 = t9;
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.Dispose()));
            x27 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.MoveNext()));
            x28 = 1;
            L_1F0A360:
            t10 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_1F0A47C;
            }
            if (x22 == 0) {
                x0 = t10;
                goto L_1F0A360;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x23 = MEM64(x22 + 0x10);
                goto L_1F0A38C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x23 = MEM64(x22 + 0x10);
            L_1F0A38C:
            t11 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t11 & 1) == 0) {
                x0 = t11;
                goto L_1F0A360;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x23 = MEM64(x22 + 0x10);
                goto L_1F0A3B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x23 = MEM64(x22 + 0x10);
            L_1F0A3B4:
            t12 = UnityEngine.Object.op_Equality(x23, x19);
            if ((t12 & 1) != 0) {
                x0 = t12;
                goto L_1F0A360;
            }
            if (x19 == 0) {
                x0 = t12;
                goto L_1F0A4AC;
            }
            local_0 = 0;
            local_8 = 0;
            local_10 = 0;
            Pixelfactor.IP.Engine.Factions.Faction.ApplyTransaction(x19, MEM32(x22 + 0x20), 11, MEM64(x22 + 0x10), 0, 0, 0, 0);
            t13 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(x19);
            if ((t13 & 1) == 0) goto L_1F0A418;
            Pixelfactor.IP.Engine.BountyHelper.OnPlayerFactionGrantedBounty(x20, x22);
            goto L_1F0A474;
            L_1F0A418:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F0A428;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F0A428:
            if (MEM8(x26 + 0x7FB) != 0) goto L_1F0A43C;
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x26 + 0x7FB) = x28;
            L_1F0A43C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F0A450;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F0A450:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F0A4B0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_1F0A4B4;
            MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x88) = (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x88) + MEM64(x22 + 0x20));
            L_1F0A474:
            MEM32(x22 + 0x20) = 0;
            goto L_1F0A360;
            L_1F0A47C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            L_1F0A488:
            return;
            L_1F0A4A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0A4AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0A4B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0A4B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F0A4E8;
            L_1F0A4E8:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F0A51C;
            }
            t14 = __cxa_begin_catch(x0);
            t15 = __cxa_end_catch(t14);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (MEM64(t14) == 0) goto L_1F0A488;
            il2cpp_helper_0xAF5570(MEM64(t14));
            x19 = x0;
            L_1F0A51C:
            x20 = 0;
            goto L_1F0A528;
            L_1F0A528:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (x20 != 0) goto L_1F0A540;
            _Unwind_Resume(x19);
            L_1F0A540:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F0A54C Offset: 0x1F0A54C
        private static void OnPlayerFactionGrantedBounty(EngineASX engine, FactionBountyItem bountyItem)
        {
            if ((*(0x3B0AAE2) & 1) != 0) {
                x1 = bountyItem;
                x19 = engine;
                x20 = bountyItem;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
                goto L_1F0A5BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT("As a result of your destruction of {0}, your account has been credited with the bounty value of {1} placed by {2}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Bounty Received" /* string literal */);
            *(0x3B0AAE2) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            L_1F0A5BC:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1F0A784;
            Pixelfactor.IP.Engine.PlayerActiveMessage.ctor(x0);
            if (engine == 0) goto L_1F0A784;
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(engine);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F0A784;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.GetLongNameElseShort(t1);
            MEM64(x0 + 0x90) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x90), t2);
            if (bountyItem == 0) goto L_1F0A784;
            if (MEM64(bountyItem + 0x10) == 0) {
                x0 = MEM64(bountyItem + 0x10);
                goto L_1F0A784;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.GetLongNameElseShort(MEM64(bountyItem + 0x10));
            MEM64(x0 + 0x20) = t3;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), t3);
            MEM8(x0 + 0x10) = 1;
            MEM64(x0 + 0x60) = "Bounty Received" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x60), "Bounty Received" /* string literal */);
            if (MEM64(bountyItem + 0x18) == 0) {
                x0 = MEM64(bountyItem + 0x18);
                goto L_1F0A784;
            }
            t4 = Pixelfactor.IP.Engine.Person.GetNameAndRank(MEM64(bountyItem + 0x18), 1, 1);
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x21 = x0;
                x22 = t4;
                x23 = MEM32(bountyItem + 0x20);
                goto L_1F0A680;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x21 = x0;
            x22 = t4;
            x23 = MEM32(bountyItem + 0x20);
            L_1F0A680:
            t5 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCredits(x23, 0);
            if (MEM64(bountyItem + 0x10) == 0) {
                x0 = t5;
                goto L_1F0A784;
            }
            t6 = Pixelfactor.IP.Engine.Factions.Faction.GetLongNameElseShort(MEM64(bountyItem + 0x10));
            t7 = System.String.Format("As a result of your destruction of {0}, your account has been credited with the bounty value of {1} placed by {2}" /* string literal */, x22, t5, t6);
            MEM64(x21 + 0x30) = t7;
            IL2CPP_WRITE_BARRIER((x21 + 0x30), t7);
            if (MEM64(engine + 0x4B0) == 0) goto L_1F0A784;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = MEM64(MEM64(engine + 0x4B0) + 0x18);
                goto L_1F0A700;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = MEM64(MEM64(engine + 0x4B0) + 0x18);
            L_1F0A700:
            t8 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t8 & 1) == 0) {
                x0 = t8;
                x8 = MEM64(engine + 0x4B0);
                goto L_1F0A738;
            }
            if (MEM64(engine + 0x4B0) == 0) {
                x0 = t8;
                goto L_1F0A784;
            }
            if (MEM64(MEM64(engine + 0x4B0) + 0x18) == 0) {
                x0 = t8;
                goto L_1F0A784;
            }
            MEM64(MEM64(MEM64(engine + 0x4B0) + 0x18) + 0x20) = (MEM64(MEM64(MEM64(engine + 0x4B0) + 0x18) + 0x20) + MEM64(bountyItem + 0x20));
            x8 = MEM64(engine + 0x4B0);
            goto L_1F0A73C;
            L_1F0A738:
            if (x8 == 0) goto L_1F0A784;
            L_1F0A73C:
            t9 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(x8);
            if (t9 == 0) {
                x0 = t9;
                goto L_1F0A784;
            }
            Pixelfactor.IP.Engine.Factions.Faction.CreateAttitudeIfNone(t9, MEM64(bountyItem + 0x10));
            if (MEM64(engine + 0x4B0) == 0) {
                x0 = MEM64(engine + 0x4B0);
                goto L_1F0A784;
            }
            Pixelfactor.IP.Engine.GamePlayer.AddMessage(MEM64(engine + 0x4B0), x21, 1, 0); // tail call
            return;
            L_1F0A784:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F0A788 Offset: 0x1F0A788
        public static int RoundBountyToNearest(float bounty)
        {
            return ((f0 / 0x43fa0000) == 0x7f800000 ? 0 : (((int)((f0 / 0x43fa0000))) * 0x1f4));
        }

        // RVA: 0x1F0A7B4 Offset: 0x1F0A7B4
        public static FactionBountyItem AddBountyWithRounding(Faction source, FactionBountyBoard bountyBoard, Person person, float bounty, double timeOfSighting, bool updateLastKnownPosition)
        {
            if ((*(0x3B0AAE3) & 1) != 0) {
                f8 = f1;
                f9 = f0;
                x19 = person;
                x2 = person;
                x20 = bounty;
                x21 = bountyBoard;
                x22 = source;
                x23 = &slot(methodof(System.Nullable<double>..ctor()));
                x3 = bounty;
                x4 = timeOfSighting;
                x5 = updateLastKnownPosition;
                goto L_1F0A80C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<double>..ctor()));
            *(0x3B0AAE3) = 1;
            f8 = f1;
            f9 = f0;
            x23 = &slot(methodof(System.Nullable<double>..ctor()));
            L_1F0A80C:
            local_0 = 0;
            local_8 = 0;
            System.Nullable<double>.ctor(sp, MEM64(x23));
            t1 = Pixelfactor.IP.Engine.BountyHelper.AddBounty(source, bountyBoard, person, ((f9 / 0x43fa0000) == 0x7f800000 ? 0 : (((int)((f9 / 0x43fa0000))) * 0x1f4)), 0, 0);
            return t1;
        }

        // RVA: 0x1F0A880 Offset: 0x1F0A880
        public static FactionBountyItem AddBounty(Faction sourceFaction, FactionBountyBoard bountyBoard, Person person, int bounty, Nullable<double> timeOfSighting, bool updateLastKnownPosition)
        {
            if ((*(0x3B0AAE4) & 1) != 0) {
                x1 = bountyBoard;
                x19 = x6;
                x2 = person;
                x20 = person;
                x21 = sourceFaction;
                x22 = updateLastKnownPosition;
                x23 = timeOfSighting;
                x24 = bounty;
                x25 = bountyBoard;
                x26 = &slot(typeof(UnityEngine.Object));
                x3 = bounty;
                x4 = timeOfSighting;
                x5 = updateLastKnownPosition;
                goto L_1F0A8FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("AddBounty: required valid pilot" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Cannot add bounty: faction {0} No bounty board specified" /* string literal */);
            *(0x3B0AAE4) = 1;
            x19 = x6;
            x26 = &slot(typeof(UnityEngine.Object));
            L_1F0A8FC:
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_1F0A90C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_1F0A90C:
            t1 = UnityEngine.Object.op_Inequality(bountyBoard, 0);
            if ((t1 & 1) == 0) {
                x27 = &slot(typeof(UnityEngine.Debug));
                goto L_1F0AA0C;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x27 = &slot(typeof(UnityEngine.Debug));
                goto L_1F0A938;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x27 = &slot(typeof(UnityEngine.Debug));
            L_1F0A938:
            t2 = UnityEngine.Object.op_Inequality(person, 0);
            if ((t2 & 1) == 0) goto L_1F0AA44;
            if (bounty < 1) goto L_1F0AA68;
            if (bountyBoard == 0) {
                x0 = t2;
                goto L_1F0AA88;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Bounty.FactionBountyBoard.AddBounty(bountyBoard, sourceFaction, person, bounty, timeOfSighting);
            if (sourceFaction == 0) {
                x0 = t3;
                goto L_1F0AA88;
            }
            if (MEM64(sourceFaction + 0x198) == 0) {
                x0 = MEM64(sourceFaction + 0x198);
                goto L_1F0AA88;
            }
            Pixelfactor.IP.Engine.EngineASX.AddBountyOnPerson(MEM64(sourceFaction + 0x198), person, t3);
            if (person == 0) goto L_1F0AA88;
            if (t3 == 0) goto L_1F0AA88;
            MEM64(t3 + 0x40) = MEM64(person + 0x68);
            IL2CPP_WRITE_BARRIER((t3 + 0x40), MEM64(person + 0x68));
            if ((x19 & 1) == 0) {
                x22 = t3;
                goto L_1F0AA6C;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x19 = MEM64((t3 + 0x40));
                x20 = (t3 + 0x40);
                x22 = t3;
                goto L_1F0A9CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x19 = MEM64((t3 + 0x40));
            x20 = (t3 + 0x40);
            x22 = t3;
            L_1F0A9CC:
            t4 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t4 & 1) == 0) goto L_1F0AA6C;
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1F0AA88;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(MEM64(x20)) + 0x1B8))(MEM64(x20), MEM64(MEM64(MEM64(x20)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.Engine.Factions.Bounty.FactionBountyItem.UpdateLastKnownPosition(x22, MEM64(MEM64(x20) + 0x20), 0);
            goto L_1F0AA6C;
            L_1F0AA0C:
            t6 = System.String.Format("Cannot add bounty: faction {0} No bounty board specified" /* string literal */, sourceFaction);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x19 = t6;
                goto L_1F0AA3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x19 = t6;
            L_1F0AA3C:
            x0 = x19;
            goto L_1F0AA60;
            L_1F0AA44:
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x19 = &slot("AddBounty: required valid pilot" /* string literal */);
                goto L_1F0AA5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x19 = &slot("AddBounty: required valid pilot" /* string literal */);
            L_1F0AA5C:
            x0 = MEM64(x19);
            L_1F0AA60:
            UnityEngine.Debug.LogError(x0);
            L_1F0AA68:
            x22 = 0;
            L_1F0AA6C:
            return x22;
            L_1F0AA88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F0AA8C Offset: 0x1F0AA8C
        public static void PayOffBountyPlacedByFactionOnFaction(EngineASX engine, Faction targetFaction, Faction bountyPlacingFaction)
        {
            if ((*(0x3B0AAE5) & 1) != 0) {
                x0 = engine;
                x1 = targetFaction;
                x19 = bountyPlacingFaction;
                x2 = bountyPlacingFaction;
                x20 = targetFaction;
                goto L_1F0AAEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Person>.GetEnumerator()));
            *(0x3B0AAE5) = 1;
            L_1F0AAEC:
            local_20 = 0;
            local_28 = 0;
            local_18 = 0;
            if (targetFaction == 0) goto L_1F0ABE4;
            if (MEM64(targetFaction + 0x208) == 0) {
                x0 = MEM64(targetFaction + 0x208);
                goto L_1F0ABE4;
            }
            t1 = System.Collections.Generic.HashSet<object>.GetEnumerator(MEM64(targetFaction + 0x208));
            x0 = t1;
            x23 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.MoveNext()));
            L_1F0AB24:
            t2 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x18));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F0ABBC;
            }
            t3 = Pixelfactor.IP.Engine.BountyHelper.GetTotalBountyPlacedOnPersonByFaction(0x3b0a000, bountyPlacingFaction);
            if (t3 < 1) {
                x21 = 0x3b0a000;
                goto L_1F0ABAC;
            }
            local_0 = 0;
            local_8 = 0;
            local_10 = 0;
            Pixelfactor.IP.Engine.Factions.Faction.ApplyTransaction(targetFaction, (-t3), 11, bountyPlacingFaction, 0, 0, 0, 0);
            if (bountyPlacingFaction == 0) goto L_1F0ABE0;
            local_0 = 0;
            local_8 = 0;
            local_10 = 0;
            Pixelfactor.IP.Engine.Factions.Faction.ApplyTransaction(bountyPlacingFaction, t3, 11, targetFaction, 0, 0, 0, 0);
            x21 = 0x3b0a000;
            L_1F0ABAC:
            Pixelfactor.IP.Engine.BountyHelper.RemoveBountiesPlacedByFactionOnPerson(bountyPlacingFaction, x21);
            goto L_1F0AB24;
            L_1F0ABBC:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x18));
            L_1F0ABC8:
            return;
            L_1F0ABE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0ABE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F0ABFC;
            L_1F0ABFC:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F0AC30;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x18));
            if (MEM64(t4) == 0) goto L_1F0ABC8;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x19 = x0;
            L_1F0AC30:
            x20 = 0;
            goto L_1F0AC3C;
            L_1F0AC3C:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x18));
            if (x20 != 0) goto L_1F0AC54;
            _Unwind_Resume(x19);
            L_1F0AC54:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F0AC60 Offset: 0x1F0AC60
        public static void PayOffBountyPlacedByFactionOnPerson(EngineASX engine, Person targetPerson, Faction bountyPlacingFaction)
        {
            t1 = Pixelfactor.IP.Engine.BountyHelper.GetTotalBountyPlacedOnPersonByFaction(targetPerson, bountyPlacingFaction);
            if (t1 < 1) {
                x19 = targetPerson;
                x20 = bountyPlacingFaction;
                goto L_1F0AD34;
            }
            if (bountyPlacingFaction == 0) {
                x0 = t1;
                goto L_1F0AD50;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(bountyPlacingFaction);
            if ((t2 & 1) == 0) {
                x0 = t2;
                x21 = t1;
                goto L_1F0ACD4;
            }
            if (engine == 0) {
                x0 = t2;
                goto L_1F0AD50;
            }
            Pixelfactor.IP.Engine.EngineASX.AddCreditsToPlayerFactionWithMsg(engine, (-t1), 11, bountyPlacingFaction, 0, 0);
            if (targetPerson != 0) {
                x21 = t1;
                goto L_1F0AD08;
            }
            goto L_1F0AD50;
            L_1F0ACD4:
            if (targetPerson == 0) goto L_1F0AD50;
            if (MEM64(targetPerson + 0x88) == 0) {
                x0 = MEM64(targetPerson + 0x88);
                goto L_1F0AD50;
            }
            local_0 = 0;
            local_8 = 0;
            local_10 = 0;
            Pixelfactor.IP.Engine.Factions.Faction.ApplyTransaction(MEM64(targetPerson + 0x88), (-x21), 11, bountyPlacingFaction, 0, 0, 0, 0);
            L_1F0AD08:
            local_0 = 0;
            local_8 = 0;
            local_10 = 0;
            Pixelfactor.IP.Engine.Factions.Faction.ApplyTransaction(bountyPlacingFaction, x21, 11, MEM64(targetPerson + 0x88), 0, 0, 0, 0);
            L_1F0AD34:
            Pixelfactor.IP.Engine.BountyHelper.RemoveBountiesPlacedByFactionOnPerson(bountyPlacingFaction, targetPerson); // tail call
            return;
            L_1F0AD50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F0AD54 Offset: 0x1F0AD54
        public static void PayOffBountyItem(EngineASX engine, FactionBountyItem item, Faction payingFaction)
        {
            if ((*(0x3B0AAE6) & 1) != 0) {
                x0 = engine;
                x1 = item;
                x19 = item;
                x2 = payingFaction;
                x20 = payingFaction;
                goto L_1F0AD88;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0AAE6) = 1;
            L_1F0AD88:
            if (item == 0) goto L_1F0AEB0;
            if (MEM32(item + 0x20) < 1) goto L_1F0AE3C;
            if (payingFaction == 0) goto L_1F0AEB0;
            local_0 = 0;
            local_8 = 0;
            local_10 = 0;
            Pixelfactor.IP.Engine.Factions.Faction.ApplyTransaction(payingFaction, (-MEM32(item + 0x20)), 11, MEM64(item + 0x10), 0, 0, 0, 0);
            MEM32(item + 0x20) = 0;
            Pixelfactor.IP.Engine.BountyHelper.ReleaseItemInternal(item);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F0ADEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F0ADEC:
            if (*(0x3B067FB) != 0) {
                x20 = 0x3b06000;
                goto L_1F0AE0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x20 = 0x3b06000;
            L_1F0AE0C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F0AE20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F0AE20:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F0AEB0;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.GetBountyValueOnPerson(MEM64(MEM64(x0 + 0xB8) + 0x10), MEM64(item + 0x18));
            if (t1 == 0) goto L_1F0AE4C;
            L_1F0AE3C:
            return;
            L_1F0AE4C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F0AE5C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F0AE5C:
            if (MEM8(x20 + 0x7FB) != 0) goto L_1F0AE78;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x20 + 0x7FB) = 1;
            L_1F0AE78:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F0AE8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F0AE8C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F0AEB0;
            }
            Pixelfactor.IP.Engine.EngineASX.RemoveBountiesOnPersonInternal(MEM64(MEM64(x0 + 0xB8) + 0x10), MEM64(item + 0x18)); // tail call
            return;
            L_1F0AEB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F0AEB4 Offset: 0x1F0AEB4
        public static bool CanFactionPlaceBounty(Faction faction, int bountyValue)
        {
            if (faction == 0) {
                x0 = faction;
                x1 = bountyValue;
                goto L_1F0AF1C;
            }
            if (MEM64(faction + 0x198) == 0) {
                x0 = MEM64(faction + 0x198);
                goto L_1F0AF1C;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(faction + 0x198));
            if (t1 == 0) {
                x0 = t1;
                goto L_1F0AF1C;
            }
            if (MEM32(t1 + 0x268) > bountyValue) goto L_1F0AEF4;
            if (MEM32(faction + 0x160) >= bountyValue) {
                x19 = faction;
                goto L_1F0AEFC;
            }
            L_1F0AEF4:
            x0 = 0;
            goto L_1F0AF10;
            L_1F0AEFC:
            t2 = Pixelfactor.IP.Engine.Factions.Faction.EstimateNonMinorShipAndStationCount(faction);
            x0 = (t2 > 0 ? 1 : 0);
            L_1F0AF10:
            return x0;
            L_1F0AF1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F0AF20 Offset: 0x1F0AF20
        public static void PlaceBountyWithNotifications(Faction sourceFaction, FactionBountyBoard bountyBoard, Person targetPerson, int bountyValue)
        {
            if ((*(0x3B0AAE7) & 1) != 0) {
                x0 = sourceFaction;
                x1 = bountyBoard;
                x19 = bountyValue;
                x2 = targetPerson;
                x20 = targetPerson;
                x21 = sourceFaction;
                x22 = bountyBoard;
                x3 = bountyValue;
                goto L_1F0AF94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<double>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT("Failed to place bounty" /* string literal */);
            *(0x3B0AAE7) = 1;
            L_1F0AF94:
            if (sourceFaction == 0) goto L_1F0B0F4;
            Pixelfactor.IP.Engine.Factions.Faction.set_Credits(sourceFaction, (MEM32(sourceFaction + 0x160) - bountyValue));
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F0AFC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F0AFC4:
            if (*(0x3B067FB) != 0) goto L_1F0AFE4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F0AFE4:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1F0AFF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1F0AFF8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F0B0F4;
            local_0 = 0;
            local_8 = 0;
            System.Nullable<double>.ctor(sp, methodof(System.Nullable<double>..ctor()));
            t1 = Pixelfactor.IP.Engine.BountyHelper.AddBounty(sourceFaction, bountyBoard, targetPerson, bountyValue, 0, 0);
            if (t1 == 0) goto L_1F0B08C;
            if (targetPerson == 0) {
                x0 = t1;
                goto L_1F0B0F4;
            }
            if (MEM64(targetPerson + 0x88) == 0) {
                x0 = MEM64(targetPerson + 0x88);
                goto L_1F0B0F4;
            }
            Pixelfactor.IP.Engine.Factions.Faction.CreateAttitudeIfNone(MEM64(targetPerson + 0x88), sourceFaction);
            if (MEM64(targetPerson + 0x88) == 0) {
                x0 = MEM64(targetPerson + 0x88);
                goto L_1F0B0F4;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(MEM64(targetPerson + 0x88));
            if ((t2 & 1) == 0) goto L_1F0B0DC;
            if (MEM64(sourceFaction + 0x198) == 0) {
                x0 = MEM64(sourceFaction + 0x198);
                goto L_1F0B0F4;
            }
            Pixelfactor.IP.Engine.EngineASX.OnBountyPlacedOnPlayerPilot(MEM64(sourceFaction + 0x198), targetPerson, sourceFaction, bountyValue);
            goto L_1F0B0DC;
            L_1F0B08C:
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) goto L_1F0B0A4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            L_1F0B0A4:
            t3 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t3 & 1) == 0) goto L_1F0B0DC;
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = &slot("Failed to place bounty" /* string literal */);
                goto L_1F0B0D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = &slot("Failed to place bounty" /* string literal */);
            L_1F0B0D0:
            UnityEngine.Debug.LogError(MEM64(x19));
            L_1F0B0DC:
            return;
            L_1F0B0F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F0B0F8 Offset: 0x1F0B0F8
        public static void UpdateBountyLastKnownPositionAndTime(Person person)
        {
            if ((*(0x3B0AAE8) & 1) != 0) {
                x19 = person;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x21 = 0x3b0a000;
                goto L_1F0B184;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionBountyItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<double>..ctor()));
            *(0x3B0AAE8) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = 0x3b0a000;
            L_1F0B184:
            local_38 = 0;
            local_40 = 0;
            local_30 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F0B19C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F0B19C:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_1F0B1BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_1F0B1BC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F0B1D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F0B1D0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F0B354;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.GetBountiesOnPerson(MEM64(MEM64(x0 + 0xB8) + 0x10), person);
            if (t1 == 0) goto L_1F0B328;
            t2 = System.Collections.Generic.List<object>.GetEnumerator(t1);
            local_30 = local_10;
            local_40 = local_20;
            x0 = t2;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.MoveNext()));
            x24 = &slot(methodof(System.Nullable<Vector3>..ctor()));
            x25 = &slot(methodof(System.Nullable<double>..ctor()));
            x26 = 1;
            L_1F0B234:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F0B31C;
            }
            if (person == 0) {
                x0 = t3;
                goto L_1F0B344;
            }
            t4 = Pixelfactor.IP.Engine.Person.get_Sector(person);
            if (x27 == 0) {
                x0 = t4;
                x1 = t4;
                goto L_1F0B348;
            }
            MEM64(x27 + 0x28) = t4;
            IL2CPP_WRITE_BARRIER((x27 + 0x28), t4);
            t5 = Pixelfactor.IP.Engine.Person.get_IsPilot(person);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1F0B234;
            }
            MEM64(x27 + 0x40) = MEM64(person + 0x68);
            IL2CPP_WRITE_BARRIER((x27 + 0x40), MEM64(person + 0x68));
            if (MEM64(person + 0x68) == 0) {
                x0 = MEM64(person + 0x68);
                goto L_1F0B34C;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(MEM64(person + 0x68)) + 0x1B8))(MEM64(person + 0x68), MEM64(MEM64(MEM64(person + 0x68)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            local_10 = 0;
            local_18 = 0;
            System.Nullable<Vector3>.ctor((sp + 0x10), MEM64(x24));
            MEM64(x27 + 0x30) = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F0B2C8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F0B2C8:
            if (MEM8(x22 + 0x7FB) != 0) goto L_1F0B2DC;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x22 + 0x7FB) = x26;
            L_1F0B2DC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F0B2F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F0B2F0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F0B350;
            local_0 = 0;
            local_8 = 0;
            System.Nullable<double>.ctor(sp, MEM64(x25));
            MEM64(x27 + 0x48) = 0;
            goto L_1F0B234;
            L_1F0B31C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            L_1F0B328:
            return;
            L_1F0B344:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0B348:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0B34C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0B350:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0B354:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F0B388;
            L_1F0B388:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F0B3C0;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (MEM64(t7) == 0) goto L_1F0B328;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x19 = x0;
            L_1F0B3C0:
            x20 = 0;
            goto L_1F0B3CC;
            L_1F0B3CC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (x20 != 0) goto L_1F0B3E4;
            _Unwind_Resume(x19);
            L_1F0B3E4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }
    }
}
