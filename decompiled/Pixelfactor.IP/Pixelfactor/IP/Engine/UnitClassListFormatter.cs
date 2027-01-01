// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1199
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public static class UnitClassListFormatter
    {
        // ---- Methods ----

        // RVA: 0x1F4C134 Offset: 0x1F4C134
        public static void FormatList(StringBuilder stringBuilder, UnitClass[] unitClasses, int startIndex)
        {
        }

        // RVA: 0x1F4C140 Offset: 0x1F4C140
        public static void FormatList(StringBuilder stringBuilder, UnitClass[] unitClasses, int startIndex, bool excludeCountForSingleItems, bool colorEncoding)
        {
            local_8 = colorEncoding;
            if ((*(0x3B0AD6A) & 1) != 0) {
                x1 = unitClasses;
                x19 = stringBuilder;
                x2 = startIndex;
                x20 = &slot(typeof(System.Collections.Generic.List<UnitClassListFormatter.UnitClassCountItem>));
                x22 = excludeCountForSingleItems;
                x23 = unitClasses;
                x24 = startIndex;
                x3 = excludeCountForSingleItems;
                x4 = colorEncoding;
                goto L_1F4C228;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitClassListFormatter.UnitClassCountItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitClassListFormatter.UnitClassCountItem>.Sort()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitClassListFormatter.UnitClassCountItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitClassListFormatter.UnitClassCountItem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitClassListFormatter.UnitClassCountItem>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitClassListFormatter.UnitClassCountItem>.set_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<UnitClassListFormatter.UnitClassCountItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitClassListFormatter.ShipInfoComparer));
            IL2CPP_RUNTIME_CLASS_INIT("{0}x {1}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            *(0x3B0AD6A) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<UnitClassListFormatter.UnitClassCountItem>));
            L_1F4C228:
            local_10 = 0;
            local_18 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1F4C590;
            local_4 = excludeCountForSingleItems;
            System.Collections.Generic.List<UnitClassListFormatter.UnitClassCountItem>.ctor(x0, 4);
            if (unitClasses == 0) goto L_1F4C590;
            if ((int)(startIndex) >= MEM64(unitClasses + 0x18)) {
                x21 = x0;
                x27 = &slot(methodof(System.Collections.Generic.List<UnitClassListFormatter.UnitClassCountItem>.get_Item()));
                goto L_1F4C3AC;
            }
            x20 = 1;
            x21 = x0;
            x22 = &slot(methodof(System.Collections.Generic.List<UnitClassListFormatter.UnitClassCountItem>.Add()));
            x27 = &slot(methodof(System.Collections.Generic.List<UnitClassListFormatter.UnitClassCountItem>.get_Item()));
            x28 = (int)(startIndex);
            x8 = MEM64(unitClasses + 0x18);
            L_1F4C284:
            if (x28 >= x8) goto L_1F4C594;
            if (MEM32(x21 + 0x18) < 1) {
                x25 = MEM64((unitClasses + x28) + 0x20);
                goto L_1F4C2F0;
            }
            x24 = 0;
            x25 = MEM64((unitClasses + x28) + 0x20);
            L_1F4C2A4:
            t1 = System.Collections.Generic.List<UnitClassListFormatter.UnitClassCountItem>.get_Item(x21, x24);
            if (MEM32(local_b0 + 0xE0) != 0) {
                x26 = t1;
                goto L_1F4C2CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x26 = t1;
            L_1F4C2CC:
            t2 = UnityEngine.Object.op_Equality(x26, x25);
            if ((t2 & 1) != 0) goto L_1F4C364;
            if ((x24 + 1) < MEM32(x21 + 0x18)) {
                x24 = (x24 + 1);
                goto L_1F4C2A4;
            }
            x0 = t2;
            L_1F4C2F0:
            local_10 = x25;
            local_18 = x20;
            IL2CPP_WRITE_BARRIER((sp + 0x10), x25);
            MEM32(x21 + 0x1C) = (MEM32(x21 + 0x1C) + 1);
            if (MEM64(x21 + 0x10) == 0) {
                x1 = x25;
                x2 = x20;
                goto L_1F4C590;
            }
            if (MEM64(x21 + 0x18) >= MEM32(MEM64(x21 + 0x10) + 0x18)) {
                x1 = x25;
                x2 = x20;
                x9 = MEM64(x22);
                goto L_1F4C34C;
            }
            MEM32(x21 + 0x18) = (MEM64(x21 + 0x18) + 1);
            MEM64((MEM64(x21 + 0x10) + MEM64(x21 + 0x18)) + 0x20) = x25;
            MEM64(((MEM64(x21 + 0x10) + MEM64(x21 + 0x18)) + 0x20) + 0x8) = x20;
            IL2CPP_WRITE_BARRIER(((MEM64(x21 + 0x10) + MEM64(x21 + 0x18)) + 0x20), 0);
            goto L_1F4C39C;
            L_1F4C34C:
            System.Collections.Generic.List<UnitClassListFormatter.UnitClassCountItem>.AddWithResize(x21, x1);
            goto L_1F4C39C;
            L_1F4C364:
            t3 = System.Collections.Generic.List<UnitClassListFormatter.UnitClassCountItem>.get_Item(x21, x24);
            System.Collections.Generic.List<UnitClassListFormatter.UnitClassCountItem>.set_Item(x21, x24, t3);
            L_1F4C39C:
            if ((x28 + 1) < MEM64(unitClasses + 0x18)) {
                x28 = (x28 + 1);
                x8 = MEM64(unitClasses + 0x18);
                goto L_1F4C284;
            }
            L_1F4C3AC:
            if (MEM32(x21 + 0x18) < 1) goto L_1F4C554;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.UnitClassListFormatter.ShipInfoComparer));
            if (x0 == 0) goto L_1F4C590;
            System.Object.ctor(x0);
            System.Collections.Generic.List<UnitClassListFormatter.UnitClassCountItem>.Sort(x21, x0);
            if (MEM32(x21 + 0x18) < 1) goto L_1F4C570;
            x20 = &slot(methodof(System.Collections.Generic.List<UnitClassListFormatter.UnitClassCountItem>.Sort()));
            x23 = 0;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x25 = &slot(typeof(int));
            x26 = &slot("{0}x {1}" /* string literal */);
            x28 = 0x3b07000;
            L_1F4C42C:
            t4 = System.Collections.Generic.List<UnitClassListFormatter.UnitClassCountItem>.get_Item(x21, x23);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F4C590;
            }
            t5 = Pixelfactor.IP.Engine.UnitClass.GetClassAndSeriesName(t4, 0);
            if ((x20 & 1) == 0) {
                x22 = t5;
                goto L_1F4C4C4;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = t5;
                goto L_1F4C464;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = t5;
            L_1F4C464:
            if (MEM8(x28 + 0xB16) != 0) goto L_1F4C47C;
            IL2CPP_RUNTIME_CLASS_INIT(x24);
            MEM8(x28 + 0xB16) = 1;
            L_1F4C47C:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1F4C490;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1F4C490:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F4C590;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F4C590;
            t6 = Pixelfactor.IP.UnityRichTextHelper.Color(x22, 0);
            x22 = t6;
            L_1F4C4C4:
            t7 = System.Collections.Generic.List<UnitClassListFormatter.UnitClassCountItem>.get_Item(x21, x23);
            if ((((x1 < 2 ? 1 : 0) & x29) & 1) != 0) {
                x0 = t7;
                goto L_1F4C52C;
            }
            System.Collections.Generic.List<UnitClassListFormatter.UnitClassCountItem>.get_Item(x21, x23);
            local_c = x1;
            il2cpp_helper_0xB0EA88(MEM64(x25));
            t8 = System.String.Format(MEM64(x26), x0, x22);
            if (stringBuilder == 0) {
                x0 = t8;
                goto L_1F4C590;
            }
            x0 = stringBuilder;
            x1 = t8;
            goto L_1F4C538;
            L_1F4C52C:
            if (stringBuilder == 0) goto L_1F4C590;
            x1 = x22;
            L_1F4C538:
            System.Text.StringBuilder.AppendLine(stringBuilder, x1);
            if ((x23 + 1) < MEM32(x21 + 0x18)) {
                x23 = (x23 + 1);
                goto L_1F4C42C;
            }
            goto L_1F4C570;
            L_1F4C554:
            if (stringBuilder == 0) goto L_1F4C590;
            System.Text.StringBuilder.AppendLine(stringBuilder, "-" /* string literal */);
            L_1F4C570:
            return;
            L_1F4C590:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F4C594:
            il2cpp_helper_0xB0EBC8(x0);
        }
    }
}
