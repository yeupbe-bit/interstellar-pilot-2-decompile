// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 2014
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public static class FactionWarFriendRequestor
    {
        // ---- Methods ----

        // RVA: 0x21067F0 Offset: 0x21067F0
        public static IEnumerable<Faction> MakeRequests(Faction faction, FactionWarDeclaration warDeclaration)
        {
            if ((*(0x3B0BC9B) & 1) != 0) {
                x1 = warDeclaration;
                x19 = &slot(typeof(System.Collections.Generic.List<FactionWarFriendRequestor.ScoredFaction>));
                x20 = 0x3b0b000;
                x21 = warDeclaration;
                x22 = faction;
                goto L_2106920;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderByDescending<FactionWarFriendRequestor.ScoredFaction, float>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<FactionWarFriendRequestor.ScoredFaction, Faction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Take<FactionWarFriendRequestor.ScoredFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.Faction));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<FactionWarFriendRequestor.ScoredFaction, Faction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<FactionWarFriendRequestor.ScoredFaction, float>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionWarFriendRequestor.ScoredFaction>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAttitude>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionWarFriendRequestor.ScoredFaction>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<FactionWarFriendRequestor.ScoredFaction>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<FactionWarFriendRequestor.ScoredFaction>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<FactionWarFriendRequestor.ScoredFaction>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Factions.FactionWarFriendRequestor.<>c.<MakeRequests>b__1_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Factions.FactionWarFriendRequestor.<>c.<MakeRequests>b__1_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionWarFriendRequestor.<>c));
            *(0x3B0BC9B) = 1;
            x19 = &slot(typeof(System.Collections.Generic.List<FactionWarFriendRequestor.ScoredFaction>));
            x20 = 0x3b0b000;
            L_2106920:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_2106D10;
            System.Collections.Generic.List<FactionWarFriendRequestor.ScoredFaction>.ctor(x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = x0;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2106968;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = x0;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2106968:
            if (*(0x3B067FB) != 0) goto L_2106988;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2106988:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_210699C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_210699C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2106D10;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_2106D10;
            }
            if (MEM64(t1 + 0x2D0) == 0) {
                x0 = t1;
                goto L_2106D10;
            }
            if (faction == 0) {
                x0 = t1;
                goto L_2106D10;
            }
            if (MEM64(faction + 0x170) == 0) {
                x0 = MEM64(faction + 0x170);
                goto L_2106D10;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(faction + 0x170));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t2;
            x20 = MEM64(MEM64(t1 + 0x2D0) + 0x30);
            x26 = &slot(typeof(Pixelfactor.IP.Engine.Factions.Faction));
            x27 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionWarFriendRequestor.<>c));
            x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.MoveNext()));
            L_2106A10:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2106B7C;
            }
            if (0x3b06000 == 0) {
                x0 = t3;
                goto L_2106D04;
            }
            if (warDeclaration == 0) {
                x0 = t3;
                goto L_2106D08;
            }
            if (MEM32(local_b0 + 0xE0) != 0) {
                x23 = 0x3b06000;
                x24 = *(0x3B06028);
                x25 = MEM64(warDeclaration + 0x18);
                goto L_2106A44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x23 = 0x3b06000;
            x24 = *(0x3B06028);
            x25 = MEM64(warDeclaration + 0x18);
            L_2106A44:
            t4 = UnityEngine.Object.op_Inequality(x24, x25);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2106A10;
            }
            if (MEM32(local_b0 + 0xE0) != 0) {
                x24 = MEM64(x23 + 0x28);
                x25 = MEM64(warDeclaration + 0x20);
                goto L_2106A70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x24 = MEM64(x23 + 0x28);
            x25 = MEM64(warDeclaration + 0x20);
            L_2106A70:
            t5 = UnityEngine.Object.op_Inequality(x24, x25);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_2106A10;
            }
            t6 = Pixelfactor.IP.Engine.Factions.FactionAttitude.GetAge(x23);
            if (x20 == 0) goto L_2106D0C;
            if (t6 <= MEM64(x20 + 0x28)) goto L_2106A10;
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x24 = MEM64(x23 + 0x28);
                goto L_2106AB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x24 = MEM64(x23 + 0x28);
            L_2106AB4:
            t7 = Pixelfactor.IP.Engine.Factions.Faction.IsEitherFactionHostileTo(faction, x24);
            if ((t7 & 1) != 0) {
                x0 = t7;
                goto L_2106A10;
            }
            t8 = Pixelfactor.IP.Engine.Factions.FactionWarFriendRequestor.ScoreRequest(faction, x23, x20);
            local_20 = local_8;
            local_30 = local_18;
            if (local_8 == 0) {
                x0 = t8;
                goto L_2106A10;
            }
            t9 = System.Nullable<FactionWarFriendRequestor.ScoredFaction>.get_Value((sp + 0x20));
            MEM32(x19 + 0x1C) = (MEM32(x19 + 0x1C) + 1);
            if (MEM64(x19 + 0x10) == 0) {
                x0 = t9;
                goto L_2106D14;
            }
            if (MEM64(x19 + 0x18) >= MEM32(MEM64(x19 + 0x10) + 0x18)) {
                x10 = methodof(System.Collections.Generic.List<FactionWarFriendRequestor.ScoredFaction>.Add());
                x2 = x1;
                x8 = t9;
                goto L_2106B60;
            }
            MEM32(x19 + 0x18) = (MEM64(x19 + 0x18) + 1);
            MEM64((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x28) = x1;
            MEM64(((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x28) - 0x8) = t9;
            IL2CPP_WRITE_BARRIER(((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x28), 0);
            goto L_2106A10;
            L_2106B60:
            System.Collections.Generic.List<FactionWarFriendRequestor.ScoredFaction>.AddWithResize(x19, x8);
            goto L_2106A10;
            L_2106B7C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_2106B90:
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x8 = MEM64(x27);
                goto L_2106BA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x8 = MEM64(x27);
            L_2106BA8:
            if (MEM64(MEM64(x8 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x8);
                goto L_2106C14;
            }
            if (MEM32(x8 + 0xE0) != 0) goto L_2106BC8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x8 = MEM64(x27);
            L_2106BC8:
            il2cpp_helper_0xB0EBB0(typeof(System.Func<FactionWarFriendRequestor.ScoredFaction, float>));
            if (x0 == 0) goto L_2106D10;
            System.Func<FactionWarFriendRequestor.ScoredFaction, float>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.Factions.FactionWarFriendRequestor.<>c.<MakeRequests>b__1_0()));
            MEM64(MEM64(MEM64(x27) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x27) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_2106C14:
            t10 = System.Linq.Enumerable.OrderByDescending<FactionWarFriendRequestor.ScoredFaction, float>(x19, x21);
            if (x20 == 0) {
                x0 = t10;
                goto L_2106D10;
            }
            t11 = System.Linq.Enumerable.Take<FactionWarFriendRequestor.ScoredFaction>(t10, MEM32(x20 + 0x38));
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x19 = t11;
                x8 = MEM64(x27);
                goto L_2106C60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x19 = t11;
            x8 = MEM64(x27);
            L_2106C60:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x20 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_2106CCC;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x20 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_2106C80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x20 = MEM64(MEM64(x8 + 0xB8) + 0x10);
            x8 = MEM64(x27);
            L_2106C80:
            il2cpp_helper_0xB0EBB0(typeof(System.Func<FactionWarFriendRequestor.ScoredFaction, Faction>));
            if (x0 == 0) goto L_2106D10;
            System.Func<FactionWarFriendRequestor.ScoredFaction, object>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.Factions.FactionWarFriendRequestor.<>c.<MakeRequests>b__1_1()));
            MEM64(MEM64(MEM64(x27) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x27) + 0xB8) + 0x10), x0);
            x20 = x0;
            L_2106CCC:
            t12 = System.Linq.Enumerable.Select<FactionWarFriendRequestor.ScoredFaction, object>(x19, x20);
            return t12;
            L_2106D04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2106D08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2106D0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2106D10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2106D14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2106D50;
            L_2106D50:
            if (x1 != 1) {
                x21 = x0;
                goto L_2106D90;
            }
            t13 = __cxa_begin_catch(x0);
            t14 = __cxa_end_catch(t13);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t13) == 0) goto L_2106B90;
            il2cpp_helper_0xAF5570(MEM64(t13));
            x21 = x0;
            L_2106D90:
            x22 = 0;
            goto L_2106D9C;
            L_2106D9C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x22 != 0) goto L_2106DBC;
            _Unwind_Resume(x21);
            L_2106DBC:
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2106DC8 Offset: 0x2106DC8
        public static Nullable<FactionWarFriendRequestor.ScoredFaction> ScoreRequest(Faction faction, FactionAttitude relation, FactionWarDeclarationSettings settings)
        {
            if ((*(0x3B0BC9C) & 1) != 0) {
                x0 = faction;
                x1 = relation;
                x19 = x8;
                x2 = settings;
                x20 = relation;
                x21 = faction;
                x22 = settings;
                goto L_2106E0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<FactionWarFriendRequestor.ScoredFaction>..ctor()));
            *(0x3B0BC9C) = 1;
            x19 = x8;
            L_2106E0C:
            local_0 = 0;
            local_8 = 0;
            if (relation == 0) goto L_2106F20;
            if (settings == 0) goto L_2106F20;
            if (MEM32(relation + 0x1C) <= MEM32(settings + 0x3C)) goto L_2106F00;
            if (MEM64(relation + 0x28) == 0) goto L_2106F20;
            if (MEM32(MEM64(relation + 0x28) + 0x1B4) > 0x20) {
                f0 = MEM32(relation + 0x1C);
                f1 = MEM32(settings + 0x40);
                x8 = MEM32(MEM64(relation + 0x28) + 0x1B4);
                goto L_2106E70;
            }
            if (MEM32(MEM64(relation + 0x28) + 0x1B4) == 1) {
                f0 = MEM32(relation + 0x1C);
                f1 = MEM32(settings + 0x40);
                f2 = *(0x2B42588);
                goto L_2106E94;
            }
            if (MEM32(MEM64(relation + 0x28) + 0x1B4) == 4) {
                f0 = MEM32(relation + 0x1C);
                f1 = MEM32(settings + 0x40);
                f2 = *(0x2B42588);
                goto L_2106E94;
            }
            if (MEM32(MEM64(relation + 0x28) + 0x1B4) != 0x20) {
                f0 = MEM32(relation + 0x1C);
                f1 = MEM32(settings + 0x40);
                goto L_2106E90;
            }
            if (faction != 0) {
                f0 = MEM32(relation + 0x1C);
                f1 = MEM32(settings + 0x40);
                f2 = *(0x2B42328);
                goto L_2106E98;
            }
            goto L_2106F20;
            L_2106E70:
            if (x8 == 0x80) {
                f2 = *(0x2ADDD84);
                goto L_2106E94;
            }
            if (x8 == 0x100) {
                f2 = *(0x2ADDD84);
                goto L_2106E94;
            }
            if (x8 == 2) {
                f2 = *(0x2ADDD84);
                goto L_2106E94;
            }
            L_2106E90:
            f2 = ?;
            L_2106E94:
            if (faction == 0) goto L_2106F20;
            L_2106E98:
            t1 = UnityEngine.Random.get_value();
            if (t1 >= 0) goto L_2106F00;
            local_0 = 0;
            local_8 = MEM64(relation + 0x28);
            IL2CPP_WRITE_BARRIER((sp + 8), MEM64(relation + 0x28));
            local_0 = ((((f0 * f1) + 0) * f2) * MEM32(faction + 0x158));
            MEM64(x19) = 0;
            MEM64(x19 + 0x8) = 0;
            MEM64(x19 + 0x10) = 0;
            System.Nullable<FactionWarFriendRequestor.ScoredFaction>.ctor(x19, ((((f0 * f1) + 0) * f2) * MEM32(faction + 0x158)));
            goto L_2106F08;
            L_2106F00:
            MEM64(x19) = 0;
            MEM64(x19 + 0x8) = 0;
            MEM64(x19 + 0x10) = 0;
            L_2106F08:
            return x0;
            L_2106F20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2106F24 Offset: 0x2106F24
        private static float GetScoreFromFactionType(FactionType factionType)
        {
            if (factionType > 0x20) {
                x0 = factionType;
                goto L_2106F58;
            }
            if (factionType == 1) goto L_2106F7C;
            if (factionType == 4) goto L_2106F7C;
            if (factionType != 0x20) goto L_2106F78;
            return factionType;
            L_2106F58:
            if (factionType == 0x80) goto L_2106F7C;
            if (factionType == 0x100) goto L_2106F7C;
            if (factionType == 2) goto L_2106F7C;
            L_2106F78:
            L_2106F7C:
            return factionType;
        }
    }
}
