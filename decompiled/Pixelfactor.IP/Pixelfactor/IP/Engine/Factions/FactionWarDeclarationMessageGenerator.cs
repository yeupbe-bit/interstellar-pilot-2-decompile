// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 2009
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public class FactionWarDeclarationMessageGenerator
    {
        // ---- Methods ----

        // RVA: 0x21044E4 Offset: 0x21044E4
        public static PlayerActiveMessage GenerateForWarDeclaredOnPlayer(FactionWarDeclaration warDeclaration)
        {
            if ((*(0x3B0BC8F) & 1) != 0) {
                x19 = warDeclaration;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
                goto L_2104564;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<Faction>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            IL2CPP_RUNTIME_CLASS_INIT(" and others" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("War declared against you by " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("#player#" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Computer" /* string literal */);
            *(0x3B0BC8F) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            L_2104564:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2104660;
            Pixelfactor.IP.Engine.PlayerActiveMessage.ctor(x0);
            MEM64(x0 + 0x20) = "Computer" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), "Computer" /* string literal */);
            MEM64(x0 + 0x90) = "#player#" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x90), "#player#" /* string literal */);
            t1 = Pixelfactor.IP.Engine.Factions.FactionWarDeclarationMessageGenerator.GenerateMessageTextForWarDeclaredOnPlayer(warDeclaration);
            MEM64(x0 + 0x30) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), t1);
            if (warDeclaration == 0) goto L_2104660;
            if (MEM64(warDeclaration + 0x18) == 0) {
                x0 = MEM64(warDeclaration + 0x18);
                goto L_2104660;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.GetShortNameElseLong(MEM64(warDeclaration + 0x18));
            t3 = System.Linq.Enumerable.Any<object>(MEM64(warDeclaration + 0x38));
            if ((t3 & 1) == 0) {
                x19 = t2;
                x20 = x0;
                x8 = "War declared against you by " /* string literal */;
                goto L_2104610;
            }
            x19 = t2;
            x20 = x0;
            x8 = "War declared against you by " /* string literal */;
            x9 = &slot(" and others" /* string literal */);
            goto L_2104620;
            L_2104610:
            x9 = MEM64(typeof(string) + 0xB8);
            L_2104620:
            t4 = System.String.Concat(x8, x19, MEM64(x9));
            MEM64(x20 + 0x60) = t4;
            IL2CPP_WRITE_BARRIER((x20 + 0x60), t4);
            MEM8(x20 + 0x10) = 1;
            return x20;
            L_2104660:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2104D78 Offset: 0x2104D78
        public static PlayerActiveMessage GenerateForWarDeclaredBetweenNpcs(FactionWarDeclaration warDeclaration)
        {
            if ((*(0x3B0BC90) & 1) != 0) {
                x19 = warDeclaration;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
                goto L_2104DD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            IL2CPP_RUNTIME_CLASS_INIT(" declares war on " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("#player#" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Computer" /* string literal */);
            *(0x3B0BC90) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            L_2104DD4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2104EA8;
            Pixelfactor.IP.Engine.PlayerActiveMessage.ctor(x0);
            MEM64(x0 + 0x20) = "Computer" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), "Computer" /* string literal */);
            MEM64(x0 + 0x90) = "#player#" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x90), "#player#" /* string literal */);
            t1 = Pixelfactor.IP.Engine.Factions.FactionWarDeclarationMessageGenerator.GenerateMessageTextForWarDeclaredBetweenNpcs(warDeclaration);
            MEM64(x0 + 0x30) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), t1);
            if (warDeclaration == 0) goto L_2104EA8;
            if (MEM64(warDeclaration + 0x18) == 0) {
                x0 = MEM64(warDeclaration + 0x18);
                goto L_2104EA8;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.GetLongNameElseShort(MEM64(warDeclaration + 0x18));
            if (MEM64(warDeclaration + 0x20) == 0) {
                x0 = t2;
                goto L_2104EA8;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.GetLongNameElseShort(MEM64(warDeclaration + 0x20));
            t4 = System.String.Concat(t2, " declares war on " /* string literal */, t3);
            MEM64(x0 + 0x60) = t4;
            IL2CPP_WRITE_BARRIER((x0 + 0x60), t4);
            MEM8(x0 + 0x10) = 1;
            return x0;
            L_2104EA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2104664 Offset: 0x2104664
        private static string GenerateMessageTextForWarDeclaredOnPlayer(FactionWarDeclaration warDeclaration)
        {
            if ((*(0x3B0BC91) & 1) != 0) {
                x19 = warDeclaration;
                x20 = 0x3b0b000;
                x21 = &slot(typeof(System.Text.StringBuilder));
                goto L_21047AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<Faction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderByDescending<Faction, long>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Faction, long>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Faction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Faction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Text.StringBuilder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Factions.FactionWarDeclarationMessageGenerator.<>c.<GenerateMessageTextForWarDeclaredOnPlayer>b__2_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionWarDeclarationMessageGenerator.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("\t" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Faction \"" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Message received from " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" (leader of " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(":" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("The following factions have also decided to join the war:" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(")" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("\" has declared war on you." /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(") has declared war on you." /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("\"" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" (" /* string literal */);
            *(0x3B0BC91) = 1;
            x20 = 0x3b0b000;
            x21 = &slot(typeof(System.Text.StringBuilder));
            L_21047AC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2104CAC;
            System.Text.StringBuilder.ctor(x0);
            if (warDeclaration == 0) {
                x20 = x0;
                goto L_2104CAC;
            }
            if (MEM64(warDeclaration + 0x18) == 0) {
                x0 = MEM64(warDeclaration + 0x18);
                x20 = x0;
                goto L_2104CAC;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancer(MEM64(warDeclaration + 0x18));
            if (MEM64(warDeclaration + 0x18) == 0) {
                x0 = t1;
                x20 = x0;
                x22 = MEM64(warDeclaration + 0x18);
                goto L_2104CAC;
            }
            if ((t1 & 1) == 0) {
                x20 = x0;
                x21 = MEM64(MEM64(warDeclaration + 0x18) + 0x1C0);
                x22 = MEM64(warDeclaration + 0x18);
                x23 = &slot(methodof(System.Linq.Enumerable.Any<Faction>()));
                x24 = &slot(typeof(Pixelfactor.IP.Engine.FactionExtensions));
                goto L_2104844;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.FactionExtensions) + 0xE0) != 0) {
                x20 = x0;
                x21 = MEM64(MEM64(warDeclaration + 0x18) + 0x1C0);
                x22 = MEM64(warDeclaration + 0x18);
                x23 = &slot(methodof(System.Linq.Enumerable.Any<Faction>()));
                x24 = &slot(typeof(Pixelfactor.IP.Engine.FactionExtensions));
                x25 = &slot(") has declared war on you." /* string literal */);
                x26 = &slot(" (" /* string literal */);
                goto L_2104818;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            x20 = x0;
            x21 = MEM64(MEM64(warDeclaration + 0x18) + 0x1C0);
            x22 = MEM64(warDeclaration + 0x18);
            x23 = &slot(methodof(System.Linq.Enumerable.Any<Faction>()));
            x24 = &slot(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            x25 = &slot(") has declared war on you." /* string literal */);
            x26 = &slot(" (" /* string literal */);
            L_2104818:
            t2 = Pixelfactor.IP.Engine.FactionExtensions.GetDescriptiveFactionName(x22, 0);
            t3 = System.String.Concat(x21, MEM64(x26), t2, MEM64(x25));
            x0 = t3;
            goto L_2104868;
            L_2104844:
            t4 = System.String.Concat("Faction \"" /* string literal */, x21, "\" has declared war on you." /* string literal */);
            x0 = t4;
            L_2104868:
            System.Text.StringBuilder.AppendLine(x20, x0);
            System.Text.StringBuilder.AppendLine(x20);
            t5 = System.Linq.Enumerable.Any<object>(MEM64(warDeclaration + 0x38));
            if ((t5 & 1) == 0) goto L_2104B48;
            System.Text.StringBuilder.AppendLine(x20, "The following factions have also decided to join the war:" /* string literal */);
            if (MEM32(typeof(Pixelfactor.IP.Engine.Factions.FactionWarDeclarationMessageGenerator.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.Factions.FactionWarDeclarationMessageGenerator.<>c);
                x21 = MEM64(warDeclaration + 0x38);
                x25 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionWarDeclarationMessageGenerator.<>c));
                goto L_21048CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Factions.FactionWarDeclarationMessageGenerator.<>c));
            x0 = typeof(Pixelfactor.IP.Engine.Factions.FactionWarDeclarationMessageGenerator.<>c);
            x21 = MEM64(warDeclaration + 0x38);
            x25 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionWarDeclarationMessageGenerator.<>c));
            L_21048CC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x22 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_2104934;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x22 = &slot(typeof(System.Func<Faction, long>));
                goto L_21048F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x25);
            x22 = &slot(typeof(System.Func<Faction, long>));
            L_21048F0:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_2104CAC;
            System.Func<object, long>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.Factions.FactionWarDeclarationMessageGenerator.<>c.<GenerateMessageTextForWarDeclaredOnPlayer>b__2_0()));
            MEM64(MEM64(MEM64(x25) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x25) + 0xB8) + 0x8), x0);
            x22 = x0;
            L_2104934:
            t6 = System.Linq.Enumerable.OrderByDescending<object, long>(x21, x22);
            if (t6 == 0) {
                x0 = t6;
                goto L_2104CAC;
            }
            if (MEM16(MEM64(t6) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Faction>);
                x21 = t6;
                goto L_210498C;
            }
            x0 = t6;
            x1 = typeof(System.Collections.Generic.IEnumerable<Faction>);
            x10 = (MEM64(MEM64(t6) + 0xB0) + 8);
            x21 = t6;
            x8 = MEM64(t6);
            x9 = MEM16(MEM64(t6) + 0x12A);
            L_2104974:
            if (MEM64(x10 - 0x8) == x1) goto L_210499C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2104974;
            }
            L_210498C:
            il2cpp_helper_0xB00148(x21);
            goto L_21049A8;
            L_210499C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21049A8:
            t7 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t7 == 0) {
                x0 = t7;
                x21 = t7;
                x25 = &slot(typeof(System.IDisposable));
                goto L_2104CB0;
            }
            x0 = t7;
            x21 = t7;
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x25 = &slot(typeof(System.IDisposable));
            x26 = &slot(typeof(System.Collections.Generic.IEnumerator<Faction>));
            x27 = &slot("\t" /* string literal */);
            L_21049DC:
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_2104A0C;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_21049F4:
            if (MEM64(x10 - 0x8) == x1) goto L_2104A1C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21049F4;
            }
            L_2104A0C:
            il2cpp_helper_0xB00148(x21);
            goto L_2104A28;
            L_2104A1C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2104A28:
            t8 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_2104AD8;
            }
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x26);
                goto L_2104A68;
            }
            x0 = t8;
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_2104A50:
            if (MEM64(x10 - 0x8) == x1) goto L_2104A78;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2104A50;
            }
            L_2104A68:
            il2cpp_helper_0xB00148(x21);
            goto L_2104A84;
            L_2104A78:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2104A84:
            t9 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = t9;
                goto L_2104AA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = t9;
            L_2104AA4:
            t10 = Pixelfactor.IP.Engine.FactionExtensions.GetDescriptiveFactionNameIncludingPilotName(x22, 0);
            t11 = System.String.Concat(MEM64(x27), t10);
            t12 = System.Text.StringBuilder.AppendLine(x20, t11);
            x0 = t12;
            goto L_21049DC;
            L_2104AD8:
            x22 = 0;
            L_2104ADC:
            if (x21 == 0) goto L_2104B38;
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_2104B10;
            }
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_2104AF8:
            if (MEM64(x10 - 0x8) == x1) goto L_2104B20;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2104AF8;
            }
            L_2104B10:
            il2cpp_helper_0xB00148(x21);
            goto L_2104B2C;
            L_2104B20:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2104B2C:
            t13 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2104B38:
            if (x22 != 0) goto L_2104CB4;
            System.Text.StringBuilder.AppendLine(x20);
            L_2104B48:
            t14 = Pixelfactor.IP.Engine.Factions.FactionWarDeclarationMessageGenerator.GeneratePersonalMessageForPlayerFromAggressor(warDeclaration);
            if (t14 == 0) goto L_2104C88;
            if (MEM64(warDeclaration + 0x18) == 0) {
                x0 = t14;
                goto L_2104CAC;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t14;
                x22 = MEM64(MEM64(warDeclaration + 0x18) + 0x88);
                goto L_2104B7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t14;
            x22 = MEM64(MEM64(warDeclaration + 0x18) + 0x88);
            L_2104B7C:
            t15 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t15 & 1) == 0) goto L_2104C88;
            if (MEM64(warDeclaration + 0x18) == 0) {
                x0 = t15;
                goto L_2104CAC;
            }
            if (MEM64(MEM64(warDeclaration + 0x18) + 0x88) == 0) {
                x0 = MEM64(MEM64(warDeclaration + 0x18) + 0x88);
                goto L_2104CAC;
            }
            t16 = Pixelfactor.IP.Engine.Person.GetNameAndRank(MEM64(MEM64(warDeclaration + 0x18) + 0x88), 1, 1);
            t17 = System.String.Concat("Message received from " /* string literal */, t16, ":" /* string literal */);
            System.Text.StringBuilder.Append(x20, t17);
            if (MEM64(warDeclaration + 0x18) == 0) {
                x0 = MEM64(warDeclaration + 0x18);
                x22 = &slot("Message received from " /* string literal */);
                goto L_2104CAC;
            }
            t18 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancer(MEM64(warDeclaration + 0x18));
            if ((t18 & 1) != 0) goto L_2104C44;
            if (MEM64(warDeclaration + 0x18) == 0) {
                x0 = MEM64(warDeclaration + 0x18);
                x22 = &slot("Message received from " /* string literal */);
                goto L_2104CAC;
            }
            t19 = Pixelfactor.IP.Engine.Factions.Faction.GetShortNameElseLong(MEM64(warDeclaration + 0x18));
            t20 = System.String.Concat(" (leader of " /* string literal */, t19, ")" /* string literal */);
            System.Text.StringBuilder.Append(x20, t20);
            L_2104C44:
            System.Text.StringBuilder.AppendLine(x20);
            System.Text.StringBuilder.AppendLine(x20);
            t21 = System.String.Concat("\"" /* string literal */, x21, "\"" /* string literal */);
            System.Text.StringBuilder.AppendLine(x20, t21);
            L_2104C88:
            goto MEM64(MEM64(x20) + 0x168); // indirect jump / switch
            L_2104CAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2104CB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2104CB4:
            il2cpp_helper_0xAF5570(x22);
            goto L_2104CD4;
            L_2104CD4:
            if (x1 != 1) {
                x23 = x0;
                goto L_2104CF4;
            }
            t22 = __cxa_begin_catch(x0);
            t23 = __cxa_end_catch(t22);
            x0 = t23;
            x22 = MEM64(t22);
            goto L_2104ADC;
            L_2104CF4:
            if (x21 == 0) {
                x22 = 0;
                goto L_2104D54;
            }
            x22 = 0;
            L_2104CFC:
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_2104D2C;
            }
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_2104D14:
            if (MEM64(x10 - 0x8) == x1) goto L_2104D3C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2104D14;
            }
            L_2104D2C:
            il2cpp_helper_0xB00148(x21);
            goto L_2104D48;
            L_2104D3C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2104D48:
            t24 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2104D54:
            if (x22 != 0) goto L_2104D60;
            _Unwind_Resume(x23);
            L_2104D60:
            il2cpp_helper_0xAF5570(x22);
            if (x21 != 0) {
                x23 = x0;
                goto L_2104CFC;
            }
            x23 = x0;
            goto L_2104D54;
        }

        // RVA: 0x2104EAC Offset: 0x2104EAC
        private static string GenerateMessageTextForWarDeclaredBetweenNpcs(FactionWarDeclaration warDeclaration)
        {
            if ((*(0x3B0BC92) & 1) != 0) {
                x19 = 0x3b0b000;
                x20 = warDeclaration;
                x21 = &slot(typeof(System.Text.StringBuilder));
                goto L_2104FA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<Faction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderByDescending<Faction, long>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Faction, long>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Faction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Faction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Text.StringBuilder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Factions.FactionWarDeclarationMessageGenerator.<>c.<GenerateMessageTextForWarDeclaredBetweenNpcs>b__3_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionWarDeclarationMessageGenerator.<>c));
            IL2CPP_RUNTIME_CLASS_INIT(" on " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("War has been declared by " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("\t" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("The following factions have also decided to join " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" in the war:" /* string literal */);
            *(0x3B0BC92) = 1;
            x19 = 0x3b0b000;
            x21 = &slot(typeof(System.Text.StringBuilder));
            L_2104FA0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_210537C;
            System.Text.StringBuilder.ctor(x0);
            if (warDeclaration == 0) {
                x19 = x0;
                goto L_210537C;
            }
            if (MEM64(warDeclaration + 0x18) == 0) {
                x0 = MEM64(warDeclaration + 0x18);
                x19 = x0;
                goto L_210537C;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetLongNameElseShort(MEM64(warDeclaration + 0x18));
            if (MEM64(warDeclaration + 0x20) == 0) {
                x0 = t1;
                x19 = x0;
                goto L_210537C;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.GetLongNameElseShort(MEM64(warDeclaration + 0x20));
            t3 = System.String.Concat("War has been declared by " /* string literal */, t1, " on " /* string literal */, t2);
            System.Text.StringBuilder.AppendLine(x0, t3);
            System.Text.StringBuilder.AppendLine(x0);
            t4 = System.Linq.Enumerable.Any<object>(MEM64(warDeclaration + 0x38));
            if ((t4 & 1) == 0) {
                x19 = x0;
                goto L_2105340;
            }
            if (MEM64(warDeclaration + 0x18) == 0) {
                x0 = MEM64(warDeclaration + 0x18);
                x19 = x0;
                x21 = t1;
                x23 = &slot(" on " /* string literal */);
                goto L_210537C;
            }
            t5 = Pixelfactor.IP.Engine.Factions.Faction.GetLongNameElseShort(MEM64(warDeclaration + 0x18));
            t6 = System.String.Concat("The following factions have also decided to join " /* string literal */, t5, " in the war:" /* string literal */);
            System.Text.StringBuilder.AppendLine(x0, t6);
            if (MEM32(typeof(Pixelfactor.IP.Engine.Factions.FactionWarDeclarationMessageGenerator.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.Factions.FactionWarDeclarationMessageGenerator.<>c);
                x19 = x0;
                x20 = MEM64(warDeclaration + 0x38);
                x23 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionWarDeclarationMessageGenerator.<>c));
                goto L_21050AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Factions.FactionWarDeclarationMessageGenerator.<>c));
            x0 = typeof(Pixelfactor.IP.Engine.Factions.FactionWarDeclarationMessageGenerator.<>c);
            x19 = x0;
            x20 = MEM64(warDeclaration + 0x38);
            x23 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionWarDeclarationMessageGenerator.<>c));
            L_21050AC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2105114;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<Faction, long>));
                goto L_21050D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<Faction, long>));
            L_21050D0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_210537C;
            System.Func<object, long>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.Factions.FactionWarDeclarationMessageGenerator.<>c.<GenerateMessageTextForWarDeclaredBetweenNpcs>b__3_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x10), x0);
            x21 = x0;
            L_2105114:
            t7 = System.Linq.Enumerable.OrderByDescending<object, long>(x20, x21);
            if (t7 == 0) {
                x0 = t7;
                goto L_210537C;
            }
            if (MEM16(MEM64(t7) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Faction>);
                x20 = t7;
                goto L_210516C;
            }
            x0 = t7;
            x1 = typeof(System.Collections.Generic.IEnumerable<Faction>);
            x10 = (MEM64(MEM64(t7) + 0xB0) + 8);
            x20 = t7;
            x8 = MEM64(t7);
            x9 = MEM16(MEM64(t7) + 0x12A);
            L_2105154:
            if (MEM64(x10 - 0x8) == x1) goto L_210517C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2105154;
            }
            L_210516C:
            il2cpp_helper_0xB00148(x20);
            goto L_2105188;
            L_210517C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2105188:
            t8 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t8 == 0) {
                x0 = t8;
                x20 = t8;
                x23 = &slot(typeof(System.IDisposable));
                goto L_2105380;
            }
            x0 = t8;
            x20 = t8;
            x22 = &slot(typeof(System.Collections.IEnumerator));
            x23 = &slot(typeof(System.IDisposable));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<Faction>));
            x25 = &slot(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            x26 = &slot("\t" /* string literal */);
            L_21051C4:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21051F4;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21051DC:
            if (MEM64(x10 - 0x8) == x1) goto L_2105204;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21051DC;
            }
            L_21051F4:
            il2cpp_helper_0xB00148(x20);
            goto L_2105210;
            L_2105204:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2105210:
            t9 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_21052C0;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_2105250;
            }
            x0 = t9;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_2105238:
            if (MEM64(x10 - 0x8) == x1) goto L_2105260;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2105238;
            }
            L_2105250:
            il2cpp_helper_0xB00148(x20);
            goto L_210526C;
            L_2105260:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_210526C:
            t10 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t10;
                goto L_210528C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t10;
            L_210528C:
            t11 = Pixelfactor.IP.Engine.FactionExtensions.GetDescriptiveFactionNameIncludingPilotName(x21, 0);
            t12 = System.String.Concat(MEM64(x26), t11);
            t13 = System.Text.StringBuilder.AppendLine(x19, t12);
            x0 = t13;
            goto L_21051C4;
            L_21052C0:
            if (x20 == 0) {
                x21 = 0;
                x22 = 6;
                goto L_2105324;
            }
            x21 = 0;
            x22 = 6;
            L_21052CC:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_21052FC;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21052E4:
            if (MEM64(x10 - 0x8) == x1) goto L_210530C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21052E4;
            }
            L_21052FC:
            il2cpp_helper_0xB00148(x20);
            goto L_2105318;
            L_210530C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2105318:
            t14 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t14;
            L_2105324:
            if (x21 != 0) goto L_2105384;
            if (x22 == 6) goto L_2105334;
            if (x22 != 0) goto L_2105364;
            L_2105334:
            System.Text.StringBuilder.AppendLine(x19);
            L_2105340:
            goto MEM64(MEM64(x19) + 0x168); // indirect jump / switch
            L_2105364:
            return x0;
            L_210537C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2105380:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2105384:
            il2cpp_helper_0xAF5570(x21);
            goto L_21053A4;
            L_21053A4:
            if (x1 != 1) {
                x22 = x0;
                goto L_21053CC;
            }
            t15 = __cxa_begin_catch(x0);
            t16 = __cxa_end_catch(t15);
            if (x20 != 0) {
                x0 = t16;
                x21 = MEM64(t15);
                x22 = 0;
                goto L_21052CC;
            }
            x0 = t16;
            x21 = MEM64(t15);
            x22 = 0;
            goto L_2105324;
            L_21053CC:
            if (x20 == 0) {
                x21 = 0;
                goto L_210542C;
            }
            x21 = 0;
            L_21053D4:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_2105404;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21053EC:
            if (MEM64(x10 - 0x8) == x1) goto L_2105414;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21053EC;
            }
            L_2105404:
            il2cpp_helper_0xB00148(x20);
            goto L_2105420;
            L_2105414:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2105420:
            t17 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_210542C:
            if (x21 != 0) goto L_2105438;
            _Unwind_Resume(x22);
            L_2105438:
            il2cpp_helper_0xAF5570(x21);
            if (x20 != 0) {
                x22 = x0;
                goto L_21053D4;
            }
            x22 = x0;
            goto L_210542C;
        }

        // RVA: 0x2105450 Offset: 0x2105450
        private static string GeneratePersonalMessageForPlayerFromAggressor(FactionWarDeclaration warDeclaration)
        {
            if ((*(0x3B0BC93) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x20 = warDeclaration;
                goto L_2105498;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            *(0x3B0BC93) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2105498:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_21054A8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_21054A8:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_21054C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_21054C8:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21054DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21054DC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2105598;
            if (warDeclaration == 0) goto L_2105598;
            if (MEM64(warDeclaration + 0x18) == 0) goto L_2105598;
            if (MEM8(x23 + 0x7FB) != 0) {
                x20 = MEM64(warDeclaration + 0x18);
                x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x1A8);
                x22 = MEM64(MEM64(warDeclaration + 0x18) + 0x88);
                goto L_2105518;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x23 + 0x7FB) = 1;
            x0 = MEM64(x19);
            x20 = MEM64(warDeclaration + 0x18);
            x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x1A8);
            x22 = MEM64(MEM64(warDeclaration + 0x18) + 0x88);
            L_2105518:
            if (MEM32(x0 + 0xE0) != 0) goto L_2105528;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_2105528:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2105598;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            Pixelfactor.IP.Engine.Factions.Faction.GetOpinion(x20, t1);
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), methodof(System.Nullable<float>..ctor()));
            if (x21 == 0) goto L_2105598;
            t2 = Pixelfactor.IP.Engine.Dialog.AdvDialogController.GetMessaage(x21, 1, x20, x22, 0);
            return t2;
            L_2105598:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x210559C Offset: 0x210559C
        public static void GenerateAndSendForWarDeclaredOnPlayer(FactionWarDeclaration warDeclaration)
        {
            if ((*(0x3B0BC94) & 1) != 0) {
                x19 = warDeclaration;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21055D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BC94) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21055D0:
            t1 = Pixelfactor.IP.Engine.Factions.FactionWarDeclarationMessageGenerator.GenerateForWarDeclaredOnPlayer(warDeclaration);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t1;
                goto L_21055F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t1;
            L_21055F0:
            if (*(0x3B067FB) != 0) goto L_2105610;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2105610:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2105624;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2105624:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2105654;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
                goto L_2105654;
            }
            Pixelfactor.IP.Engine.GamePlayer.AddMessage(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0), x19, 1, 1); // tail call
            return;
            L_2105654:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2105658 Offset: 0x2105658
        public static void GenerateAndSendForWarDeclaredBetweenNpcs(FactionWarDeclaration warDeclaration)
        {
            if ((*(0x3B0BC95) & 1) != 0) {
                x19 = warDeclaration;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_210568C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BC95) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_210568C:
            t1 = Pixelfactor.IP.Engine.Factions.FactionWarDeclarationMessageGenerator.GenerateForWarDeclaredBetweenNpcs(warDeclaration);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t1;
                goto L_21056AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t1;
            L_21056AC:
            if (*(0x3B067FB) != 0) goto L_21056CC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21056CC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21056E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21056E0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2105710;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
                goto L_2105710;
            }
            Pixelfactor.IP.Engine.GamePlayer.AddMessage(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0), x19, 1, 0); // tail call
            return;
            L_2105710:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2105714 Offset: 0x2105714
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
