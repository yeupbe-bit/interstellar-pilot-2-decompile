// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP
// TypeDefIndex: 19
// ============================================================================
namespace Pixelfactor.IP
{
    public static class Drawing
    {
        // ---- Methods ----

        // RVA: 0x1D68E40 Offset: 0x1D68E40
        public static Color MultiLevelColorLerp(IList<Color> colors, float val)
        {
            if ((*(0x3B09CC0) & 1) != 0) {
                f8 = f0;
                x0 = colors;
                x1 = val;
                x19 = colors;
                goto L_1D68E8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.ICollection<Color>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IList<Color>));
            *(0x3B09CC0) = 1;
            f8 = f0;
            L_1D68E8C:
            if (f8 <= 0) {
                x21 = &slot(typeof(System.Collections.Generic.IList<Color>));
                goto L_1D68EF4;
            }
            if (f8 >= ?) {
                x20 = &slot(typeof(System.Collections.Generic.ICollection<Color>));
                x21 = &slot(typeof(System.Collections.Generic.IList<Color>));
                goto L_1D68F74;
            }
            if (colors == 0) goto L_1D6924C;
            if (MEM16(MEM64(colors) + 0x12A) == 0) {
                f13 = ?;
                x1 = typeof(System.Collections.Generic.ICollection<Color>);
                x20 = &slot(typeof(System.Collections.Generic.ICollection<Color>));
                x21 = &slot(typeof(System.Collections.Generic.IList<Color>));
                goto L_1D68EE4;
            }
            f13 = ?;
            x1 = typeof(System.Collections.Generic.ICollection<Color>);
            x10 = (MEM64(MEM64(colors) + 0xB0) + 8);
            x20 = &slot(typeof(System.Collections.Generic.ICollection<Color>));
            x21 = &slot(typeof(System.Collections.Generic.IList<Color>));
            x8 = MEM64(colors);
            x9 = MEM16(MEM64(colors) + 0x12A);
            L_1D68ECC:
            if (MEM64(x10 - 0x8) == x1) goto L_1D68F54;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D68ECC;
            }
            L_1D68EE4:
            il2cpp_helper_0xB00148(colors);
            goto L_1D68F60;
            L_1D68EF4:
            if (colors == 0) goto L_1D6924C;
            if (MEM16(MEM64(colors) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_1D68F28;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(colors) + 0xB0) + 8);
            x8 = MEM64(colors);
            x9 = MEM16(MEM64(colors) + 0x12A);
            L_1D68F10:
            if (MEM64(x10 - 0x8) == x1) goto L_1D68F38;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D68F10;
            }
            L_1D68F28:
            il2cpp_helper_0xB00148(colors);
            goto L_1D68F44;
            L_1D68F38:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D68F44:
            x0 = colors;
            x1 = 0;
            x2 = MEM64(x0 + 0x8);
            x8 = MEM64(x0);
            goto L_1D6906C;
            L_1D68F54:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D68F60:
            t1 = INDIRECT_CALL(MEM64(x0))(colors, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 != 1) {
                x0 = t1;
                goto L_1D68FB8;
            }
            x0 = t1;
            L_1D68F74:
            if (colors == 0) goto L_1D6924C;
            if (MEM16(MEM64(colors) + 0x12A) == 0) {
                x1 = MEM64(x20);
                goto L_1D68FA8;
            }
            x1 = MEM64(x20);
            x10 = (MEM64(MEM64(colors) + 0xB0) + 8);
            x8 = MEM64(colors);
            x9 = MEM16(MEM64(colors) + 0x12A);
            L_1D68F90:
            if (MEM64(x10 - 0x8) == x1) goto L_1D68FF8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D68F90;
            }
            L_1D68FA8:
            il2cpp_helper_0xB00148(colors);
            goto L_1D69004;
            L_1D68FB8:
            if (MEM16(MEM64(colors) + 0x12A) == 0) {
                x1 = MEM64(x20);
                goto L_1D68FE8;
            }
            x1 = MEM64(x20);
            x10 = (MEM64(MEM64(colors) + 0xB0) + 8);
            x8 = MEM64(colors);
            x9 = MEM16(MEM64(colors) + 0x12A);
            L_1D68FD0:
            if (MEM64(x10 - 0x8) == x1) goto L_1D6908C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D68FD0;
            }
            L_1D68FE8:
            il2cpp_helper_0xB00148(colors);
            goto L_1D69098;
            L_1D68FF8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D69004:
            t2 = INDIRECT_CALL(MEM64(x0))(colors, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM16(MEM64(colors) + 0x12A) == 0) {
                x1 = MEM64(x21);
                x20 = (t2 - 1);
                goto L_1D69044;
            }
            x0 = t2;
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(colors) + 0xB0) + 8);
            x20 = (t2 - 1);
            x8 = MEM64(colors);
            x9 = MEM16(MEM64(colors) + 0x12A);
            L_1D6902C:
            if (MEM64(x10 - 0x8) == x1) goto L_1D69054;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D6902C;
            }
            L_1D69044:
            il2cpp_helper_0xB00148(colors);
            goto L_1D69060;
            L_1D69054:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D69060:
            x0 = colors;
            x1 = x20;
            x2 = MEM64(x0 + 0x8);
            x8 = MEM64(x0);
            L_1D6906C:
            t3 = INDIRECT_CALL(x8)(colors, x1, x2, x3, x4, x5, x6, x7);
            x0 = t3;
            L_1D69070:
            return x0;
            L_1D6908C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D69098:
            t4 = INDIRECT_CALL(MEM64(x0))(colors, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM16(MEM64(colors) + 0x12A) == 0) {
                x1 = MEM64(x20);
                x20 = (((float)((t4 - 1)) * f8) == 0x7f800000 ? -0x80000000 : ((int)(((float)((t4 - 1)) * f8))));
                goto L_1D690F8;
            }
            x0 = t4;
            x1 = MEM64(x20);
            x10 = (MEM64(MEM64(colors) + 0xB0) + 8);
            x20 = (((float)((t4 - 1)) * f8) == 0x7f800000 ? -0x80000000 : ((int)(((float)((t4 - 1)) * f8))));
            x8 = MEM64(colors);
            x9 = MEM16(MEM64(colors) + 0x12A);
            L_1D690E0:
            if (MEM64(x10 - 0x8) == x1) goto L_1D69108;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D690E0;
            }
            L_1D690F8:
            il2cpp_helper_0xB00148(colors);
            goto L_1D69114;
            L_1D69108:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D69114:
            t5 = INDIRECT_CALL(MEM64(x0))(colors, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM16(MEM64(colors) + 0x12A) == 0) {
                f9 = (float)((t5 - 1));
                x1 = MEM64(x21);
                goto L_1D69158;
            }
            f9 = (float)((t5 - 1));
            x0 = t5;
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(colors) + 0xB0) + 8);
            x8 = MEM64(colors);
            x9 = MEM16(MEM64(colors) + 0x12A);
            L_1D69140:
            if (MEM64(x10 - 0x8) == x1) goto L_1D69168;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D69140;
            }
            L_1D69158:
            il2cpp_helper_0xB00148(colors);
            goto L_1D69174;
            L_1D69168:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D69174:
            t6 = INDIRECT_CALL(MEM64(x0))(colors, x20, MEM64(x0 + 0x8), x3, x4, x5, x6, x7);
            if (MEM16(MEM64(colors) + 0x12A) == 0) {
                f10 = f1;
                f11 = f2;
                f12 = f3;
                f14 = (f13 / f9);
                f9 = f0;
                x1 = MEM64(x21);
                x21 = (x20 + 1);
                goto L_1D691CC;
            }
            f10 = f1;
            f11 = f2;
            f12 = f3;
            f14 = (f13 / f9);
            f9 = f0;
            x0 = t6;
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(colors) + 0xB0) + 8);
            x21 = (x20 + 1);
            x8 = MEM64(colors);
            x9 = MEM16(MEM64(colors) + 0x12A);
            L_1D691B4:
            if (MEM64(x10 - 0x8) == x1) goto L_1D691DC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D691B4;
            }
            L_1D691CC:
            il2cpp_helper_0xB00148(colors);
            goto L_1D691E8;
            L_1D691DC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D691E8:
            t7 = INDIRECT_CALL(MEM64(x0))(colors, x21, MEM64(x0 + 0x8), x3, x4, x5, x6, x7);
            x0 = t7;
            goto L_1D69070;
            L_1D6924C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
