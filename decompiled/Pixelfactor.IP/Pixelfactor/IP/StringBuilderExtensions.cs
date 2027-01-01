// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP
// TypeDefIndex: 51
// ============================================================================
namespace Pixelfactor.IP
{
    public static class StringBuilderExtensions
    {
        // ---- Fields ----
        private static readonly char[] ms_digits; // 0x0
        private static readonly uint ms_default_decimal_places; // 0x8
        private static readonly char ms_default_pad_char; // 0xC

        // ---- Methods ----

        public static StringBuilder ConcatFormat<A>(StringBuilder string_builder, string format_string, A arg1) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: StringBuilderExtensions.ConcatFormat<__Il2CppFullySharedGenericType>
        // RVA: 0xDCF2D0 Offset: 0xDCF2D0
        public static StringBuilder ConcatFormat<A>(StringBuilder string_builder, string format_string, A arg1)
        {
            local_b48 = MEM64(x25 + 0x28);
            local_b98 = arg1;
            if (MEM64(x3 + 0x38) != 0) {
                x1 = format_string;
                x19 = format_string;
                x2 = arg1;
                x20 = string_builder;
                x21 = x3;
                x22 = arg1;
                x8 = MEM64(x3 + 0x38);
                goto L_DCF334;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.StringBuilderExtensions));
            if (MEM64(x3 + 0x38) != 0) {
                x21 = x3;
                x8 = MEM64(x3 + 0x38);
                goto L_DCF334;
            }
            il2cpp_helper_0xAFFFA8(x3);
            x21 = x3;
            x8 = MEM64(x3 + 0x38);
            L_DCF334:
            if ((MEM8(MEM64(x8) + 0x132) & 1) != 0) {
                x0 = MEM64(x8);
                goto L_DCF344;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x8));
            L_DCF344:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_DCF354;
            x24 = 8;
            goto L_DCF35C;
            L_DCF354:
            il2cpp_helper_0xB0EEE8(x0);
            x24 = (x0 - 0x10);
            L_DCF35C:
            if ((MEM8(MEM64(MEM64(x21 + 0x38)) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x21 + 0x38));
                x23 = (sp - ((x24 + 15) & 0x1fffffff0));
                goto L_DCF384;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x21 + 0x38)));
            x23 = (sp - ((x24 + 15) & 0x1fffffff0));
            L_DCF384:
            memcpy(x23, (MEM32(x0 + 0x28) < 0 ? arg1 : (x29 - 0x98)), x24);
            if (MEM32(typeof(Pixelfactor.IP.StringBuilderExtensions) + 0xE0) != 0) goto L_DCF3B8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.StringBuilderExtensions));
            L_DCF3B8:
            if ((MEM8(MEM64(MEM64(x21 + 0x38)) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x21 + 0x38));
                x21 = MEM64(MEM64(x21 + 0x38) + 0x8);
                x22 = MEM64(MEM64(MEM64(x21 + 0x38) + 0x8));
                goto L_DCF3D0;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x21 + 0x38)));
            x21 = MEM64(MEM64(x21 + 0x38) + 0x8);
            x22 = MEM64(MEM64(MEM64(x21 + 0x38) + 0x8));
            L_DCF3D0:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) {
                x8 = MEM32(x0 + 0x28);
                goto L_DCF3DC;
            }
            x23 = MEM64(x23);
            x8 = MEM32(x0 + 0x28);
            L_DCF3DC:
            local_b50 = 0;
            local_b54 = 0;
            local_b90 = string_builder;
            local_b88 = format_string;
            local_b80 = x23;
            local_b78 = (x29 - 0x4c);
            local_b70 = (x29 - 0x50);
            local_b68 = (x29 - 0x54);
            t1 = INDIRECT_CALL(MEM64(x21 + 0x10))(x22, x21, 0, (x29 - 0x90), (x29 - 0x60), x5, x6, x7);
            if (MEM64(x25 + 0x28) != MEM64(x25 + 0x28)) {
                x0 = local_b60;
                goto L_DCF448;
            }
            return local_b60;
            L_DCF448:
            __stack_chk_fail(x0);
        }

        public static StringBuilder ConcatFormat<A, B>(StringBuilder string_builder, string format_string, A arg1, B arg2) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: StringBuilderExtensions.ConcatFormat<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
        // RVA: 0xDCF44C Offset: 0xDCF44C
        public static StringBuilder ConcatFormat<A, B>(StringBuilder string_builder, string format_string, A arg1, B arg2)
        {
            local_bb0 = format_string;
            local_b58 = MEM64(x28 + 0x28);
            local_ba8 = arg2;
            local_ba0 = arg1;
            if (MEM64(x4 + 0x38) != 0) {
                x1 = format_string;
                x2 = arg1;
                x20 = string_builder;
                x21 = x4;
                x22 = arg2;
                x24 = arg1;
                x3 = arg2;
                x8 = MEM64(x4 + 0x38);
                goto L_DCF4B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.StringBuilderExtensions));
            if (MEM64(x4 + 0x38) != 0) {
                x21 = x4;
                x8 = MEM64(x4 + 0x38);
                goto L_DCF4B8;
            }
            il2cpp_helper_0xAFFFA8(x4);
            x21 = x4;
            x8 = MEM64(x4 + 0x38);
            L_DCF4B8:
            if ((MEM8(MEM64(x8) + 0x132) & 1) != 0) {
                x0 = MEM64(x8);
                goto L_DCF4C8;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x8));
            L_DCF4C8:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_DCF4D8;
            x26 = 8;
            goto L_DCF4E0;
            L_DCF4D8:
            il2cpp_helper_0xB0EEE8(x0);
            x26 = (x0 - 0x10);
            L_DCF4E0:
            if ((MEM8(MEM64(MEM64(x21 + 0x38) + 0x8) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x21 + 0x38) + 0x8);
                goto L_DCF4F4;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x21 + 0x38) + 0x8));
            L_DCF4F4:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_DCF504;
            x27 = 8;
            goto L_DCF50C;
            L_DCF504:
            il2cpp_helper_0xB0EEE8(x0);
            x27 = (x0 - 0x10);
            L_DCF50C:
            if ((MEM8(MEM64(MEM64(x21 + 0x38)) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x21 + 0x38));
                x19 = MEM64(x21 + 0x38);
                x23 = (sp - ((x26 + 15) & 0x1fffffff0));
                x25 = (sp - ((x27 + 15) & 0x1fffffff0));
                goto L_DCF54C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x21 + 0x38)));
            x19 = MEM64(x21 + 0x38);
            x23 = (sp - ((x26 + 15) & 0x1fffffff0));
            x25 = (sp - ((x27 + 15) & 0x1fffffff0));
            L_DCF54C:
            memcpy(x23, (MEM32(x0 + 0x28) < 0 ? arg1 : (x29 - 0xa0)), x26);
            if ((MEM8(MEM64(x19 + 0x8) + 0x132) & 1) != 0) {
                x0 = MEM64(x19 + 0x8);
                goto L_DCF578;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x19 + 0x8));
            L_DCF578:
            memcpy(x25, (MEM32(x0 + 0x28) < 0 ? arg2 : (x29 - 0xa8)), x27);
            if (MEM32(typeof(Pixelfactor.IP.StringBuilderExtensions) + 0xE0) != 0) goto L_DCF5AC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.StringBuilderExtensions));
            L_DCF5AC:
            if ((MEM8(MEM64(MEM64(x21 + 0x38)) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x21 + 0x38));
                x22 = MEM64(MEM64(x21 + 0x38) + 0x10);
                x24 = MEM64(MEM64(MEM64(x21 + 0x38) + 0x10));
                goto L_DCF5C8;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x21 + 0x38)));
            x22 = MEM64(MEM64(x21 + 0x38) + 0x10);
            x24 = MEM64(MEM64(MEM64(x21 + 0x38) + 0x10));
            L_DCF5C8:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_DCF5D4;
            x23 = MEM64(x23);
            L_DCF5D4:
            if ((MEM8(MEM64(MEM64(x21 + 0x38) + 0x8) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x21 + 0x38) + 0x8);
                goto L_DCF5E8;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x21 + 0x38) + 0x8));
            L_DCF5E8:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_DCF5F4;
            x25 = MEM64(x25);
            L_DCF5F4:
            local_b60 = 0;
            local_b88 = x23;
            local_b80 = x25;
            local_b98 = string_builder;
            local_b90 = format_string;
            local_b78 = (x29 - 0x5c);
            local_b70 = (x29 - 0x60);
            t1 = INDIRECT_CALL(MEM64(x22 + 0x10))(x24, x22, 0, (x29 - 0x98), (x29 - 0x68), x5, x6, x7);
            if (MEM64(x28 + 0x28) != MEM64(x28 + 0x28)) {
                x0 = local_b68;
                goto L_DCF660;
            }
            return local_b68;
            L_DCF660:
            __stack_chk_fail(x0);
        }

        public static StringBuilder ConcatFormat<A, B, C>(StringBuilder string_builder, string format_string, A arg1, B arg2, C arg3) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: StringBuilderExtensions.ConcatFormat<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
        // RVA: 0xDCF664 Offset: 0xDCF664
        public static StringBuilder ConcatFormat<A, B, C>(StringBuilder string_builder, string format_string, A arg1, B arg2, C arg3)
        {
            local_bc0 = format_string;
            local_bb8 = x8;
            local_b58 = MEM64(x8 + 0x28);
            local_ba8 = arg2;
            local_ba0 = arg1;
            local_bd0 = arg3;
            local_bc8 = string_builder;
            local_bb0 = arg3;
            if (MEM64(x5 + 0x38) != 0) {
                x1 = format_string;
                x2 = arg1;
                x21 = x5;
                x23 = arg2;
                x27 = arg1;
                x3 = arg2;
                x4 = arg3;
                x8 = MEM64(x5 + 0x38);
                goto L_DCF6D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.StringBuilderExtensions));
            if (MEM64(x5 + 0x38) != 0) {
                x21 = x5;
                x8 = MEM64(x5 + 0x38);
                goto L_DCF6D4;
            }
            il2cpp_helper_0xAFFFA8(x5);
            x21 = x5;
            x8 = MEM64(x5 + 0x38);
            L_DCF6D4:
            if ((MEM8(MEM64(x8) + 0x132) & 1) != 0) {
                x0 = MEM64(x8);
                goto L_DCF6E4;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x8));
            L_DCF6E4:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_DCF6F4;
            x28 = 8;
            goto L_DCF6FC;
            L_DCF6F4:
            il2cpp_helper_0xB0EEE8(x0);
            x28 = (x0 - 0x10);
            L_DCF6FC:
            if ((MEM8(MEM64(MEM64(x21 + 0x38) + 0x8) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x21 + 0x38) + 0x8);
                goto L_DCF710;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x21 + 0x38) + 0x8));
            L_DCF710:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_DCF720;
            x19 = 8;
            goto L_DCF728;
            L_DCF720:
            il2cpp_helper_0xB0EEE8(x0);
            x19 = (x0 - 0x10);
            L_DCF728:
            if ((MEM8(MEM64(MEM64(x21 + 0x38) + 0x10) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x21 + 0x38) + 0x10);
                goto L_DCF73C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x21 + 0x38) + 0x10));
            L_DCF73C:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_DCF74C;
            x20 = 8;
            goto L_DCF754;
            L_DCF74C:
            il2cpp_helper_0xB0EEE8(x0);
            x20 = (x0 - 0x10);
            L_DCF754:
            if ((MEM8(MEM64(MEM64(x21 + 0x38)) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x21 + 0x38));
                x22 = MEM64(x21 + 0x38);
                x24 = (sp - ((x28 + 15) & 0x1fffffff0));
                x25 = (sp - ((x19 + 15) & 0x1fffffff0));
                x26 = (sp - ((x20 + 15) & 0x1fffffff0));
                goto L_DCF7A8;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x21 + 0x38)));
            x22 = MEM64(x21 + 0x38);
            x24 = (sp - ((x28 + 15) & 0x1fffffff0));
            x25 = (sp - ((x19 + 15) & 0x1fffffff0));
            x26 = (sp - ((x20 + 15) & 0x1fffffff0));
            L_DCF7A8:
            memcpy(x24, (MEM32(x0 + 0x28) < 0 ? arg1 : (x29 - 0xa0)), x28);
            if ((MEM8(MEM64(x22 + 0x8) + 0x132) & 1) != 0) {
                x0 = MEM64(x22 + 0x8);
                goto L_DCF7D8;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x22 + 0x8));
            x22 = MEM64(x21 + 0x38);
            L_DCF7D8:
            memcpy(x25, (MEM32(x0 + 0x28) < 0 ? arg2 : (x29 - 0xa8)), x19);
            if ((MEM8(MEM64(x22 + 0x10) + 0x132) & 1) != 0) {
                x0 = MEM64(x22 + 0x10);
                goto L_DCF804;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x22 + 0x10));
            L_DCF804:
            memcpy(x26, (MEM32(x0 + 0x28) < 0 ? arg3 : (x29 - 0xb0)), x20);
            if (MEM32(typeof(Pixelfactor.IP.StringBuilderExtensions) + 0xE0) != 0) goto L_DCF83C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.StringBuilderExtensions));
            L_DCF83C:
            if ((MEM8(MEM64(MEM64(x21 + 0x38)) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x21 + 0x38));
                x19 = MEM64(MEM64(x21 + 0x38) + 0x18);
                x20 = MEM64(MEM64(MEM64(x21 + 0x38) + 0x18));
                goto L_DCF858;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x21 + 0x38)));
            x19 = MEM64(MEM64(x21 + 0x38) + 0x18);
            x20 = MEM64(MEM64(MEM64(x21 + 0x38) + 0x18));
            L_DCF858:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_DCF864;
            x24 = MEM64(x24);
            L_DCF864:
            if ((MEM8(MEM64(MEM64(x21 + 0x38) + 0x8) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x21 + 0x38) + 0x8);
                goto L_DCF878;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x21 + 0x38) + 0x8));
            L_DCF878:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_DCF884;
            x25 = MEM64(x25);
            L_DCF884:
            if ((MEM8(MEM64(MEM64(x21 + 0x38) + 0x10) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x21 + 0x38) + 0x10);
                goto L_DCF898;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x21 + 0x38) + 0x10));
            L_DCF898:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_DCF8A4;
            x26 = MEM64(x26);
            L_DCF8A4:
            local_b5c = 0;
            local_b80 = x25;
            local_b78 = x26;
            local_b90 = format_string;
            local_b88 = x24;
            local_b98 = string_builder;
            local_b70 = (x29 - 0x5c);
            t1 = INDIRECT_CALL(MEM64(x19 + 0x10))(x20, x19, 0, (x29 - 0x98), (x29 - 0x68), x5, x6, x7);
            if (MEM64(x8 + 0x28) != MEM64(x8 + 0x28)) {
                x0 = local_b68;
                goto L_DCF918;
            }
            return local_b68;
            L_DCF918:
            __stack_chk_fail(x0);
        }

        public static StringBuilder ConcatFormat<A, B, C, D>(StringBuilder string_builder, string format_string, A arg1, B arg2, C arg3, D arg4) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: StringBuilderExtensions.ConcatFormat<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
        // RVA: 0xDCF91C Offset: 0xDCF91C
        public static StringBuilder ConcatFormat<A, B, C, D>(StringBuilder string_builder, string format_string, A arg1, B arg2, C arg3, D arg4)
        {
            local_b60 = MEM64(x23 + 0x28);
            local_bf0 = arg1;
            local_be8 = arg2;
            local_ba8 = arg2;
            local_ba0 = arg1;
            local_be0 = arg3;
            local_bd8 = arg4;
            local_bb8 = arg4;
            local_bb0 = arg3;
            if (MEM64(x6 + 0x38) != 0) {
                x1 = format_string;
                x19 = string_builder;
                x2 = arg1;
                x20 = format_string;
                x21 = x6;
                x3 = arg2;
                x4 = arg3;
                x5 = arg4;
                x8 = MEM64(x6 + 0x38);
                goto L_DCF98C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.StringBuilderExtensions));
            if (MEM64(x6 + 0x38) != 0) {
                x21 = x6;
                x8 = MEM64(x6 + 0x38);
                goto L_DCF98C;
            }
            il2cpp_helper_0xAFFFA8(x6);
            x21 = x6;
            x8 = MEM64(x6 + 0x38);
            L_DCF98C:
            if ((MEM8(MEM64(x8) + 0x132) & 1) != 0) {
                x0 = MEM64(x8);
                goto L_DCF99C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x8));
            L_DCF99C:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_DCF9AC;
            x22 = 8;
            goto L_DCF9B4;
            L_DCF9AC:
            il2cpp_helper_0xB0EEE8(x0);
            x22 = (x0 - 0x10);
            L_DCF9B4:
            if ((MEM8(MEM64(MEM64(x21 + 0x38) + 0x10) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x21 + 0x38) + 0x10);
                goto L_DCF9C8;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x21 + 0x38) + 0x10));
            L_DCF9C8:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_DCF9D8;
            x24 = 8;
            goto L_DCF9E0;
            L_DCF9D8:
            il2cpp_helper_0xB0EEE8(x0);
            x24 = (x0 - 0x10);
            L_DCF9E0:
            if ((MEM8(MEM64(MEM64(x21 + 0x38) + 0x20) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x21 + 0x38) + 0x20);
                goto L_DCF9F4;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x21 + 0x38) + 0x20));
            L_DCF9F4:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_DCFA04;
            x25 = 8;
            goto L_DCFA0C;
            L_DCFA04:
            il2cpp_helper_0xB0EEE8(x0);
            x25 = (x0 - 0x10);
            L_DCFA0C:
            if ((MEM8(MEM64(MEM64(x21 + 0x38) + 0x30) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x21 + 0x38) + 0x30);
                goto L_DCFA20;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x21 + 0x38) + 0x30));
            L_DCFA20:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_DCFA30;
            x10 = 8;
            goto L_DCFA38;
            L_DCFA30:
            il2cpp_helper_0xB0EEE8(x0);
            x10 = (x0 - 0x10);
            L_DCFA38:
            local_bc0 = (sp - ((x22 + 15) & 0x1fffffff0));
            local_bc8 = (sp - ((x24 + 15) & 0x1fffffff0));
            local_bd0 = (sp - ((x25 + 15) & 0x1fffffff0));
            if (format_string == 0) goto L_DCFF80;
            if (MEM32(format_string + 0x10) < 1) {
                x8 = MEM32(format_string + 0x10);
                goto L_DCFF28;
            }
            MEM64((x29 - 0x10) - 0x100) = x10;
            MEM64((x29 - 8) - 0x100) = x25;
            local_b100 = x24;
            local_bf8 = x22;
            MEM64((x29 - 0x18) - 0x100) = x23;
            x22 = 0;
            x27 = 0;
            L_DCFAC8:
            t1 = System.String.get_Chars(format_string, x27);
            if ((t1 & 0xffff) != 0x7b) {
                x0 = t1;
                goto L_DCFB3C;
            }
            if ((t1 & 0xffff) <= 0x7b) {
                x3 = (x27 - x22);
                goto L_DCFB04;
            }
            if (string_builder == 0) {
                x0 = t1;
                x3 = (x27 - x22);
                goto L_DCFF80;
            }
            System.Text.StringBuilder.Append(string_builder, format_string, x22, (x27 - x22));
            L_DCFB04:
            t2 = System.String.get_Chars(format_string, (x27 + 1));
            if ((t2 & 0xffff) != 0x7b) {
                x0 = t2;
                goto L_DCFB44;
            }
            if (string_builder == 0) {
                x0 = t2;
                goto L_DCFF80;
            }
            t3 = System.Text.StringBuilder.Append(string_builder, 0x7b);
            x0 = t3;
            x27 = (x27 + 3);
            goto L_DCFF0C;
            L_DCFB3C:
            x27 = (x27 + 1);
            goto L_DCFF10;
            L_DCFB44:
            t4 = System.String.get_Chars(format_string, (x27 + 2));
            if ((t4 & 0xffff) != 0x3a) {
                x22 = (x27 + 2);
                x28 = x0;
                goto L_DCFBBC;
            }
            t5 = System.String.get_Chars(format_string, (x27 + 3));
            if ((t5 & 0xffff) != 0x30) {
                x22 = (x27 + 3);
                x28 = x0;
                goto L_DCFBD0;
            }
            x22 = (x27 + 3);
            x23 = 0;
            x28 = x0;
            x8 = (t5 & 0xffff);
            L_DCFB8C:
            t6 = System.String.get_Chars(format_string, ((x27 + x23) + 4));
            if ((t6 & 0xffff) == 0x30) {
                x23 = (x23 + 1);
                x8 = (t6 & 0xffff);
                goto L_DCFB8C;
            }
            x22 = ((x27 + (x23 + 1)) + 3);
            x23 = (x23 + 1);
            goto L_DCFBD4;
            L_DCFBBC:
            L_DCFBC0:
            x27 = x22;
            goto L_DCFCB0;
            L_DCFBD0:
            x23 = 0;
            L_DCFBD4:
            t7 = System.String.get_Chars(format_string, x22);
            if ((t7 & 0xffff) != 0x58) goto L_DCFC38;
            t8 = System.String.get_Chars(format_string, (x22 + 1));
            if ((t8 & 0xffff) < 0x30) {
                x27 = (x22 + 1);
                goto L_DCFC2C;
            }
            t9 = System.String.get_Chars(format_string, (x22 + 1));
            if ((t9 & 0xffff) <= 0x39) {
                x27 = (x22 + 1);
                goto L_DCFC8C;
            }
            x27 = (x22 + 1);
            L_DCFC2C:
            goto L_DCFCB0;
            L_DCFC38:
            t10 = System.String.get_Chars(format_string, x22);
            if ((t10 & 0xffff) != 0x2e) goto L_DCFBC0;
            x24 = -1;
            x8 = (t10 & 0xffff);
            L_DCFC58:
            t11 = System.String.get_Chars(format_string, ((x22 + x24) + 2));
            if ((t11 & 0xffff) == 0x30) {
                x24 = (x24 + 1);
                x8 = (t11 & 0xffff);
                goto L_DCFC58;
            }
            x27 = ((x22 + (x24 + 1)) + 1);
            goto L_DCFCB0;
            L_DCFC8C:
            t12 = System.String.get_Chars(format_string, x27);
            x27 = (x22 + 2);
            L_DCFCB0:
            t13 = System.String.get_Chars(format_string, x27);
            if ((t13 & 0xffff) != 0x7d) {
                x27 = (x27 + 1);
                goto L_DCFCB0;
            }
            if (((x28 & 0xffff) - 0x30) > 3) {
                x0 = t13;
                x27 = (x27 + 1);
                goto L_DCFF0C;
            }
            goto (0xdcfcf8 + MEM8(0x2addf04[((x28 & 0xffff) - 0x30)])); // indirect jump / switch
            L_DCFF0C:
            x22 = x27;
            L_DCFF10:
            if (x27 < MEM32(format_string + 0x10)) goto L_DCFAC8;
            x23 = MEM64((x29 - 0x18) - 0x100);
            x8 = MEM32(format_string + 0x10);
            goto L_DCFF2C;
            L_DCFF28:
            x22 = 0;
            L_DCFF2C:
            if (x27 <= MEM32(format_string + 0x10)) {
                x3 = (x8 - x22);
                goto L_DCFF4C;
            }
            if (string_builder == 0) {
                x3 = (x8 - x22);
                goto L_DCFF80;
            }
            t14 = System.Text.StringBuilder.Append(string_builder, format_string, x22, (x8 - x22));
            x0 = t14;
            L_DCFF4C:
            if (MEM64(x23 + 0x28) != MEM64(x23 + 0x28)) goto L_DCFF84;
            return string_builder;
            L_DCFF80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_DCFF84:
            __stack_chk_fail(x0);
        }

        private static void ConcatFormatValue<T>(StringBuilder string_builder, T arg, uint padding, uint base_value, uint decimal_places) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: StringBuilderExtensions.ConcatFormatValue<__Il2CppFullySharedGenericType>
        // RVA: 0xDCFF88 Offset: 0xDCFF88
        private static void ConcatFormatValue<T>(StringBuilder string_builder, T arg, uint padding, uint base_value, uint decimal_places)
        {
            local_b94 = decimal_places;
            local_b90 = base_value;
            local_b8c = padding;
            local_b88 = x8;
            local_b68 = MEM64(x8 + 0x28);
            local_b80 = arg;
            if (MEM64(x5 + 0x38) != 0) {
                x1 = arg;
                x2 = padding;
                x23 = x5;
                x24 = arg;
                x3 = base_value;
                x4 = decimal_places;
                x8 = MEM64(x5 + 0x38);
                goto L_DD0008;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Convert));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.StringBuilderExtensions));
            if (MEM64(x5 + 0x38) != 0) {
                x23 = x5;
                x8 = MEM64(x5 + 0x38);
                goto L_DD0008;
            }
            il2cpp_helper_0xAFFFA8(x5);
            x23 = x5;
            x8 = MEM64(x5 + 0x38);
            L_DD0008:
            if ((MEM8(MEM64(x8) + 0x132) & 1) != 0) {
                x0 = MEM64(x8);
                goto L_DD0018;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x8));
            L_DD0018:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_DD0028;
            x0 = 0x18;
            goto L_DD002C;
            L_DD0028:
            il2cpp_helper_0xB0EEE8(x0);
            L_DD002C:
            if ((MEM8(MEM64(MEM64(x23 + 0x38)) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x23 + 0x38));
                x26 = (sp - ((x0 + 15) & 0x1fffffff0));
                goto L_DD0058;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x23 + 0x38)));
            x26 = (sp - ((x0 + 15) & 0x1fffffff0));
            L_DD0058:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_DD0068;
            x0 = 0x18;
            goto L_DD006C;
            L_DD0068:
            il2cpp_helper_0xB0EEE8(x0);
            L_DD006C:
            local_ba0 = (sp - ((x0 + 15) & 0x1fffffff0));
            if ((MEM8(MEM64(MEM64(x23 + 0x38)) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x23 + 0x38));
                goto L_DD009C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x23 + 0x38)));
            L_DD009C:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_DD00AC;
            x0 = 0x18;
            goto L_DD00B0;
            L_DD00AC:
            il2cpp_helper_0xB0EEE8(x0);
            L_DD00B0:
            if ((MEM8(MEM64(MEM64(x23 + 0x38)) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x23 + 0x38));
                goto L_DD00DC;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x23 + 0x38)));
            L_DD00DC:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_DD00EC;
            x0 = 0x18;
            goto L_DD00F0;
            L_DD00EC:
            il2cpp_helper_0xB0EEE8(x0);
            L_DD00F0:
            if ((MEM8(MEM64(MEM64(x23 + 0x38)) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x23 + 0x38));
                x9 = sp;
                goto L_DD011C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x23 + 0x38)));
            L_DD011C:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_DD012C;
            x8 = 8;
            goto L_DD0134;
            L_DD012C:
            il2cpp_helper_0xB0EEE8(x0);
            x8 = (x0 - 0x10);
            L_DD0134:
            if ((MEM8(MEM64(MEM64(x23 + 0x38)) + 0x132) & 1) != 0) {
                x22 = MEM64(MEM64(x23 + 0x38));
                x8 = MEM64(x23 + 0x38);
                goto L_DD016C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x23 + 0x38)));
            x22 = x0;
            x8 = MEM64(x23 + 0x38);
            L_DD016C:
            if ((MEM8(MEM64(x8) + 0x132) & 1) != 0) {
                x0 = MEM64(x8);
                x19 = MEM64(x8 + 0x8);
                goto L_DD017C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x8));
            x19 = MEM64(x8 + 0x8);
            L_DD017C:
            il2cpp_helper_0xB0F3D4(x22);
            if ((local_b78 - 9) > 9) goto L_DD046C;
            goto (0xdd01cc + MEM8(0x2addf08[(local_b78 - 9)])); // indirect jump / switch
            L_DD046C:
            if (MEM64(x8 + 0x28) != MEM64(x8 + 0x28)) goto L_DD04A4;
            return;
            L_DD04A4:
            t1 = __stack_chk_fail(x0);
            IL2CPP_THROW_NULL_REFERENCE(t1);
        }

        // RVA: 0x1D6E9C8 Offset: 0x1D6E9C8
        public static StringBuilder Concat(StringBuilder string_builder, uint uint_val, uint pad_amount, char pad_char, uint base_val)
        {
            if ((*(0x3B09CEE) & 1) != 0) {
                x1 = uint_val;
                x19 = base_val;
                x2 = pad_amount;
                x20 = string_builder;
                x21 = uint_val;
                x22 = pad_char;
                x23 = pad_amount;
                x3 = pad_char;
                x4 = base_val;
                goto L_1D6EA1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.StringBuilderExtensions));
            *(0x3B09CEE) = 1;
            L_1D6EA1C:
            x25 = &slot(typeof(Pixelfactor.IP.StringBuilderExtensions));
            x26 = 0;
            x8 = &slot(typeof(System.Math));
            x9 = uint_val;
            L_1D6EA34:
            if (uint_val >= base_val) {
                x26 = (x26 - 1);
                x9 = (uint_val /u base_val);
                goto L_1D6EA34;
            }
            if (MEM32(MEM64(x8) + 0xE0) != 0) {
                x24 = (-(x26 - 1));
                x26 = (x26 - 1);
                goto L_1D6EA58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x8));
            x24 = (-(x26 - 1));
            x26 = (x26 - 1);
            L_1D6EA58:
            t1 = System.Math.Max(pad_amount, x24);
            if (string_builder == 0) {
                x0 = t1;
                goto L_1D6EB14;
            }
            System.Text.StringBuilder.Append(string_builder, pad_char, t1);
            t2 = System.Text.StringBuilder.get_Length(string_builder);
            if (x26 == 0) goto L_1D6EAF8;
            x22 = 0;
            x23 = (t2 - 1);
            x24 = (x26 + 1);
            L_1D6EA9C:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_1D6EAB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_1D6EAB0:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_1D6EB14;
            if ((uint_val - ((uint_val /u base_val) * base_val)) >= MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18)) goto L_1D6EB18;
            System.Text.StringBuilder.set_Chars(string_builder, (x23 + x22), MEM16((MEM64(MEM64(x0 + 0xB8)) + (uint_val - ((uint_val /u base_val) * base_val))) + 0x20));
            if (x24 != x22) {
                x21 = (uint_val /u base_val);
                x22 = (x22 - 1);
                goto L_1D6EA9C;
            }
            L_1D6EAF8:
            return string_builder;
            L_1D6EB14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D6EB18:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1D6EB1C Offset: 0x1D6EB1C
        public static StringBuilder Concat(StringBuilder string_builder, uint uint_val)
        {
            if ((*(0x3B09CEF) & 1) != 0) {
                x1 = uint_val;
                x19 = uint_val;
                x20 = string_builder;
                x21 = &slot(typeof(Pixelfactor.IP.StringBuilderExtensions));
                goto L_1D6EB58;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.StringBuilderExtensions));
            *(0x3B09CEF) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.StringBuilderExtensions));
            L_1D6EB58:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1D6EB6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1D6EB6C:
            return Pixelfactor.IP.StringBuilderExtensions.Concat(string_builder, uint_val, 0, MEM16(MEM64(x0 + 0xB8) + 0xC), 10); // tail call
        }

        // RVA: 0x1D6EB94 Offset: 0x1D6EB94
        public static StringBuilder Concat(StringBuilder string_builder, uint uint_val, uint pad_amount)
        {
            if ((*(0x3B09CF0) & 1) != 0) {
                x1 = uint_val;
                x19 = pad_amount;
                x2 = pad_amount;
                x20 = uint_val;
                x21 = string_builder;
                x22 = &slot(typeof(Pixelfactor.IP.StringBuilderExtensions));
                goto L_1D6EBD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.StringBuilderExtensions));
            *(0x3B09CF0) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.StringBuilderExtensions));
            L_1D6EBD4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1D6EBE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1D6EBE8:
            return Pixelfactor.IP.StringBuilderExtensions.Concat(string_builder, uint_val, pad_amount, MEM16(MEM64(x0 + 0xB8) + 0xC), 10); // tail call
        }

        // RVA: 0x1D6EC10 Offset: 0x1D6EC10
        public static StringBuilder Concat(StringBuilder string_builder, uint uint_val, uint pad_amount, char pad_char)
        {
            if ((*(0x3B09CF1) & 1) != 0) {
                x1 = uint_val;
                x19 = pad_char;
                x2 = pad_amount;
                x20 = pad_amount;
                x21 = uint_val;
                x22 = string_builder;
                x23 = &slot(typeof(Pixelfactor.IP.StringBuilderExtensions));
                x3 = pad_char;
                goto L_1D6EC58;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.StringBuilderExtensions));
            *(0x3B09CF1) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.StringBuilderExtensions));
            L_1D6EC58:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1D6EC68;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1D6EC68:
            return Pixelfactor.IP.StringBuilderExtensions.Concat(string_builder, uint_val, pad_amount, pad_char, 10); // tail call
        }

        // RVA: 0x1D6EC90 Offset: 0x1D6EC90
        public static StringBuilder Concat(StringBuilder string_builder, int int_val, uint pad_amount, char pad_char, uint base_val)
        {
            if ((*(0x3B09CF2) & 1) != 0) {
                x0 = string_builder;
                x1 = int_val;
                x19 = string_builder;
                x2 = pad_amount;
                x20 = base_val;
                x21 = pad_char;
                x22 = pad_amount;
                x23 = int_val;
                x3 = pad_char;
                x4 = base_val;
                goto L_1D6ECD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.StringBuilderExtensions));
            *(0x3B09CF2) = 1;
            L_1D6ECD4:
            if (((int_val >> 31) & 1) != 0) {
                x24 = &slot(typeof(Pixelfactor.IP.StringBuilderExtensions));
                goto L_1D6ECE8;
            }
            x0 = typeof(Pixelfactor.IP.StringBuilderExtensions);
            goto L_1D6ED04;
            L_1D6ECE8:
            if (string_builder == 0) goto L_1D6ED3C;
            System.Text.StringBuilder.Append(string_builder, 0x2d);
            x0 = MEM64(x24);
            x23 = (-int_val);
            L_1D6ED04:
            if (MEM32(x0 + 0xE0) != 0) goto L_1D6ED10;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_1D6ED10:
            t1 = Pixelfactor.IP.StringBuilderExtensions.Concat(string_builder, x23, pad_amount, pad_char, base_val);
            return t1;
            L_1D6ED3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D6ED40 Offset: 0x1D6ED40
        public static StringBuilder Concat(StringBuilder string_builder, int int_val)
        {
            if ((*(0x3B09CF3) & 1) != 0) {
                x1 = int_val;
                x19 = int_val;
                x20 = string_builder;
                x21 = &slot(typeof(Pixelfactor.IP.StringBuilderExtensions));
                goto L_1D6ED7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.StringBuilderExtensions));
            *(0x3B09CF3) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.StringBuilderExtensions));
            L_1D6ED7C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1D6ED90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1D6ED90:
            return Pixelfactor.IP.StringBuilderExtensions.Concat(string_builder, int_val, 0, MEM16(MEM64(x0 + 0xB8) + 0xC), 10); // tail call
        }

        // RVA: 0x1D6EDB8 Offset: 0x1D6EDB8
        public static StringBuilder Concat(StringBuilder string_builder, int int_val, uint pad_amount)
        {
            if ((*(0x3B09CF4) & 1) != 0) {
                x1 = int_val;
                x19 = pad_amount;
                x2 = pad_amount;
                x20 = int_val;
                x21 = string_builder;
                x22 = &slot(typeof(Pixelfactor.IP.StringBuilderExtensions));
                goto L_1D6EDF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.StringBuilderExtensions));
            *(0x3B09CF4) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.StringBuilderExtensions));
            L_1D6EDF8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1D6EE0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1D6EE0C:
            return Pixelfactor.IP.StringBuilderExtensions.Concat(string_builder, int_val, pad_amount, MEM16(MEM64(x0 + 0xB8) + 0xC), 10); // tail call
        }

        // RVA: 0x1D6EE34 Offset: 0x1D6EE34
        public static StringBuilder Concat(StringBuilder string_builder, int int_val, uint pad_amount, char pad_char)
        {
            if ((*(0x3B09CF5) & 1) != 0) {
                x1 = int_val;
                x19 = pad_char;
                x2 = pad_amount;
                x20 = pad_amount;
                x21 = int_val;
                x22 = string_builder;
                x23 = &slot(typeof(Pixelfactor.IP.StringBuilderExtensions));
                x3 = pad_char;
                goto L_1D6EE7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.StringBuilderExtensions));
            *(0x3B09CF5) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.StringBuilderExtensions));
            L_1D6EE7C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1D6EE8C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1D6EE8C:
            return Pixelfactor.IP.StringBuilderExtensions.Concat(string_builder, int_val, pad_amount, pad_char, 10); // tail call
        }

        // RVA: 0x1D6EEB4 Offset: 0x1D6EEB4
        public static StringBuilder Concat(StringBuilder string_builder, float float_val, uint decimal_places, uint pad_amount, char pad_char)
        {
            if ((*(0x3B09CF6) & 1) != 0) {
                f8 = f0;
                x1 = float_val;
                x19 = string_builder;
                x2 = decimal_places;
                x20 = float_val;
                x21 = pad_amount;
                x22 = decimal_places;
                x3 = pad_amount;
                x4 = pad_char;
                goto L_1D6EF08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.StringBuilderExtensions));
            *(0x3B09CF6) = 1;
            f8 = f0;
            L_1D6EF08:
            if (float_val == 0) {
                x24 = &slot(typeof(Pixelfactor.IP.StringBuilderExtensions));
                goto L_1D6EFD8;
            }
            if (MEM32(typeof(Pixelfactor.IP.StringBuilderExtensions) + 0xE0) != 0) {
                x23 = (f8 == 0x7f800000 ? -0x80000000 : ((int)(f8)));
                x24 = &slot(typeof(Pixelfactor.IP.StringBuilderExtensions));
                goto L_1D6EF3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.StringBuilderExtensions));
            x23 = (f8 == 0x7f800000 ? -0x80000000 : ((int)(f8)));
            x24 = &slot(typeof(Pixelfactor.IP.StringBuilderExtensions));
            L_1D6EF3C:
            t1 = Pixelfactor.IP.StringBuilderExtensions.Concat(string_builder, x23, decimal_places, pad_amount, 10);
            if (string_builder == 0) {
                x0 = t1;
                goto L_1D6F04C;
            }
            System.Text.StringBuilder.Append(string_builder, 0x2e);
            if (MEM32(typeof(System.Math) + 0xE0) != 0) goto L_1D6EF80;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_1D6EF80:
            f0 = (float)(x23);
            f1 = ?;
            L_1D6EF8C:
            if (f8 != 0x7f800000) {
                f0 = (f0 * f1);
                x20 = (float_val - 1);
                goto L_1D6EF8C;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                f8 = ((f0 * f1) + ?);
                goto L_1D6EFB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            f8 = ((f0 * f1) + ?);
            L_1D6EFB0:
            Pixelfactor.IP.StringBuilderExtensions.Concat(string_builder, (f8 < 0 ? ((int)(f8)) : ((int)(f8))), 0, 0x30, 10);
            goto L_1D6F030;
            L_1D6EFD8:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = ((f8 < 0 ? (f8 + ?) : (f8 + ?)) == 0x7f800000 ? -0x80000000 : ((int)((f8 < 0 ? (f8 + ?) : (f8 + ?)))));
                goto L_1D6F018;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = ((f8 < 0 ? (f8 + ?) : (f8 + ?)) == 0x7f800000 ? -0x80000000 : ((int)((f8 < 0 ? (f8 + ?) : (f8 + ?)))));
            L_1D6F018:
            Pixelfactor.IP.StringBuilderExtensions.Concat(string_builder, x20, decimal_places, x21, 10);
            L_1D6F030:
            return string_builder;
            L_1D6F04C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D6F050 Offset: 0x1D6F050
        public static StringBuilder Concat(StringBuilder string_builder, float float_val)
        {
            if ((*(0x3B09CF7) & 1) != 0) {
                f8 = f0;
                x1 = float_val;
                x19 = string_builder;
                x20 = &slot(typeof(Pixelfactor.IP.StringBuilderExtensions));
                goto L_1D6F08C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.StringBuilderExtensions));
            *(0x3B09CF7) = 1;
            f8 = f0;
            x20 = &slot(typeof(Pixelfactor.IP.StringBuilderExtensions));
            L_1D6F08C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1D6F0A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1D6F0A0:
            return Pixelfactor.IP.StringBuilderExtensions.Concat(string_builder, MEM32(MEM64(x0 + 0xB8) + 0x8), 0, MEM16(MEM64(x0 + 0xB8) + 0xC), x4); // tail call
        }

        // RVA: 0x1D6F0C8 Offset: 0x1D6F0C8
        public static StringBuilder Concat(StringBuilder string_builder, float float_val, uint decimal_places)
        {
            if ((*(0x3B09CF8) & 1) != 0) {
                f8 = f0;
                x1 = float_val;
                x19 = float_val;
                x2 = decimal_places;
                x20 = string_builder;
                x21 = &slot(typeof(Pixelfactor.IP.StringBuilderExtensions));
                goto L_1D6F10C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.StringBuilderExtensions));
            *(0x3B09CF8) = 1;
            f8 = f0;
            x21 = &slot(typeof(Pixelfactor.IP.StringBuilderExtensions));
            L_1D6F10C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1D6F120;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1D6F120:
            return Pixelfactor.IP.StringBuilderExtensions.Concat(string_builder, float_val, 0, MEM16(MEM64(x0 + 0xB8) + 0xC), x4); // tail call
        }

        // RVA: 0x1D6F14C Offset: 0x1D6F14C
        public static StringBuilder Concat(StringBuilder string_builder, float float_val, uint decimal_places, uint pad_amount)
        {
            if ((*(0x3B09CF9) & 1) != 0) {
                f8 = f0;
                x1 = float_val;
                x19 = decimal_places;
                x2 = decimal_places;
                x20 = float_val;
                x21 = string_builder;
                x22 = &slot(typeof(Pixelfactor.IP.StringBuilderExtensions));
                x3 = pad_amount;
                goto L_1D6F194;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.StringBuilderExtensions));
            *(0x3B09CF9) = 1;
            f8 = f0;
            x22 = &slot(typeof(Pixelfactor.IP.StringBuilderExtensions));
            L_1D6F194:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1D6F1A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1D6F1A8:
            return Pixelfactor.IP.StringBuilderExtensions.Concat(string_builder, float_val, decimal_places, MEM16(MEM64(x0 + 0xB8) + 0xC), x4); // tail call
        }

        // RVA: 0x1D6F1D4 Offset: 0x1D6F1D4
        private static void .cctor()
        {
            if ((*(0x3B09CFA) & 1) != 0) {
                x19 = &slot(metadata(Field$<PrivateImplementationDetails>.2EF83B43314F8CD03190EEE30ECCF048DA37791237F27C62A579F23EACE9FD70));
                x20 = &slot(typeof(Pixelfactor.IP.StringBuilderExtensions));
                x22 = &slot(typeof(char[]));
                goto L_1D6F230;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(char[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.StringBuilderExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(metadata(Field$<PrivateImplementationDetails>.2EF83B43314F8CD03190EEE30ECCF048DA37791237F27C62A579F23EACE9FD70));
            *(0x3B09CFA) = 1;
            x19 = &slot(metadata(Field$<PrivateImplementationDetails>.2EF83B43314F8CD03190EEE30ECCF048DA37791237F27C62A579F23EACE9FD70));
            x20 = &slot(typeof(Pixelfactor.IP.StringBuilderExtensions));
            x22 = &slot(typeof(char[]));
            L_1D6F230:
            il2cpp_helper_0xB0E9F0(MEM64(x22));
            System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(x0, MEM64(x19));
            MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0);
            MEM32(MEM64(MEM64(x20) + 0xB8) + 0x8) = 5;
            MEM16(MEM64(MEM64(x20) + 0xB8) + 0xC) = 0x30;
            return;
        }
    }
}
