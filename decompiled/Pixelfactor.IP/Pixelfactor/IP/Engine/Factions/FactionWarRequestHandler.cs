// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 2015
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public static class FactionWarRequestHandler
    {
        // ---- Methods ----

        // RVA: 0x2107008 Offset: 0x2107008
        public static bool HandleRequest(Faction requestor, Faction requested, FactionWarDeclaration warDeclaration)
        {
            if ((*(0x3B0BC9E) & 1) != 0) {
                x0 = requestor;
                x1 = requested;
                x19 = requested;
                x2 = warDeclaration;
                x20 = warDeclaration;
                x21 = requestor;
                goto L_2107088;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BC9E) = 1;
            L_2107088:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (requested == 0) goto L_210731C;
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetOrCreateAttitude(requested, requestor);
            if (t1 == 0) {
                x0 = t1;
                goto L_21071CC;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = t1;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_21070C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = t1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_21070C4:
            t2 = UnityEngine.Object.op_Equality(requested, requestor);
            if ((t2 & 1) != 0) goto L_21071C8;
            if (warDeclaration == 0) {
                x0 = t2;
                goto L_210731C;
            }
            if (MEM64(warDeclaration + 0x48) == 0) {
                x0 = MEM64(warDeclaration + 0x48);
                goto L_210731C;
            }
            t3 = System.Collections.Generic.List<object>.Contains(MEM64(warDeclaration + 0x48), requested);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2107114;
            }
            if (MEM64(warDeclaration + 0x40) == 0) {
                x0 = MEM64(warDeclaration + 0x40);
                goto L_210731C;
            }
            t4 = System.Collections.Generic.List<object>.Contains(MEM64(warDeclaration + 0x40), requested);
            if ((t4 & 1) != 0) goto L_21071C8;
            x0 = t4;
            L_2107114:
            if (MEM32(x22 + 0x1C) < 0) goto L_21071C8;
            if (requestor == 0) goto L_210731C;
            t5 = Pixelfactor.IP.Engine.Factions.Faction.GetRelativeNetWorthTo(requestor, requested);
            if (t5 <= ?) {
                f9 = (((MEM32(x22 + 0x1C) * MEM32(x22 + 0x1C)) * ?) + (((MEM32(requested + 0x1B4) == 0x800 ? ? : ?) + (MEM32(requested + 0x14C) * ?)) + (MEM32(requested + 0x158) + MEM32(requested + 0x158))));
                goto L_21071A0;
            }
            f9 = ((((MEM32(x22 + 0x1C) * MEM32(x22 + 0x1C)) * ?) + (((MEM32(requested + 0x1B4) == 0x800 ? ? : ?) + (MEM32(requested + 0x14C) * ?)) + (MEM32(requested + 0x158) + MEM32(requested + 0x158)))) + (t5 >= 0 ? ((min(t5, ?) / ?) * ?) : 0));
            L_21071A0:
            if (MEM32(warDeclaration + 0x28) == 1) goto L_21071E8;
            if (MEM32(warDeclaration + 0x28) == 0xc8) goto L_21071E8;
            if (MEM32(warDeclaration + 0x28) != 0x64) goto L_210721C;
            x0 = MEM64(x23);
            x22 = MEM64(warDeclaration + 0x18);
            goto L_21071F0;
            L_21071C8:
            x0 = 0;
            L_21071CC:
            return x0;
            L_21071E8:
            x0 = MEM64(x23);
            x22 = MEM64(warDeclaration + 0x20);
            L_21071F0:
            if (MEM32(x0 + 0xE0) != 0) goto L_21071FC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_21071FC:
            t6 = UnityEngine.Object.op_Equality(requestor, x22);
            f9 = ((t6 & 1) != 0 ? (f9 + ?) : f9);
            L_210721C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(warDeclaration + 0x18);
                goto L_2107230;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(warDeclaration + 0x18);
            L_2107230:
            t7 = UnityEngine.Object.op_Equality(requestor, x22);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(warDeclaration[((t7 & 1) != 0 ? 0x20 : 0x18)]);
                x23 = MEM64(warDeclaration + 0x18);
                goto L_2107268;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(warDeclaration[((t7 & 1) != 0 ? 0x20 : 0x18)]);
            x23 = MEM64(warDeclaration + 0x18);
            L_2107268:
            t8 = UnityEngine.Object.op_Equality(requestor, x23);
            t9 = Pixelfactor.IP.Engine.Factions.Faction.GetCachedNetWorth(requested);
            t10 = Pixelfactor.IP.Engine.Factions.FactionWarRequestHandler.GetScoreBasedOnOpposingFaction(requested, x22, x2);
            if (MEM64(warDeclaration[((t8 & 1) != 0 ? 0x30 : 0x38)]) == 0) goto L_210731C;
            t11 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(warDeclaration[((t8 & 1) != 0 ? 0x30 : 0x38)]));
            f8 = (float)(t9);
            f9 = (f9 + t10);
            x0 = t11;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            L_21072DC:
            t12 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t12 & 1) == 0) {
                x0 = t12;
                goto L_2107304;
            }
            t13 = Pixelfactor.IP.Engine.Factions.FactionWarRequestHandler.GetScoreBasedOnOpposingFaction(requested, x22, x2);
            f9 = (f9 + t13);
            goto L_21072DC;
            L_2107304:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_2107310:
            x0 = (f9 > 0 ? 1 : 0);
            goto L_21071CC;
            L_210731C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2107324:
            if (x1 != 1) {
                x20 = x0;
                goto L_2107358;
            }
            t14 = __cxa_begin_catch(x0);
            t15 = __cxa_end_catch(t14);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t14) == 0) goto L_2107310;
            il2cpp_helper_0xAF5570(MEM64(t14));
            x20 = x0;
            L_2107358:
            x19 = 0;
            goto L_2107364;
            L_2107364:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x19 != 0) goto L_210737C;
            _Unwind_Resume(x20);
            L_210737C:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2107388 Offset: 0x2107388
        private static float GetBaseScore(Faction requested)
        {
            if (requested == 0) {
                x0 = requested;
                goto L_21073AC;
            }
            return requested;
            L_21073AC:
            IL2CPP_THROW_NULL_REFERENCE(requested);
        }

        // RVA: 0x21073B0 Offset: 0x21073B0
        private static float GetScoreBasedOnOpposingFaction(Faction requested, float requestedPower, Faction opposingFaction)
        {
            if ((*(0x3B0BC9F) & 1) != 0) {
                f8 = f0;
                x0 = requested;
                x1 = requestedPower;
                x19 = requested;
                x2 = opposingFaction;
                x20 = requestedPower;
                goto L_21073EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            *(0x3B0BC9F) = 1;
            f8 = f0;
            L_21073EC:
            if (f8 == 0) goto L_21074BC;
            if (requested == 0) goto L_21075A4;
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetOrCreateAttitude(requested, requestedPower);
            t2 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileToOrAlwaysHostileTo(requested, requestedPower);
            if ((t2 & 1) != 0) {
                f9 = *(0x2ADDD84);
                x0 = t2;
                goto L_21074C0;
            }
            if (t1 == 0) {
                x0 = t2;
                goto L_21075A4;
            }
            if (MEM32(t1 + 0x18) == 1) {
                f9 = *(0x2ADDD84);
                x0 = t2;
                goto L_21074C0;
            }
            if (MEM32(t1 + 0x18) == 1) {
                x0 = t2;
                goto L_21074D8;
            }
            if (MEM32(t1 + 0x18) != 0) {
                f9 = 0;
                goto L_21074F8;
            }
            if (requestedPower == 0) {
                x0 = t2;
                goto L_21075A4;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.get_IsCivilianFromFactionType(requestedPower);
            if ((t3 & 1) != 0) {
                x0 = t3;
                x21 = t1;
                goto L_2107474;
            }
            if (MEM32(requestedPower + 0x150) <= *(0x2ADDD78)) {
                f1 = 0;
                x21 = t1;
                goto L_21074A8;
            }
            x0 = t3;
            x21 = t1;
            L_2107474:
            if (MEM32(requested + 0x150) <= *(0x2ADDD88)) {
                f1 = 0;
                goto L_21074A8;
            }
            t4 = powf(MEM32(requested + 0x150), *(0x2B42320));
            f1 = ((t4 * ?) + 0);
            L_21074A8:
            if (MEM32(x21 + 0x1C) <= 0) {
                f0 = MEM32(x21 + 0x1C);
                goto L_21074E4;
            }
            f0 = MEM32(x21 + 0x1C);
            f2 = ?;
            goto L_21074F0;
            L_21074BC:
            f9 = 0;
            L_21074C0:
            return x0;
            L_21074D8:
            f9 = -0x3b860000;
            goto L_21074C0;
            L_21074E4:
            f0 = abs(f0);
            f2 = *(0x2B445F0);
            L_21074F0:
            f9 = (f1 + (f0 * f2));
            L_21074F8:
            if (MEM32(typeof(Pixelfactor.IP.Engine.FactionExtensions) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.FactionExtensions));
                goto L_2107510;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            L_2107510:
            t5 = Pixelfactor.IP.Engine.FactionExtensions.IsBanditOrOutlaw(requested);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_210754C;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2107530;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2107530:
            t6 = Pixelfactor.IP.Engine.FactionExtensions.IsBanditOrOutlaw(requestedPower);
            f9 = ((t6 & 1) != 0 ? (f9 + ?) : f9);
            x0 = t6;
            L_210754C:
            if (MEM32(requested + 0x14C) >= 0) goto L_21074C0;
            if (requestedPower == 0) goto L_21075A4;
            t7 = Pixelfactor.IP.Engine.Factions.Faction.GetCachedNetWorth(requestedPower);
            if (t7 < 1) {
                x0 = t7;
                goto L_21074C0;
            }
            if ((f8 / (float)(t7)) >= 0) {
                x0 = t7;
                goto L_21074C0;
            }
            f9 = (f9 - ((? - (f8 / (float)(t7))) * ((? - MEM32(requested + 0x14C)) * ?)));
            x0 = t7;
            goto L_21074C0;
            L_21075A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
