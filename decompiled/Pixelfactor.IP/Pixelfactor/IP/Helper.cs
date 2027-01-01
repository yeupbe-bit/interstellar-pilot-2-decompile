// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP
// TypeDefIndex: 25
// ============================================================================
namespace Pixelfactor.IP
{
    public static class Helper
    {
        // ---- Fields ----
        private static StringBuilder str; // 0x0

        // ---- Methods ----

        // RVA: 0x1D6A030 Offset: 0x1D6A030
        public static string Pluralise(string str, int count)
        {
            if ((*(0x3B09CC7) & 1) != 0) {
                x19 = str;
                x20 = count;
                goto L_1D6A060;
            }
            IL2CPP_RUNTIME_CLASS_INIT("s" /* string literal */);
            *(0x3B09CC7) = 1;
            L_1D6A060:
            if (count != 1) goto L_1D6A078;
            return str;
            L_1D6A078:
            return System.String.Concat(str, "s" /* string literal */); // tail call
        }

        // RVA: 0x1D6A098 Offset: 0x1D6A098
        public static ulong PairId(int x, int y)
        {
            return (x > y ? y : x);
        }

        // RVA: 0x1D6A0B8 Offset: 0x1D6A0B8
        public static ulong OrderedPairId(int x, int y)
        {
            return x;
        }

        // RVA: 0x1D6A0C4 Offset: 0x1D6A0C4
        public static float ToRoundedInteger(float value, float rounding)
        {
            return value;
        }

        // RVA: 0x1D6A0F0 Offset: 0x1D6A0F0
        public static int BoolToInt(bool val)
        {
            return (val & 1);
        }

        // RVA: 0x1D6A0F8 Offset: 0x1D6A0F8
        public static bool IntToBool(int val)
        {
            return (val != 0 ? 1 : 0);
        }

        // RVA: 0x1D6A104 Offset: 0x1D6A104
        public static int BoolTo01(bool val)
        {
            return (val & 1);
        }

        // RVA: 0x1D6A10C Offset: 0x1D6A10C
        public static Color ColorFromRgb(float r, float g, float b)
        {
            return r;
        }

        // RVA: 0x1D6A128 Offset: 0x1D6A128
        public static Color ColorFromRgba(float r, int g, float b, float a)
        {
            return r;
        }

        // RVA: 0x1D6A150 Offset: 0x1D6A150
        public static string BoolToYesNo(bool p)
        {
            if ((*(0x3B09CC8) & 1) != 0) {
                x19 = p;
                x20 = &slot("Yes" /* string literal */);
                x22 = &slot("No" /* string literal */);
                goto L_1D6A19C;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Yes" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("No" /* string literal */);
            *(0x3B09CC8) = 1;
            x20 = &slot("Yes" /* string literal */);
            x22 = &slot("No" /* string literal */);
            L_1D6A19C:
            return MEM64(((p & 1) != 0 ? x20 : x22));
        }

        // RVA: 0x1D6A1B8 Offset: 0x1D6A1B8
        private static void .cctor()
        {
            if ((*(0x3B09CC9) & 1) != 0) {
                x20 = &slot(typeof(System.Text.StringBuilder));
                goto L_1D6A1F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Helper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Text.StringBuilder));
            *(0x3B09CC9) = 1;
            x20 = &slot(typeof(System.Text.StringBuilder));
            L_1D6A1F4:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1D6A238;
            System.Text.StringBuilder.ctor(x0);
            MEM64(MEM64(typeof(Pixelfactor.IP.Helper) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.Helper) + 0xB8), x0); // tail call
            return;
            L_1D6A238:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
