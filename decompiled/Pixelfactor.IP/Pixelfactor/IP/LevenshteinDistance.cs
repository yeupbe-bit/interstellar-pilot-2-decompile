// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP
// TypeDefIndex: 26
// ============================================================================
namespace Pixelfactor.IP
{
    public static class LevenshteinDistance
    {
        // ---- Fields ----
        private const int maxStringLength = 256;
        private static int[,] d; // 0x0

        // ---- Methods ----

        // RVA: 0x1D6A23C Offset: 0x1D6A23C
        public static int Dist(string s, string t)
        {
            local_10 = s;
            if ((*(0x3B09CCA) & 1) != 0) {
                x0 = s;
                x1 = t;
                x26 = t;
                goto L_1D6A28C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LevenshteinDistance));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B09CCA) = 1;
            L_1D6A28C:
            if (s == 0) goto L_1D6A5A4;
            if (t == 0) goto L_1D6A5A4;
            if (MEM32(s + 0x10) == 0) {
                x28 = MEM32(t + 0x10);
                goto L_1D6A57C;
            }
            if (MEM32(t + 0x10) == 0) {
                x19 = MEM32(s + 0x10);
                goto L_1D6A578;
            }
            if (((MEM32(s + 0x10) >> 31) & 1) != 0) {
                x19 = MEM32(s + 0x10);
                x27 = &slot(typeof(Pixelfactor.IP.LevenshteinDistance));
                x28 = MEM32(t + 0x10);
                goto L_1D6A314;
            }
            x0 = typeof(Pixelfactor.IP.LevenshteinDistance);
            x19 = MEM32(s + 0x10);
            x20 = 0;
            x27 = &slot(typeof(Pixelfactor.IP.LevenshteinDistance));
            x28 = MEM32(t + 0x10);
            L_1D6A2C0:
            if (MEM32(x0 + 0xE0) != 0) goto L_1D6A2D0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x27);
            L_1D6A2D0:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_1D6A5A4;
            if (x20 >= MEM32(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10))) goto L_1D6A5A0;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + 0x10) == 0) goto L_1D6A5A0;
            MEM32((MEM64(MEM64(x0 + 0xB8)) + (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + 0x10) * (int)(x20))) + 0x20) = x20;
            if ((x20 + 1) <= x19) {
                x20 = (x20 + 1);
                goto L_1D6A2C0;
            }
            L_1D6A314:
            if (((x28 >> 31) & 1) != 0) goto L_1D6A370;
            x0 = MEM64(x27);
            x20 = 0;
            L_1D6A320:
            if (MEM32(x0 + 0xE0) != 0) goto L_1D6A330;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x27);
            L_1D6A330:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_1D6A5A4;
            if (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10)) == 0) goto L_1D6A5A0;
            if (x20 >= MEM32(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + 0x10)) goto L_1D6A5A0;
            MEM32((MEM64(MEM64(x0 + 0xB8)) + (int)(x20)) + 0x20) = x20;
            if ((x20 + 1) <= x28) {
                x20 = (x20 + 1);
                goto L_1D6A320;
            }
            L_1D6A370:
            if (x19 < 1) goto L_1D6A524;
            local_20 = 1;
            local_8 = x19;
            x8 = 1;
            L_1D6A384:
            if (x28 < 1) goto L_1D6A50C;
            local_18 = 1;
            local_28 = 0;
            L_1D6A3A8:
            t1 = System.String.get_Chars(t, (x29 - 1));
            t2 = System.String.get_Chars(s, 0);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x0 = t2;
                x22 = ((t1 & 0xffff) != t2 ? 1 : 0);
                x23 = (x29 - 1);
                x8 = MEM64(x27);
                goto L_1D6A3F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x22 = ((t1 & 0xffff) != t2 ? 1 : 0);
            x23 = (x29 - 1);
            x8 = MEM64(x27);
            L_1D6A3F0:
            if (MEM64(MEM64(x8 + 0xB8)) == 0) goto L_1D6A5A4;
            if (0 >= MEM32(MEM64(MEM64(MEM64(x8 + 0xB8)) + 0x10))) goto L_1D6A5A0;
            if (x29 >= MEM64(MEM64(MEM64(MEM64(x8 + 0xB8)) + 0x10) + 0x10)) goto L_1D6A5A0;
            if (1 >= MEM32(MEM64(MEM64(MEM64(x8 + 0xB8)) + 0x10))) goto L_1D6A5A0;
            if (x23 >= MEM64(MEM64(MEM64(MEM64(x8 + 0xB8)) + 0x10) + 0x10)) goto L_1D6A5A0;
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x0 = typeof(System.Math);
                x19 = MEM32((MEM64(MEM64(x8 + 0xB8)) + ((int)(x29) + (MEM64(MEM64(MEM64(MEM64(x8 + 0xB8)) + 0x10) + 0x10) * 0))) + 0x20);
                x20 = (int)(x29);
                x21 = (int)(x23);
                x24 = MEM64(MEM64(x8 + 0xB8));
                x25 = MEM32((MEM64(MEM64(x8 + 0xB8)) + ((int)(x23) + (MEM64(MEM64(MEM64(MEM64(x8 + 0xB8)) + 0x10) + 0x10) * 1))) + 0x20);
                goto L_1D6A474;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            x19 = MEM32((MEM64(MEM64(x8 + 0xB8)) + ((int)(x29) + (MEM64(MEM64(MEM64(MEM64(x8 + 0xB8)) + 0x10) + 0x10) * 0))) + 0x20);
            x20 = (int)(x29);
            x21 = (int)(x23);
            x24 = MEM64(MEM64(x8 + 0xB8));
            x25 = MEM32((MEM64(MEM64(x8 + 0xB8)) + ((int)(x23) + (MEM64(MEM64(MEM64(MEM64(x8 + 0xB8)) + 0x10) + 0x10) * 1))) + 0x20);
            L_1D6A474:
            t3 = System.Math.Min((x19 + 1), (x25 + 1));
            if (MEM64(MEM64(MEM64(x27) + 0xB8)) == 0) {
                x0 = t3;
                goto L_1D6A5A4;
            }
            if (0 >= MEM32(MEM64(MEM64(MEM64(MEM64(x27) + 0xB8)) + 0x10))) {
                x0 = t3;
                goto L_1D6A5A0;
            }
            if (x23 >= MEM64(MEM64(MEM64(MEM64(MEM64(x27) + 0xB8)) + 0x10) + 0x10)) {
                x0 = t3;
                goto L_1D6A5A0;
            }
            t4 = System.Math.Min(t3, (MEM32((MEM64(MEM64(MEM64(x27) + 0xB8)) + (x21 + (MEM64(MEM64(MEM64(MEM64(MEM64(x27) + 0xB8)) + 0x10) + 0x10) * 0))) + 0x20) + x22));
            if (1 >= MEM32(MEM64(x24 + 0x10))) {
                x0 = t4;
                goto L_1D6A5A0;
            }
            if (x29 >= MEM64(MEM64(x24 + 0x10) + 0x10)) {
                x0 = t4;
                goto L_1D6A5A0;
            }
            MEM32((x24 + (x20 + (MEM64(MEM64(x24 + 0x10) + 0x10) * 1))) + 0x20) = t4;
            if (x29 <= x28) goto L_1D6A3A8;
            L_1D6A50C:
            local_20 = 2;
            if (2 <= x19) {
                x8 = 2;
                goto L_1D6A384;
            }
            L_1D6A524:
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x0 = MEM64(x27);
                goto L_1D6A538;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x0 = MEM64(x27);
            L_1D6A538:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_1D6A5A4;
            if (x19 >= MEM32(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10))) goto L_1D6A5A0;
            if (x28 >= MEM64(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + 0x10)) goto L_1D6A5A0;
            x28 = MEM32((MEM64(MEM64(x0 + 0xB8)) + ((int)(x28) + (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + 0x10) * (int)(x19)))) + 0x20);
            goto L_1D6A57C;
            L_1D6A578:
            x28 = x19;
            L_1D6A57C:
            return x28;
            L_1D6A5A0:
            il2cpp_helper_0xB0EBC8(x0);
            L_1D6A5A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D6A5A8 Offset: 0x1D6A5A8
        private static void .cctor()
        {
            if ((*(0x3B09CCB) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.LevenshteinDistance));
                x20 = &slot(typeof(int[,]));
                goto L_1D6A5F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int[,]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LevenshteinDistance));
            *(0x3B09CCB) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.LevenshteinDistance));
            x20 = &slot(typeof(int[,]));
            L_1D6A5F0:
            local_0 = *(0x2B41880);
            il2cpp_helper_0xB0E9F8(MEM64(x20));
            MEM64(MEM64(MEM64(x19) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(MEM64(x19) + 0xB8), x0);
            return;
        }
    }
}
