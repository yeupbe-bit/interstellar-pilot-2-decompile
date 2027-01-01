// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 1990
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public static class FactionPeaceController
    {
        // ---- Methods ----

        // RVA: 0x20FD9A0 Offset: 0x20FD9A0
        private static float GetOpinionChangeOnMakePeace(Faction faction)
        {
            if ((*(0x3B0BC51) & 1) != 0) {
                x19 = faction;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20FD9D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BC51) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20FD9D8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20FD9E8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20FD9E8:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_20FDA08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_20FDA08:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20FDA1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20FDA1C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20FDACC;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_20FDACC;
            }
            if (MEM64(t1 + 0x2D0) == 0) {
                x0 = t1;
                goto L_20FDACC;
            }
            if (MEM8(x21 + 0x7FB) != 0) {
                f8 = MEM32(MEM64(t1 + 0x2D0) + 0x9C);
                goto L_20FDA5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            f8 = MEM32(MEM64(t1 + 0x2D0) + 0x9C);
            L_20FDA5C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20FDA70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20FDA70:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20FDACC;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t2 == 0) {
                x0 = t2;
                goto L_20FDACC;
            }
            if (MEM64(t2 + 0x2D0) == 0) {
                x0 = t2;
                goto L_20FDACC;
            }
            if (faction == 0) {
                x0 = t2;
                goto L_20FDACC;
            }
            return t2;
            L_20FDACC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20FDAD0 Offset: 0x20FDAD0
        public static void EnforcePeace(FactionAIBase factionAI, FactionAttitude attitude)
        {
            if ((*(0x3B0BC52) & 1) != 0) {
                x0 = factionAI;
                x1 = attitude;
                x19 = factionAI;
                x21 = attitude;
                goto L_20FDB10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Person>.get_Count()));
            *(0x3B0BC52) = 1;
            L_20FDB10:
            if (attitude == 0) goto L_20FDCB4;
            if (factionAI == 0) goto L_20FDCB4;
            if (MEM64(factionAI + 0xA8) == 0) {
                x0 = MEM64(factionAI + 0xA8);
                goto L_20FDCB4;
            }
            Pixelfactor.IP.Engine.Factions.Faction.SetAsNeutralWith(MEM64(factionAI + 0xA8), MEM64(attitude + 0x28));
            if (MEM64(attitude + 0x28) == 0) goto L_20FDCB4;
            Pixelfactor.IP.Engine.Factions.Faction.SetAsNeutralWith(MEM64(attitude + 0x28), MEM64(factionAI + 0xA8));
            if (MEM64(factionAI + 0xA8) == 0) {
                x0 = MEM64(factionAI + 0xA8);
                goto L_20FDCB4;
            }
            Pixelfactor.IP.Engine.Factions.Faction.RemoveRecentDamageFrom(MEM64(factionAI + 0xA8), MEM64(attitude + 0x28));
            Pixelfactor.IP.Engine.Factions.Faction.RemoveRecentDamageFrom(MEM64(attitude + 0x28), MEM64(factionAI + 0xA8));
            t1 = Pixelfactor.IP.Engine.Factions.FactionPeaceController.GetOpinionChangeOnMakePeace(MEM64(factionAI + 0xA8));
            Pixelfactor.IP.Engine.Factions.FactionAttitude.SetOpinionAndRecordTimeOfChange(attitude, 0, 0);
            t2 = Pixelfactor.IP.Engine.Factions.Faction.GetOrCreateAttitude(MEM64(attitude + 0x28), MEM64(factionAI + 0xA8));
            if (t2 == 0) {
                x0 = t2;
                goto L_20FDCB4;
            }
            t3 = Pixelfactor.IP.Engine.Factions.FactionPeaceController.GetOpinionChangeOnMakePeace(MEM64(attitude + 0x28));
            Pixelfactor.IP.Engine.Factions.FactionAttitude.SetOpinionAndRecordTimeOfChange(t2, 0, 0);
            if (MEM64(factionAI + 0xA8) == 0) goto L_20FDCB4;
            if (MEM64(MEM64(factionAI + 0xA8) + 0x208) == 0) goto L_20FDCB4;
            if (MEM32(MEM64(MEM64(factionAI + 0xA8) + 0x208) + 0x20) < 1) goto L_20FDCA4;
            if (MEM64(MEM64(attitude + 0x28) + 0x208) == 0) goto L_20FDCB4;
            if (MEM32(MEM64(MEM64(attitude + 0x28) + 0x208) + 0x20) < 1) goto L_20FDCA4;
            t4 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(MEM64(attitude + 0x28));
            if ((t4 & 1) != 0) goto L_20FDCA4;
            t5 = Pixelfactor.IP.Engine.Factions.FactionPeaceController.ShouldShowPlayerNotificationForNpcPeace(MEM64(factionAI + 0xA8), MEM64(attitude + 0x28));
            if ((t5 & 1) == 0) goto L_20FDCA4;
            t6 = Pixelfactor.IP.Engine.Factions.FactionPeaceController.GenerateForPeaceDeclaredBetweenNpcs(MEM64(factionAI + 0xA8), MEM64(attitude + 0x28));
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = t6;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20FDC3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = t6;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20FDC3C:
            if (*(0x3B067FB) != 0) goto L_20FDC5C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20FDC5C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20FDC70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20FDC70:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20FDCB4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
                goto L_20FDCB4;
            }
            Pixelfactor.IP.Engine.GamePlayer.AddMessage(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0), x19, 1, 0); // tail call
            return;
            L_20FDCA4:
            return;
            L_20FDCB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20FDE84 Offset: 0x20FDE84
        public static PlayerActiveMessage GenerateForPeaceDeclaredBetweenNpcs(Faction faction1, Faction faction2)
        {
            if ((*(0x3B0BC53) & 1) != 0) {
                x1 = faction2;
                x19 = faction2;
                x20 = faction1;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
                goto L_20FDEF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            IL2CPP_RUNTIME_CLASS_INIT("Peace between " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" and " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("#player#" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Computer" /* string literal */);
            *(0x3B0BC53) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            L_20FDEF0:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_20FDFD0;
            Pixelfactor.IP.Engine.PlayerActiveMessage.ctor(x0);
            MEM64(x0 + 0x20) = "Computer" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), "Computer" /* string literal */);
            MEM64(x0 + 0x90) = "#player#" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x90), "#player#" /* string literal */);
            t1 = Pixelfactor.IP.Engine.Factions.FactionPeaceController.GenerateMessageTextForPeaceDeclaredBetweenNpcs(faction1, faction2);
            MEM64(x0 + 0x30) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), t1);
            if (faction1 == 0) goto L_20FDFD0;
            t2 = Pixelfactor.IP.Engine.Factions.Faction.GetLongNameElseShort(faction1);
            if (faction2 == 0) {
                x0 = t2;
                goto L_20FDFD0;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.GetLongNameElseShort(faction2);
            t4 = System.String.Concat("Peace between " /* string literal */, t2, " and " /* string literal */, t3);
            MEM64(x0 + 0x60) = t4;
            IL2CPP_WRITE_BARRIER((x0 + 0x60), t4);
            MEM8(x0 + 0x10) = 1;
            return x0;
            L_20FDFD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20FDCB8 Offset: 0x20FDCB8
        public static bool ShouldShowPlayerNotificationForNpcPeace(Faction faction1, Faction faction2)
        {
            if ((*(0x3B0BC54) & 1) != 0) {
                x0 = faction1;
                x1 = faction2;
                x19 = faction2;
                x20 = faction1;
                goto L_20FDCF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            *(0x3B0BC54) = 1;
            L_20FDCF8:
            if (faction1 == 0) goto L_20FDE80;
            t1 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancer(faction1);
            if ((t1 & 1) != 0) goto L_20FDE6C;
            if (faction2 == 0) {
                x0 = t1;
                goto L_20FDE80;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancer(faction2);
            if ((t2 & 1) != 0) goto L_20FDE6C;
            t3 = Pixelfactor.IP.Engine.Factions.Faction.get_IsAIFactionType(faction1);
            if ((t3 & 1) == 0) goto L_20FDE6C;
            t4 = Pixelfactor.IP.Engine.Factions.Faction.get_IsAIFactionType(faction2);
            if ((t4 & 1) == 0) goto L_20FDE6C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.FactionExtensions) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.FactionExtensions));
                goto L_20FDD58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            L_20FDD58:
            t5 = Pixelfactor.IP.Engine.FactionExtensions.IsBanditOrOutlaw(faction1);
            if ((t5 & 1) != 0) goto L_20FDE6C;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20FDD78;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20FDD78:
            t6 = Pixelfactor.IP.Engine.FactionExtensions.IsBanditOrOutlaw(faction2);
            if ((t6 & 1) != 0) goto L_20FDE6C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20FDDA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20FDDA0:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_20FDDC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_20FDDC0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20FDDD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20FDDD4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20FDE80;
            }
            t7 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t7 == 0) {
                x0 = t7;
                goto L_20FDE80;
            }
            t8 = Pixelfactor.IP.Engine.Factions.Faction.HasAttitudeToFaction(t7, faction1);
            if ((t8 & 1) == 0) goto L_20FDE6C;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20FDE0C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20FDE0C:
            if (MEM8(x22 + 0x7FB) != 0) goto L_20FDE28;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_20FDE28:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20FDE3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20FDE3C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20FDE80;
            }
            t9 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t9 == 0) {
                x0 = t9;
                goto L_20FDE80;
            }
            return Pixelfactor.IP.Engine.Factions.Faction.HasAttitudeToFaction(t9, faction2); // tail call
            L_20FDE6C:
            return 0;
            L_20FDE80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20FDFD4 Offset: 0x20FDFD4
        private static string GenerateMessageTextForPeaceDeclaredBetweenNpcs(Faction faction1, Faction faction2)
        {
            if ((*(0x3B0BC55) & 1) != 0) {
                x1 = faction2;
                x20 = &slot(typeof(System.Text.StringBuilder));
                x21 = faction2;
                x22 = faction1;
                goto L_20FE040;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Text.StringBuilder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string[]));
            IL2CPP_RUNTIME_CLASS_INIT(". All hostilities between the parties have ceased." /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Peace treaty has been signed by " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" and " /* string literal */);
            *(0x3B0BC55) = 1;
            x20 = &slot(typeof(System.Text.StringBuilder));
            L_20FE040:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_20FE238;
            System.Text.StringBuilder.ctor(x0);
            il2cpp_helper_0xB0E9F0(typeof(string[]));
            if (x0 == 0) goto L_20FE238;
            if ("Peace treaty has been signed by " /* string literal */ == 0) {
                x1 = "Peace treaty has been signed by " /* string literal */;
                x19 = x0;
                x20 = x0;
                goto L_20FE0A8;
            }
            il2cpp_helper_0xB0EA84("Peace treaty has been signed by " /* string literal */);
            if (x0 == 0) goto L_20FE23C;
            x1 = "Peace treaty has been signed by " /* string literal */;
            x19 = x0;
            x20 = x0;
            x8 = "Peace treaty has been signed by " /* string literal */;
            goto L_20FE0AC;
            L_20FE0A8:
            x8 = 0;
            L_20FE0AC:
            if (MEM32(x20 + 0x18) == 0) goto L_20FE234;
            MEM64(x20 + 0x20) = x8;
            IL2CPP_WRITE_BARRIER((x20 + 0x20), x1);
            if (faction1 == 0) goto L_20FE238;
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetLongNameElseShort(faction1);
            if (t1 == 0) {
                x0 = t1;
                x22 = t1;
                goto L_20FE0EC;
            }
            il2cpp_helper_0xB0EA84(t1);
            if (x0 == 0) goto L_20FE23C;
            x22 = t1;
            L_20FE0EC:
            if (MEM32(x20 + 0x18) <= 1) goto L_20FE234;
            MEM64(x20 + 0x28) = x22;
            IL2CPP_WRITE_BARRIER((x20 + 0x28), x22);
            if (" and " /* string literal */ == 0) {
                x1 = " and " /* string literal */;
                goto L_20FE13C;
            }
            il2cpp_helper_0xB0EA84(" and " /* string literal */);
            if (x0 == 0) goto L_20FE23C;
            x1 = " and " /* string literal */;
            x8 = " and " /* string literal */;
            goto L_20FE140;
            L_20FE13C:
            x8 = 0;
            L_20FE140:
            if (MEM32(x20 + 0x18) <= 2) goto L_20FE234;
            MEM64(x20 + 0x30) = x8;
            IL2CPP_WRITE_BARRIER((x20 + 0x30), x1);
            if (faction2 == 0) goto L_20FE238;
            t2 = Pixelfactor.IP.Engine.Factions.Faction.GetLongNameElseShort(faction2);
            if (t2 == 0) {
                x0 = t2;
                x21 = t2;
                goto L_20FE184;
            }
            il2cpp_helper_0xB0EA84(t2);
            if (x0 == 0) goto L_20FE23C;
            x21 = t2;
            L_20FE184:
            if (MEM32(x20 + 0x18) <= 3) goto L_20FE234;
            MEM64(x20 + 0x38) = x21;
            IL2CPP_WRITE_BARRIER((x20 + 0x38), x21);
            if (". All hostilities between the parties have ceased." /* string literal */ == 0) {
                x1 = ". All hostilities between the parties have ceased." /* string literal */;
                goto L_20FE1D4;
            }
            il2cpp_helper_0xB0EA84(". All hostilities between the parties have ceased." /* string literal */);
            if (x0 == 0) goto L_20FE23C;
            x1 = ". All hostilities between the parties have ceased." /* string literal */;
            x8 = ". All hostilities between the parties have ceased." /* string literal */;
            goto L_20FE1D8;
            L_20FE1D4:
            x8 = 0;
            L_20FE1D8:
            if (MEM32(x20 + 0x18) <= 4) goto L_20FE234;
            MEM64(x20 + 0x40) = x8;
            IL2CPP_WRITE_BARRIER((x20 + 0x40), x1);
            t3 = System.String.Concat(x20);
            System.Text.StringBuilder.AppendLine(x19, t3);
            System.Text.StringBuilder.AppendLine(x19);
            goto MEM64(MEM64(x19) + 0x168); // indirect jump / switch
            L_20FE234:
            il2cpp_helper_0xB0EBC8(x0);
            L_20FE238:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20FE23C:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
        }
    }
}
