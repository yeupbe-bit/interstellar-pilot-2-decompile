// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Core.Units
// TypeDefIndex: 2183
// ============================================================================
namespace Pixelfactor.IP.Engine.Core.Units
{
    public class KilledUnitHandler
    {
        // ---- Methods ----

        // RVA: 0x2131648 Offset: 0x2131648
        public static void Handle(KillData killData)
        {
            if ((*(0x3B0BE27) & 1) != 0) {
                x0 = killData;
                x19 = killData;
                goto L_21316E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<KilledUnit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<KilledPerson>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<KilledUnit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<KilledPerson>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<KilledPerson>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<KilledUnit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<KilledPerson>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<KilledUnit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BE27) = 1;
            L_21316E8:
            local_50 = 0;
            local_70 = f0;
            local_78 = f0;
            local_60 = f0;
            local_30 = f0;
            local_38 = f0;
            if (killData == 0) goto L_21318F8;
            if (MEM64(killData + 0x28) == 0) {
                x0 = MEM64(killData + 0x28);
                goto L_21318F8;
            }
            t1 = System.Collections.Generic.List<KilledUnit>.GetEnumerator(MEM64(killData + 0x28));
            local_60 = local_0;
            local_68 = local_8;
            local_80 = local_20;
            x0 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<KilledPerson>.Dispose()));
            x24 = &slot(typeof(UnityEngine.Object));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<KilledPerson>.MoveNext()));
            x26 = &slot(methodof(System.Collections.Generic.List<KilledPerson>.GetEnumerator()));
            x27 = &slot(methodof(System.Collections.Generic.List.Enumerator<KilledUnit>.Dispose()));
            x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<KilledUnit>.MoveNext()));
            L_213175C:
            t2 = System.Collections.Generic.List.Enumerator<KilledUnit>.MoveNext((sp + 0x60));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2131824;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = 0x3b0b000;
                goto L_2131784;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = 0x3b0b000;
            L_2131784:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_21317C8;
            if (x20 == 0) {
                x0 = t3;
                goto L_21318EC;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.get_IsValidInGame(x20);
            if ((t4 & 1) == 0) goto L_21317C8;
            Pixelfactor.IP.Engine.Factions.Faction.HandleOwnedUnitKilled(x20, x21, x22, MEM64(killData + 0x18), MEM64(killData + 0x10), MEM32(killData + 0x30));
            L_21317C8:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = MEM64(killData + 0x10);
                goto L_21317DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = MEM64(killData + 0x10);
            L_21317DC:
            t5 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_213175C;
            }
            if (MEM64(killData + 0x10) == 0) {
                x0 = MEM64(killData + 0x10);
                goto L_21318F0;
            }
            t6 = Pixelfactor.IP.Engine.Factions.Faction.get_IsValidInGame(MEM64(killData + 0x10));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_213175C;
            }
            if (MEM64(killData + 0x10) == 0) {
                x0 = MEM64(killData + 0x10);
                goto L_21318F4;
            }
            Pixelfactor.IP.Engine.Factions.Faction.HandleKilledAnotherFactionsUnit(MEM64(killData + 0x10), x21, MEM64(killData + 0x18), x20);
            goto L_213175C;
            L_2131824:
            System.Collections.Generic.List.Enumerator<KilledUnit>.Dispose((sp + 0x60));
            L_2131830:
            if (MEM64(killData + 0x20) == 0) {
                x0 = MEM64(killData + 0x20);
                goto L_21318F8;
            }
            t7 = System.Collections.Generic.List<KilledPerson>.GetEnumerator(MEM64(killData + 0x20));
            local_30 = local_0;
            local_38 = local_8;
            local_50 = local_20;
            x0 = t7;
            L_2131854:
            t8 = System.Collections.Generic.List.Enumerator<KilledPerson>.MoveNext((sp + 0x30));
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_21318BC;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_2131878;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_2131878:
            t9 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_2131854;
            }
            if (x21 == 0) {
                x0 = t9;
                goto L_21318E8;
            }
            t10 = Pixelfactor.IP.Engine.Factions.Faction.get_IsValidInGame(x21);
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_2131854;
            }
            Pixelfactor.IP.Engine.Factions.Faction.HandleOwnedPersonKilled(x21, x20, MEM64(killData + 0x18), MEM64(killData + 0x10), MEM32(killData + 0x30));
            goto L_2131854;
            L_21318BC:
            System.Collections.Generic.List.Enumerator<KilledPerson>.Dispose((sp + 0x30));
            L_21318C8:
            return;
            L_21318E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21318EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21318F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21318F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21318F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_213193C;
            L_213193C:
            if (x1 != 1) goto L_2131964;
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            System.Collections.Generic.List.Enumerator<KilledUnit>.Dispose((sp + 0x60));
            if (MEM64(t11) == 0) goto L_2131830;
            x20 = MEM64(t11);
            goto L_21319B8;
            L_2131964:
            x19 = x0;
            x20 = 0;
            goto L_2131974;
            L_2131974:
            System.Collections.Generic.List.Enumerator<KilledUnit>.Dispose((sp + 0x60));
            if (x20 == 0) goto L_21319DC;
            il2cpp_helper_0xAF5570(x20);
            if (x1 != 1) {
                x19 = x0;
                goto L_21319C0;
            }
            t13 = __cxa_begin_catch(x0);
            t14 = __cxa_end_catch(t13);
            System.Collections.Generic.List.Enumerator<KilledPerson>.Dispose((sp + 0x30));
            if (MEM64(t13) == 0) goto L_21318C8;
            x19 = x0;
            x20 = MEM64(t13);
            L_21319B8:
            il2cpp_helper_0xAF5570(x20);
            L_21319C0:
            x20 = 0;
            goto L_21319CC;
            L_21319CC:
            System.Collections.Generic.List.Enumerator<KilledPerson>.Dispose((sp + 0x30));
            if (x20 != 0) goto L_21319E4;
            L_21319DC:
            _Unwind_Resume(x19);
            L_21319E4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x21319F0 Offset: 0x21319F0
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
