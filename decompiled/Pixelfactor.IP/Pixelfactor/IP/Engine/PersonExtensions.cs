// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1124
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public static class PersonExtensions
    {
        // ---- Methods ----

        // RVA: 0x1F2349C Offset: 0x1F2349C
        public static Fleet GetFleet(Person person)
        {
            if ((*(0x3B0ABC2) & 1) != 0) {
                x0 = person;
                x19 = person;
                goto L_1F234C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ABC2) = 1;
            L_1F234C8:
            if (person == 0) goto L_1F23518;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = MEM64(person + 0x58);
                goto L_1F234E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = MEM64(person + 0x58);
            L_1F234E8:
            t1 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_1F2350C;
            }
            if (x19 == 0) {
                x0 = 0;
                goto L_1F23518;
            }
            x0 = MEM64(x19 + 0x98);
            L_1F2350C:
            return x0;
            L_1F23518:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2351C Offset: 0x1F2351C
        public static Unit GetRootUnit(Person person)
        {
            if ((*(0x3B0ABC3) & 1) != 0) {
                x0 = person;
                x19 = person;
                goto L_1F23548;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ABC3) = 1;
            L_1F23548:
            if (person == 0) goto L_1F235A4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(person + 0x68);
                goto L_1F23568;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(person + 0x68);
            L_1F23568:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F23594;
            if (MEM64(person + 0x68) == 0) {
                x0 = MEM64(person + 0x68);
                goto L_1F235A4;
            }
            return Pixelfactor.IP.Engine.Unit.GetRootUnit(MEM64(person + 0x68)); // tail call
            L_1F23594:
            return 0;
            L_1F235A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F235A8 Offset: 0x1F235A8
        public static bool IsInCombat(Person person)
        {
            if ((*(0x3B0ABC4) & 1) != 0) {
                x0 = person;
                x19 = person;
                goto L_1F235E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0ABC4) = 1;
            L_1F235E0:
            if (person == 0) goto L_1F23654;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(person + 0x68);
                goto L_1F23600;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(person + 0x68);
            L_1F23600:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F23644;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x19 = MEM64(person + 0x68);
                goto L_1F23630;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x19 = MEM64(person + 0x68);
            L_1F23630:
            return Pixelfactor.IP.Engine.UnitExtensions.IsInCombat(x19); // tail call
            L_1F23644:
            return 0;
            L_1F23654:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F23658 Offset: 0x1F23658
        public static string GetShortNameAndFaction(Person person)
        {
            if ((*(0x3B0ABC5) & 1) != 0) {
                x0 = person;
                x19 = person;
                goto L_1F2369C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(")" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" (" /* string literal */);
            *(0x3B0ABC5) = 1;
            L_1F2369C:
            if (person == 0) goto L_1F23738;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(person + 0x88);
                goto L_1F236BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(person + 0x88);
            L_1F236BC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            t2 = Pixelfactor.IP.Engine.Person.GetNameAndRank(person, 1, 1);
            if ((t1 & 1) == 0) {
                x20 = t2;
                goto L_1F23728;
            }
            if (MEM64(person + 0x88) == 0) {
                x0 = MEM64(person + 0x88);
                goto L_1F23738;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.GetShortNameElseLong(MEM64(person + 0x88));
            return System.String.Concat(t2, " (" /* string literal */, t3, ")" /* string literal */); // tail call
            L_1F23728:
            return x20;
            L_1F23738:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2373C Offset: 0x1F2373C
        public static bool IsLocalFaction(Person person)
        {
            if ((*(0x3B0ABC6) & 1) != 0) {
                x0 = person;
                x19 = person;
                goto L_1F23768;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ABC6) = 1;
            L_1F23768:
            if (person == 0) goto L_1F237C4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(person + 0x88);
                goto L_1F23788;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(person + 0x88);
            L_1F23788:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F237B4;
            if (MEM64(person + 0x88) == 0) {
                x0 = MEM64(person + 0x88);
                goto L_1F237C4;
            }
            return Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(MEM64(person + 0x88)); // tail call
            L_1F237B4:
            return 0;
            L_1F237C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F237C8 Offset: 0x1F237C8
        public static bool HasBounty(Person person)
        {
            if ((*(0x3B0ABC7) & 1) != 0) {
                x19 = person;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F237FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0ABC7) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F237FC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F2380C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F2380C:
            if (*(0x3B067FB) != 0) goto L_1F2382C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F2382C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F23840;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F23840:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F23860;
            }
            return Pixelfactor.IP.Engine.EngineASX.HasPersonGotBounty(MEM64(MEM64(x0 + 0xB8) + 0x10), person); // tail call
            L_1F23860:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F23864 Offset: 0x1F23864
        public static string GetPilotExtraInfoText(Person pilot)
        {
            if ((*(0x3B0ABC8) & 1) != 0) {
                x0 = pilot;
                x19 = pilot;
                goto L_1F238EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT("Bounty: {0}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Deaths: {0:N0}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Kills: {0:N0}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(", " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("" /* string literal */);
            *(0x3B0ABC8) = 1;
            L_1F238EC:
            if (pilot == 0) goto L_1F23AD0;
            if (MEM32(pilot + 0x50) < 1) {
                x20 = "" /* string literal */;
                x22 = &slot(typeof(int));
                goto L_1F23950;
            }
            local_c = MEM32(pilot + 0x50);
            il2cpp_helper_0xB0EA88(typeof(int));
            t1 = System.String.Format("Kills: {0:N0}" /* string literal */, x0);
            t2 = System.String.Concat("" /* string literal */, t1);
            x0 = t2;
            x20 = t2;
            x22 = &slot(typeof(int));
            L_1F23950:
            if (MEM32(pilot + 0x40) < 1) {
                x21 = &slot(", " /* string literal */);
                goto L_1F239CC;
            }
            if (x20 == 0) goto L_1F23AD0;
            if (MEM32(x20 + 0x10) < 1) {
                x21 = &slot(", " /* string literal */);
                x23 = &slot("Deaths: {0:N0}" /* string literal */);
                x8 = MEM32(pilot + 0x40);
                goto L_1F23994;
            }
            t3 = System.String.Concat(x20, ", " /* string literal */);
            x20 = t3;
            x21 = &slot(", " /* string literal */);
            x23 = &slot("Deaths: {0:N0}" /* string literal */);
            x8 = MEM32(pilot + 0x40);
            L_1F23994:
            local_8 = x8;
            il2cpp_helper_0xB0EA88(MEM64(x22));
            t4 = System.String.Format(MEM64(x23), x0);
            t5 = System.String.Concat(x20, t4);
            x20 = t5;
            L_1F239CC:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F239E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F239E4:
            if (*(0x3B067FB) != 0) goto L_1F23A04;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F23A04:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F23A18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F23A18:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F23AD0;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.GetBountyValueOnPerson(MEM64(MEM64(x0 + 0xB8) + 0x10), pilot);
            if (t6 < 1) goto L_1F23AB8;
            if (x20 == 0) {
                x0 = t6;
                goto L_1F23AD0;
            }
            if (MEM32(x20 + 0x10) < 1) {
                x19 = t6;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
                goto L_1F23A68;
            }
            t7 = System.String.Concat(x20, MEM64(x21));
            x19 = t6;
            x20 = t7;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            L_1F23A68:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = &slot("Bounty: {0}" /* string literal */);
                goto L_1F23A80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = &slot("Bounty: {0}" /* string literal */);
            L_1F23A80:
            t8 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCredits(x19, 0);
            t9 = System.String.Format(MEM64(x21), t8);
            t10 = System.String.Concat(x20, t9);
            x20 = t10;
            L_1F23AB8:
            return x20;
            L_1F23AD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
