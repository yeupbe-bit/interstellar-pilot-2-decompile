// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 1984
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public static class FactionLeaderPicker
    {
        // ---- Methods ----

        // RVA: 0x20FA640 Offset: 0x20FA640
        public static Person PickBasedOnShipSize(Faction faction)
        {
            if ((*(0x3B0BC39) & 1) != 0) {
                x0 = faction;
                x19 = faction;
                goto L_20FA6A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Person>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BC39) = 1;
            L_20FA6A8:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (faction == 0) goto L_20FA7DC;
            if (MEM64(faction + 0x208) == 0) {
                x0 = MEM64(faction + 0x208);
                goto L_20FA7DC;
            }
            t1 = System.Collections.Generic.HashSet<object>.GetEnumerator(MEM64(faction + 0x208));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x19 = 0;
            x21 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            x24 = 0;
            L_20FA700:
            t2 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20FA7AC;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = 0x3b0b000;
                goto L_20FA724;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = 0x3b0b000;
            L_20FA724:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20FA700;
            }
            if (x20 == 0) {
                x0 = t3;
                goto L_20FA7D4;
            }
            if (MEM8(x20 + 0xC0) != 0) {
                x0 = t3;
                goto L_20FA700;
            }
            t4 = Pixelfactor.IP.Engine.Person.get_IsPilot(x20);
            if ((t4 & 1) == 0) goto L_20FA76C;
            if (MEM64(x20 + 0x68) == 0) {
                x0 = t4;
                goto L_20FA7E0;
            }
            if (MEM64(MEM64(x20 + 0x68) + 0xE0) == 0) {
                x0 = t4;
                goto L_20FA7E8;
            }
            x25 = MEM32(MEM64(MEM64(x20 + 0x68) + 0xE0) + 0xC0);
            goto L_20FA770;
            L_20FA76C:
            x25 = 0;
            L_20FA770:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_20FA780;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_20FA780:
            t5 = UnityEngine.Object.op_Equality(x19, 0);
            x0 = t5;
            x19 = ((((x25 > x24 ? 1 : 0) | t5) & 1) != 0 ? x20 : x19);
            x24 = ((((x25 > x24 ? 1 : 0) | t5) & 1) != 0 ? x25 : x24);
            goto L_20FA700;
            L_20FA7AC:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            L_20FA7B8:
            return x19;
            L_20FA7D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20FA7DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20FA7E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20FA7E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x22 = x21;
            goto L_20FA814;
            L_20FA814:
            if (x1 != 1) {
                x20 = x0;
                goto L_20FA848;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) == 0) goto L_20FA7B8;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x20 = x0;
            L_20FA848:
            x21 = 0;
            goto L_20FA854;
            L_20FA854:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_20FA86C;
            _Unwind_Resume(x20);
            L_20FA86C:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20FA878 Offset: 0x20FA878
        public static Person PickBasedOnRank(Faction faction)
        {
            if ((*(0x3B0BC3A) & 1) != 0) {
                x0 = faction;
                x19 = 0x3b0b000;
                x20 = faction;
                goto L_20FA928;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<PilotRankingSystemRank>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<PilotRankingSystemRank, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Person>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PilotRankingSystemRank>.IndexOf()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Factions.FactionLeaderPicker.<>c__DisplayClass1_0.<PickBasedOnRank>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionLeaderPicker.<>c__DisplayClass1_0));
            *(0x3B0BC3A) = 1;
            x19 = 0x3b0b000;
            L_20FA928:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (faction == 0) goto L_20FAB88;
            if (MEM64(faction + 0x208) == 0) {
                x0 = MEM64(faction + 0x208);
                goto L_20FAB88;
            }
            t1 = System.Collections.Generic.HashSet<object>.GetEnumerator(MEM64(faction + 0x208));
            local_20 = local_8;
            local_30 = local_18;
            f8 = 0;
            x0 = t1;
            x19 = 0;
            x25 = &slot(methodof(Pixelfactor.IP.Engine.Factions.FactionLeaderPicker.<>c__DisplayClass1_0.<PickBasedOnRank>b__0()));
            x26 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.MoveNext()));
            x27 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionLeaderPicker.<>c__DisplayClass1_0));
            x28 = &slot(typeof(UnityEngine.Object));
            L_20FA990:
            t2 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20FAB2C;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x27));
            if (x0 == 0) goto L_20FAB68;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = local_18;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), local_18);
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x21 = (x0 + 0x10);
                x22 = x0;
                x23 = MEM64((x0 + 0x10));
                goto L_20FA9E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x21 = (x0 + 0x10);
            x22 = x0;
            x23 = MEM64((x0 + 0x10));
            L_20FA9E4:
            t3 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20FA990;
            }
            if (MEM64(x21) == 0) {
                x0 = t3;
                goto L_20FAB6C;
            }
            if (MEM8(MEM64(x21) + 0xC0) != 0) {
                x0 = t3;
                goto L_20FA990;
            }
            t4 = Pixelfactor.IP.Engine.Person.get_IsPilot(MEM64(x21));
            if ((t4 & 1) == 0) {
                x0 = t4;
                x8 = MEM64(x21);
                goto L_20FAA38;
            }
            if (MEM64(x21) == 0) {
                x0 = t4;
                goto L_20FAB74;
            }
            if (MEM64(MEM64(x21) + 0x68) == 0) {
                x0 = t4;
                goto L_20FAB78;
            }
            if (MEM64(MEM64(MEM64(x21) + 0x68) + 0xE0) == 0) {
                x0 = t4;
                goto L_20FAB70;
            }
            f9 = MEM32(MEM64(MEM64(MEM64(x21) + 0x68) + 0xE0) + 0x18);
            x8 = MEM64(x21);
            goto L_20FAA40;
            L_20FAA38:
            if (x8 == 0) goto L_20FAB84;
            f9 = 0;
            L_20FAA40:
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x23 = MEM64(x8 + 0x38);
                goto L_20FAA54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x23 = MEM64(x8 + 0x38);
            L_20FAA54:
            t5 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t5 & 1) == 0) goto L_20FAAF0;
            if (MEM64(faction + 0x1D0) == 0) {
                x0 = t5;
                goto L_20FAB7C;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Func<PilotRankingSystemRank, bool>));
            if (x0 == 0) goto L_20FAB80;
            System.Func<object, bool>.ctor(x0, x22, MEM64(x25));
            t6 = System.Linq.Enumerable.FirstOrDefault<object>(MEM64(MEM64(faction + 0x1D0) + 0x28), x0);
            if (t6 == 0) {
                x1 = t6;
                goto L_20FAAF0;
            }
            if (MEM64(faction + 0x1D0) == 0) {
                x0 = t6;
                x1 = t6;
                goto L_20FAB8C;
            }
            if (MEM64(MEM64(faction + 0x1D0) + 0x28) == 0) {
                x0 = MEM64(MEM64(faction + 0x1D0) + 0x28);
                x1 = t6;
                goto L_20FAB90;
            }
            t7 = System.Collections.Generic.List<object>.IndexOf(MEM64(MEM64(faction + 0x1D0) + 0x28), t6);
            if (((t7 >> 31) & 1) != 0) goto L_20FAAF0;
            f9 = (f9 + ((float)(t7) * 0x42c80000));
            L_20FAAF0:
            if (MEM32(MEM64(x28) + 0xE0) != 0) goto L_20FAB00;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            L_20FAB00:
            t8 = UnityEngine.Object.op_Equality(x19, 0);
            if ((((f9 > f8 ? 1 : 0) | t8) & 1) == 0) {
                x0 = t8;
                goto L_20FA990;
            }
            f8 = f9;
            x0 = t8;
            x19 = MEM64(x21);
            goto L_20FA990;
            L_20FAB2C:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            L_20FAB40:
            return x19;
            L_20FAB68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20FAB6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20FAB70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20FAB74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20FAB78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20FAB7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20FAB80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20FAB84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20FAB88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20FAB8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20FAB90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20FABEC;
            L_20FABEC:
            if (x1 != 1) {
                x20 = x0;
                goto L_20FAC28;
            }
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t9) == 0) goto L_20FAB40;
            il2cpp_helper_0xAF5570(MEM64(t9));
            x20 = x0;
            L_20FAC28:
            x21 = 0;
            goto L_20FAC34;
            L_20FAC34:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_20FAC54;
            _Unwind_Resume(x20);
            L_20FAC54:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }
    }
}
