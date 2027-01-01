// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.PlayerStats
// TypeDefIndex: 317
// ============================================================================
namespace Pixelfactor.IP.UI.PlayerStats
{
    public class PlayerStatGenerator : StatGeneratorUI<GamePlayer>
    {
        // ---- Methods ----

        // RVA: 0x2156D30 Offset: 0x2156D30
        protected override void refresh()
        {
            if ((*(0x3B0BFC5) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.StatGeneratorUI<GamePlayer>.refresh()));
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_2156E9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.StatGeneratorUI<GamePlayer>.AddStat()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.StatGeneratorUI<GamePlayer>.AddStat()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.StatGeneratorUI<GamePlayer>.refresh()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT("Net worth" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Highest scratchcard win" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Bounty claimed" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Deaths" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Ships mined to death" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0} / {1}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Ships lost" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Current bounty" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Ships owned" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Stations owned" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Stations lost" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Ships claimed" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Sectors discovered" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Scratchcards scratched" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Stations killed" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Ships killed" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Sectors visited" /* string literal */);
            *(0x3B0BFC5) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.StatGeneratorUI<GamePlayer>.refresh()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_2156E9C:
            Pixelfactor.IP.UI.StatGeneratorUI<object>.refresh(this);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(this + 0x20);
                goto L_2156EBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(this + 0x20);
            L_2156EBC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2157510;
            if (MEM64(this + 0x20) == 0) {
                x0 = t1;
                goto L_215752C;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this + 0x20) + 0x30);
                goto L_2156EEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(MEM64(this + 0x20) + 0x30);
            L_2156EEC:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2157510;
            Pixelfactor.IP.UI.PlayerStats.PlayerStatGenerator.AddDateStat(this);
            Pixelfactor.IP.UI.PlayerStats.PlayerStatGenerator.AddCreditsStat(this);
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_215752C;
            }
            t3 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(this + 0x20));
            if (t3 == 0) {
                x0 = t3;
                goto L_215752C;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.GetCachedNetWorth(t3);
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x20 = t4;
                x21 = &slot(methodof(Pixelfactor.IP.UI.StatGeneratorUI<GamePlayer>.AddStat()));
                x22 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
                x24 = &slot("Net worth" /* string literal */);
                goto L_2156F5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x20 = t4;
            x21 = &slot(methodof(Pixelfactor.IP.UI.StatGeneratorUI<GamePlayer>.AddStat()));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x24 = &slot("Net worth" /* string literal */);
            L_2156F5C:
            t5 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCredits(x20, 1);
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, MEM64(x24), t5);
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_215752C;
            }
            t6 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(this + 0x20));
            if (t6 == 0) {
                x0 = t6;
                goto L_215752C;
            }
            if (MEM64(t6 + 0xA0) == 0) {
                x0 = MEM64(t6 + 0xA0);
                goto L_215752C;
            }
            t7 = Pixelfactor.IP.Engine.Factions.FactionIntel.get_DiscoveredScenesCount(MEM64(t6 + 0xA0));
            local_c = t7;
            il2cpp_helper_0xB0EA88(typeof(int));
            if (MEM64(this + 0x20) == 0) goto L_215752C;
            if (MEM64(MEM64(this + 0x20) + 0x30) == 0) goto L_215752C;
            if (MEM64(MEM64(MEM64(this + 0x20) + 0x30) + 0x5A8) == 0) goto L_215752C;
            local_8 = MEM32(MEM64(MEM64(MEM64(this + 0x20) + 0x30) + 0x5A8) + 0x18);
            il2cpp_helper_0xB0EA88(typeof(int));
            t8 = System.String.Format("{0} / {1}" /* string literal */, x0, x0);
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, "Sectors discovered" /* string literal */, t8);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x24 = &slot(typeof(int));
                x25 = &slot("{0} / {1}" /* string literal */);
                x26 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2157044;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x24 = &slot(typeof(int));
            x25 = &slot("{0} / {1}" /* string literal */);
            x26 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2157044:
            if (*(0x3B067FB) != 0) goto L_2157064;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2157064:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_2157078;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_2157078:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_215752C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) goto L_215752C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x18) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x18);
                goto L_215752C;
            }
            t9 = Pixelfactor.IP.Engine.Core.GamePlayerStats.get_SectorsVisitedCount(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x18));
            if (MEM64(this + 0x20) == 0) {
                x0 = t9;
                goto L_215752C;
            }
            if (MEM64(MEM64(this + 0x20) + 0x30) == 0) {
                x0 = t9;
                goto L_215752C;
            }
            if (MEM64(MEM64(MEM64(this + 0x20) + 0x30) + 0x5A8) == 0) {
                x0 = t9;
                goto L_215752C;
            }
            local_4 = (t9 < MEM32(MEM64(MEM64(MEM64(this + 0x20) + 0x30) + 0x5A8) + 0x18) ? t9 : MEM32(MEM64(MEM64(MEM64(this + 0x20) + 0x30) + 0x5A8) + 0x18));
            il2cpp_helper_0xB0EA88(MEM64(x24));
            if (MEM64(this + 0x20) == 0) goto L_215752C;
            if (MEM64(MEM64(this + 0x20) + 0x30) == 0) goto L_215752C;
            if (MEM64(MEM64(MEM64(this + 0x20) + 0x30) + 0x5A8) == 0) goto L_215752C;
            local_0 = MEM32(MEM64(MEM64(MEM64(this + 0x20) + 0x30) + 0x5A8) + 0x18);
            il2cpp_helper_0xB0EA88(MEM64(x24));
            t10 = System.String.Format(MEM64(x25), x0, x0);
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, "Sectors visited" /* string literal */, t10);
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_215752C;
            }
            t11 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(this + 0x20));
            if (t11 == 0) {
                x0 = t11;
                goto L_215752C;
            }
            t12 = Pixelfactor.IP.Engine.Factions.Faction.GetCountOfUnitType(t11, 1);
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, "Ships owned" /* string literal */, methodof(Pixelfactor.IP.UI.StatGeneratorUI<GamePlayer>.AddStat()));
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_215752C;
            }
            t13 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(this + 0x20));
            if (t13 == 0) {
                x0 = t13;
                goto L_215752C;
            }
            t14 = Pixelfactor.IP.Engine.Factions.Faction.GetCountOfUnitType(t13, 2);
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, "Stations owned" /* string literal */, methodof(Pixelfactor.IP.UI.StatGeneratorUI<GamePlayer>.AddStat()));
            if (MEM64(this + 0x20) == 0) goto L_215752C;
            if (MEM64(MEM64(this + 0x20) + 0x30) == 0) goto L_215752C;
            if (MEM64(MEM64(MEM64(this + 0x20) + 0x30) + 0x4B0) == 0) goto L_215752C;
            if (MEM64(MEM64(MEM64(MEM64(this + 0x20) + 0x30) + 0x4B0) + 0x48) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(this + 0x20) + 0x30) + 0x4B0) + 0x48);
                goto L_215752C;
            }
            t15 = Pixelfactor.IP.Engine.Person.GetTotalBounty(MEM64(MEM64(MEM64(MEM64(this + 0x20) + 0x30) + 0x4B0) + 0x48));
            t16 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCredits(t15, 0);
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, "Current bounty" /* string literal */, t16);
            if (MEM64(this + 0x20) == 0) goto L_215752C;
            if (MEM64(MEM64(this + 0x20) + 0x30) == 0) goto L_215752C;
            if (MEM64(MEM64(MEM64(this + 0x20) + 0x30) + 0x4B0) == 0) goto L_215752C;
            if (MEM64(MEM64(MEM64(MEM64(this + 0x20) + 0x30) + 0x4B0) + 0x18) == 0) goto L_215752C;
            t17 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCredits(MEM64(MEM64(MEM64(MEM64(MEM64(this + 0x20) + 0x30) + 0x4B0) + 0x18) + 0x20), 0);
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, "Bounty claimed" /* string literal */, t17);
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_215752C;
            }
            if (MEM64(MEM64(this + 0x20) + 0x48) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_215752C;
            }
            if (MEM32(MEM64(MEM64(this + 0x20) + 0x48) + 0x40) < 1) {
                x0 = MEM64(this + 0x20);
                x24 = &slot(methodof(Pixelfactor.IP.UI.StatGeneratorUI<GamePlayer>.AddStat()));
                goto L_21572B0;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM32(MEM64(MEM64(this + 0x20) + 0x48) + 0x40);
                x24 = &slot(methodof(Pixelfactor.IP.UI.StatGeneratorUI<GamePlayer>.AddStat()));
                x25 = &slot("Deaths" /* string literal */);
                goto L_2157288;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM32(MEM64(MEM64(this + 0x20) + 0x48) + 0x40);
            x24 = &slot(methodof(Pixelfactor.IP.UI.StatGeneratorUI<GamePlayer>.AddStat()));
            x25 = &slot("Deaths" /* string literal */);
            L_2157288:
            t18 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatNumber(x20);
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, MEM64(x25), t18);
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_215752C;
            }
            x0 = MEM64(this + 0x20);
            L_21572B0:
            t19 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(x0);
            if (t19 == 0) {
                x0 = t19;
                goto L_215752C;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(t19 + 0x140);
                goto L_21572D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(t19 + 0x140);
            L_21572D4:
            t20 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t20 & 1) == 0) goto L_2157510;
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_215752C;
            }
            t21 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(this + 0x20));
            if (t21 == 0) {
                x0 = t21;
                goto L_215752C;
            }
            if (MEM64(t21 + 0x140) == 0) {
                x0 = t21;
                goto L_215752C;
            }
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, "Ships claimed" /* string literal */, MEM64(x24));
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_215752C;
            }
            t22 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(this + 0x20));
            if (t22 == 0) {
                x0 = t22;
                goto L_215752C;
            }
            if (MEM64(t22 + 0x140) == 0) {
                x0 = MEM64(t22 + 0x140);
                goto L_215752C;
            }
            t23 = Pixelfactor.IP.Engine.Factions.FactionStats.GetUnitsLostCountByType(MEM64(t22 + 0x140), 1);
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, "Ships lost" /* string literal */, MEM64(x24));
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_215752C;
            }
            t24 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(this + 0x20));
            if (t24 == 0) {
                x0 = t24;
                goto L_215752C;
            }
            if (MEM64(t24 + 0x140) == 0) {
                x0 = MEM64(t24 + 0x140);
                goto L_215752C;
            }
            t25 = Pixelfactor.IP.Engine.Factions.FactionStats.GetUnitsLostCountByType(MEM64(t24 + 0x140), 2);
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, "Stations lost" /* string literal */, MEM64(x24));
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_215752C;
            }
            t26 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(this + 0x20));
            if (t26 == 0) {
                x0 = t26;
                goto L_215752C;
            }
            if (MEM64(t26 + 0x140) == 0) {
                x0 = MEM64(t26 + 0x140);
                goto L_215752C;
            }
            t27 = Pixelfactor.IP.Engine.Factions.FactionStats.GetUnitsKilledCountByType(MEM64(t26 + 0x140), 1);
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, "Ships killed" /* string literal */, MEM64(x24));
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_215752C;
            }
            t28 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(this + 0x20));
            if (t28 == 0) {
                x0 = t28;
                goto L_215752C;
            }
            if (MEM64(t28 + 0x140) == 0) {
                x0 = MEM64(t28 + 0x140);
                goto L_215752C;
            }
            t29 = Pixelfactor.IP.Engine.Factions.FactionStats.GetUnitsKilledCountByType(MEM64(t28 + 0x140), 2);
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, "Stations killed" /* string literal */, MEM64(x24));
            if (MEM64(this + 0x20) == 0) goto L_215752C;
            if (MEM64(MEM64(this + 0x20) + 0x30) == 0) goto L_215752C;
            if (MEM64(MEM64(MEM64(this + 0x20) + 0x30) + 0x4B0) == 0) goto L_215752C;
            if (MEM64(MEM64(MEM64(MEM64(this + 0x20) + 0x30) + 0x4B0) + 0x18) == 0) goto L_215752C;
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, "Ships mined to death" /* string literal */, MEM64(x24));
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_215752C;
            }
            t30 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(this + 0x20));
            if (t30 == 0) {
                x0 = t30;
                goto L_215752C;
            }
            if (MEM64(t30 + 0x140) == 0) {
                x0 = t30;
                goto L_215752C;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM32(MEM64(t30 + 0x140) + 0x2C);
                x22 = &slot("Scratchcards scratched" /* string literal */);
                goto L_21574AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM32(MEM64(t30 + 0x140) + 0x2C);
            x22 = &slot("Scratchcards scratched" /* string literal */);
            L_21574AC:
            t31 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatNumber(x20);
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, MEM64(x22), t31);
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_215752C;
            }
            t32 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(this + 0x20));
            if (t32 == 0) {
                x0 = t32;
                goto L_215752C;
            }
            if (MEM64(t32 + 0x140) == 0) {
                x0 = t32;
                goto L_215752C;
            }
            t33 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatNumber(MEM32(MEM64(t32 + 0x140) + 0x28));
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, "Highest scratchcard win" /* string literal */, t33);
            L_2157510:
            return;
            L_215752C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2157644 Offset: 0x2157644
        private void AddCreditsStat()
        {
            if ((*(0x3B0BFC6) & 1) != 0) {
                x19 = this;
                goto L_21576A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.StatGeneratorUI<GamePlayer>.AddStat()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT("Credits" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0} ({1})" /* string literal */);
            *(0x3B0BFC6) = 1;
            L_21576A4:
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_215777C;
            }
            t1 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(this + 0x20));
            if (MEM32(typeof(Pixelfactor.IP.Engine.FactionExtensions) + 0xE0) != 0) {
                x20 = t1;
                goto L_21576D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            x20 = t1;
            L_21576D4:
            t2 = Pixelfactor.IP.Engine.FactionExtensions.GetWealthLevelDescription(x20);
            if (MEM64(this + 0x20) == 0) {
                x0 = t2;
                goto L_215777C;
            }
            t3 = Pixelfactor.IP.Engine.GamePlayer.get_Credits(MEM64(this + 0x20));
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x20 = t2;
                x21 = t3;
                goto L_2157718;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x20 = t2;
            x21 = t3;
            L_2157718:
            t4 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCredits(x21, 1);
            if (x20 == 0) {
                x22 = &slot("Credits" /* string literal */);
                x23 = &slot(methodof(Pixelfactor.IP.UI.StatGeneratorUI<GamePlayer>.AddStat()));
                goto L_2157760;
            }
            t5 = System.String.Format("{0} ({1})" /* string literal */, t4, x20);
            x22 = &slot("Credits" /* string literal */);
            x23 = &slot(methodof(Pixelfactor.IP.UI.StatGeneratorUI<GamePlayer>.AddStat()));
            L_2157760:
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, MEM64(x22), t5); // tail call
            return;
            L_215777C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2157530 Offset: 0x2157530
        private void AddDateStat()
        {
            if ((*(0x3B0BFC7) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2157588;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.StatGeneratorUI<GamePlayer>.AddStat()));
            IL2CPP_RUNTIME_CLASS_INIT("Date" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0} (Day {1})" /* string literal */);
            *(0x3B0BFC7) = 1;
            L_2157588:
            if (MEM64(this + 0x20) == 0) goto L_2157640;
            if (MEM64(MEM64(this + 0x20) + 0x30) == 0) goto L_2157640;
            if (MEM64(MEM64(MEM64(this + 0x20) + 0x30) + 0x718) == 0) {
                x0 = MEM64(MEM64(MEM64(this + 0x20) + 0x30) + 0x718);
                goto L_2157640;
            }
            t1 = Pixelfactor.IP.Engine.DateAndTimeUtils.get_FormattedGameWorldDate(MEM64(MEM64(MEM64(this + 0x20) + 0x30) + 0x718));
            if (MEM64(this + 0x20) == 0) {
                x0 = t1;
                goto L_2157640;
            }
            if (MEM64(MEM64(this + 0x20) + 0x30) == 0) {
                x0 = t1;
                goto L_2157640;
            }
            if (MEM64(MEM64(MEM64(this + 0x20) + 0x30) + 0x718) == 0) {
                x0 = MEM64(MEM64(MEM64(this + 0x20) + 0x30) + 0x718);
                goto L_2157640;
            }
            t2 = Pixelfactor.IP.Engine.DateAndTimeUtils.GetGameWorldDay(MEM64(MEM64(MEM64(this + 0x20) + 0x30) + 0x718));
            local_c = t2;
            il2cpp_helper_0xB0EA88(typeof(int));
            t3 = System.String.Format("{0} (Day {1})" /* string literal */, t1, x0);
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, "Date" /* string literal */, t3);
            return;
            L_2157640:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2157780 Offset: 0x2157780
        public void .ctor()
        {
            if ((*(0x3B0BFC8) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.StatGeneratorUI<GamePlayer>..ctor()));
                goto L_21577B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.StatGeneratorUI<GamePlayer>..ctor()));
            *(0x3B0BFC8) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.StatGeneratorUI<GamePlayer>..ctor()));
            L_21577B4:
            Pixelfactor.IP.UI.StatGeneratorUI<object>.ctor(this); // tail call
            return;
        }
    }
}
