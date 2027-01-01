// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.OutlawNamesGenerator.dll
// Namespace: Pixelfactor.IP.OutlawNamesGenerator
// TypeDefIndex: 11621
// ============================================================================
namespace Pixelfactor.IP.OutlawNamesGenerator
{
    public static class Levenshtein
    {
        // ---- Methods ----

        // RVA: 0x1D7E620 Offset: 0x1D7E620
        public static int Compute(string s, string t)
        {
            local_8 = s;
            if ((*(0x3B09D99) & 1) != 0) {
                x0 = s;
                x1 = t;
                x27 = t;
                goto L_1D7E670;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int[,]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B09D99) = 1;
            L_1D7E670:
            if (s == 0) goto L_1D7E914;
            if (t == 0) goto L_1D7E914;
            local_20 = (int)((MEM32(s + 0x10) + 1));
            local_28 = (int)((MEM32(t + 0x10) + 1));
            il2cpp_helper_0xB0E9F8(typeof(int[,]));
            if (MEM32(s + 0x10) == 0) {
                x28 = MEM32(t + 0x10);
                goto L_1D7E8EC;
            }
            if (MEM32(t + 0x10) == 0) {
                x19 = MEM32(s + 0x10);
                goto L_1D7E8E8;
            }
            if (((MEM32(s + 0x10) >> 31) & 1) != 0) {
                x19 = MEM32(s + 0x10);
                x22 = x0;
                x28 = MEM32(t + 0x10);
                goto L_1D7E700;
            }
            if (x0 == 0) goto L_1D7E914;
            x10 = 0;
            x19 = MEM32(s + 0x10);
            x22 = x0;
            x28 = MEM32(t + 0x10);
            x8 = MEM64(x0 + 0x10);
            x9 = MEM32(MEM64(x0 + 0x10));
            L_1D7E6D0:
            if (x10 >= x9) goto L_1D7E910;
            if (MEM64(x8 + 0x10) == 0) goto L_1D7E910;
            MEM32((x22 + (MEM64(x8 + 0x10) * (int)(x10))) + 0x20) = x10;
            if ((x10 + 1) <= x19) {
                x10 = (x10 + 1);
                goto L_1D7E6D0;
            }
            x12 = (x10 + 1);
            L_1D7E700:
            if (((x28 >> 31) & 1) != 0) goto L_1D7E740;
            if (x22 == 0) goto L_1D7E914;
            x10 = 0;
            x8 = MEM64(x22 + 0x10);
            x9 = MEM32(MEM64(x22 + 0x10));
            L_1D7E714:
            if (x9 == 0) goto L_1D7E910;
            if (x10 >= MEM32(x8 + 0x10)) goto L_1D7E910;
            MEM32((x22 + (int)(x10)) + 0x20) = x10;
            if ((x10 + 1) <= x28) {
                x10 = (x10 + 1);
                x12 = (x10 + 1);
                goto L_1D7E714;
            }
            L_1D7E740:
            if (x19 < 1) goto L_1D7E8B0;
            local_18 = 1;
            local_0 = x19;
            x8 = 1;
            L_1D7E754:
            if (x28 < 1) goto L_1D7E898;
            local_10 = 1;
            x23 = 0;
            L_1D7E774:
            t1 = System.String.get_Chars(t, (x29 - 1));
            t2 = System.String.get_Chars(s, x23);
            if (x22 == 0) {
                x0 = t2;
                goto L_1D7E914;
            }
            if (x23 >= MEM32(MEM64(x22 + 0x10))) {
                x0 = t2;
                goto L_1D7E910;
            }
            if (x29 >= MEM64(MEM64(x22 + 0x10) + 0x10)) {
                x0 = t2;
                goto L_1D7E910;
            }
            if (1 >= MEM32(MEM64(x22 + 0x10))) {
                x0 = t2;
                goto L_1D7E910;
            }
            if ((x29 - 1) >= MEM64(MEM64(x22 + 0x10) + 0x10)) {
                x0 = t2;
                goto L_1D7E910;
            }
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x0 = typeof(System.Math);
                x19 = MEM32((x22 + ((int)((x29 - 1)) + (MEM64(MEM64(x22 + 0x10) + 0x10) * 1))) + 0x20);
                x20 = (int)((x29 - 1));
                x21 = MEM32((x22 + ((int)(x29) + (MEM64(MEM64(x22 + 0x10) + 0x10) * x23))) + 0x20);
                x24 = (x29 - 1);
                x25 = ((t1 & 0xffff) != t2 ? 1 : 0);
                x26 = (int)(x29);
                goto L_1D7E818;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            x19 = MEM32((x22 + ((int)((x29 - 1)) + (MEM64(MEM64(x22 + 0x10) + 0x10) * 1))) + 0x20);
            x20 = (int)((x29 - 1));
            x21 = MEM32((x22 + ((int)(x29) + (MEM64(MEM64(x22 + 0x10) + 0x10) * x23))) + 0x20);
            x24 = (x29 - 1);
            x25 = ((t1 & 0xffff) != t2 ? 1 : 0);
            x26 = (int)(x29);
            L_1D7E818:
            t3 = System.Math.Min((x21 + 1), (x19 + 1));
            if (x23 >= MEM32(MEM64(x22 + 0x10))) {
                x0 = t3;
                goto L_1D7E910;
            }
            if (x24 >= MEM64(MEM64(x22 + 0x10) + 0x10)) {
                x0 = t3;
                goto L_1D7E910;
            }
            t4 = System.Math.Min(t3, (MEM32((x22 + (x20 + (MEM64(MEM64(x22 + 0x10) + 0x10) * x23))) + 0x20) + x25));
            if (1 >= MEM32(MEM64(x22 + 0x10))) {
                x0 = t4;
                goto L_1D7E910;
            }
            if (x29 >= MEM64(MEM64(x22 + 0x10) + 0x10)) {
                x0 = t4;
                goto L_1D7E910;
            }
            MEM32((x22 + (x26 + (MEM64(MEM64(x22 + 0x10) + 0x10) * 1))) + 0x20) = t4;
            if (x29 <= x28) goto L_1D7E774;
            x0 = t4;
            L_1D7E898:
            local_18 = 2;
            if (2 <= x19) {
                x8 = 2;
                goto L_1D7E754;
            }
            L_1D7E8B0:
            if (x22 == 0) goto L_1D7E914;
            if (x19 >= MEM32(MEM64(x22 + 0x10))) goto L_1D7E910;
            if (x28 >= MEM64(MEM64(x22 + 0x10) + 0x10)) goto L_1D7E910;
            x28 = MEM32((x22 + ((int)(x28) + (MEM64(MEM64(x22 + 0x10) + 0x10) * (int)(x19)))) + 0x20);
            goto L_1D7E8EC;
            L_1D7E8E8:
            x28 = x19;
            L_1D7E8EC:
            return x28;
            L_1D7E910:
            il2cpp_helper_0xB0EBC8(x0);
            L_1D7E914:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
