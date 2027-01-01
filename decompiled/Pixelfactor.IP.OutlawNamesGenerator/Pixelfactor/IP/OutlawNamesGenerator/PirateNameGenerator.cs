// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.OutlawNamesGenerator.dll
// Namespace: Pixelfactor.IP.OutlawNamesGenerator
// TypeDefIndex: 11627
// ============================================================================
namespace Pixelfactor.IP.OutlawNamesGenerator
{
    public class PirateNameGenerator
    {
        // ---- Fields ----
        private static StringBuilder stringBuilder; // 0x0
        private static TextInfo textInfo; // 0x8

        // ---- Methods ----

        // RVA: 0x1D7ECE0 Offset: 0x1D7ECE0
        public static GeneratedPirateName GenerateName(PirateNameData pirateNameData, Nullable<int> personCount, GenderChoice genderChoice, float probabilityOfAdjective)
        {
            if ((*(0x3B09D9B) & 1) != 0) {
                f8 = f0;
                x1 = personCount;
                x19 = genderChoice;
                x2 = genderChoice;
                x20 = personCount;
                x22 = pirateNameData;
                x23 = &slot(typeof(Pixelfactor.IP.OutlawNamesGenerator.PirateNameGenerator.<>c__DisplayClass2_0));
                x3 = probabilityOfAdjective;
                goto L_1D7EE18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<PirateGroupName>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<PirateName>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<string>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<PirateGroupName>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<PirateName>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<string>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<PirateName, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<string, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<PirateGroupName, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.OutlawNamesGenerator.GeneratedPirateName));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.OutlawNamesGenerator.PirateNameGenerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.OutlawNamesGenerator.PirateNameGenerator.<>c__DisplayClass2_0.<GenerateName>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.OutlawNamesGenerator.PirateNameGenerator.<>c__DisplayClass2_0.<GenerateName>b__1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.OutlawNamesGenerator.PirateNameGenerator.<>c__DisplayClass2_0.<GenerateName>b__2()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.OutlawNamesGenerator.PirateNameGenerator.<>c__DisplayClass2_0));
            IL2CPP_RUNTIME_CLASS_INIT(" " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("" /* string literal */);
            *(0x3B09D9B) = 1;
            f8 = f0;
            x23 = &slot(typeof(Pixelfactor.IP.OutlawNamesGenerator.PirateNameGenerator.<>c__DisplayClass2_0));
            L_1D7EE18:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1D7F3EC;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = personCount;
            MEM32((x0 + 0x10) + 0x8) = genderChoice;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.OutlawNamesGenerator.GeneratedPirateName));
            if (x0 == 0) goto L_1D7F3EC;
            System.Object.ctor(x0);
            if (MEM32(typeof(Pixelfactor.IP.OutlawNamesGenerator.PirateNameGenerator) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.OutlawNamesGenerator.PirateNameGenerator);
                x19 = x0;
                x21 = (x0 + 0x10);
                x24 = x0;
                x26 = &slot(typeof(Pixelfactor.IP.OutlawNamesGenerator.PirateNameGenerator));
                goto L_1D7EE78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.OutlawNamesGenerator.PirateNameGenerator));
            x0 = typeof(Pixelfactor.IP.OutlawNamesGenerator.PirateNameGenerator);
            x19 = x0;
            x21 = (x0 + 0x10);
            x24 = x0;
            x26 = &slot(typeof(Pixelfactor.IP.OutlawNamesGenerator.PirateNameGenerator));
            L_1D7EE78:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_1D7F3EC;
            }
            System.Text.StringBuilder.set_Length(MEM64(MEM64(x0 + 0xB8)), 0);
            if (MEM8(x21) == 0) {
                x27 = &slot("" /* string literal */);
                goto L_1D7EF18;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                x27 = &slot("" /* string literal */);
                goto L_1D7EEB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            x27 = &slot("" /* string literal */);
            L_1D7EEB4:
            if (pirateNameData == 0) goto L_1D7F3EC;
            t1 = System.Nullable<int>.get_Value(x21);
            if (MEM64(pirateNameData + 0x28) == 0) {
                x0 = t1;
                goto L_1D7F3EC;
            }
            if ((t1 - 1) >= MEM32(MEM64(pirateNameData + 0x28) + 0x18)) {
                x0 = t1;
                goto L_1D7F3F0;
            }
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = t1;
                goto L_1D7F3EC;
            }
            t2 = System.Globalization.TextInfo.ToTitleCase(MEM64(MEM64(x0 + 0xB8) + 0x8), (MEM64((MEM64(pirateNameData + 0x28) + (t1 - 1)) + 0x20) == 0 ? MEM64(x27) : MEM64((MEM64(pirateNameData + 0x28) + (t1 - 1)) + 0x20)));
            x20 = t2;
            goto L_1D7EF20;
            L_1D7EF18:
            if (pirateNameData == 0) goto L_1D7F3EC;
            x20 = 0;
            L_1D7EF20:
            il2cpp_helper_0xB0EBB0(typeof(System.Func<PirateName, bool>));
            if (x0 == 0) goto L_1D7F3EC;
            System.Func<object, bool>.ctor(x0, x24, methodof(Pixelfactor.IP.OutlawNamesGenerator.PirateNameGenerator.<>c__DisplayClass2_0.<GenerateName>b__0()));
            t3 = System.Linq.Enumerable.Where<object>(MEM64(pirateNameData + 0x20), x0);
            t4 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(t3);
            MEM64(x24 + 0x20) = t4;
            IL2CPP_WRITE_BARRIER((x24 + 0x20), t4);
            if (MEM64((x24 + 0x20)) == 0) goto L_1D7F3EC;
            if (MEM32(MEM64((x24 + 0x20)) + 0x10) == 2) {
                x21 = (x24 + 0x20);
                goto L_1D7EFBC;
            }
            if (MEM32(MEM64((x24 + 0x20)) + 0x10) != 0) {
                x21 = (x24 + 0x20);
                goto L_1D7F020;
            }
            t5 = UnityEngine.Random.get_value();
            if (t5 >= 0) {
                x21 = (x24 + 0x20);
                x23 = 0;
                goto L_1D7F024;
            }
            x21 = (x24 + 0x20);
            L_1D7EFBC:
            il2cpp_helper_0xB0EBB0(typeof(System.Func<string, bool>));
            if (x0 == 0) goto L_1D7F3EC;
            System.Func<object, bool>.ctor(x0, x24, methodof(Pixelfactor.IP.OutlawNamesGenerator.PirateNameGenerator.<>c__DisplayClass2_0.<GenerateName>b__1()));
            t6 = System.Linq.Enumerable.Where<object>(MEM64(pirateNameData + 0x10), x0);
            t7 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(t6);
            x23 = t7;
            goto L_1D7F024;
            L_1D7F020:
            x23 = 0;
            L_1D7F024:
            t8 = System.String.IsNullOrWhiteSpace(x23);
            if ((t8 & 1) != 0) goto L_1D7F068;
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_1D7F048;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_1D7F048:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_1D7F3EC;
            }
            System.Text.StringBuilder.Append(MEM64(MEM64(x0 + 0xB8)), (x23 == 0 ? MEM64(x27) : x23));
            L_1D7F068:
            t9 = UnityEngine.Random.get_value();
            if (MEM32(x24 + 0x18) == 0) {
                f8 = t9;
                x25 = &slot(" " /* string literal */);
                x28 = &slot("-" /* string literal */);
                x8 = MEM64(x24 + 0x20);
                goto L_1D7F0A0;
            }
            if (MEM64(x24 + 0x20) == 0) goto L_1D7F3EC;
            if (MEM32(MEM64(x24 + 0x20) + 0x28) != 0) {
                f8 = t9;
                x25 = &slot(" " /* string literal */);
                x28 = &slot("-" /* string literal */);
                x8 = MEM64(x24 + 0x20);
                goto L_1D7F0A4;
            }
            x28 = &slot("-" /* string literal */);
            goto L_1D7F0CC;
            L_1D7F0A0:
            if (x8 == 0) goto L_1D7F3EC;
            L_1D7F0A4:
            if (MEM64(x8 + 0x18) == 0) {
                x0 = MEM64(x8 + 0x18);
                goto L_1D7F3EC;
            }
            t10 = System.String.Contains(MEM64(x8 + 0x18), MEM64(x28));
            if (f8 >= 0) goto L_1D7F19C;
            if ((t10 & 1) != 0) goto L_1D7F19C;
            L_1D7F0CC:
            il2cpp_helper_0xB0EBB0(typeof(System.Func<PirateGroupName, bool>));
            if (x0 == 0) goto L_1D7F3EC;
            System.Func<object, bool>.ctor(x0, x24, methodof(Pixelfactor.IP.OutlawNamesGenerator.PirateNameGenerator.<>c__DisplayClass2_0.<GenerateName>b__2()));
            t11 = System.Linq.Enumerable.Where<object>(MEM64(pirateNameData + 0x18), x0);
            t12 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(t11);
            if (t12 == 0) goto L_1D7F1B0;
            t13 = System.String.IsNullOrWhiteSpace(x23);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = MEM64(t12 + 0x10);
                x24 = t12;
                x25 = t13;
                x8 = MEM64(x26);
                goto L_1D7F15C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = MEM64(t12 + 0x10);
            x24 = t12;
            x25 = t13;
            x8 = MEM64(x26);
            L_1D7F15C:
            if ((x25 & 1) == 0) {
                x0 = MEM64(MEM64(x8 + 0xB8));
                goto L_1D7F230;
            }
            if (MEM64(x21) == 0) {
                x0 = MEM64(MEM64(x8 + 0xB8));
                goto L_1D7F3EC;
            }
            if (MEM64(MEM64(x8 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x8 + 0xB8));
                goto L_1D7F3EC;
            }
            System.Text.StringBuilder.Append(MEM64(MEM64(x8 + 0xB8)), MEM64(MEM64(x21) + 0x18));
            x1 = MEM64(x24 + 0x10);
            x24 = MEM64(MEM64(MEM64(x26) + 0xB8));
            x25 = &slot(" " /* string literal */);
            goto L_1D7F290;
            L_1D7F19C:
            t14 = System.String.IsNullOrWhiteSpace(x23);
            if ((t14 & 1) == 0) goto L_1D7F1C8;
            goto L_1D7F1F4;
            L_1D7F1B0:
            t15 = System.String.IsNullOrWhiteSpace(x23);
            if ((t15 & 1) != 0) {
                x25 = &slot(" " /* string literal */);
                goto L_1D7F1F4;
            }
            x25 = &slot(" " /* string literal */);
            L_1D7F1C8:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_1D7F1DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_1D7F1DC:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_1D7F3EC;
            }
            System.Text.StringBuilder.Append(MEM64(MEM64(x0 + 0xB8)), MEM64(x25));
            L_1D7F1F4:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_1D7F208;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_1D7F208:
            if (MEM64(x21) == 0) goto L_1D7F3EC;
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_1D7F3EC;
            }
            System.Text.StringBuilder.Append(MEM64(MEM64(x0 + 0xB8)), MEM64(MEM64(x21) + 0x20));
            x22 = 0;
            goto L_1D7F2B0;
            L_1D7F230:
            if (x0 == 0) goto L_1D7F3EC;
            t16 = System.Text.StringBuilder.Append(x0, MEM64(x28));
            if (MEM64(x21) == 0) {
                x0 = t16;
                goto L_1D7F3EC;
            }
            if (MEM64(MEM64(x21) + 0x18) == 0) {
                x0 = MEM64(MEM64(x21) + 0x18);
                goto L_1D7F3EC;
            }
            t17 = System.String.ToLower(MEM64(MEM64(x21) + 0x18));
            if (MEM64(MEM64(MEM64(x26) + 0xB8)) == 0) {
                x0 = t17;
                goto L_1D7F3EC;
            }
            System.Text.StringBuilder.Append(MEM64(MEM64(MEM64(x26) + 0xB8)), t17);
            x1 = MEM64(x24 + 0x10);
            x24 = MEM64(MEM64(MEM64(x26) + 0xB8));
            x25 = &slot(" " /* string literal */);
            L_1D7F290:
            t18 = System.String.Concat(MEM64(x25), x1);
            if (x24 == 0) {
                x0 = t18;
                goto L_1D7F3EC;
            }
            System.Text.StringBuilder.Append(x24, t18);
            L_1D7F2B0:
            t19 = System.String.IsNullOrWhiteSpace(x23);
            if ((t19 & 1) != 0) {
                x0 = t19;
                goto L_1D7F2D0;
            }
            t20 = System.String.IsNullOrWhiteSpace(x22);
            if ((t20 & 1) == 0) goto L_1D7F2EC;
            x0 = t20;
            L_1D7F2D0:
            if (MEM64(x21) == 0) goto L_1D7F3EC;
            if (MEM64(MEM64(x21) + 0x20) == 0) {
                x1 = MEM64(MEM64(x21) + 0x20);
                goto L_1D7F3EC;
            }
            if (MEM32(MEM64(MEM64(x21) + 0x20) + 0x10) <= 9) {
                x1 = MEM64(MEM64(x21) + 0x20);
                goto L_1D7F320;
            }
            x1 = MEM64(MEM64(x21) + 0x20);
            L_1D7F2EC:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_1D7F300;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_1D7F300:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_1D7F3EC;
            }
            t21 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8))) + 0x168))(MEM64(MEM64(x0 + 0xB8)), MEM64(MEM64(MEM64(MEM64(x0 + 0xB8))) + 0x170), x2, x3, x4, x5, x6, x7);
            t22 = Pixelfactor.IP.OutlawNamesGenerator.PirateNameGenerator.CreateAbbeviatedShortName(t21);
            x1 = t22;
            L_1D7F320:
            MEM64(x19 + 0x18) = x1;
            IL2CPP_WRITE_BARRIER((x19 + 0x18), x1);
            t23 = System.String.IsNullOrWhiteSpace(x20);
            if ((t23 & 1) != 0) goto L_1D7F38C;
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_1D7F350;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_1D7F350:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_1D7F3EC;
            }
            System.Text.StringBuilder.Insert(MEM64(MEM64(x0 + 0xB8)), 0, MEM64(x25));
            if (MEM64(MEM64(MEM64(x26) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(MEM64(x26) + 0xB8));
                goto L_1D7F3EC;
            }
            System.Text.StringBuilder.Insert(MEM64(MEM64(MEM64(x26) + 0xB8)), 0, x20);
            L_1D7F38C:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_1D7F3A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_1D7F3A0:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_1D7F3EC;
            }
            t24 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8))) + 0x168))(MEM64(MEM64(x0 + 0xB8)), MEM64(MEM64(MEM64(MEM64(x0 + 0xB8))) + 0x170), x2, x3, x4, x5, x6, x7);
            MEM64(x19 + 0x10) = t24;
            IL2CPP_WRITE_BARRIER((x19 + 0x10), t24);
            return x19;
            L_1D7F3EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D7F3F0:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1D7F3FC Offset: 0x1D7F3FC
        private static string CreateAbbeviatedShortName(string name)
        {
            if ((*(0x3B09D9C) & 1) != 0) {
                x0 = name;
                x19 = name;
                goto L_1D7F468;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(char[]));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<string, char>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToArray<char>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<string, char>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.OutlawNamesGenerator.PirateNameGenerator.<>c.<CreateAbbeviatedShortName>b__3_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.OutlawNamesGenerator.PirateNameGenerator.<>c));
            *(0x3B09D9C) = 1;
            L_1D7F468:
            if (name == 0) goto L_1D7F5C8;
            t1 = System.String.Contains(name, 0x20);
            if ((t1 & 1) != 0) goto L_1D7F494;
            t2 = System.String.Contains(name, 0x2d);
            if ((t2 & 1) == 0) goto L_1D7F5B4;
            L_1D7F494:
            il2cpp_helper_0xB0E9F0(typeof(char[]));
            if (x0 == 0) goto L_1D7F5C8;
            if (MEM32(x0 + 0x18) == 0) {
                x1 = x0;
                goto L_1D7F5CC;
            }
            MEM16(x0 + 0x20) = 0x20;
            if (MEM32(x0 + 0x18) == 1) {
                x1 = x0;
                goto L_1D7F5CC;
            }
            MEM16(x0 + 0x22) = 0x2d;
            t3 = System.String.Split(name, x0, 1);
            if (MEM32(typeof(Pixelfactor.IP.OutlawNamesGenerator.PirateNameGenerator.<>c) + 0xE0) != 0) {
                x19 = t3;
                x22 = &slot(typeof(Pixelfactor.IP.OutlawNamesGenerator.PirateNameGenerator.<>c));
                x8 = typeof(Pixelfactor.IP.OutlawNamesGenerator.PirateNameGenerator.<>c);
                goto L_1D7F504;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.OutlawNamesGenerator.PirateNameGenerator.<>c));
            x19 = t3;
            x22 = &slot(typeof(Pixelfactor.IP.OutlawNamesGenerator.PirateNameGenerator.<>c));
            x8 = typeof(Pixelfactor.IP.OutlawNamesGenerator.PirateNameGenerator.<>c);
            L_1D7F504:
            if (MEM64(MEM64(x8 + 0xB8) + 0x8) != 0) {
                x20 = MEM64(MEM64(x8 + 0xB8) + 0x8);
                goto L_1D7F570;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<string, char>));
                goto L_1D7F52C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x20 = &slot(typeof(System.Func<string, char>));
            x8 = MEM64(x22);
            L_1D7F52C:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1D7F5C8;
            System.Func<object, char>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.OutlawNamesGenerator.PirateNameGenerator.<>c.<CreateAbbeviatedShortName>b__3_0()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x8), x0);
            x20 = x0;
            L_1D7F570:
            t4 = System.Linq.Enumerable.Select<object, char>(x19, x20);
            t5 = System.Linq.Enumerable.ToArray<char>(t4);
            return System.String.CreateString(0, t5); // tail call
            L_1D7F5B4:
            return x19;
            L_1D7F5C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D7F5CC:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1D7F5D0 Offset: 0x1D7F5D0
        private static bool CanMixGroupGenderWithNameGender(GenderChoice preference, GenderChoice nameGender, GenderChoice groupGender)
        {
            return ((preference == 0 ? 0 : (nameGender == 0 ? preference : 0)) == groupGender ? 1 : 0);
        }

        // RVA: 0x1D7F5EC Offset: 0x1D7F5EC
        private static bool CanUseAdjective(string prefix, PirateName pirateName)
        {
            if (prefix == 0) {
                x0 = prefix;
                x1 = pirateName;
                goto L_1D7F678;
            }
            if (MEM32(prefix + 0x10) < 3) goto L_1D7F66C;
            if (pirateName == 0) goto L_1D7F678;
            if (MEM64(pirateName + 0x18) == 0) goto L_1D7F678;
            if (MEM32(MEM64(pirateName + 0x18) + 0x10) < 3) goto L_1D7F66C;
            t1 = System.String.Substring(prefix, 0, 3);
            if (MEM64(pirateName + 0x18) == 0) {
                x0 = t1;
                goto L_1D7F678;
            }
            t2 = System.String.Substring(MEM64(pirateName + 0x18), 0, 3);
            t3 = System.String.Equals(t1, t2, 3);
            if ((t3 & 1) != 0) {
                x0 = 0;
                goto L_1D7F670;
            }
            L_1D7F66C:
            x0 = 1;
            L_1D7F670:
            return x0;
            L_1D7F678:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D7F67C Offset: 0x1D7F67C
        public List<GeneratedPirateName> Generate(PirateNameData pirateNameData, int numberToGenerate = 64)
        {
            if ((*(0x3B09D9D) & 1) != 0) {
                x1 = pirateNameData;
                x19 = numberToGenerate;
                x2 = numberToGenerate;
                x20 = pirateNameData;
                x22 = &slot(typeof(System.Collections.Generic.List<GeneratedPirateName>));
                goto L_1D7F74C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Globalization.CultureInfo));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<string>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<string>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<string>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.HashSet<string>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<GeneratedPirateName>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<GeneratedPirateName>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<GeneratedPirateName>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<GeneratedPirateName>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.OutlawNamesGenerator.PirateNameGenerator));
            IL2CPP_RUNTIME_CLASS_INIT("en-GB" /* string literal */);
            *(0x3B09D9D) = 1;
            x22 = &slot(typeof(System.Collections.Generic.List<GeneratedPirateName>));
            L_1D7F74C:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1D7F930;
            System.Collections.Generic.List<object>.ctor(x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.HashSet<string>));
            if (x0 == 0) goto L_1D7F930;
            System.Collections.Generic.HashSet<object>.ctor(x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Globalization.CultureInfo));
            if (x0 == 0) goto L_1D7F930;
            System.Globalization.CultureInfo.ctor(x0, "en-GB" /* string literal */, 0);
            t1 = INDIRECT_CALL(MEM64(MEM64(x0) + 0x1D8))(x0, MEM64(MEM64(x0) + 0x1E0), x2, x3, x4, x5, x6, x7);
            if (MEM32(x0 + 0x18) >= numberToGenerate) {
                x21 = x0;
                goto L_1D7F90C;
            }
            f8 = *(0x2ADDBE0);
            f9 = *(0x2ADDC50);
            x21 = x0;
            x22 = x0;
            x24 = &slot(methodof(System.Nullable<int>..ctor()));
            x25 = &slot(typeof(Pixelfactor.IP.OutlawNamesGenerator.PirateNameGenerator));
            x26 = &slot(methodof(System.Collections.Generic.HashSet<string>.Contains()));
            x27 = &slot(methodof(System.Collections.Generic.HashSet<string>.Add()));
            x28 = &slot(methodof(System.Collections.Generic.List<GeneratedPirateName>.Add()));
            L_1D7F818:
            t2 = UnityEngine.Random.get_value();
            if (t2 >= 0) {
                x23 = 0;
                goto L_1D7F854;
            }
            t3 = UnityEngine.Random.Range(2, 5);
            local_18 = 0;
            System.Nullable<int>.ctor((sp + 0x18), t3);
            x23 = 0;
            L_1D7F854:
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_1D7F864;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1D7F864:
            t4 = Pixelfactor.IP.OutlawNamesGenerator.PirateNameGenerator.GenerateName(pirateNameData, x23, 0, x3);
            if (t4 == 0) {
                x0 = t4;
                goto L_1D7F930;
            }
            t5 = System.Collections.Generic.HashSet<object>.Contains(x22, MEM64(t4 + 0x10));
            if ((t5 & 1) != 0) goto L_1D7F900;
            t6 = System.Collections.Generic.HashSet<object>.Add(x22, MEM64(t4 + 0x10));
            MEM32(x21 + 0x1C) = (MEM32(x21 + 0x1C) + 1);
            if (MEM64(x21 + 0x10) == 0) {
                x0 = t6;
                goto L_1D7F930;
            }
            if (MEM64(x21 + 0x18) >= MEM32(MEM64(x21 + 0x10) + 0x18)) {
                x23 = t4;
                x9 = MEM64(x28);
                goto L_1D7F8E8;
            }
            MEM32(x21 + 0x18) = (MEM64(x21 + 0x18) + 1);
            MEM64((MEM64(x21 + 0x10) + MEM64(x21 + 0x18)) + 0x20) = t4;
            IL2CPP_WRITE_BARRIER(((MEM64(x21 + 0x10) + MEM64(x21 + 0x18)) + 0x20), t4);
            goto L_1D7F900;
            L_1D7F8E8:
            System.Collections.Generic.List<object>.AddWithResize(x21, x23);
            L_1D7F900:
            if (MEM32(x21 + 0x18) < numberToGenerate) goto L_1D7F818;
            L_1D7F90C:
            return x21;
            L_1D7F930:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D7F934 Offset: 0x1D7F934
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }

        // RVA: 0x1D7F93C Offset: 0x1D7F93C
        private static void .cctor()
        {
            if ((*(0x3B09D9E) & 1) != 0) {
                x20 = &slot(typeof(System.Text.StringBuilder));
                goto L_1D7F990;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Globalization.CultureInfo));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.OutlawNamesGenerator.PirateNameGenerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Text.StringBuilder));
            IL2CPP_RUNTIME_CLASS_INIT("en-GB" /* string literal */);
            *(0x3B09D9E) = 1;
            x20 = &slot(typeof(System.Text.StringBuilder));
            L_1D7F990:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1D7FA2C;
            System.Text.StringBuilder.ctor(x0);
            MEM64(MEM64(typeof(Pixelfactor.IP.OutlawNamesGenerator.PirateNameGenerator) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.OutlawNamesGenerator.PirateNameGenerator) + 0xB8), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Globalization.CultureInfo));
            if (x0 == 0) goto L_1D7FA2C;
            System.Globalization.CultureInfo.ctor(x0, "en-GB" /* string literal */, 0);
            t1 = INDIRECT_CALL(MEM64(MEM64(x0) + 0x1D8))(x0, MEM64(MEM64(x0) + 0x1E0), x2, x3, x4, x5, x6, x7);
            MEM64(MEM64(typeof(Pixelfactor.IP.OutlawNamesGenerator.PirateNameGenerator) + 0xB8) + 0x8) = t1;
            IL2CPP_WRITE_BARRIER((MEM64(typeof(Pixelfactor.IP.OutlawNamesGenerator.PirateNameGenerator) + 0xB8) + 0x8), t1); // tail call
            return;
            L_1D7FA2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
