// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP
// TypeDefIndex: 61
// ============================================================================
namespace Pixelfactor.IP
{
    public static class UnitNamer
    {
        // ---- Fields ----
        private static StringBuilder stringBuilder; // 0x0

        // ---- Methods ----

        // RVA: 0x1D70ED4 Offset: 0x1D70ED4
        public static string GetPilotNameShipAndFleet(Person person)
        {
            if ((*(0x3B09D0F) & 1) != 0) {
                x0 = person;
                x19 = person;
                goto L_1D70F00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UnitNamer));
            *(0x3B09D0F) = 1;
            L_1D70F00:
            if (person == 0) goto L_1D70F4C;
            t1 = Pixelfactor.IP.Engine.PersonExtensions.GetFleet(person);
            if (MEM32(typeof(Pixelfactor.IP.UnitNamer) + 0xE0) != 0) {
                x20 = MEM64(person + 0x68);
                x21 = t1;
                goto L_1D70F34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UnitNamer));
            x20 = MEM64(person + 0x68);
            x21 = t1;
            L_1D70F34:
            return Pixelfactor.IP.UnitNamer.GetPilotNameShipAndFleet(person, x20, x21); // tail call
            L_1D70F4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D70F50 Offset: 0x1D70F50
        public static string GetPilotNameShipAndFleet(Person person, Unit currentUnit, Fleet currentFleet)
        {
            if ((*(0x3B09D10) & 1) != 0) {
                x1 = currentUnit;
                x2 = currentFleet;
                x21 = person;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1D70FC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UnitNamer));
            IL2CPP_RUNTIME_CLASS_INIT(" in " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(", " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" ({0})" /* string literal */);
            *(0x3B09D10) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1D70FC0:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1D70FD0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1D70FD0:
            t1 = UnityEngine.Object.op_Equality(person, 0);
            if ((t1 & 1) == 0) goto L_1D70FF8;
            return 0;
            L_1D70FF8:
            il2cpp_helper_0x1D7D5FC(0); // tail call
            return x0;
        }

        // RVA: 0x1D711E4 Offset: 0x1D711E4
        public static string GetPilotNameShipAndFaction(Person person, Unit currentUnit, Faction currentFaction)
        {
            if ((*(0x3B09D11) & 1) != 0) {
                x1 = currentUnit;
                x19 = currentFaction;
                x2 = currentFaction;
                x20 = currentUnit;
                x21 = person;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1D71254;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UnitNamer));
            IL2CPP_RUNTIME_CLASS_INIT(" in " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(", " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" ({0})" /* string literal */);
            *(0x3B09D11) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1D71254:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1D71264;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1D71264:
            t1 = UnityEngine.Object.op_Equality(person, 0);
            if ((t1 & 1) == 0) goto L_1D7128C;
            return 0;
            L_1D7128C:
            if (MEM32(typeof(Pixelfactor.IP.UnitNamer) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UnitNamer);
                x22 = &slot(typeof(Pixelfactor.IP.UnitNamer));
                goto L_1D712A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UnitNamer));
            x0 = typeof(Pixelfactor.IP.UnitNamer);
            x22 = &slot(typeof(Pixelfactor.IP.UnitNamer));
            L_1D712A8:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_1D71474;
            }
            System.Text.StringBuilder.set_Length(MEM64(MEM64(x0 + 0xB8)), 0);
            if (person == 0) goto L_1D71474;
            t2 = Pixelfactor.IP.Engine.Person.GetNameAndRank(person, 1, 1);
            t3 = System.String.IsNullOrWhiteSpace(t2);
            if ((t3 & 1) == 0) {
                x21 = t2;
                goto L_1D712F4;
            }
            x21 = &slot(", " /* string literal */);
            goto L_1D71328;
            L_1D712F4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1D71308;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1D71308:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_1D71474;
            }
            System.Text.StringBuilder.Append(MEM64(MEM64(x0 + 0xB8)), x21);
            x21 = &slot(" in " /* string literal */);
            L_1D71328:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1D71338;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1D71338:
            t4 = UnityEngine.Object.op_Inequality(currentUnit, 0);
            if ((t4 & 1) == 0) goto L_1D713BC;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1D71360;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1D71360:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_1D71474;
            }
            System.Text.StringBuilder.Append(MEM64(MEM64(x0 + 0xB8)), MEM64(x21));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1D7138C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1D7138C:
            if (currentUnit == 0) goto L_1D71474;
            t5 = Pixelfactor.IP.Engine.Unit.GetClassAndSeriesName(currentUnit, 0);
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = t5;
                goto L_1D71474;
            }
            System.Text.StringBuilder.Append(MEM64(MEM64(x0 + 0xB8)), t5);
            L_1D713BC:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1D713CC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1D713CC:
            t6 = UnityEngine.Object.op_Inequality(currentFaction, 0);
            if ((t6 & 1) == 0) goto L_1D7143C;
            if (currentFaction == 0) {
                x0 = t6;
                goto L_1D71474;
            }
            t7 = Pixelfactor.IP.Engine.Factions.Faction.GetFriendlyName(currentFaction, 1);
            t8 = System.String.IsNullOrWhiteSpace(t7);
            if ((t8 & 1) != 0) goto L_1D7143C;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                x19 = t7;
                goto L_1D71418;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            x19 = t7;
            L_1D71418:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_1D71474;
            }
            System.Text.StringBuilder.AppendFormat(MEM64(MEM64(x0 + 0xB8)), " ({0})" /* string literal */, x19);
            L_1D7143C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1D71450;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1D71450:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_1D71474;
            }
            goto MEM64(MEM64(MEM64(MEM64(x0 + 0xB8))) + 0x168); // indirect jump / switch
            L_1D71474:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D71478 Offset: 0x1D71478
        public static string GetDesignation(Unit unit, bool shortName = False)
        {
            if ((*(0x3B09D12) & 1) != 0) {
                x0 = unit;
                x1 = shortName;
                x19 = shortName;
                x20 = unit;
                goto L_1D714F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UnitNamer));
            IL2CPP_RUNTIME_CLASS_INIT("\"" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Abandoned " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" \"" /* string literal */);
            *(0x3B09D12) = 1;
            L_1D714F4:
            if (unit == 0) goto L_1D7178C;
            t1 = System.String.IsNullOrEmpty(MEM64(unit + 0xE8));
            if ((t1 & 1) == 0) {
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1D71540;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t2 != 1) {
                x0 = 0;
                goto L_1D7177C;
            }
            if (MEM64(unit + 0xE0) == 0) {
                x0 = 0;
                goto L_1D7178C;
            }
            if (MEM32(MEM64(unit + 0xE0) + 0xA0) == 0) {
                x0 = 0;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1D715D8;
            }
            x0 = 0;
            goto L_1D7177C;
            L_1D71540:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(unit + 0xA8);
                goto L_1D71554;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(unit + 0xA8);
            L_1D71554:
            t3 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t3 & 1) == 0) goto L_1D71574;
            x8 = &slot("Abandoned " /* string literal */);
            goto L_1D71584;
            L_1D71574:
            x8 = MEM64(typeof(string) + 0xB8);
            L_1D71584:
            if ((shortName & 1) == 0) {
                x21 = MEM64(x8);
                x22 = &slot("\"" /* string literal */);
                x23 = &slot(" \"" /* string literal */);
                goto L_1D715AC;
            }
            t4 = System.String.IsNullOrEmpty(MEM64(unit + 0xF0));
            if ((t4 & 1) == 0) {
                x21 = MEM64(x8);
                x22 = &slot("\"" /* string literal */);
                x23 = &slot(" \"" /* string literal */);
                goto L_1D715B4;
            }
            x21 = MEM64(x8);
            x22 = &slot("\"" /* string literal */);
            x23 = &slot(" \"" /* string literal */);
            L_1D715AC:
            goto L_1D715B8;
            L_1D715B4:
            L_1D715B8:
            return System.String.Concat(x21, MEM64(x23), MEM64(unit + 0xF0), MEM64(x22)); // tail call
            L_1D715D8:
            if (MEM64(unit + 0x88) == 0) goto L_1D7178C;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(MEM64(unit + 0x88) + 0x140);
                goto L_1D715F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(MEM64(unit + 0x88) + 0x140);
            L_1D715F4:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) {
                x0 = 0;
                goto L_1D7177C;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(unit + 0xA8);
                goto L_1D71624;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(unit + 0xA8);
            L_1D71624:
            t6 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t6 & 1) == 0) {
                x0 = 0;
                goto L_1D7177C;
            }
            if (MEM64(unit + 0xA8) == 0) {
                x0 = 0;
                goto L_1D7178C;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(MEM64(unit + 0xA8) + 0x1A0);
                goto L_1D7165C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(MEM64(unit + 0xA8) + 0x1A0);
            L_1D7165C:
            t7 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t7 & 1) == 0) {
                x0 = 0;
                goto L_1D7177C;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_1D71690;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1D71690:
            t8 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(unit);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t8;
                goto L_1D716B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t8;
            L_1D716B4:
            t9 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_1D71714;
            }
            if (x21 == 0) {
                x0 = t9;
                goto L_1D7178C;
            }
            t10 = System.String.IsNullOrWhiteSpace(MEM64(x21 + 0x88));
            if ((t10 & 1) == 0) goto L_1D7176C;
            if (MEM32(x21 + 0x40) == 0) {
                x0 = t10;
                goto L_1D71714;
            }
            if (MEM32(typeof(Pixelfactor.IP.UnitNamer) + 0xE0) != 0) {
                x21 = MEM32(x21 + 0x40);
                x22 = MEM64(unit + 0xA8);
                goto L_1D71700;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UnitNamer));
            x21 = MEM32(x21 + 0x40);
            x22 = MEM64(unit + 0xA8);
            L_1D71700:
            t11 = Pixelfactor.IP.UnitNamer.GetDesignationFromFleetStrategy(x22, x21, (shortName & 1));
            if (t11 != 0) {
                x0 = t11;
                goto L_1D7177C;
            }
            x0 = t11;
            L_1D71714:
            if (MEM64(unit + 0xA8) == 0) goto L_1D7178C;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(MEM64(unit + 0xA8) + 0x68);
                goto L_1D71730;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(MEM64(unit + 0xA8) + 0x68);
            L_1D71730:
            t12 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t12 & 1) == 0) {
                x0 = 0;
                goto L_1D7177C;
            }
            if ((shortName & 1) == 0) {
                x0 = 0;
                goto L_1D71774;
            }
            if (x20 == 0) {
                x0 = 0;
                goto L_1D7178C;
            }
            t13 = System.String.IsNullOrEmpty(MEM64(x20 + 0x58));
            if ((t13 & 1) != 0) goto L_1D71778;
            x0 = MEM64(x20 + 0x58);
            goto L_1D7177C;
            L_1D7176C:
            x0 = MEM64(x21 + 0x88);
            goto L_1D7177C;
            L_1D71774:
            if (x20 == 0) goto L_1D7178C;
            L_1D71778:
            x0 = MEM64(x20 + 0x48);
            L_1D7177C:
            return x0;
            L_1D7178C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D71790 Offset: 0x1D71790
        private static string GetDesignationFromFleetStrategy(Faction faction, FactionStrategy fleetStrategy, bool shortName)
        {
            if ((*(0x3B09D13) & 1) != 0) {
                x19 = fleetStrategy;
                x20 = shortName;
                goto L_1D71840;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Equipment Dealer" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Eq. Dealer" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Scavenger" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Explorer" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Trader" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Transport" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Hunter" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Scout" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Miner" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Bounty Hunter" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Escort" /* string literal */);
            *(0x3B09D13) = 1;
            L_1D71840:
            if (fleetStrategy > 0x20) {
                x8 = &slot("Explorer" /* string literal */);
                goto L_1D71894;
            }
            if (fleetStrategy > 8) goto L_1D718B4;
            if ((fleetStrategy - 1) > 3) goto L_1D71944;
            goto (0x1d71880 + MEM8(0x2b41890[(fleetStrategy - 1)])); // indirect jump / switch
            L_1D71894:
            if (fleetStrategy > 0x80) goto L_1D718D4;
            if (fleetStrategy != 0x40) goto L_1D718EC;
            if ((shortName & 1) == 0) goto L_1D71910;
            x8 = &slot("Eq. Dealer" /* string literal */);
            goto L_1D71964;
            L_1D718B4:
            if (fleetStrategy == 0x10) goto L_1D718FC;
            if (fleetStrategy != 0x20) goto L_1D71908;
            if ((shortName & 1) == 0) goto L_1D7195C;
            x8 = &slot("Hunter" /* string literal */);
            goto L_1D71964;
            L_1D718D4:
            if (fleetStrategy == 0x100) goto L_1D71964;
            x8 = &slot("Escort" /* string literal */);
            goto L_1D71950;
            L_1D718EC:
            x8 = &slot("Transport" /* string literal */);
            goto L_1D71950;
            L_1D718FC:
            x8 = &slot("Miner" /* string literal */);
            goto L_1D71964;
            L_1D71908:
            x0 = 0;
            goto L_1D71968;
            L_1D71910:
            x8 = &slot("Equipment Dealer" /* string literal */);
            goto L_1D71964;
            L_1D71944:
            x8 = &slot("Scavenger" /* string literal */);
            L_1D71950:
            x0 = (fleetStrategy == 8 ? MEM64(x8) : 0);
            goto L_1D71968;
            L_1D7195C:
            x8 = &slot("Bounty Hunter" /* string literal */);
            L_1D71964:
            x0 = MEM64(x8);
            L_1D71968:
            return x0;
        }

        // RVA: 0x1D7197C Offset: 0x1D7197C
        public static string GetNameWithFactionAndFleet(Faction ourFaction, Unit unit, bool usePilotNamesAsDesignations, bool preferShortUnitName, bool preferShortFactionName, out bool showingShipNameInLabel)
        {
            if ((*(0x3B09D14) & 1) != 0) {
                x0 = ourFaction;
                x1 = unit;
                x19 = preferShortFactionName;
                x2 = usePilotNamesAsDesignations;
                x20 = showingShipNameInLabel;
                x21 = unit;
                x22 = preferShortUnitName;
                x23 = usePilotNamesAsDesignations;
                x24 = ourFaction;
                x3 = preferShortUnitName;
                x4 = preferShortFactionName;
                x5 = showingShipNameInLabel;
                goto L_1D719E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UnitNamer));
            IL2CPP_RUNTIME_CLASS_INIT(" ({0})" /* string literal */);
            *(0x3B09D14) = 1;
            L_1D719E0:
            if (unit == 0) goto L_1D71B34;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x25 = MEM64(unit + 0xA8);
                goto L_1D71A00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x25 = MEM64(unit + 0xA8);
            L_1D71A00:
            t1 = UnityEngine.Object.op_Inequality(x25, 0);
            if ((t1 & 1) == 0) goto L_1D71A28;
            if (x25 == 0) {
                x0 = t1;
                goto L_1D71B34;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(x25);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1D71B04;
            }
            L_1D71A28:
            t3 = Pixelfactor.IP.Engine.Unit.GetClassAndSeriesName(unit, 0);
            if (t3 == 0) {
                x0 = t3;
                goto L_1D71B34;
            }
            x22 = ((MEM32(t3 + 0x10) > 0x10 ? 1 : 0) & preferShortUnitName);
            x26 = 0;
            L_1D71A50:
            if (MEM32(typeof(Pixelfactor.IP.UnitNamer) + 0xE0) != 0) goto L_1D71A68;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UnitNamer));
            L_1D71A68:
            t4 = Pixelfactor.IP.UnitNamer.GetName(ourFaction, unit, (usePilotNamesAsDesignations & 1), (x22 & 1), showingShipNameInLabel);
            if (x26 == 0) {
                x20 = t4;
                goto L_1D71AA8;
            }
            if (x25 == 0) {
                x0 = t4;
                goto L_1D71B34;
            }
            if ((preferShortFactionName & 1) == 0) {
                x0 = x25;
                x20 = t4;
                x21 = &slot(" ({0})" /* string literal */);
                goto L_1D71AC4;
            }
            t5 = Pixelfactor.IP.Engine.Factions.Faction.GetShortFriendlyName(x25);
            x0 = t5;
            x20 = t4;
            x21 = &slot(" ({0})" /* string literal */);
            goto L_1D71AD0;
            L_1D71AA8:
            return x20;
            L_1D71AC4:
            t6 = Pixelfactor.IP.Engine.Factions.Faction.GetFriendlyName(x0, 0);
            x0 = t6;
            L_1D71AD0:
            t7 = System.String.Format(MEM64(x21), x0);
            return System.String.Concat(x20, t7); // tail call
            L_1D71B04:
            if (MEM64(x21 + 0xE0) == 0) goto L_1D71B34;
            if (MEM32(MEM64(x21 + 0xE0) + 0x38) != 0x200) goto L_1D71B2C;
            t8 = System.String.op_Inequality(MEM64(x21 + 0xE8), MEM64(x25 + 0x1C0));
            if ((t8 & 1) == 0) goto L_1D71A28;
            L_1D71B2C:
            x26 = 1;
            goto L_1D71A50;
            L_1D71B34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D71B38 Offset: 0x1D71B38
        public static string GetName(Faction ourFaction, Unit unit, bool usePilotNamesAsDesignations, bool preferShortName, out bool showingShipNameInLabel)
        {
            if ((*(0x3B09D15) & 1) != 0) {
                x0 = ourFaction;
                x1 = unit;
                x19 = unit;
                x2 = usePilotNamesAsDesignations;
                x20 = preferShortName;
                x21 = showingShipNameInLabel;
                x22 = usePilotNamesAsDesignations;
                x23 = ourFaction;
                x3 = preferShortName;
                x4 = showingShipNameInLabel;
                goto L_1D71BD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UnitNamer));
            IL2CPP_RUNTIME_CLASS_INIT("\"{0}\"" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("\" (" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(")" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("\"" /* string literal */);
            *(0x3B09D15) = 1;
            L_1D71BD4:
            MEM8(showingShipNameInLabel) = 0;
            if (unit == 0) goto L_1D7210C;
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t1 == 0x10) {
                x24 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_1D71C10;
            }
            if (t1 == 8) {
                x26 = &slot(typeof(Pixelfactor.IP.UnitNamer));
                goto L_1D71C44;
            }
            if (t1 != 4) {
                x24 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                x26 = &slot(typeof(Pixelfactor.IP.UnitNamer));
                goto L_1D71C7C;
            }
            x24 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1D71C10:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1D71C20;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1D71C20:
            L_1D71C24:
            return Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(unit, (preferShortName & 1)); // tail call
            L_1D71C44:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x19 = MEM64(unit + 0xB8);
                goto L_1D71C58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x19 = MEM64(unit + 0xB8);
            L_1D71C58:
            return Pixelfactor.IP.UnitNamer.GetWormholeName(ourFaction, x19, (preferShortName & 1)); // tail call
            L_1D71C7C:
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_1D71C8C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_1D71C8C:
            t2 = Pixelfactor.IP.UnitNamer.GetDesignation(x19, (preferShortName & 1));
            t3 = System.String.IsNullOrEmpty(t2);
            if ((t3 & 1) == 0) {
                x23 = t2;
                goto L_1D71EC0;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x23 = MEM64(x19 + 0x88);
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_1D71CC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x23 = MEM64(x19 + 0x88);
            x25 = &slot(typeof(UnityEngine.Object));
            L_1D71CC4:
            t4 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t4 & 1) == 0) goto L_1D71E64;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x23 = MEM64(x19 + 0xA8);
                goto L_1D71CEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x23 = MEM64(x19 + 0xA8);
            L_1D71CEC:
            t5 = UnityEngine.Object.op_Equality(x23, 0);
            if ((t5 & 1) == 0) goto L_1D71D2C;
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_1D71D10;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_1D71D10:
            return Pixelfactor.IP.UnitNamer.GetNameOfFactionlessUnit(x19); // tail call
            L_1D71D2C:
            t6 = Pixelfactor.IP.Engine.Unit.get_UnitType(x19);
            if (t6 != 1) goto L_1D71DD8;
            t7 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(x19);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1D71DF0;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1D71D60;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1D71D60:
            t8 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(x19);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = t8;
                goto L_1D71D84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = t8;
            L_1D71D84:
            t9 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t9 & 1) == 0) goto L_1D71EDC;
            if (MEM64(x19 + 0x88) == 0) {
                x0 = t9;
                goto L_1D7210C;
            }
            t10 = System.String.IsNullOrEmpty(MEM64(MEM64(x19 + 0x88) + 0x168));
            if ((t10 & 1) == 0) goto L_1D71F38;
            if (x22 == 0) {
                x0 = t10;
                goto L_1D7210C;
            }
            return Pixelfactor.IP.Engine.Fleet.GetFriendlyName(x22, 1); // tail call
            L_1D71DD8:
            t11 = Pixelfactor.IP.Engine.Unit.get_UnitType(x19);
            if (t11 == 2) goto L_1D71C10;
            goto L_1D71E64;
            L_1D71DF0:
            if ((x22 & 1) == 0) goto L_1D71E54;
            if (MEM64(x19 + 0x88) == 0) goto L_1D7210C;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = MEM64(MEM64(x19 + 0x88) + 0x140);
                goto L_1D71E10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = MEM64(MEM64(x19 + 0x88) + 0x140);
            L_1D71E10:
            t12 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t12 & 1) == 0) {
                x0 = t12;
                goto L_1D71E54;
            }
            if (MEM64(x19 + 0x88) == 0) {
                x0 = t12;
                goto L_1D7210C;
            }
            if (MEM64(MEM64(x19 + 0x88) + 0x140) == 0) {
                x0 = MEM64(MEM64(x19 + 0x88) + 0x140);
                goto L_1D7210C;
            }
            if ((preferShortName & 1) == 0) goto L_1D71F90;
            return Pixelfactor.IP.Engine.Person.get_ShortNameWithShortRank(MEM64(MEM64(x19 + 0x88) + 0x140)); // tail call
            L_1D71E54:
            if (MEM64(x19 + 0xE0) == 0) goto L_1D7210C;
            if (MEM32(MEM64(x19 + 0xE0) + 0xA0) == 0) goto L_1D71EFC;
            L_1D71E64:
            if (MEM64(x19 + 0xE0) == 0) {
                x0 = MEM64(x19 + 0xE0);
                goto L_1D7210C;
            }
            if (MEM32(MEM64(x19 + 0xE0) + 0xA0) != 1) {
                x0 = MEM64(x19 + 0xE0);
                goto L_1D71E98;
            }
            return Pixelfactor.IP.Engine.UnitClass.GetClassAndSeriesName(MEM64(x19 + 0xE0), 1); // tail call
            L_1D71E98:
            if ((preferShortName & 1) == 0) goto L_1D71EAC;
            t13 = System.String.IsNullOrWhiteSpace(MEM64(x0 + 0x78));
            if ((t13 & 1) == 0) {
                x0 = t13;
                goto L_1D71EB4;
            }
            L_1D71EAC:
            x23 = MEM64(x19 + 0x28);
            goto L_1D71EC0;
            L_1D71EB4:
            if (MEM64(x19 + 0xE0) == 0) goto L_1D7210C;
            x23 = MEM64(MEM64(x19 + 0xE0) + 0x78);
            L_1D71EC0:
            return x23;
            L_1D71EDC:
            MEM8(showingShipNameInLabel) = 1;
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1D71EF4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1D71EF4:
            goto L_1D71C24;
            L_1D71EFC:
            MEM8(showingShipNameInLabel) = 1;
            if (MEM64(x19 + 0x88) == 0) goto L_1D7210C;
            return System.String.Format("\"{0}\"" /* string literal */, MEM64(MEM64(x19 + 0x88) + 0x168)); // tail call
            L_1D71F38:
            MEM8(showingShipNameInLabel) = 1;
            il2cpp_helper_0xB0E9F0(typeof(string[]));
            if (x0 == 0) goto L_1D7210C;
            if ("\"" /* string literal */ == 0) {
                x1 = "\"" /* string literal */;
                x20 = x0;
                goto L_1D71FA8;
            }
            il2cpp_helper_0xB0EA84("\"" /* string literal */);
            if (x0 == 0) goto L_1D72114;
            x1 = "\"" /* string literal */;
            x20 = x0;
            x8 = "\"" /* string literal */;
            goto L_1D71FAC;
            L_1D71F90:
            return Pixelfactor.IP.Engine.Person.get_FullNameWithFullRank(x0); // tail call
            L_1D71FA8:
            x8 = 0;
            L_1D71FAC:
            if (MEM32(x20 + 0x18) == 0) goto L_1D72110;
            MEM64(x20 + 0x20) = x8;
            IL2CPP_WRITE_BARRIER((x20 + 0x20), x1);
            if (MEM64(x19 + 0x88) == 0) goto L_1D7210C;
            if (MEM64(MEM64(x19 + 0x88) + 0x168) == 0) {
                x19 = MEM64(MEM64(x19 + 0x88) + 0x168);
                goto L_1D71FE4;
            }
            il2cpp_helper_0xB0EA84(MEM64(MEM64(x19 + 0x88) + 0x168));
            if (x0 == 0) goto L_1D72114;
            x19 = MEM64(MEM64(x19 + 0x88) + 0x168);
            L_1D71FE4:
            if (MEM32(x20 + 0x18) <= 1) goto L_1D72110;
            MEM64(x20 + 0x28) = x19;
            IL2CPP_WRITE_BARRIER((x20 + 0x28), x19);
            if ("\" (" /* string literal */ == 0) {
                x1 = "\" (" /* string literal */;
                goto L_1D72034;
            }
            il2cpp_helper_0xB0EA84("\" (" /* string literal */);
            if (x0 == 0) goto L_1D72114;
            x1 = "\" (" /* string literal */;
            x8 = "\" (" /* string literal */;
            goto L_1D72038;
            L_1D72034:
            x8 = 0;
            L_1D72038:
            if (MEM32(x20 + 0x18) <= 2) goto L_1D72110;
            MEM64(x20 + 0x30) = x8;
            IL2CPP_WRITE_BARRIER((x20 + 0x30), x1);
            if (x22 == 0) goto L_1D7210C;
            t14 = Pixelfactor.IP.Engine.Fleet.GetFriendlyName(x22, 1);
            if (t14 == 0) {
                x0 = t14;
                x19 = t14;
                goto L_1D72080;
            }
            il2cpp_helper_0xB0EA84(t14);
            if (x0 == 0) goto L_1D72114;
            x19 = t14;
            L_1D72080:
            if (MEM32(x20 + 0x18) <= 3) goto L_1D72110;
            MEM64(x20 + 0x38) = x19;
            IL2CPP_WRITE_BARRIER((x20 + 0x38), x19);
            if (")" /* string literal */ == 0) {
                x1 = ")" /* string literal */;
                goto L_1D720D0;
            }
            il2cpp_helper_0xB0EA84(")" /* string literal */);
            if (x0 == 0) goto L_1D72114;
            x1 = ")" /* string literal */;
            x8 = ")" /* string literal */;
            goto L_1D720D4;
            L_1D720D0:
            x8 = 0;
            L_1D720D4:
            if (MEM32(x20 + 0x18) <= 4) goto L_1D72110;
            MEM64(x20 + 0x40) = x8;
            IL2CPP_WRITE_BARRIER((x20 + 0x40), x1);
            return System.String.Concat(x20); // tail call
            L_1D7210C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D72110:
            il2cpp_helper_0xB0EBC8(x0);
            L_1D72114:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1D721E0 Offset: 0x1D721E0
        public static string GetNameOfFactionlessUnit(Unit unit)
        {
            if ((*(0x3B09D16) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_1D72224;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("Abandoned Object" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Abandoned " /* string literal */);
            *(0x3B09D16) = 1;
            L_1D72224:
            if (unit == 0) goto L_1D722B0;
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t1 == 2) {
                x20 = &slot("Abandoned " /* string literal */);
                goto L_1D7226C;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x20 = &slot("Abandoned " /* string literal */);
                goto L_1D7225C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x20 = &slot("Abandoned " /* string literal */);
            L_1D7225C:
            t2 = Pixelfactor.IP.Engine.UnitExtensions.IsShip(unit);
            if ((t2 & 1) == 0) goto L_1D72298;
            L_1D7226C:
            t3 = Pixelfactor.IP.Engine.Unit.GetClassAndSeriesName(unit, 1);
            return System.String.Concat(MEM64(x20), t3); // tail call
            L_1D72298:
            return "Abandoned Object" /* string literal */;
            L_1D722B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D72120 Offset: 0x1D72120
        public static string GetWormholeName(Faction ourFaction, Wormhole wormhole, bool preferShortName)
        {
            if ((*(0x3B09D17) & 1) != 0) {
                x1 = wormhole;
                x19 = wormhole;
                x2 = preferShortName;
                x20 = preferShortName;
                x21 = ourFaction;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1D72160;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09D17) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1D72160:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1D72170;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1D72170:
            t1 = UnityEngine.Object.op_Equality(ourFaction, 0);
            if ((t1 & 1) != 0) {
                x0 = t1;
                goto L_1D721A0;
            }
            if (ourFaction == 0) {
                x0 = t1;
                goto L_1D721DC;
            }
            if (MEM64(ourFaction + 0xA0) == 0) {
                x0 = MEM64(ourFaction + 0xA0);
                goto L_1D721DC;
            }
            t2 = Pixelfactor.IP.Engine.Factions.FactionIntel.HasWormholeBeenEntered(MEM64(ourFaction + 0xA0), wormhole);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1D721C0;
            }
            x0 = t2;
            L_1D721A0:
            if (wormhole == 0) goto L_1D721DC;
            return Pixelfactor.IP.Engine.Wormhole.GetFriendlyName(wormhole, (preferShortName & 1)); // tail call
            L_1D721C0:
            if (wormhole == 0) goto L_1D721DC;
            return Pixelfactor.IP.Engine.Wormhole.GetUnexploredName(wormhole); // tail call
            L_1D721DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D722B4 Offset: 0x1D722B4
        public static string GetFriendlyNameAndFactionShortNameAndSector(Unit unit)
        {
            if ((*(0x3B09D18) & 1) != 0) {
                x19 = unit;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_1D7232C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(" in " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(")" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" (" /* string literal */);
            *(0x3B09D18) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1D7232C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1D7233C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1D7233C:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(unit, 0);
            if (unit == 0) {
                x0 = t1;
                goto L_1D72598;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(unit + 0xA8);
                x21 = t1;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1D72370;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(unit + 0xA8);
            x21 = t1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1D72370:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                x22 = &slot(" in " /* string literal */);
                goto L_1D7240C;
            }
            il2cpp_helper_0xB0E9F0(typeof(string[]));
            if (x0 == 0) goto L_1D72598;
            if (x21 == 0) {
                x20 = x0;
                x22 = &slot(" in " /* string literal */);
                goto L_1D723C0;
            }
            il2cpp_helper_0xB0EA84(x21);
            if (x0 == 0) {
                x20 = x0;
                goto L_1D7254C;
            }
            x20 = x0;
            x22 = &slot(" in " /* string literal */);
            L_1D723C0:
            if (MEM32(x20 + 0x18) == 0) goto L_1D7259C;
            MEM64(x20 + 0x20) = x21;
            IL2CPP_WRITE_BARRIER((x20 + 0x20), x21);
            if (" (" /* string literal */ == 0) {
                x1 = " (" /* string literal */;
                goto L_1D72438;
            }
            il2cpp_helper_0xB0EA84(" (" /* string literal */);
            if (x0 == 0) goto L_1D7254C;
            x1 = " (" /* string literal */;
            x8 = " (" /* string literal */;
            goto L_1D7243C;
            L_1D7240C:
            if (MEM64(unit + 0x20) == 0) goto L_1D72598;
            return System.String.Concat(x21, MEM64(x22), MEM64(MEM64(unit + 0x20) + 0xB0)); // tail call
            L_1D72438:
            x8 = 0;
            L_1D7243C:
            if (MEM32(x20 + 0x18) <= 1) goto L_1D7259C;
            MEM64(x20 + 0x28) = x8;
            IL2CPP_WRITE_BARRIER((x20 + 0x28), x1);
            if (MEM64(unit + 0xA8) == 0) {
                x0 = MEM64(unit + 0xA8);
                goto L_1D72598;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.GetShortNameElseLong(MEM64(unit + 0xA8));
            if (t3 == 0) {
                x0 = t3;
                x21 = t3;
                goto L_1D72480;
            }
            il2cpp_helper_0xB0EA84(t3);
            if (x0 == 0) goto L_1D7254C;
            x21 = t3;
            L_1D72480:
            if (MEM32(x20 + 0x18) <= 2) goto L_1D7259C;
            MEM64(x20 + 0x30) = x21;
            IL2CPP_WRITE_BARRIER((x20 + 0x30), x21);
            if (")" /* string literal */ == 0) {
                x1 = ")" /* string literal */;
                goto L_1D724D0;
            }
            il2cpp_helper_0xB0EA84(")" /* string literal */);
            if (x0 == 0) goto L_1D7254C;
            x1 = ")" /* string literal */;
            x8 = ")" /* string literal */;
            goto L_1D724D4;
            L_1D724D0:
            x8 = 0;
            L_1D724D4:
            if (MEM32(x20 + 0x18) <= 3) goto L_1D7259C;
            MEM64(x20 + 0x38) = x8;
            IL2CPP_WRITE_BARRIER((x20 + 0x38), x1);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(unit + 0x20);
                goto L_1D72500;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(unit + 0x20);
            L_1D72500:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1D72558;
            }
            if (MEM64(unit + 0x20) == 0) {
                x0 = t4;
                goto L_1D72598;
            }
            t5 = System.String.Concat(MEM64(x22), MEM64(MEM64(unit + 0x20) + 0xB0));
            if (t5 == 0) {
                x0 = t5;
                x19 = t5;
                goto L_1D7255C;
            }
            il2cpp_helper_0xB0EA84(t5);
            if (x0 != 0) {
                x19 = t5;
                x8 = t5;
                goto L_1D72560;
            }
            L_1D7254C:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            L_1D72558:
            x19 = 0;
            L_1D7255C:
            x8 = 0;
            L_1D72560:
            if (MEM32(x20 + 0x18) <= 4) goto L_1D7259C;
            MEM64(x20 + 0x40) = x8;
            IL2CPP_WRITE_BARRIER((x20 + 0x40), x19);
            return System.String.Concat(x20); // tail call
            L_1D72598:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D7259C:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1D725A0 Offset: 0x1D725A0
        public static string GetFriendlyNameInBracketsAndFactionShortNameAndLastKnownSector(Faction ourFaction, Sector ourSector, Unit unit, bool colourByHostility = True, bool shortName = False)
        {
            if ((*(0x3B09D19) & 1) != 0) {
                x1 = ourSector;
                x19 = ourSector;
                x2 = unit;
                x20 = shortName;
                x21 = ourFaction;
                x22 = unit;
                x23 = colourByHostility;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                x3 = colourByHostility;
                x4 = shortName;
                goto L_1D72660;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<WorldNavpoint>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<WorldNavpoint>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UnitNamer));
            IL2CPP_RUNTIME_CLASS_INIT("] (" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(")" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("]" /* string literal */);
            *(0x3B09D19) = 1;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1D72660:
            local_40 = f0;
            local_48 = f0;
            local_30 = f0;
            local_68 = 0;
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1D72680;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1D72680:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyNameForFaction(unit, ourFaction, (shortName & 1), (colourByHostility & 1));
            if (unit == 0) {
                x0 = t1;
                goto L_1D729E4;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(unit) + 0x178))(unit, MEM64(MEM64(unit) + 0x180), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                x20 = t1;
                goto L_1D726BC;
            }
            x20 = t1;
            x24 = MEM64(unit + 0x20);
            goto L_1D72720;
            L_1D726BC:
            if (ourFaction == 0) goto L_1D729E4;
            if (MEM64(ourFaction + 0xA0) == 0) {
                x0 = MEM64(ourFaction + 0xA0);
                goto L_1D729E4;
            }
            t3 = Pixelfactor.IP.Engine.Factions.FactionIntel.GetLastKnownPosition(MEM64(ourFaction + 0xA0), unit, (sp + 0x68), 0);
            local_30 = local_0;
            local_38 = local_8;
            local_50 = local_20;
            if (local_0 == 0) goto L_1D7271C;
            System.Nullable<WorldNavpoint>.get_Value((sp + 0x30));
            x24 = MEM64(unit + 0x20);
            goto L_1D72720;
            L_1D7271C:
            x24 = 0;
            L_1D72720:
            if (MEM32(typeof(Pixelfactor.IP.UnitNamer) + 0xE0) != 0) {
                x26 = &slot(typeof(UnityEngine.Object));
                goto L_1D72740;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UnitNamer));
            x26 = &slot(typeof(UnityEngine.Object));
            L_1D72740:
            t4 = Pixelfactor.IP.UnitNamer.GetSectorNameAndDistanceForFaction(ourFaction, ourSector, x24, 1);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x19 = t4;
                x24 = MEM64(unit + 0xA8);
                goto L_1D72770;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x19 = t4;
            x24 = MEM64(unit + 0xA8);
            L_1D72770:
            t5 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t5 & 1) == 0) {
                x25 = &slot("[" /* string literal */);
                goto L_1D72844;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x24 = MEM64(unit + 0xA8);
                x25 = &slot("[" /* string literal */);
                goto L_1D727A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x24 = MEM64(unit + 0xA8);
            x25 = &slot("[" /* string literal */);
            L_1D727A0:
            t6 = UnityEngine.Object.op_Inequality(x24, ourFaction);
            if ((t6 & 1) == 0) goto L_1D72844;
            if (MEM64(unit + 0xA8) == 0) {
                x0 = t6;
                goto L_1D729E4;
            }
            t7 = System.String.op_Inequality(MEM64(MEM64(unit + 0xA8) + 0x1C0), MEM64(unit + 0xE8));
            if ((t7 & 1) == 0) goto L_1D72844;
            if (MEM64(unit + 0xA8) == 0) {
                x0 = MEM64(unit + 0xA8);
                goto L_1D729E4;
            }
            t8 = Pixelfactor.IP.Engine.Factions.Faction.GetShortNameElseLong(MEM64(unit + 0xA8));
            if ((colourByHostility & 1) == 0) {
                x24 = t8;
                x26 = &slot(typeof(string[]));
                goto L_1D72804;
            }
            t9 = Pixelfactor.IP.UnityRichTextHelper.ColorFromOpinion(t8, ourFaction, MEM64(unit + 0xA8));
            x24 = t9;
            x26 = &slot(typeof(string[]));
            L_1D72804:
            il2cpp_helper_0xB0E9F0(MEM64(x26));
            if (x0 == 0) goto L_1D729E4;
            if (MEM64(x25) == 0) {
                x1 = MEM64(x25);
                x21 = x0;
                goto L_1D72880;
            }
            il2cpp_helper_0xB0EA84(MEM64(x25));
            if (x0 == 0) goto L_1D729EC;
            x1 = MEM64(x25);
            x21 = x0;
            x8 = MEM64(x25);
            goto L_1D72884;
            L_1D72844:
            t10 = System.String.Concat(MEM64(x25), x20, "]" /* string literal */, x19);
            x0 = t10;
            L_1D72864:
            return x0;
            L_1D72880:
            x8 = 0;
            L_1D72884:
            if (MEM32(x21 + 0x18) == 0) goto L_1D729E8;
            MEM64(x21 + 0x20) = x8;
            IL2CPP_WRITE_BARRIER((x21 + 0x20), x1);
            if (x20 == 0) goto L_1D728B0;
            il2cpp_helper_0xB0EA84(x20);
            if (x0 == 0) goto L_1D729EC;
            L_1D728B0:
            if (MEM32(x21 + 0x18) <= 1) goto L_1D729E8;
            MEM64(x21 + 0x28) = x20;
            IL2CPP_WRITE_BARRIER((x21 + 0x28), x20);
            if ("] (" /* string literal */ == 0) {
                x1 = "] (" /* string literal */;
                goto L_1D72900;
            }
            il2cpp_helper_0xB0EA84("] (" /* string literal */);
            if (x0 == 0) goto L_1D729EC;
            x1 = "] (" /* string literal */;
            x8 = "] (" /* string literal */;
            goto L_1D72904;
            L_1D72900:
            x8 = 0;
            L_1D72904:
            if (MEM32(x21 + 0x18) <= 2) goto L_1D729E8;
            MEM64(x21 + 0x30) = x8;
            IL2CPP_WRITE_BARRIER((x21 + 0x30), x1);
            if (x24 == 0) goto L_1D72934;
            il2cpp_helper_0xB0EA84(x24);
            if (x0 == 0) goto L_1D729EC;
            L_1D72934:
            if (MEM32(x21 + 0x18) <= 3) goto L_1D729E8;
            MEM64(x21 + 0x38) = x24;
            IL2CPP_WRITE_BARRIER((x21 + 0x38), x24);
            if (")" /* string literal */ == 0) {
                x1 = ")" /* string literal */;
                goto L_1D72984;
            }
            il2cpp_helper_0xB0EA84(")" /* string literal */);
            if (x0 == 0) goto L_1D729EC;
            x1 = ")" /* string literal */;
            x8 = ")" /* string literal */;
            goto L_1D72988;
            L_1D72984:
            x8 = 0;
            L_1D72988:
            if (MEM32(x21 + 0x18) <= 4) goto L_1D729E8;
            MEM64(x21 + 0x40) = x8;
            IL2CPP_WRITE_BARRIER((x21 + 0x40), x1);
            if (x19 == 0) goto L_1D729B8;
            il2cpp_helper_0xB0EA84(x19);
            if (x0 == 0) goto L_1D729EC;
            L_1D729B8:
            if (MEM32(x21 + 0x18) <= 5) goto L_1D729E8;
            MEM64(x21 + 0x48) = x19;
            IL2CPP_WRITE_BARRIER((x21 + 0x48), x19);
            t11 = System.String.Concat(x21);
            x0 = t11;
            goto L_1D72864;
            L_1D729E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D729E8:
            il2cpp_helper_0xB0EBC8(x0);
            L_1D729EC:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1D729F8 Offset: 0x1D729F8
        public static string GetSectorNameAndDistanceForFaction(Faction ourFaction, Sector ourSector, Sector targetSector, bool includeInText = False)
        {
            if ((*(0x3B09D1A) & 1) != 0) {
                x1 = ourSector;
                x19 = targetSector;
                x2 = targetSector;
                x20 = ourFaction;
                x21 = ourSector;
                x22 = includeInText;
                x23 = &slot(typeof(UnityEngine.Object));
                x25 = &slot(typeof(string));
                x3 = includeInText;
                goto L_1D72A6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UnitNamer));
            IL2CPP_RUNTIME_CLASS_INIT(" in " /* string literal */);
            *(0x3B09D1A) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            x25 = &slot(typeof(string));
            L_1D72A6C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x23 = MEM64(MEM64(MEM64(x25) + 0xB8));
                goto L_1D72A88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x23 = MEM64(MEM64(MEM64(x25) + 0xB8));
            L_1D72A88:
            t1 = UnityEngine.Object.op_Inequality(targetSector, 0);
            if ((t1 & 1) == 0) goto L_1D72B0C;
            if (targetSector == 0) {
                x0 = t1;
                goto L_1D72B24;
            }
            if ((includeInText & 1) == 0) {
                x23 = MEM64(targetSector + 0xB0);
                x24 = &slot(typeof(Pixelfactor.IP.UnitNamer));
                goto L_1D72ACC;
            }
            t2 = System.String.Concat(" in " /* string literal */, MEM64(targetSector + 0xB0));
            x23 = t2;
            x24 = &slot(typeof(Pixelfactor.IP.UnitNamer));
            L_1D72ACC:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1D72ADC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1D72ADC:
            t3 = Pixelfactor.IP.UnitNamer.AppendJumpDistanceIfMoreThanZero(ourSector, targetSector, ourFaction);
            return System.String.Concat(x23, t3); // tail call
            L_1D72B0C:
            return x23;
            L_1D72B24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D72BE0 Offset: 0x1D72BE0
        public static string AppendJumpDistanceIfMoreThanZero(Sector ourSector, Sector targetSector, Faction ourFaction)
        {
            if ((*(0x3B09D1B) & 1) != 0) {
                x1 = targetSector;
                x19 = targetSector;
                x2 = ourFaction;
                x20 = ourSector;
                x21 = ourFaction;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1D72C54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            IL2CPP_RUNTIME_CLASS_INIT(" (<sprite name=\"Wormhole\"> {0})" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" (<sprite name=\"Wormhole\"> -)" /* string literal */);
            *(0x3B09D1B) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1D72C54:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1D72C64;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1D72C64:
            t1 = UnityEngine.Object.op_Inequality(ourFaction, 0);
            if ((t1 & 1) == 0) goto L_1D72D24;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1D72C88;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1D72C88:
            t2 = UnityEngine.Object.op_Inequality(ourSector, 0);
            if ((t2 & 1) == 0) goto L_1D72D24;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1D72CAC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1D72CAC:
            t3 = UnityEngine.Object.op_Inequality(ourSector, targetSector);
            if ((t3 & 1) == 0) goto L_1D72D24;
            if (ourFaction == 0) {
                x0 = t3;
                goto L_1D72D58;
            }
            if (MEM64(ourFaction + 0xA0) == 0) {
                x0 = MEM64(ourFaction + 0xA0);
                goto L_1D72D58;
            }
            t4 = Pixelfactor.IP.Engine.Factions.FactionIntel.GetUniversePath(MEM64(ourFaction + 0xA0), ourSector, targetSector);
            if (t4 == 0) goto L_1D72D4C;
            if (((MEM32(t4 + 0x10) >> 31) & 1) != 0) goto L_1D72D4C;
            if (MEM32(t4 + 0x10) == 0) goto L_1D72D24;
            local_c = MEM32(t4 + 0x10);
            il2cpp_helper_0xB0EA88(typeof(int));
            t5 = System.String.Format(" (<sprite name=\"Wormhole\"> {0})" /* string literal */, x0);
            x0 = t5;
            goto L_1D72D38;
            L_1D72D24:
            x8 = MEM64(typeof(string) + 0xB8);
            L_1D72D34:
            x0 = MEM64(x8);
            L_1D72D38:
            return x0;
            L_1D72D4C:
            x8 = &slot(" (<sprite name=\"Wormhole\"> -)" /* string literal */);
            goto L_1D72D34;
            L_1D72D58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D72D5C Offset: 0x1D72D5C
        public static string GetNameAndFactionShortNameInParenthesis(Unit unit)
        {
            if ((*(0x3B09D1C) & 1) != 0) {
                x19 = unit;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_1D72DB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(")" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" (" /* string literal */);
            *(0x3B09D1C) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1D72DB4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1D72DC4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1D72DC4:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(unit, 0);
            if (unit == 0) {
                x0 = t1;
                goto L_1D72E78;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = MEM64(unit + 0xA8);
                goto L_1D72DF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = MEM64(unit + 0xA8);
            L_1D72DF8:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1D72E68;
            if (MEM64(unit + 0xA8) == 0) {
                x0 = t2;
                goto L_1D72E78;
            }
            t3 = System.String.op_Inequality(MEM64(MEM64(unit + 0xA8) + 0x1C0), MEM64(unit + 0xE8));
            if ((t3 & 1) == 0) goto L_1D72E68;
            if (MEM64(unit + 0xA8) == 0) {
                x0 = MEM64(unit + 0xA8);
                goto L_1D72E78;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.GetShortNameElseLong(MEM64(unit + 0xA8));
            return System.String.Concat(x20, " (" /* string literal */, t4, ")" /* string literal */); // tail call
            L_1D72E68:
            return x20;
            L_1D72E78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D72E7C Offset: 0x1D72E7C
        public static string GetNameAndFactionLongNameInParenthesis(Unit unit)
        {
            if ((*(0x3B09D1D) & 1) != 0) {
                x19 = unit;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_1D72ED4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(")" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" (" /* string literal */);
            *(0x3B09D1D) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1D72ED4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1D72EE4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1D72EE4:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(unit, 0);
            if (unit == 0) {
                x0 = t1;
                goto L_1D72F98;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = MEM64(unit + 0xA8);
                goto L_1D72F18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = MEM64(unit + 0xA8);
            L_1D72F18:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1D72F88;
            if (MEM64(unit + 0xA8) == 0) {
                x0 = t2;
                goto L_1D72F98;
            }
            t3 = System.String.op_Inequality(MEM64(MEM64(unit + 0xA8) + 0x1C0), MEM64(unit + 0xE8));
            if ((t3 & 1) == 0) goto L_1D72F88;
            if (MEM64(unit + 0xA8) == 0) {
                x0 = MEM64(unit + 0xA8);
                goto L_1D72F98;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.GetLongNameElseShort(MEM64(unit + 0xA8));
            return System.String.Concat(x20, " (" /* string literal */, t4, ")" /* string literal */); // tail call
            L_1D72F88:
            return x20;
            L_1D72F98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D72F9C Offset: 0x1D72F9C
        public static string GetNameAndFactionShortNameInParenthesisForPlayer(Unit unit, bool shortName = False)
        {
            if ((*(0x3B09D1E) & 1) != 0) {
                x1 = shortName;
                x19 = unit;
                x20 = shortName;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1D73008;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(")" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" (" /* string literal */);
            *(0x3B09D1E) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1D73008:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1D73018;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1D73018:
            if (*(0x3B067FB) != 0) goto L_1D73038;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1D73038:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1D7304C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1D7304C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1D73158;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x21 = t1;
                goto L_1D73080;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x21 = t1;
            L_1D73080:
            t2 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyNameForFaction(unit, x21, (shortName & 1), 0);
            if (unit == 0) {
                x0 = t2;
                goto L_1D73158;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t2;
                x21 = MEM64(unit + 0xA8);
                goto L_1D730BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t2;
            x21 = MEM64(unit + 0xA8);
            L_1D730BC:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_1D73100;
            if (MEM64(unit + 0xA8) == 0) {
                x0 = t3;
                goto L_1D73158;
            }
            t4 = System.String.op_Inequality(MEM64(MEM64(unit + 0xA8) + 0x1C0), MEM64(unit + 0xE8));
            if ((t4 & 1) == 0) goto L_1D73100;
            if (MEM64(unit + 0xA8) == 0) {
                x0 = MEM64(unit + 0xA8);
                goto L_1D73158;
            }
            t5 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(MEM64(unit + 0xA8));
            if ((t5 & 1) == 0) goto L_1D73114;
            L_1D73100:
            return x20;
            L_1D73114:
            if (MEM64(unit + 0xA8) == 0) {
                x0 = MEM64(unit + 0xA8);
                goto L_1D73158;
            }
            t6 = Pixelfactor.IP.Engine.Factions.Faction.GetShortNameElseLong(MEM64(unit + 0xA8));
            return System.String.Concat(x20, " (" /* string literal */, t6, ")" /* string literal */); // tail call
            L_1D73158:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D7315C Offset: 0x1D7315C
        public static string GetNameAndFactionLongNameInParenthesisForPlayer(Unit unit)
        {
            if ((*(0x3B09D1F) & 1) != 0) {
                x19 = unit;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1D731C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(")" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" (" /* string literal */);
            *(0x3B09D1F) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1D731C0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1D731D0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1D731D0:
            if (*(0x3B067FB) != 0) goto L_1D731F0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1D731F0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1D73204;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1D73204:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1D73308;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x20 = t1;
                goto L_1D73238;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x20 = t1;
            L_1D73238:
            t2 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyNameForFaction(unit, x20, 0, 0);
            if (unit == 0) {
                x0 = t2;
                goto L_1D73308;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t2;
                x21 = MEM64(unit + 0xA8);
                goto L_1D73274;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t2;
            x21 = MEM64(unit + 0xA8);
            L_1D73274:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_1D732B8;
            if (MEM64(unit + 0xA8) == 0) {
                x0 = t3;
                goto L_1D73308;
            }
            t4 = System.String.op_Inequality(MEM64(MEM64(unit + 0xA8) + 0x1C0), MEM64(unit + 0xE8));
            if ((t4 & 1) == 0) goto L_1D732B8;
            if (MEM64(unit + 0xA8) == 0) {
                x0 = MEM64(unit + 0xA8);
                goto L_1D73308;
            }
            t5 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(MEM64(unit + 0xA8));
            if ((t5 & 1) == 0) goto L_1D732C8;
            L_1D732B8:
            return x20;
            L_1D732C8:
            if (MEM64(unit + 0xA8) == 0) {
                x0 = MEM64(unit + 0xA8);
                goto L_1D73308;
            }
            t6 = Pixelfactor.IP.Engine.Factions.Faction.GetLongNameElseShort(MEM64(unit + 0xA8));
            return System.String.Concat(x20, " (" /* string literal */, t6, ")" /* string literal */); // tail call
            L_1D73308:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D7330C Offset: 0x1D7330C
        private static void .cctor()
        {
            if ((*(0x3B09D20) & 1) != 0) {
                x20 = &slot(typeof(System.Text.StringBuilder));
                goto L_1D73348;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Text.StringBuilder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UnitNamer));
            *(0x3B09D20) = 1;
            x20 = &slot(typeof(System.Text.StringBuilder));
            L_1D73348:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1D7338C;
            System.Text.StringBuilder.ctor(x0);
            MEM64(MEM64(typeof(Pixelfactor.IP.UnitNamer) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.UnitNamer) + 0xB8), x0); // tail call
            return;
            L_1D7338C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
