// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 2010
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public class FactionWarDeclarationsController
    {
        // ---- Methods ----

        // RVA: 0x21057C4 Offset: 0x21057C4
        public FactionWarDeclaration CreateWarDeclaration(Faction aggressorFaction, Faction defenderFaction, FactionWarMotivation warMotivation)
        {
            if ((*(0x3B0BC97) & 1) != 0) {
                x1 = aggressorFaction;
                x19 = defenderFaction;
                x2 = defenderFaction;
                x21 = aggressorFaction;
                x22 = warMotivation;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionWarDeclaration));
                x3 = warMotivation;
                goto L_2105838;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionWarDeclaration));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Faction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BC97) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionWarDeclaration));
            L_2105838:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_2105A2C;
            MEM32(x0 + 0x28) = -1;
            System.Object.ctor(x0);
            MEM64(x0 + 0x18) = aggressorFaction;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), aggressorFaction);
            MEM64(x0 + 0x20) = defenderFaction;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), defenderFaction);
            MEM32(x0 + 0x28) = warMotivation;
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<Faction>));
            if (x0 == 0) goto L_2105A2C;
            System.Collections.Generic.List<object>.ctor(x0);
            MEM64(x0 + 0x40) = x0;
            IL2CPP_WRITE_BARRIER((x0 + 0x40), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<Faction>));
            if (x0 == 0) goto L_2105A2C;
            System.Collections.Generic.List<object>.ctor(x0);
            MEM64(x0 + 0x48) = x0;
            IL2CPP_WRITE_BARRIER((x0 + 0x48), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<Faction>));
            if (x0 == 0) goto L_2105A2C;
            System.Collections.Generic.List<object>.ctor(x0);
            MEM64(x0 + 0x30) = x0;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<Faction>));
            if (x0 == 0) goto L_2105A2C;
            System.Collections.Generic.List<object>.ctor(x0);
            MEM64(x0 + 0x38) = x0;
            IL2CPP_WRITE_BARRIER((x0 + 0x38), x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = x0;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2105944;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = x0;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2105944:
            if (*(0x3B067FB) != 0) goto L_2105964;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2105964:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_2105978;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_2105978:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2105A2C;
            MEM64(x20 + 0x10) = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600);
            if (aggressorFaction == 0) goto L_2105A2C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = MEM64(aggressorFaction + 0x1A0);
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_21059AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = MEM64(aggressorFaction + 0x1A0);
            x23 = &slot(typeof(UnityEngine.Object));
            L_21059AC:
            t1 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_21059D4;
            }
            if (MEM64(aggressorFaction + 0x1A0) == 0) {
                x0 = MEM64(aggressorFaction + 0x1A0);
                goto L_2105A2C;
            }
            Pixelfactor.IP.Engine.Factions.FactionAIBase.OnRequestFriendsToJoinWar(MEM64(aggressorFaction + 0x1A0), x20);
            L_21059D4:
            if (defenderFaction == 0) goto L_2105A2C;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(defenderFaction + 0x1A0);
                goto L_21059EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(defenderFaction + 0x1A0);
            L_21059EC:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_2105A14;
            if (MEM64(defenderFaction + 0x1A0) == 0) {
                x0 = MEM64(defenderFaction + 0x1A0);
                goto L_2105A2C;
            }
            Pixelfactor.IP.Engine.Factions.FactionAIBase.OnRequestFriendsToJoinWar(MEM64(defenderFaction + 0x1A0), x20);
            L_2105A14:
            return x20;
            L_2105A2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2105A30 Offset: 0x2105A30
        public void ApplyWarDeclaration(FactionWarDeclaration factionWarDeclaration)
        {
            Pixelfactor.IP.Engine.Factions.FactionWarDeclarationsController.ApplyWarDeclarationNeutrality(factionWarDeclaration);
            Pixelfactor.IP.Engine.Factions.FactionWarDeclarationsController.ApplyWarDeclarationRelations(this, factionWarDeclaration); // tail call
            return;
        }

        // RVA: 0x2106668 Offset: 0x2106668
        private void ChangeOpinionForPartyAtWar(Faction faction, Faction otherFaction)
        {
            if ((*(0x3B0BC98) & 1) != 0) {
                x1 = faction;
                x19 = otherFaction;
                x2 = otherFaction;
                x20 = faction;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21066A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BC98) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21066A4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_21066B4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_21066B4:
            if (*(0x3B067FB) != 0) goto L_21066D4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21066D4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21066E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21066E8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2106748;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_2106748;
            }
            if (MEM64(t1 + 0x2D0) == 0) {
                x0 = t1;
                goto L_2106748;
            }
            if (MEM64(MEM64(t1 + 0x2D0) + 0x30) == 0) {
                x0 = t1;
                goto L_2106748;
            }
            if (faction == 0) {
                x0 = t1;
                goto L_2106748;
            }
            Pixelfactor.IP.Engine.Factions.Faction.ChangeOpinion(faction, otherFaction, 0); // tail call
            return;
            L_2106748:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2105E50 Offset: 0x2105E50
        private void ApplyWarDeclarationRelations(FactionWarDeclaration factionWarDeclaration)
        {
            if ((*(0x3B0BC99) & 1) != 0) {
                x1 = factionWarDeclaration;
                x19 = factionWarDeclaration;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2105EF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Faction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Faction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            *(0x3B0BC99) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2105EF4:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_2105F0C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_2105F0C:
            if (*(0x3B067FB) != 0) goto L_2105F2C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2105F2C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2105F40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2105F40:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_210641C;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_210641C;
            }
            if (MEM64(t1 + 0x2D0) == 0) {
                x0 = t1;
                goto L_210641C;
            }
            if (factionWarDeclaration == 0) {
                x0 = t1;
                goto L_210641C;
            }
            Pixelfactor.IP.Engine.Factions.FactionWarDeclarationsController.ChangeOpinionForPartyAtWar(t1, MEM64(factionWarDeclaration + 0x20), MEM64(factionWarDeclaration + 0x18));
            Pixelfactor.IP.Engine.Factions.FactionWarDeclarationsController.ChangeOpinionForPartyAtWar(x0, MEM64(factionWarDeclaration + 0x18), MEM64(factionWarDeclaration + 0x20));
            if (MEM64(factionWarDeclaration + 0x30) == 0) {
                x0 = MEM64(factionWarDeclaration + 0x30);
                goto L_210641C;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(factionWarDeclaration + 0x30));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x23 = &slot(typeof(System.IDisposable));
            x24 = MEM64(MEM64(t1 + 0x2D0) + 0x30);
            x25 = &slot(typeof(System.Collections.Generic.IEnumerable<Faction>));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x27 = &slot(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            L_2105FC4:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2105FF4;
            }
            if (x24 == 0) {
                x0 = t3;
                goto L_21063FC;
            }
            if (MEM64(factionWarDeclaration + 0x20) == 0) {
                x0 = MEM64(factionWarDeclaration + 0x20);
                goto L_2106400;
            }
            Pixelfactor.IP.Engine.Factions.Faction.ChangeOpinion(MEM64(factionWarDeclaration + 0x20), local_18, 0);
            goto L_2105FC4;
            L_2105FF4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(factionWarDeclaration + 0x38) == 0) {
                x0 = MEM64(factionWarDeclaration + 0x38);
                goto L_210641C;
            }
            t4 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(factionWarDeclaration + 0x38));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t4;
            L_2106024:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_2106054;
            }
            if (x24 == 0) {
                x0 = t5;
                goto L_2106404;
            }
            if (MEM64(factionWarDeclaration + 0x18) == 0) {
                x0 = MEM64(factionWarDeclaration + 0x18);
                goto L_2106408;
            }
            Pixelfactor.IP.Engine.Factions.Faction.ChangeOpinion(MEM64(factionWarDeclaration + 0x18), local_18, 0);
            goto L_2106024;
            L_2106054:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            t6 = Pixelfactor.IP.Engine.Factions.FactionWarDeclaration.GetDefendersDeclinedToJoin(factionWarDeclaration);
            if (t6 == 0) {
                x0 = t6;
                goto L_210641C;
            }
            if (MEM16(MEM64(t6) + 0x12A) == 0) {
                x1 = MEM64(x25);
                x20 = t6;
                goto L_21060A0;
            }
            x0 = t6;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(t6) + 0xB0) + 8);
            x20 = t6;
            x8 = MEM64(t6);
            x9 = MEM16(MEM64(t6) + 0x12A);
            L_2106088:
            if (MEM64(x10 - 0x8) == x1) goto L_21060B0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2106088;
            }
            L_21060A0:
            il2cpp_helper_0xB00148(x20);
            goto L_21060BC;
            L_21060B0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21060BC:
            t7 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t7 == 0) {
                x0 = t7;
                x20 = t7;
                goto L_2106420;
            }
            x0 = t7;
            x20 = t7;
            x21 = &slot(typeof(System.Collections.IEnumerator));
            x22 = &slot(typeof(System.Collections.Generic.IEnumerator<Faction>));
            L_21060E0:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_2106110;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21060F8:
            if (MEM64(x10 - 0x8) == x1) goto L_2106120;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21060F8;
            }
            L_2106110:
            il2cpp_helper_0xB00148(x20);
            goto L_210612C;
            L_2106120:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_210612C:
            t8 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_21061B4;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_210616C;
            }
            x0 = t8;
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_2106154:
            if (MEM64(x10 - 0x8) == x1) goto L_210617C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2106154;
            }
            L_210616C:
            il2cpp_helper_0xB00148(x20);
            goto L_2106188;
            L_210617C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2106188:
            t9 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x24 == 0) {
                x0 = t9;
                x1 = t9;
                goto L_210640C;
            }
            if (MEM64(factionWarDeclaration + 0x20) == 0) {
                x0 = MEM64(factionWarDeclaration + 0x20);
                x1 = t9;
                goto L_2106410;
            }
            Pixelfactor.IP.Engine.Factions.Faction.ChangeOpinion(MEM64(factionWarDeclaration + 0x20), t9, 0);
            goto L_21060E0;
            L_21061B4:
            if (x20 == 0) {
                x21 = 10;
                x22 = 0;
                goto L_2106218;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x23);
                x21 = 10;
                x22 = 0;
                goto L_21061F0;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x21 = 10;
            x22 = 0;
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21061D8:
            if (MEM64(x10 - 0x8) == x1) goto L_2106200;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21061D8;
            }
            L_21061F0:
            il2cpp_helper_0xB00148(x20);
            goto L_210620C;
            L_2106200:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_210620C:
            t10 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2106218:
            if (x22 != 0) goto L_2106424;
            if (x21 == 10) goto L_2106228;
            if (x21 != 0) goto L_21063E0;
            L_2106228:
            t11 = Pixelfactor.IP.Engine.Factions.FactionWarDeclaration.GetAggressorsDeclinedToJoin(factionWarDeclaration);
            if (t11 == 0) {
                x0 = t11;
                goto L_210641C;
            }
            if (MEM16(MEM64(t11) + 0x12A) == 0) {
                x1 = MEM64(x25);
                x20 = t11;
                goto L_2106268;
            }
            x0 = t11;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(t11) + 0xB0) + 8);
            x20 = t11;
            x8 = MEM64(t11);
            x9 = MEM16(MEM64(t11) + 0x12A);
            L_2106250:
            if (MEM64(x10 - 0x8) == x1) goto L_2106278;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2106250;
            }
            L_2106268:
            il2cpp_helper_0xB00148(x20);
            goto L_2106284;
            L_2106278:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2106284:
            t12 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t12 == 0) {
                x0 = t12;
                x20 = t12;
                goto L_210642C;
            }
            x0 = t12;
            x20 = t12;
            x21 = &slot(typeof(System.Collections.IEnumerator));
            x22 = &slot(typeof(System.Collections.Generic.IEnumerator<Faction>));
            L_21062A8:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_21062D8;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21062C0:
            if (MEM64(x10 - 0x8) == x1) goto L_21062E8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21062C0;
            }
            L_21062D8:
            il2cpp_helper_0xB00148(x20);
            goto L_21062F4;
            L_21062E8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21062F4:
            t13 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t13 & 1) == 0) {
                x0 = t13;
                goto L_210637C;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_2106334;
            }
            x0 = t13;
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_210631C:
            if (MEM64(x10 - 0x8) == x1) goto L_2106344;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_210631C;
            }
            L_2106334:
            il2cpp_helper_0xB00148(x20);
            goto L_2106350;
            L_2106344:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2106350:
            t14 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x24 == 0) {
                x0 = t14;
                x1 = t14;
                goto L_2106414;
            }
            if (MEM64(factionWarDeclaration + 0x18) == 0) {
                x0 = MEM64(factionWarDeclaration + 0x18);
                x1 = t14;
                goto L_2106418;
            }
            Pixelfactor.IP.Engine.Factions.Faction.ChangeOpinion(MEM64(factionWarDeclaration + 0x18), t14, 0);
            goto L_21062A8;
            L_210637C:
            x19 = 0;
            L_2106380:
            if (x20 == 0) goto L_21063DC;
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_21063B4;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_210639C:
            if (MEM64(x10 - 0x8) == x1) goto L_21063C4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_210639C;
            }
            L_21063B4:
            il2cpp_helper_0xB00148(x20);
            goto L_21063D0;
            L_21063C4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21063D0:
            t15 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21063DC:
            if (x19 != 0) goto L_2106430;
            L_21063E0:
            return;
            L_21063FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2106400:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2106404:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2106408:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_210640C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2106410:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2106414:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2106418:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_210641C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2106420:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2106424:
            il2cpp_helper_0xAF5570(x22);
            L_210642C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2106430:
            il2cpp_helper_0xAF5570(x19);
            goto L_2106520;
            L_2106520:
            if (x1 != 1) {
                x21 = x0;
                goto L_2106540;
            }
            t16 = __cxa_begin_catch(x0);
            t17 = __cxa_end_catch(t16);
            x0 = t17;
            x19 = MEM64(t16);
            goto L_2106380;
            L_2106540:
            if (x20 == 0) {
                x19 = 0;
                goto L_21065A0;
            }
            x19 = 0;
            L_2106548:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_2106578;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_2106560:
            if (MEM64(x10 - 0x8) == x1) goto L_2106588;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2106560;
            }
            L_2106578:
            il2cpp_helper_0xB00148(x20);
            goto L_2106594;
            L_2106588:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2106594:
            t18 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21065A0:
            if (x19 == 0) goto L_2106648;
            il2cpp_helper_0xAF5570(x19);
            if (x20 != 0) {
                x21 = x0;
                goto L_2106548;
            }
            x21 = x0;
            goto L_21065A0;
            L_21065EC:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_210661C;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_2106604:
            if (MEM64(x10 - 0x8) == x1) goto L_210662C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2106604;
            }
            L_210661C:
            il2cpp_helper_0xB00148(x20);
            goto L_2106638;
            L_210662C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2106638:
            t19 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2106644:
            if (x22 != 0) goto L_2106650;
            L_2106648:
            _Unwind_Resume(x21);
            L_2106650:
            il2cpp_helper_0xAF5570(x22);
            if (x20 != 0) {
                x21 = x0;
                goto L_21065EC;
            }
            x21 = x0;
            goto L_2106644;
        }

        // RVA: 0x2105A5C Offset: 0x2105A5C
        private static void ApplyWarDeclarationNeutrality(FactionWarDeclaration factionWarDeclaration)
        {
            if ((*(0x3B0BC9A) & 1) != 0) {
                x0 = factionWarDeclaration;
                x19 = factionWarDeclaration;
                goto L_2105AB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            *(0x3B0BC9A) = 1;
            L_2105AB8:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (factionWarDeclaration == 0) goto L_2105D50;
            Pixelfactor.IP.Engine.Factions.FactionWarDeclarationsController.SetAtWarTwoWay(MEM64(factionWarDeclaration + 0x18), MEM64(factionWarDeclaration + 0x20));
            if (MEM64(factionWarDeclaration + 0x30) == 0) {
                x0 = MEM64(factionWarDeclaration + 0x30);
                goto L_2105D50;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(factionWarDeclaration + 0x30));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t1;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            L_2105B10:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2105BCC;
            }
            Pixelfactor.IP.Engine.Factions.FactionWarDeclarationsController.SetAtWarTwoWay(MEM64(factionWarDeclaration + 0x18), 0x3b0b000);
            if (MEM64(factionWarDeclaration + 0x38) == 0) {
                x0 = MEM64(factionWarDeclaration + 0x38);
                goto L_2105D38;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(factionWarDeclaration + 0x38));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t3;
            x20 = 0x3b0b000;
            L_2105B54:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2105B84;
            }
            if (x20 == 0) {
                x0 = t4;
                goto L_2105B9C;
            }
            t5 = Pixelfactor.IP.Engine.Factions.Faction.SetAsHostileTo(x20, local_18, 0, 0);
            x0 = t5;
            goto L_2105B54;
            L_2105B84:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (0 == 0) {
                x21 = 0;
                goto L_2105B10;
            }
            x21 = 0;
            goto L_2105D3C;
            L_2105B9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2105D38;
            L_2105BCC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_2105BD8:
            if (MEM64(factionWarDeclaration + 0x38) == 0) {
                x0 = MEM64(factionWarDeclaration + 0x38);
                goto L_2105D50;
            }
            t6 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(factionWarDeclaration + 0x38));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t6;
            L_2105BFC:
            t7 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_2105CCC;
            }
            Pixelfactor.IP.Engine.Factions.FactionWarDeclarationsController.SetAtWarTwoWay(x20, MEM64(factionWarDeclaration + 0x20));
            if (MEM64(factionWarDeclaration + 0x30) == 0) {
                x0 = MEM64(factionWarDeclaration + 0x30);
                goto L_2105D44;
            }
            t8 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(factionWarDeclaration + 0x30));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t8;
            L_2105C40:
            t9 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_2105C70;
            }
            if (x20 == 0) {
                x0 = t9;
                goto L_2105C98;
            }
            t10 = Pixelfactor.IP.Engine.Factions.Faction.SetAsHostileTo(x20, local_18, 0, 0);
            x0 = t10;
            goto L_2105C40;
            L_2105C70:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (0 != 0) {
                x21 = 0;
                goto L_2105D48;
            }
            if (7 == 7) {
                x21 = 0;
                goto L_2105BFC;
            }
            if (7 == 0) {
                x21 = 0;
                goto L_2105BFC;
            }
            goto L_2105CCC;
            L_2105C98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2105D38;
            L_2105CCC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_2105CD8:
            return;
            L_2105D38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2105D3C:
            il2cpp_helper_0xAF5570(x21);
            L_2105D44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2105D48:
            il2cpp_helper_0xAF5570(x21);
            L_2105D50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2105D88;
            L_2105D88:
            if (x1 != 1) {
                x20 = x0;
                goto L_2105DBC;
            }
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t11) == 0) goto L_2105CD8;
            il2cpp_helper_0xAF5570(MEM64(t11));
            x20 = x0;
            L_2105DBC:
            x19 = 0;
            goto L_2105DC8;
            L_2105DC8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x19 == 0) goto L_2105E3C;
            il2cpp_helper_0xAF5570(x19);
            goto L_2105DEC;
            L_2105DEC:
            if (x1 != 1) {
                x20 = x0;
                goto L_2105E20;
            }
            t13 = __cxa_begin_catch(x0);
            t14 = __cxa_end_catch(t13);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t13) == 0) {
                x21 = MEM64(t13);
                goto L_2105BD8;
            }
            il2cpp_helper_0xAF5570(MEM64(t13));
            x20 = x0;
            L_2105E20:
            x21 = 0;
            goto L_2105E2C;
            L_2105E2C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x21 != 0) goto L_2105E44;
            L_2105E3C:
            _Unwind_Resume(x20);
            L_2105E44:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x210674C Offset: 0x210674C
        public static void SetAtWarTwoWay(Faction f1, Faction f2)
        {
            if (f1 == 0) {
                x0 = f1;
                x1 = f2;
                goto L_2106794;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.SetAsHostileTo(f1, f2, 0, 0);
            if (f2 == 0) {
                x0 = t1;
                goto L_2106794;
            }
            return Pixelfactor.IP.Engine.Factions.Faction.SetAsHostileTo(f2, f1, 0, 0); // tail call
            L_2106794:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2106798 Offset: 0x2106798
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
