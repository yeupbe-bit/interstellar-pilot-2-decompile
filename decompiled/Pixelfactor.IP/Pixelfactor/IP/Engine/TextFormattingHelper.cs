// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1387
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public static class TextFormattingHelper
    {
        // ---- Fields ----
        private static StringBuilder stringBuilder; // 0x0

        // ---- Methods ----

        // RVA: 0x1FD7924 Offset: 0x1FD7924
        public static string GetColouredSceneNameAndDistance(Sector sector, Sector currentSector)
        {
            if ((*(0x3B0B2DB) & 1) != 0) {
                x19 = currentSector;
                x20 = sector;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
                goto L_1FD7968;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            *(0x3B0B2DB) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            L_1FD7968:
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.ColorBySecurity(sector);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f10 = f2;
                f11 = f3;
                f8 = f0;
                f9 = f1;
                goto L_1FD7994;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f10 = f2;
            f11 = f3;
            f8 = f0;
            f9 = f1;
            L_1FD7994:
            Pixelfactor.IP.Engine.TextFormattingHelper.GetSectorNameAndDistance(sector, currentSector);
            return Pixelfactor.IP.UnityRichTextHelper.Color(x0, 0); // tail call
        }

        // RVA: 0x1FD7AB8 Offset: 0x1FD7AB8
        public static Color GetSectorColourForPlayer(Sector sector)
        {
            return Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.ColorBySecurity(sector); // tail call
        }

        // RVA: 0x1FD7AC0 Offset: 0x1FD7AC0
        public static string GetColouredSceneName(Sector sector)
        {
            if ((*(0x3B0B2DC) & 1) != 0) {
                x19 = sector;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1FD7B08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("[Unknown sector]" /* string literal */);
            *(0x3B0B2DC) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1FD7B08:
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.ColorBySecurity(sector);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                f10 = f2;
                f11 = f3;
                f8 = f0;
                f9 = f1;
                goto L_1FD7B34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            f10 = f2;
            f11 = f3;
            f8 = f0;
            f9 = f1;
            L_1FD7B34:
            t1 = UnityEngine.Object.op_Inequality(sector, 0);
            if ((t1 & 1) == 0) goto L_1FD7B54;
            if (sector == 0) {
                x0 = t1;
                goto L_1FD7B88;
            }
            x8 = (sector + 0xb0);
            goto L_1FD7B5C;
            L_1FD7B54:
            x8 = &slot("[Unknown sector]" /* string literal */);
            L_1FD7B5C:
            return Pixelfactor.IP.UnityRichTextHelper.Color(MEM64(x8), 0); // tail call
            L_1FD7B88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD7B8C Offset: 0x1FD7B8C
        public static string FormatCargoAmount(int amount)
        {
            if ((*(0x3B0B2DD) & 1) != 0) {
                x19 = amount;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
                goto L_1FD7BC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            *(0x3B0B2DD) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            L_1FD7BC0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FD7BD0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FD7BD0:
        }

        // RVA: 0x1FD7C30 Offset: 0x1FD7C30
        public static string FormatCargoVolume(float volume)
        {
            local_c = f0;
            if ((*(0x3B0B2DE) & 1) != 0) {
                x0 = volume;
                x20 = &slot("N1" /* string literal */);
                goto L_1FD7C64;
            }
            IL2CPP_RUNTIME_CLASS_INIT("N1" /* string literal */);
            *(0x3B0B2DE) = 1;
            x20 = &slot("N1" /* string literal */);
            L_1FD7C64:
            t1 = System.Single.ToString((sp + 12), MEM64(x20));
            return t1;
        }

        // RVA: 0x1FD7C80 Offset: 0x1FD7C80
        public static string FormatHullValue(float value)
        {
            local_c = f0;
            if ((*(0x3B0B2DF) & 1) != 0) {
                x0 = value;
                x20 = &slot("N0" /* string literal */);
                goto L_1FD7CB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT("N0" /* string literal */);
            *(0x3B0B2DF) = 1;
            x20 = &slot("N0" /* string literal */);
            L_1FD7CB4:
            t1 = System.Single.ToString((sp + 12), MEM64(x20));
            return t1;
        }

        // RVA: 0x1FD7BE0 Offset: 0x1FD7BE0
        public static string FormatNumber(int num)
        {
            local_c = num;
            if ((*(0x3B0B2E0) & 1) != 0) {
                x0 = num;
                x20 = &slot("N0" /* string literal */);
                goto L_1FD7C14;
            }
            IL2CPP_RUNTIME_CLASS_INIT("N0" /* string literal */);
            *(0x3B0B2E0) = 1;
            x20 = &slot("N0" /* string literal */);
            L_1FD7C14:
            t1 = System.Int32.ToString((sp + 12), MEM64(x20));
            return t1;
        }

        // RVA: 0x1FD7CD0 Offset: 0x1FD7CD0
        public static string FormatNumber(float num)
        {
            local_c = f0;
            if ((*(0x3B0B2E1) & 1) != 0) {
                x0 = num;
                x20 = &slot("N0" /* string literal */);
                goto L_1FD7D04;
            }
            IL2CPP_RUNTIME_CLASS_INIT("N0" /* string literal */);
            *(0x3B0B2E1) = 1;
            x20 = &slot("N0" /* string literal */);
            L_1FD7D04:
            t1 = System.Single.ToString((sp + 12), MEM64(x20));
            return t1;
        }

        // RVA: 0x1FD7D20 Offset: 0x1FD7D20
        public static string FormatCredits(int money, bool includeSuffix = False)
        {
            local_c = money;
            if ((*(0x3B0B2E2) & 1) != 0) {
                x0 = money;
                x19 = includeSuffix;
                x21 = &slot("N0" /* string literal */);
                goto L_1FD7D68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(" Cr" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("N0" /* string literal */);
            *(0x3B0B2E2) = 1;
            x21 = &slot("N0" /* string literal */);
            L_1FD7D68:
            t1 = System.Int32.ToString((sp + 12), MEM64(x21));
            if ((includeSuffix & 1) == 0) {
                x0 = t1;
                goto L_1FD7D90;
            }
            t2 = System.String.Concat(t1, " Cr" /* string literal */);
            x0 = t2;
            L_1FD7D90:
            return x0;
        }

        // RVA: 0x1FD7DA0 Offset: 0x1FD7DA0
        public static string FormatCredits(long money, bool includeSuffix = False)
        {
            local_8 = money;
            if ((*(0x3B0B2E3) & 1) != 0) {
                x0 = money;
                x19 = includeSuffix;
                x21 = &slot("N0" /* string literal */);
                goto L_1FD7DE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(" Cr" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("N0" /* string literal */);
            *(0x3B0B2E3) = 1;
            x21 = &slot("N0" /* string literal */);
            L_1FD7DE8:
            t1 = System.Int64.ToString((sp + 8), MEM64(x21));
            if ((includeSuffix & 1) == 0) {
                x0 = t1;
                goto L_1FD7E10;
            }
            t2 = System.String.Concat(t1, " Cr" /* string literal */);
            x0 = t2;
            L_1FD7E10:
            return x0;
        }

        // RVA: 0x1FD7E20 Offset: 0x1FD7E20
        public static string FormatCreditsWithDashForZero(int money, bool includeSuffix = False)
        {
            if ((*(0x3B0B2E4) & 1) != 0) {
                x1 = includeSuffix;
                x19 = includeSuffix;
                x20 = money;
                goto L_1FD7E5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            *(0x3B0B2E4) = 1;
            L_1FD7E5C:
            if (money == 0) goto L_1FD7E8C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) goto L_1FD7E78;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            L_1FD7E78:
            return Pixelfactor.IP.Engine.TextFormattingHelper.FormatCredits(money, (includeSuffix & 1)); // tail call
            L_1FD7E8C:
            return "-" /* string literal */;
        }

        // RVA: 0x1FD7EA4 Offset: 0x1FD7EA4
        public static string get_UnlimitedCargoText()
        {
            if ((*(0x3B0B2E5) & 1) != 0) {
                x20 = &slot("999" /* string literal */);
                goto L_1FD7ED4;
            }
            IL2CPP_RUNTIME_CLASS_INIT("999" /* string literal */);
            *(0x3B0B2E5) = 1;
            x20 = &slot("999" /* string literal */);
            L_1FD7ED4:
            return MEM64(x20);
        }

        // RVA: 0x1FD79CC Offset: 0x1FD79CC
        public static string GetSectorNameAndDistance(Sector sector, Sector currentSector)
        {
            if ((*(0x3B0B2E6) & 1) != 0) {
                x1 = currentSector;
                x19 = sector;
                x20 = currentSector;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1FD7A20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            *(0x3B0B2E6) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FD7A20:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1FD7A30;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1FD7A30:
            t1 = UnityEngine.Object.op_Inequality(currentSector, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1FD7A9C;
            }
            if (currentSector == 0) {
                x0 = t1;
                goto L_1FD7AB4;
            }
            t2 = Pixelfactor.IP.Engine.Sector.GetJumpDistanceTo(currentSector, sector);
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), t2);
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) goto L_1FD7A8C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            L_1FD7A8C:
            t3 = Pixelfactor.IP.Engine.TextFormattingHelper.GetSectorNameAndDistance(sector, 0);
            x0 = t3;
            goto L_1FD7AA4;
            L_1FD7A9C:
            if (sector == 0) goto L_1FD7AB4;
            x0 = MEM64(sector + 0xB0);
            L_1FD7AA4:
            return x0;
            L_1FD7AB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD7EE4 Offset: 0x1FD7EE4
        public static string GetSectorNameAndDistance(Sector sector, Nullable<int> gateDist)
        {
            local_8 = gateDist;
            if ((*(0x3B0B2E7) & 1) != 0) {
                x1 = gateDist;
                x19 = gateDist;
                x20 = sector;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
                goto L_1FD7F6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.StringBuilderExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT(")" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" (" /* string literal */);
            *(0x3B0B2E7) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            L_1FD7F6C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FD7F80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FD7F80:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_1FD80B0;
            }
            System.Text.StringBuilder.set_Length(MEM64(MEM64(x0 + 0xB8)), 0);
            if (sector == 0) goto L_1FD80B0;
            if (MEM64(MEM64(MEM64(x21) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(MEM64(x21) + 0xB8));
                goto L_1FD80B0;
            }
            System.Text.StringBuilder.Append(MEM64(MEM64(MEM64(x21) + 0xB8)), MEM64(sector + 0xB0));
            if ((gateDist & 0xff) == 0) goto L_1FD8074;
            if ((gateDist >> 32) < 1) goto L_1FD8074;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FD7FE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FD7FE0:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_1FD80B0;
            }
            t1 = System.Text.StringBuilder.Append(MEM64(MEM64(x0 + 0xB8)), " (" /* string literal */);
            t2 = System.Nullable<int>.get_Value((sp + 8));
            if (MEM32(typeof(Pixelfactor.IP.StringBuilderExtensions) + 0xE0) != 0) {
                x19 = MEM64(MEM64(MEM64(x21) + 0xB8));
                x20 = t2;
                goto L_1FD8040;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.StringBuilderExtensions));
            x19 = MEM64(MEM64(MEM64(x21) + 0xB8));
            x20 = t2;
            L_1FD8040:
            Pixelfactor.IP.StringBuilderExtensions.Concat(x19, x20);
            if (MEM64(MEM64(MEM64(x21) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(MEM64(x21) + 0xB8));
                goto L_1FD80B0;
            }
            System.Text.StringBuilder.Append(MEM64(MEM64(MEM64(x21) + 0xB8)), ")" /* string literal */);
            L_1FD8074:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FD8088;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FD8088:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_1FD80B0;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8))) + 0x168))(MEM64(MEM64(x0 + 0xB8)), MEM64(MEM64(MEM64(MEM64(x0 + 0xB8))) + 0x170), x2, x3, x4, x5, x6, x7);
            return t3;
            L_1FD80B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD80B4 Offset: 0x1FD80B4
        public static void FormatDistance(float dist, StringBuilder stringBuilder)
        {
            if ((*(0x3B0B2E8) & 1) != 0) {
                f8 = f0;
                x1 = stringBuilder;
                x19 = dist;
                goto L_1FD8100;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.StringBuilderExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT("k" /* string literal */);
            *(0x3B0B2E8) = 1;
            f8 = f0;
            L_1FD8100:
            if (f8 >= 0x447a0000) goto L_1FD815C;
            if (MEM32(typeof(Pixelfactor.IP.StringBuilderExtensions) + 0xE0) != 0) {
                x20 = (f8 == 0x7f800000 ? -0x80000000 : ((int)(f8)));
                goto L_1FD8140;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.StringBuilderExtensions));
            x20 = (f8 == 0x7f800000 ? -0x80000000 : ((int)(f8)));
            L_1FD8140:
            return Pixelfactor.IP.StringBuilderExtensions.Concat(dist, x20); // tail call
            L_1FD815C:
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) goto L_1FD8174;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            L_1FD8174:
            Pixelfactor.IP.Engine.TextFormattingHelper.AppendRounded1(dist, x1);
            if (dist == 0) goto L_1FD81B0;
            return System.Text.StringBuilder.Append(dist, "k" /* string literal */); // tail call
            L_1FD81B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD8294 Offset: 0x1FD8294
        public static string FormatDistance(float dist)
        {
            if ((*(0x3B0B2E9) & 1) != 0) {
                f8 = f0;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
                goto L_1FD82CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            *(0x3B0B2E9) = 1;
            f8 = f0;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            L_1FD82CC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FD82DC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FD82DC:
        }

        // RVA: 0x1FD846C Offset: 0x1FD846C
        public static StringBuilder FormatDistanceNonAlloc(float dist)
        {
            if ((*(0x3B0B2EA) & 1) != 0) {
                f8 = f0;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
                goto L_1FD84A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            *(0x3B0B2EA) = 1;
            f8 = f0;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            L_1FD84A4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FD84B4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FD84B4:
        }

        // RVA: 0x1FD8638 Offset: 0x1FD8638
        public static StringBuilder FormatSpeedNonAlloc(float speed)
        {
            if ((*(0x3B0B2EB) & 1) != 0) {
                f8 = f0;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
                goto L_1FD8670;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            *(0x3B0B2EB) = 1;
            f8 = f0;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            L_1FD8670:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FD8680;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FD8680:
            return Pixelfactor.IP.Engine.TextFormattingHelper.FormatNumberThousandsNonAlloc(x0); // tail call
        }

        // RVA: 0x1FD82F0 Offset: 0x1FD82F0
        public static string FormatNumberThousands(float value)
        {
            if ((*(0x3B0B2EC) & 1) != 0) {
                f8 = f0;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
                goto L_1FD8340;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.StringBuilderExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT("k" /* string literal */);
            *(0x3B0B2EC) = 1;
            f8 = f0;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            L_1FD8340:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FD8354;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FD8354:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_1FD8468;
            }
            System.Text.StringBuilder.set_Length(MEM64(MEM64(x0 + 0xB8)), 0);
            if (f8 >= 0x447a0000) goto L_1FD83E0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                x19 = (f8 == 0x7f800000 ? -0x80000000 : ((int)(f8)));
                x20 = &slot(typeof(Pixelfactor.IP.StringBuilderExtensions));
                goto L_1FD83B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            x19 = (f8 == 0x7f800000 ? -0x80000000 : ((int)(f8)));
            x20 = &slot(typeof(Pixelfactor.IP.StringBuilderExtensions));
            L_1FD83B0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8));
                goto L_1FD83CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(MEM64(x0 + 0xB8));
            L_1FD83CC:
            Pixelfactor.IP.StringBuilderExtensions.Concat(x20, x19);
            goto L_1FD8430;
            L_1FD83E0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FD83F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FD83F4:
            Pixelfactor.IP.Engine.TextFormattingHelper.AppendRounded1(MEM64(MEM64(x0 + 0xB8)), x1);
            if (MEM64(MEM64(MEM64(x21) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(MEM64(x21) + 0xB8));
                goto L_1FD8468;
            }
            System.Text.StringBuilder.Append(MEM64(MEM64(MEM64(x21) + 0xB8)), "k" /* string literal */);
            L_1FD8430:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FD8444;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FD8444:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_1FD8468;
            }
            goto MEM64(MEM64(MEM64(MEM64(x0 + 0xB8))) + 0x168); // indirect jump / switch
            L_1FD8468:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD84C8 Offset: 0x1FD84C8
        public static StringBuilder FormatNumberThousandsNonAlloc(float value)
        {
            if ((*(0x3B0B2ED) & 1) != 0) {
                f8 = f0;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
                goto L_1FD8518;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.StringBuilderExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT("k" /* string literal */);
            *(0x3B0B2ED) = 1;
            f8 = f0;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            L_1FD8518:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FD852C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FD852C:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_1FD8634;
            }
            System.Text.StringBuilder.set_Length(MEM64(MEM64(x0 + 0xB8)), 0);
            if (f8 >= 0x447a0000) goto L_1FD85B8;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                x19 = (f8 == 0x7f800000 ? -0x80000000 : ((int)(f8)));
                x20 = &slot(typeof(Pixelfactor.IP.StringBuilderExtensions));
                goto L_1FD8588;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            x19 = (f8 == 0x7f800000 ? -0x80000000 : ((int)(f8)));
            x20 = &slot(typeof(Pixelfactor.IP.StringBuilderExtensions));
            L_1FD8588:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8));
                goto L_1FD85A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(MEM64(x0 + 0xB8));
            L_1FD85A4:
            Pixelfactor.IP.StringBuilderExtensions.Concat(x20, x19);
            goto L_1FD8608;
            L_1FD85B8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FD85CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FD85CC:
            Pixelfactor.IP.Engine.TextFormattingHelper.AppendRounded1(MEM64(MEM64(x0 + 0xB8)), x1);
            if (MEM64(MEM64(MEM64(x21) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(MEM64(x21) + 0xB8));
                goto L_1FD8634;
            }
            System.Text.StringBuilder.Append(MEM64(MEM64(MEM64(x21) + 0xB8)), "k" /* string literal */);
            L_1FD8608:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FD861C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FD861C:
            return MEM64(MEM64(x0 + 0xB8));
            L_1FD8634:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD81B4 Offset: 0x1FD81B4
        public static void AppendRounded1(StringBuilder stringBuilder, float val)
        {
            if ((*(0x3B0B2EE) & 1) != 0) {
                f8 = f0;
                x1 = val;
                x19 = stringBuilder;
                x20 = &slot(typeof(Pixelfactor.IP.StringBuilderExtensions));
                goto L_1FD81FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.StringBuilderExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("." /* string literal */);
            *(0x3B0B2EE) = 1;
            f8 = f0;
            x20 = &slot(typeof(Pixelfactor.IP.StringBuilderExtensions));
            L_1FD81FC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = (f8 == 0x7f800000 ? -0x80000000 : ((int)(f8)));
                goto L_1FD8224;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = (f8 == 0x7f800000 ? -0x80000000 : ((int)(f8)));
            L_1FD8224:
            t1 = Pixelfactor.IP.StringBuilderExtensions.Concat(stringBuilder, x20);
            if (stringBuilder == 0) {
                x0 = t1;
                goto L_1FD8290;
            }
            System.Text.StringBuilder.Append(stringBuilder, "." /* string literal */);
            return Pixelfactor.IP.StringBuilderExtensions.Concat(stringBuilder, (((f8 - (float)(x20)) * ?) == 0x7f800000 ? -0x80000000 : ((int)(((f8 - (float)(x20)) * ?))))); // tail call
            L_1FD8290:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD8694 Offset: 0x1FD8694
        public static string WarningColor(string text, EngineASX engine)
        {
            if (engine == 0) {
                x0 = text;
                x1 = engine;
                goto L_1FD86B8;
            }
            return Pixelfactor.IP.UnityRichTextHelper.Color(text, 0); // tail call
            L_1FD86B8:
            IL2CPP_THROW_NULL_REFERENCE(text);
        }

        // RVA: 0x1FD86BC Offset: 0x1FD86BC
        public static string FormatSectorPosition(Vector3 localSectorPosition)
        {
            if ((*(0x3B0B2EF) & 1) != 0) {
                f8 = f2;
                f9 = f0;
                x20 = &slot("X: {0:N2}k Y: {1:N2}k" /* string literal */);
                x21 = &slot(typeof(float));
                goto L_1FD8710;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(float));
            IL2CPP_RUNTIME_CLASS_INIT("X: {0:N2}k Y: {1:N2}k" /* string literal */);
            *(0x3B0B2EF) = 1;
            f8 = f2;
            f9 = f0;
            x20 = &slot("X: {0:N2}k Y: {1:N2}k" /* string literal */);
            x21 = &slot(typeof(float));
            L_1FD8710:
            local_c = (f9 / 0x447a0000);
            il2cpp_helper_0xB0EA88(MEM64(x21));
            local_8 = (f8 / 0x447a0000);
            il2cpp_helper_0xB0EA88(MEM64(x21));
            t1 = System.String.Format(MEM64(x20), x0, x0);
            return t1;
        }

        // RVA: 0x1FD8770 Offset: 0x1FD8770
        public static void FormatSectorPositionNonAlloc(Vector3 localSectorPosition, StringBuilder stringBuilder)
        {
            if ((*(0x3B0B2F0) & 1) != 0) {
                f8 = f2;
                f9 = f0;
                x1 = stringBuilder;
                x19 = localSectorPosition;
                x21 = &slot(typeof(float));
                goto L_1FD87C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(float));
            IL2CPP_RUNTIME_CLASS_INIT("X: {0:N2}k Y: {1:N2}k" /* string literal */);
            *(0x3B0B2F0) = 1;
            f8 = f2;
            f9 = f0;
            x21 = &slot(typeof(float));
            L_1FD87C0:
            local_c = (f9 / 0x447a0000);
            il2cpp_helper_0xB0EA88(MEM64(x21));
            local_8 = (f8 / 0x447a0000);
            il2cpp_helper_0xB0EA88(MEM64(x21));
            if (localSectorPosition == 0) goto L_1FD882C;
            System.Text.StringBuilder.AppendFormat(localSectorPosition, "X: {0:N2}k Y: {1:N2}k" /* string literal */, x0, x0);
            return;
            L_1FD882C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD8830 Offset: 0x1FD8830
        public static string FormatSectorAndPosition(Sector sector, Vector3 sectorPosition)
        {
            if ((*(0x3B0B2F1) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = sectorPosition;
                x19 = sector;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
                goto L_1FD8890;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT("}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(", {" /* string literal */);
            *(0x3B0B2F1) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            L_1FD8890:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FD88A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FD88A0:
            t1 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatSectorPosition(x0);
            if (sector == 0) {
                x0 = t1;
                goto L_1FD88EC;
            }
            return System.String.Concat(MEM64(sector + 0xB0), ", {" /* string literal */, t1, "}" /* string literal */); // tail call
            L_1FD88EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD88F0 Offset: 0x1FD88F0
        private static void .cctor()
        {
            if ((*(0x3B0B2F2) & 1) != 0) {
                x20 = &slot(typeof(System.Text.StringBuilder));
                goto L_1FD892C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Text.StringBuilder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            *(0x3B0B2F2) = 1;
            x20 = &slot(typeof(System.Text.StringBuilder));
            L_1FD892C:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1FD8970;
            System.Text.StringBuilder.ctor(x0);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xB8), x0); // tail call
            return;
            L_1FD8970:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
