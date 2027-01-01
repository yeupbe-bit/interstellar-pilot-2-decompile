// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Core.Units
// TypeDefIndex: 2185
// ============================================================================
namespace Pixelfactor.IP.Engine.Core.Units
{
    public static class SectorObjectExtensions
    {
        // ---- Methods ----

        // RVA: 0x2131A00 Offset: 0x2131A00
        public static string GetSectorAndLocationText(SectorObject unit)
        {
            if ((*(0x3B0BE28) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_2131A64;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT("}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Unknown" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(", {" /* string literal */);
            *(0x3B0BE28) = 1;
            L_2131A64:
            if (unit == 0) goto L_2131B34;
            t1 = INDIRECT_CALL(MEM64(MEM64(unit) + 0x1B8))(unit, MEM64(MEM64(unit) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x20 = MEM64(unit + 0x20);
                goto L_2131AA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x20 = MEM64(unit + 0x20);
            L_2131AA0:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2131AC4;
            if (MEM64(unit + 0x20) == 0) {
                x0 = t2;
                goto L_2131B34;
            }
            x8 = (MEM64(unit + 0x20) + 0xb0);
            goto L_2131ACC;
            L_2131AC4:
            x8 = &slot("Unknown" /* string literal */);
            L_2131ACC:
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x19 = MEM64(x8);
                x20 = &slot("}" /* string literal */);
                x21 = &slot(", {" /* string literal */);
                goto L_2131AF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x19 = MEM64(x8);
            x20 = &slot("}" /* string literal */);
            x21 = &slot(", {" /* string literal */);
            L_2131AF8:
            t3 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatSectorPosition(0);
            return System.String.Concat(x19, MEM64(x21), t3, MEM64(x20)); // tail call
            L_2131B34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2131B38 Offset: 0x2131B38
        public static void GetSectorAndLocationTextNonAlloc(SectorObject unit, StringBuilder stringBuilder)
        {
            if ((*(0x3B0BE29) & 1) != 0) {
                x0 = unit;
                x1 = stringBuilder;
                x19 = stringBuilder;
                x20 = unit;
                goto L_2131BA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT("}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Unknown" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(", {" /* string literal */);
            *(0x3B0BE29) = 1;
            L_2131BA4:
            if (unit == 0) goto L_2131C98;
            t1 = INDIRECT_CALL(MEM64(MEM64(unit) + 0x1B8))(unit, MEM64(MEM64(unit) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x21 = MEM64(unit + 0x20);
                goto L_2131BE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x21 = MEM64(unit + 0x20);
            L_2131BE0:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2131C08;
            }
            if (MEM64(unit + 0x20) == 0) {
                x0 = t2;
                goto L_2131C98;
            }
            if (stringBuilder != 0) {
                x8 = (MEM64(unit + 0x20) + 0xb0);
                goto L_2131C14;
            }
            x0 = t2;
            goto L_2131C98;
            L_2131C08:
            if (stringBuilder == 0) goto L_2131C98;
            x8 = &slot("Unknown" /* string literal */);
            L_2131C14:
            System.Text.StringBuilder.Append(stringBuilder, MEM64(x8));
            System.Text.StringBuilder.Append(stringBuilder, ", {" /* string literal */);
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x20 = &slot("}" /* string literal */);
                goto L_2131C5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x20 = &slot("}" /* string literal */);
            L_2131C5C:
            Pixelfactor.IP.Engine.TextFormattingHelper.FormatSectorPositionNonAlloc(stringBuilder, 0);
            return System.Text.StringBuilder.Append(stringBuilder, MEM64(x20)); // tail call
            L_2131C98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
