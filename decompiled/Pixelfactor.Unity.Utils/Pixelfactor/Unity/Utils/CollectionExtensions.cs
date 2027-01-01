// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.Unity.Utils.dll
// Namespace: Pixelfactor.Unity.Utils
// TypeDefIndex: 11594
// ============================================================================
namespace Pixelfactor.Unity.Utils
{
    public static class CollectionExtensions
    {
        // ---- Methods ----

        public static TValue GetItemOrDefault<TKey, TValue>(IDictionary<TKey, TValue> dictionary, TKey key) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: CollectionExtensions.GetItemOrDefault<int, object>
        // RVA: 0xCFF644 Offset: 0xCFF644
        public static TValue GetItemOrDefault<TKey, TValue>(IDictionary<TKey, TValue> dictionary, TKey key)
        {
            if (MEM64(x2 + 0x38) != 0) {
                x0 = dictionary;
                x1 = key;
                x19 = key;
                x20 = dictionary;
                x21 = x2;
                goto L_CFF66C;
            }
            il2cpp_helper_0xAFFFA8(x2);
            x21 = x2;
            L_CFF66C:
            local_8 = 0;
            if (dictionary == 0) goto L_CFF70C;
            if ((MEM8(MEM64(MEM64(x21 + 0x38)) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x21 + 0x38));
                goto L_CFF690;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x21 + 0x38)));
            x1 = x0;
            L_CFF690:
            if (MEM16(MEM64(dictionary) + 0x12A) == 0) goto L_CFF6BC;
            x10 = (MEM64(MEM64(dictionary) + 0xB0) + 8);
            x8 = MEM64(dictionary);
            x9 = MEM16(MEM64(dictionary) + 0x12A);
            L_CFF6A4:
            if (MEM64(x10 - 0x8) == x1) goto L_CFF6CC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_CFF6A4;
            }
            L_CFF6BC:
            il2cpp_helper_0xB00148(dictionary);
            goto L_CFF6DC;
            L_CFF6CC:
            x0 = ((x8 + (MEM32(x10) + 7)) + 0x138);
            L_CFF6DC:
            t1 = INDIRECT_CALL(MEM64(x0))(dictionary, key, (sp + 8), MEM64(x0 + 0x8), x4, x5, x6, x7);
            return ((t1 & 1) != 0 ? 0 : 0);
            L_CFF70C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: CollectionExtensions.GetItemOrDefault<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
        // RVA: 0xCFF710 Offset: 0xCFF710
        public static TValue GetItemOrDefault<TKey, TValue>(IDictionary<TKey, TValue> dictionary, TKey key)
        {
            local_b80 = x2;
            local_b58 = MEM64(x19 + 0x28);
            local_b78 = key;
            if (MEM64(x3 + 0x38) != 0) {
                x1 = key;
                x20 = dictionary;
                x24 = x3;
                x27 = key;
                x8 = MEM64(x3 + 0x38);
                goto L_CFF764;
            }
            il2cpp_helper_0xAFFFA8(x3);
            x24 = x3;
            x8 = MEM64(x3 + 0x38);
            L_CFF764:
            if ((MEM8(MEM64(x8 + 0x20) + 0x132) & 1) != 0) {
                x0 = MEM64(x8 + 0x20);
                goto L_CFF774;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x8 + 0x20));
            L_CFF774:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_CFF784;
            x21 = 8;
            goto L_CFF78C;
            L_CFF784:
            il2cpp_helper_0xB0EEE8(x0);
            x21 = (x0 - 0x10);
            L_CFF78C:
            if ((MEM8(MEM64(MEM64(x24 + 0x38) + 0x8) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x24 + 0x38) + 0x8);
                goto L_CFF7A0;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x24 + 0x38) + 0x8));
            L_CFF7A0:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_CFF7B0;
            x28 = 8;
            goto L_CFF7B8;
            L_CFF7B0:
            il2cpp_helper_0xB0EEE8(x0);
            x28 = (x0 - 0x10);
            L_CFF7B8:
            memset((sp - ((x21 + 15) & 0x1fffffff0)), 0, x21);
            memset((sp - ((x21 + 15) & 0x1fffffff0)), 0, x21);
            if ((MEM8(MEM64(MEM64(x24 + 0x38) + 0x8) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x24 + 0x38) + 0x8);
                x22 = (sp - ((x21 + 15) & 0x1fffffff0));
                x23 = (sp - ((x21 + 15) & 0x1fffffff0));
                x25 = (sp - ((x21 + 15) & 0x1fffffff0));
                x26 = (sp - ((x28 + 15) & 0x1fffffff0));
                goto L_CFF82C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x24 + 0x38) + 0x8));
            x22 = (sp - ((x21 + 15) & 0x1fffffff0));
            x23 = (sp - ((x21 + 15) & 0x1fffffff0));
            x25 = (sp - ((x21 + 15) & 0x1fffffff0));
            x26 = (sp - ((x28 + 15) & 0x1fffffff0));
            L_CFF82C:
            memcpy(x26, (MEM32(x0 + 0x28) < 0 ? key : (x29 - 0x78)), x28);
            if (dictionary == 0) goto L_CFF960;
            if ((MEM8(MEM64(MEM64(x24 + 0x38)) + 0x132) & 1) != 0) {
                x27 = MEM64(MEM64(x24 + 0x38));
                x8 = MEM64(x24 + 0x38);
                goto L_CFF86C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x24 + 0x38)));
            x27 = x0;
            x8 = MEM64(x24 + 0x38);
            L_CFF86C:
            if ((MEM8(MEM64(x8 + 0x8) + 0x132) & 1) != 0) {
                x0 = MEM64(x8 + 0x8);
                goto L_CFF87C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x8 + 0x8));
            L_CFF87C:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_CFF888;
            x26 = MEM64(x26);
            L_CFF888:
            if (MEM16(MEM64(dictionary) + 0x12A) == 0) goto L_CFF8B4;
            x10 = (MEM64(MEM64(dictionary) + 0xB0) + 8);
            x8 = MEM64(dictionary);
            x9 = MEM16(MEM64(dictionary) + 0x12A);
            L_CFF89C:
            if (MEM64(x10 - 0x8) == x27) goto L_CFF8C8;
            if (MEM64(x10 - 0x8) != x27) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_CFF89C;
            }
            L_CFF8B4:
            il2cpp_helper_0xB00148(dictionary);
            goto L_CFF8D8;
            L_CFF8C8:
            x0 = ((x8 + (MEM32(x10) + 7)) + 0x138);
            L_CFF8D8:
            local_b70 = x26;
            local_b68 = x23;
            t1 = INDIRECT_CALL(MEM64(MEM64(x0 + 0x8) + 0x10))(MEM64(MEM64(x0 + 0x8) + 0x8), MEM64(x0 + 0x8), dictionary, (x29 - 0x70), (x29 - 0x5c), x5, x6, x7);
            if (local_b5c != 0) goto L_CFF910;
            memset(x25, 0, x21);
            x23 = x25;
            L_CFF910:
            memcpy(x22, x23, x21);
            memcpy(x2, x22, x21);
            if (MEM64(x19 + 0x28) != MEM64(x19 + 0x28)) goto L_CFF964;
            return x0;
            L_CFF960:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_CFF964:
            __stack_chk_fail(x0);
        }

        public static T ItemOrDefault<T>(IList<T> list, int index) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: CollectionExtensions.ItemOrDefault<object>
        // RVA: 0xD03C08 Offset: 0xD03C08
        public static T ItemOrDefault<T>(IList<T> list, int index)
        {
            if (MEM64(x2 + 0x38) == 0) {
                x1 = index;
                x19 = index;
                x20 = list;
                x21 = x2;
                goto L_D03C84;
            }
            if (((index >> 31) & 1) != 0) goto L_D03D0C;
            x0 = list;
            x21 = x2;
            L_D03C28:
            if (list == 0) goto L_D03D40;
            if ((MEM8(MEM64(MEM64(x21 + 0x38) + 0x8) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x21 + 0x38) + 0x8);
                goto L_D03C48;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x21 + 0x38) + 0x8));
            x1 = x0;
            L_D03C48:
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_D03C74;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_D03C5C:
            if (MEM64(x10 - 0x8) == x1) goto L_D03C94;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D03C5C;
            }
            L_D03C74:
            il2cpp_helper_0xB00148(list);
            goto L_D03CA0;
            L_D03C84:
            il2cpp_helper_0xAFFFA8(x21);
            if (((index >> 31) & 1) == 0) goto L_D03C28;
            goto L_D03D0C;
            L_D03C94:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D03CA0:
            t1 = INDIRECT_CALL(MEM64(x0))(list, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 <= index) goto L_D03D0C;
            if ((MEM8(MEM64(MEM64(x21 + 0x38)) + 0x132) & 1) != 0) {
                x0 = t1;
                x1 = MEM64(MEM64(x21 + 0x38));
                goto L_D03CD0;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x21 + 0x38)));
            x1 = x0;
            L_D03CD0:
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_D03CFC;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_D03CE4:
            if (MEM64(x10 - 0x8) == x1) goto L_D03D1C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D03CE4;
            }
            L_D03CFC:
            il2cpp_helper_0xB00148(list);
            goto L_D03D28;
            L_D03D0C:
            return 0;
            L_D03D1C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D03D28:
            goto MEM64(x0); // indirect jump / switch
            L_D03D40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: CollectionExtensions.ItemOrDefault<__Il2CppFullySharedGenericType>
        // RVA: 0xD03D44 Offset: 0xD03D44
        public static T ItemOrDefault<T>(IList<T> list, int index)
        {
            local_b48 = MEM64(x26 + 0x28);
            if (MEM64(x3 + 0x38) != 0) {
                x1 = index;
                x19 = x2;
                x20 = list;
                x23 = index;
                x24 = x3;
                x8 = MEM64(x3 + 0x38);
                goto L_D03D90;
            }
            il2cpp_helper_0xAFFFA8(x3);
            x19 = x2;
            x24 = x3;
            x8 = MEM64(x3 + 0x38);
            L_D03D90:
            if ((MEM8(MEM64(x8 + 0x20) + 0x132) & 1) != 0) {
                x0 = MEM64(x8 + 0x20);
                goto L_D03DA0;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x8 + 0x20));
            L_D03DA0:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_D03DB0;
            x21 = 8;
            goto L_D03DB8;
            L_D03DB0:
            il2cpp_helper_0xB0EEE8(x0);
            x21 = (x0 - 0x10);
            L_D03DB8:
            memset((sp - ((x21 + 15) & 0x1fffffff0)), 0, x21);
            if (((index >> 31) & 1) != 0) {
                x22 = (sp - ((x21 + 15) & 0x1fffffff0));
                x25 = (sp - ((x21 + 15) & 0x1fffffff0));
                goto L_D03ED4;
            }
            if (list == 0) goto L_D03F64;
            if ((MEM8(MEM64(MEM64(x24 + 0x38) + 0x8) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x24 + 0x38) + 0x8);
                x22 = (sp - ((x21 + 15) & 0x1fffffff0));
                x25 = (sp - ((x21 + 15) & 0x1fffffff0));
                goto L_D03E0C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x24 + 0x38) + 0x8));
            x1 = x0;
            x22 = (sp - ((x21 + 15) & 0x1fffffff0));
            x25 = (sp - ((x21 + 15) & 0x1fffffff0));
            L_D03E0C:
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_D03E38;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_D03E20:
            if (MEM64(x10 - 0x8) == x1) goto L_D03E48;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D03E20;
            }
            L_D03E38:
            il2cpp_helper_0xB00148(list);
            goto L_D03E54;
            L_D03E48:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D03E54:
            t1 = INDIRECT_CALL(MEM64(MEM64(x0 + 0x8) + 0x10))(MEM64(MEM64(x0 + 0x8) + 0x8), MEM64(x0 + 0x8), list, 0, (x29 - 0x60), x5, x6, x7);
            if (local_b60 <= index) goto L_D03ED4;
            if ((MEM8(MEM64(MEM64(x24 + 0x38)) + 0x132) & 1) != 0) {
                x0 = t1;
                x1 = MEM64(MEM64(x24 + 0x38));
                goto L_D03E94;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x24 + 0x38)));
            x1 = x0;
            L_D03E94:
            local_b4c = index;
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_D03EC4;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_D03EAC:
            if (MEM64(x10 - 0x8) == x1) goto L_D03EF8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D03EAC;
            }
            L_D03EC4:
            il2cpp_helper_0xB00148(list);
            goto L_D03F04;
            L_D03ED4:
            memset(x25, 0, x21);
            memcpy(x22, x25, x21);
            goto L_D03F24;
            L_D03EF8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            x8 = (x8 + MEM64(x10));
            L_D03F04:
            local_b60 = (x29 - 0x4c);
            local_b58 = x22;
            t2 = INDIRECT_CALL(MEM64(MEM64(x0 + 0x8) + 0x10))(MEM64(MEM64(x0 + 0x8) + 0x8), MEM64(x0 + 0x8), list, (x29 - 0x60), x22, x5, x6, x7);
            L_D03F24:
            memcpy(x19, x22, x21);
            if (MEM64(x26 + 0x28) != MEM64(x26 + 0x28)) goto L_D03F60;
            return x0;
            L_D03F60:
            t3 = __stack_chk_fail(x0);
            x0 = t3;
            L_D03F64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public static void TrimNulls<T>(IList<T> list) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: CollectionExtensions.TrimNulls<object>
        // RVA: 0xD0486C Offset: 0xD0486C
        public static void TrimNulls<T>(IList<T> list)
        {
            if (MEM64(x1 + 0x38) != 0) {
                x0 = list;
                x19 = x1;
                x20 = list;
                goto L_D0488C;
            }
            il2cpp_helper_0xAFFFA8(x1);
            x19 = x1;
            L_D0488C:
            if (list == 0) goto L_D04A20;
            x21 = 0;
            L_D04894:
            if ((MEM8(MEM64(MEM64(x19 + 0x38) + 0x20) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x19 + 0x38) + 0x20);
                goto L_D048B0;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x19 + 0x38) + 0x20));
            x1 = x0;
            L_D048B0:
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_D048DC;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_D048C4:
            if (MEM64(x10 - 0x8) == x1) goto L_D048EC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D048C4;
            }
            L_D048DC:
            il2cpp_helper_0xB00148(list);
            goto L_D048F8;
            L_D048EC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D048F8:
            t1 = INDIRECT_CALL(MEM64(x0))(list, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x21 >= t1) goto L_D04A14;
            if ((MEM8(MEM64(MEM64(x19 + 0x38)) + 0x132) & 1) != 0) {
                x0 = t1;
                x1 = MEM64(MEM64(x19 + 0x38));
                goto L_D04928;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x19 + 0x38)));
            x1 = x0;
            L_D04928:
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_D04954;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_D0493C:
            if (MEM64(x10 - 0x8) == x1) goto L_D04964;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D0493C;
            }
            L_D04954:
            il2cpp_helper_0xB00148(list);
            goto L_D04970;
            L_D04964:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D04970:
            t2 = INDIRECT_CALL(MEM64(x0))(list, x21, MEM64(x0 + 0x8), x3, x4, x5, x6, x7);
            t3 = System.Object.Equals(t2, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_D04A0C;
            }
            if ((MEM8(MEM64(MEM64(x19 + 0x38)) + 0x132) & 1) != 0) {
                x0 = t3;
                x1 = MEM64(MEM64(x19 + 0x38));
                goto L_D049AC;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x19 + 0x38)));
            x1 = x0;
            L_D049AC:
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_D049D8;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_D049C0:
            if (MEM64(x10 - 0x8) == x1) goto L_D049E8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D049C0;
            }
            L_D049D8:
            il2cpp_helper_0xB00148(list);
            goto L_D049F8;
            L_D049E8:
            x0 = ((x8 + (MEM32(x10) + 4)) + 0x138);
            L_D049F8:
            t4 = INDIRECT_CALL(MEM64(x0))(list, x21, MEM64(x0 + 0x8), x3, x4, x5, x6, x7);
            x0 = t4;
            x21 = (x21 - 1);
            L_D04A0C:
            x21 = (x21 + 1);
            goto L_D04894;
            L_D04A14:
            return;
            L_D04A20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: CollectionExtensions.TrimNulls<__Il2CppFullySharedGenericType>
        // RVA: 0xD04A24 Offset: 0xD04A24
        public static void TrimNulls<T>(IList<T> list)
        {
            local_b38 = MEM64(x22 + 0x28);
            if (MEM64(x1 + 0x38) != 0) {
                x19 = x1;
                x20 = list;
                x8 = MEM64(x1 + 0x38);
                goto L_D04A64;
            }
            il2cpp_helper_0xAFFFA8(x1);
            x19 = x1;
            x8 = MEM64(x1 + 0x38);
            L_D04A64:
            if ((MEM8(MEM64(x8 + 0x10) + 0x132) & 1) != 0) {
                x0 = MEM64(x8 + 0x10);
                goto L_D04A74;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x8 + 0x10));
            L_D04A74:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_D04A84;
            x8 = 8;
            goto L_D04A8C;
            L_D04A84:
            il2cpp_helper_0xB0EEE8(x0);
            x8 = (x0 - 0x10);
            L_D04A8C:
            if (list == 0) goto L_D04CA0;
            x21 = (sp - ((x8 + 15) & 0x1fffffff0));
            x23 = 0;
            x24 = (x29 - 0x3c);
            L_D04AAC:
            if ((MEM8(MEM64(MEM64(x19 + 0x38) + 0x20) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x19 + 0x38) + 0x20);
                goto L_D04AC8;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x19 + 0x38) + 0x20));
            x1 = x0;
            L_D04AC8:
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_D04AF4;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_D04ADC:
            if (MEM64(x10 - 0x8) == x1) goto L_D04B04;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D04ADC;
            }
            L_D04AF4:
            il2cpp_helper_0xB00148(list);
            goto L_D04B10;
            L_D04B04:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D04B10:
            t1 = INDIRECT_CALL(MEM64(MEM64(x0 + 0x8) + 0x10))(MEM64(MEM64(x0 + 0x8) + 0x8), MEM64(x0 + 0x8), list, 0, (x29 - 0x50), x5, x6, x7);
            if (x23 >= local_b50) {
                x0 = t1;
                goto L_D04C78;
            }
            if ((MEM8(MEM64(MEM64(x19 + 0x38)) + 0x132) & 1) != 0) {
                x0 = t1;
                x1 = MEM64(MEM64(x19 + 0x38));
                goto L_D04B50;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x19 + 0x38)));
            x1 = x0;
            L_D04B50:
            local_b3c = x23;
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_D04B80;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_D04B68:
            if (MEM64(x10 - 0x8) == x1) goto L_D04B90;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D04B68;
            }
            L_D04B80:
            il2cpp_helper_0xB00148(list);
            goto L_D04B9C;
            L_D04B90:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D04B9C:
            local_b50 = x24;
            local_b48 = x21;
            t2 = INDIRECT_CALL(MEM64(MEM64(x0 + 0x8) + 0x10))(MEM64(MEM64(x0 + 0x8) + 0x8), MEM64(x0 + 0x8), list, (x29 - 0x50), x21, x5, x6, x7);
            if ((MEM8(MEM64(MEM64(x19 + 0x38) + 0x10) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x19 + 0x38) + 0x10);
                goto L_D04BCC;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x19 + 0x38) + 0x10));
            L_D04BCC:
            il2cpp_helper_0xB0EA88(x0);
            t3 = System.Object.Equals(x0, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_D04C70;
            }
            if ((MEM8(MEM64(MEM64(x19 + 0x38)) + 0x132) & 1) != 0) {
                x0 = t3;
                x1 = MEM64(MEM64(x19 + 0x38));
                goto L_D04C00;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x19 + 0x38)));
            x1 = x0;
            L_D04C00:
            local_b3c = x23;
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_D04C30;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_D04C18:
            if (MEM64(x10 - 0x8) == x1) goto L_D04C40;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D04C18;
            }
            L_D04C30:
            il2cpp_helper_0xB00148(list);
            goto L_D04C50;
            L_D04C40:
            x0 = ((x8 + (MEM32(x10) + 4)) + 0x138);
            L_D04C50:
            local_b50 = x24;
            t4 = INDIRECT_CALL(MEM64(MEM64(x0 + 0x8) + 0x10))(MEM64(MEM64(x0 + 0x8) + 0x8), MEM64(x0 + 0x8), list, (x29 - 0x50), (x29 - 0x3c), x5, x6, x7);
            x0 = t4;
            x23 = (x23 - 1);
            L_D04C70:
            x23 = (x23 + 1);
            goto L_D04AAC;
            L_D04C78:
            if (MEM64(x22 + 0x28) != MEM64(x22 + 0x28)) goto L_D04CA4;
            return;
            L_D04CA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_D04CA4:
            __stack_chk_fail(x0);
        }

        public static T GetNextItem<T>(IList<T> list, int step, T currentItem) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: CollectionExtensions.GetNextItem<object>
        // RVA: 0xCFF968 Offset: 0xCFF968
        public static T GetNextItem<T>(IList<T> list, int step, T currentItem)
        {
            if (MEM64(x3 + 0x38) != 0) {
                x0 = list;
                x1 = step;
                x19 = list;
                x2 = currentItem;
                x20 = x3;
                x21 = step;
                x22 = currentItem;
                goto L_CFF994;
            }
            il2cpp_helper_0xAFFFA8(x3);
            x20 = x3;
            L_CFF994:
            if (list == 0) goto L_CFFD14;
            if ((MEM8(MEM64(MEM64(x20 + 0x38) + 0x8) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x20 + 0x38) + 0x8);
                goto L_CFF9B4;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38) + 0x8));
            x1 = x0;
            L_CFF9B4:
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_CFF9E0;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_CFF9C8:
            if (MEM64(x10 - 0x8) == x1) goto L_CFF9F0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_CFF9C8;
            }
            L_CFF9E0:
            il2cpp_helper_0xB00148(list);
            goto L_CFF9FC;
            L_CFF9F0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_CFF9FC:
            t1 = INDIRECT_CALL(MEM64(x0))(list, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_CFFA6C;
            if (currentItem == 0) {
                x0 = t1;
                goto L_CFFAA0;
            }
            if ((MEM8(MEM64(MEM64(x20 + 0x38) + 0x8) + 0x132) & 1) != 0) {
                x0 = t1;
                x1 = MEM64(MEM64(x20 + 0x38) + 0x8);
                goto L_CFFA30;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38) + 0x8));
            x1 = x0;
            L_CFFA30:
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_CFFA5C;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_CFFA44:
            if (MEM64(x10 - 0x8) == x1) goto L_CFFA80;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_CFFA44;
            }
            L_CFFA5C:
            il2cpp_helper_0xB00148(list);
            goto L_CFFA8C;
            L_CFFA6C:
            return 0;
            L_CFFA80:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_CFFA8C:
            t2 = INDIRECT_CALL(MEM64(x0))(list, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 != 1) {
                x0 = t2;
                goto L_CFFAF8;
            }
            x0 = t2;
            L_CFFAA0:
            if ((MEM8(MEM64(MEM64(x20 + 0x38)) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x20 + 0x38));
                goto L_CFFABC;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38)));
            x1 = x0;
            L_CFFABC:
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_CFFAE8;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_CFFAD0:
            if (MEM64(x10 - 0x8) == x1) goto L_CFFB50;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_CFFAD0;
            }
            L_CFFAE8:
            il2cpp_helper_0xB00148(list);
            goto L_CFFB5C;
            L_CFFAF8:
            if ((MEM8(MEM64(MEM64(x20 + 0x38)) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x20 + 0x38));
                goto L_CFFB14;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38)));
            x1 = x0;
            L_CFFB14:
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_CFFB40;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_CFFB28:
            if (MEM64(x10 - 0x8) == x1) goto L_CFFB6C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_CFFB28;
            }
            L_CFFB40:
            il2cpp_helper_0xB00148(list);
            goto L_CFFB7C;
            L_CFFB50:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_CFFB5C:
            goto L_CFFD04;
            L_CFFB6C:
            x0 = ((x8 + (MEM32(x10) + 2)) + 0x138);
            L_CFFB7C:
            t3 = INDIRECT_CALL(MEM64(x0))(list, currentItem, MEM64(x0 + 0x8), x3, x4, x5, x6, x7);
            if (MEM64(x10 - 0x8) < 0) {
                x0 = t3;
                x21 = (t3 + step);
                goto L_CFFC0C;
            }
            if ((MEM8(MEM64(MEM64(x20 + 0x38) + 0x8) + 0x132) & 1) != 0) {
                x0 = t3;
                x1 = MEM64(MEM64(x20 + 0x38) + 0x8);
                x21 = (t3 + step);
                goto L_CFFBB0;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38) + 0x8));
            x1 = x0;
            x21 = (t3 + step);
            L_CFFBB0:
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_CFFBDC;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_CFFBC4:
            if (MEM64(x10 - 0x8) == x1) goto L_CFFBEC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_CFFBC4;
            }
            L_CFFBDC:
            il2cpp_helper_0xB00148(list);
            goto L_CFFBF8;
            L_CFFBEC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_CFFBF8:
            t4 = INDIRECT_CALL(MEM64(x0))(list, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x21 < t4) {
                x0 = t4;
                goto L_CFFC94;
            }
            x0 = t4;
            L_CFFC0C:
            if ((MEM8(MEM64(MEM64(x20 + 0x38) + 0x8) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x20 + 0x38) + 0x8);
                goto L_CFFC28;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38) + 0x8));
            x1 = x0;
            L_CFFC28:
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_CFFC54;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_CFFC3C:
            if (MEM64(x10 - 0x8) == x1) goto L_CFFC64;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_CFFC3C;
            }
            L_CFFC54:
            il2cpp_helper_0xB00148(list);
            goto L_CFFC70;
            L_CFFC64:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_CFFC70:
            t5 = INDIRECT_CALL(MEM64(x0))(list, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            t6 = Pixelfactor.Maths.WrapValue(x21, 0, t5);
            x0 = t6;
            x21 = t6;
            L_CFFC94:
            if ((MEM8(MEM64(MEM64(x20 + 0x38)) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x20 + 0x38));
                goto L_CFFCB0;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38)));
            x1 = x0;
            L_CFFCB0:
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_CFFCDC;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_CFFCC4:
            if (MEM64(x10 - 0x8) == x1) goto L_CFFCEC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_CFFCC4;
            }
            L_CFFCDC:
            il2cpp_helper_0xB00148(list);
            goto L_CFFCF8;
            L_CFFCEC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_CFFCF8:
            L_CFFD04:
            goto MEM64(x0); // indirect jump / switch
            L_CFFD14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: CollectionExtensions.GetNextItem<__Il2CppFullySharedGenericType>
        // RVA: 0xCFFD18 Offset: 0xCFFD18
        public static T GetNextItem<T>(IList<T> list, int step, T currentItem)
        {
            local_b58 = MEM64(x26 + 0x28);
            local_b78 = currentItem;
            if (MEM64(x4 + 0x38) != 0) {
                x1 = step;
                x19 = x3;
                x2 = currentItem;
                x20 = list;
                x23 = step;
                x24 = currentItem;
                x27 = (x4 + 0x38);
                x8 = MEM64(x4 + 0x38);
                goto L_CFFD74;
            }
            il2cpp_helper_0xAFFFA8(x4);
            x19 = x3;
            x27 = (x4 + 0x38);
            x8 = MEM64(x4 + 0x38);
            L_CFFD74:
            if ((MEM8(MEM64(x8 + 0x18) + 0x132) & 1) != 0) {
                x0 = MEM64(x8 + 0x18);
                goto L_CFFD84;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x8 + 0x18));
            L_CFFD84:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_CFFD94;
            x8 = 8;
            goto L_CFFD9C;
            L_CFFD94:
            il2cpp_helper_0xB0EEE8(x0);
            x8 = (x0 - 0x10);
            L_CFFD9C:
            memset((sp - ((x8 + 15) & 0x1fffffff0)), 0, x8);
            if (list == 0) goto L_D00274;
            if ((MEM8(MEM64(MEM64(x27) + 0x8) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x27) + 0x8);
                x21 = x8;
                x22 = (sp - ((x8 + 15) & 0x1fffffff0));
                x25 = (sp - ((x8 + 15) & 0x1fffffff0));
                goto L_CFFDF0;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x27) + 0x8));
            x1 = x0;
            x21 = x8;
            x22 = (sp - ((x8 + 15) & 0x1fffffff0));
            x25 = (sp - ((x8 + 15) & 0x1fffffff0));
            L_CFFDF0:
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_CFFE1C;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_CFFE04:
            if (MEM64(x10 - 0x8) == x1) goto L_CFFE2C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_CFFE04;
            }
            L_CFFE1C:
            il2cpp_helper_0xB00148(list);
            goto L_CFFE38;
            L_CFFE2C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_CFFE38:
            t1 = INDIRECT_CALL(MEM64(MEM64(x0 + 0x8) + 0x10))(MEM64(MEM64(x0 + 0x8) + 0x8), MEM64(x0 + 0x8), list, 0, (x29 - 0x70), x5, x6, x7);
            if (local_b70 < 1) goto L_CFFF04;
            if ((MEM8(MEM64(MEM64(x27) + 0x18) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x27) + 0x18);
                x25 = MEM64(x27);
                goto L_CFFE74;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x27) + 0x18));
            x25 = MEM64(x27);
            L_CFFE74:
            memcpy(x22, (MEM32(x0 + 0x28) < 0 ? currentItem : (x29 - 0x78)), x21);
            if ((MEM8(MEM64(x25 + 0x18) + 0x132) & 1) != 0) {
                x0 = MEM64(x25 + 0x18);
                goto L_CFFEA0;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x25 + 0x18));
            L_CFFEA0:
            il2cpp_helper_0xB0EB58(x0);
            if ((x0 & 1) == 0) goto L_CFFF58;
            if ((MEM8(MEM64(MEM64(x27) + 0x8) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x27) + 0x8);
                goto L_CFFEC8;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x27) + 0x8));
            x1 = x0;
            L_CFFEC8:
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_CFFEF4;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_CFFEDC:
            if (MEM64(x10 - 0x8) == x1) goto L_CFFF28;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_CFFEDC;
            }
            L_CFFEF4:
            il2cpp_helper_0xB00148(list);
            goto L_CFFF34;
            L_CFFF04:
            memset(x25, 0, x21);
            memcpy(x22, x25, x21);
            goto L_D00234;
            L_CFFF28:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_CFFF34:
            t2 = INDIRECT_CALL(MEM64(MEM64(x0 + 0x8) + 0x10))(MEM64(MEM64(x0 + 0x8) + 0x8), MEM64(x0 + 0x8), list, 0, (x29 - 0x70), x5, x6, x7);
            if (local_b70 != 1) goto L_CFFFA8;
            x0 = t2;
            L_CFFF58:
            if ((MEM8(MEM64(MEM64(x27)) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x27));
                goto L_CFFF74;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x27)));
            x1 = x0;
            L_CFFF74:
            local_b5c = 0;
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_D001F8;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_CFFF8C:
            if (MEM64(x10 - 0x8) == x1) goto L_D00208;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_CFFF8C;
            }
            goto L_D001F8;
            L_CFFFA8:
            if ((MEM8(MEM64(MEM64(x27) + 0x18) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x27) + 0x18);
                x25 = MEM64(x27);
                goto L_CFFFC0;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x27) + 0x18));
            x25 = MEM64(x27);
            L_CFFFC0:
            memcpy(x22, (MEM32(x0 + 0x28) < 0 ? currentItem : (x29 - 0x78)), x21);
            if ((MEM8(MEM64(x25) + 0x132) & 1) != 0) {
                x24 = MEM64(x25);
                goto L_CFFFF8;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x25));
            x24 = x0;
            x25 = MEM64(x27);
            L_CFFFF8:
            if ((MEM8(MEM64(x25 + 0x18) + 0x132) & 1) != 0) {
                x0 = MEM64(x25 + 0x18);
                goto L_D00008;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x25 + 0x18));
            L_D00008:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) {
                x25 = x22;
                goto L_D00018;
            }
            x25 = MEM64(x22);
            L_D00018:
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_D00044;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_D0002C:
            if (MEM64(x10 - 0x8) == x24) goto L_D00058;
            if (MEM64(x10 - 0x8) != x24) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D0002C;
            }
            L_D00044:
            il2cpp_helper_0xB00148(list);
            goto L_D00068;
            L_D00058:
            x0 = ((x8 + (MEM32(x10) + 2)) + 0x138);
            L_D00068:
            local_b70 = x25;
            t3 = INDIRECT_CALL(MEM64(MEM64(x0 + 0x8) + 0x10))(MEM64(MEM64(x0 + 0x8) + 0x8), MEM64(x0 + 0x8), list, (x29 - 0x70), (x29 - 0x5c), x5, x6, x7);
            if (MEM64(x10 - 0x8) < 0) {
                x0 = t3;
                x23 = (0 + step);
                goto L_D00118;
            }
            if ((MEM8(MEM64(MEM64(x27) + 0x8) + 0x132) & 1) != 0) {
                x0 = t3;
                x1 = MEM64(MEM64(x27) + 0x8);
                x23 = (0 + step);
                goto L_D000AC;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x27) + 0x8));
            x1 = x0;
            x23 = (0 + step);
            L_D000AC:
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_D000D8;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_D000C0:
            if (MEM64(x10 - 0x8) == x1) goto L_D000E8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D000C0;
            }
            L_D000D8:
            il2cpp_helper_0xB00148(list);
            goto L_D000F4;
            L_D000E8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D000F4:
            t4 = INDIRECT_CALL(MEM64(MEM64(x0 + 0x8) + 0x10))(MEM64(MEM64(x0 + 0x8) + 0x8), MEM64(x0 + 0x8), list, 0, (x29 - 0x70), x5, x6, x7);
            if (x23 < x25) {
                x0 = t4;
                goto L_D001AC;
            }
            x0 = t4;
            L_D00118:
            if ((MEM8(MEM64(MEM64(x27) + 0x8) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x27) + 0x8);
                goto L_D00134;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x27) + 0x8));
            x1 = x0;
            L_D00134:
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_D00160;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_D00148:
            if (MEM64(x10 - 0x8) == x1) goto L_D00170;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D00148;
            }
            L_D00160:
            il2cpp_helper_0xB00148(list);
            goto L_D0017C;
            L_D00170:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D0017C:
            t5 = INDIRECT_CALL(MEM64(MEM64(x0 + 0x8) + 0x10))(MEM64(MEM64(x0 + 0x8) + 0x8), MEM64(x0 + 0x8), list, 0, (x29 - 0x70), x5, x6, x7);
            t6 = Pixelfactor.Maths.WrapValue(x23, 0, x25);
            x0 = t6;
            x23 = t6;
            L_D001AC:
            if ((MEM8(MEM64(MEM64(x27)) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x27));
                goto L_D001C8;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x27)));
            x1 = x0;
            L_D001C8:
            local_b5c = x23;
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_D001F8;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_D001E0:
            if (MEM64(x10 - 0x8) == x1) goto L_D00208;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D001E0;
            }
            L_D001F8:
            il2cpp_helper_0xB00148(list);
            goto L_D00214;
            L_D00208:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            x8 = (x8 + MEM64(x10));
            L_D00214:
            local_b70 = (x29 - 0x5c);
            local_b68 = x22;
            t7 = INDIRECT_CALL(MEM64(MEM64(x0 + 0x8) + 0x10))(MEM64(MEM64(x0 + 0x8) + 0x8), MEM64(x0 + 0x8), list, (x29 - 0x70), x22, x5, x6, x7);
            L_D00234:
            memcpy(x19, x22, x21);
            if (MEM64(x26 + 0x28) != MEM64(x26 + 0x28)) goto L_D00278;
            return x0;
            L_D00274:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_D00278:
            __stack_chk_fail(x0);
        }

        public static T GetRandom<T>(IEnumerable<T> list) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: CollectionExtensions.GetRandom<KeyValuePair<object, object>>
        // RVA: 0xD0027C Offset: 0xD0027C
        public static T GetRandom<T>(IEnumerable<T> list)
        {
            if (MEM64(x1 + 0x38) == 0) {
                x19 = list;
                x20 = x1;
                goto L_D0029C;
            }
            if (list != 0) {
                x20 = x1;
                goto L_D002A8;
            }
            goto L_D002E8;
            L_D0029C:
            il2cpp_helper_0xAFFFA8(x20);
            if (list == 0) goto L_D002E8;
            L_D002A8:
            t1 = System.Linq.Enumerable.Count<KeyValuePair<object, object>>(list);
            if (t1 < 1) goto L_D002E8;
            t2 = UnityEngine.Random.Range(0, t1);
            t3 = System.Linq.Enumerable.ElementAt<KeyValuePair<object, object>>(list, t2);
            x0 = t3;
            goto L_D002F0;
            L_D002E8:
            x0 = 0;
            L_D002F0:
            return x0;
        }

        // GenericInstMethod: CollectionExtensions.GetRandom<object>
        // RVA: 0xD00680 Offset: 0xD00680
        public static T GetRandom<T>(IEnumerable<T> list)
        {
            if (MEM64(x1 + 0x38) == 0) {
                x19 = x1;
                x20 = list;
                goto L_D006A0;
            }
            if (list != 0) {
                x19 = x1;
                goto L_D006AC;
            }
            goto L_D006F0;
            L_D006A0:
            il2cpp_helper_0xAFFFA8(x19);
            if (list == 0) goto L_D006F0;
            L_D006AC:
            t1 = System.Linq.Enumerable.Count<object>(list);
            if (t1 < 1) goto L_D006F0;
            t2 = UnityEngine.Random.Range(0, t1);
            return System.Linq.Enumerable.ElementAt<object>(list, t2); // tail call
            L_D006F0:
            return 0;
        }

        // GenericInstMethod: CollectionExtensions.GetRandom<__Il2CppFullySharedGenericType>
        // RVA: 0xD008B4 Offset: 0xD008B4
        public static T GetRandom<T>(IEnumerable<T> list)
        {
            local_b48 = MEM64(x25 + 0x28);
            if (MEM64(x2 + 0x38) != 0) {
                x19 = x1;
                x20 = x2;
                x21 = list;
                x8 = MEM64(x2 + 0x38);
                goto L_D008FC;
            }
            il2cpp_helper_0xAFFFA8(x2);
            x19 = x1;
            x20 = x2;
            x8 = MEM64(x2 + 0x38);
            L_D008FC:
            if ((MEM8(MEM64(x8 + 0x18) + 0x132) & 1) != 0) {
                x0 = MEM64(x8 + 0x18);
                goto L_D0090C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x8 + 0x18));
            L_D0090C:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_D0091C;
            x22 = 8;
            goto L_D00924;
            L_D0091C:
            il2cpp_helper_0xB0EEE8(x0);
            x22 = (x0 - 0x10);
            L_D00924:
            memset((sp - ((x22 + 15) & 0x1fffffff0)), 0, x22);
            if (list == 0) {
                x23 = (sp - ((x22 + 15) & 0x1fffffff0));
                x24 = (sp - ((x22 + 15) & 0x1fffffff0));
                goto L_D009CC;
            }
            local_b68 = list;
            t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(x20 + 0x38) + 0x8) + 0x10))(MEM64(MEM64(MEM64(x20 + 0x38) + 0x8)), MEM64(MEM64(x20 + 0x38) + 0x8), 0, (x29 - 0x68), (x29 - 0x4c), x5, x6, x7);
            if (local_b4c < 1) {
                x23 = (sp - ((x22 + 15) & 0x1fffffff0));
                x24 = (sp - ((x22 + 15) & 0x1fffffff0));
                goto L_D009CC;
            }
            t2 = UnityEngine.Random.Range(0, local_b4c);
            local_b4c = t2;
            local_b68 = list;
            local_b60 = (x29 - 0x4c);
            local_b58 = (sp - ((x22 + 15) & 0x1fffffff0));
            t3 = INDIRECT_CALL(MEM64(MEM64(MEM64(x20 + 0x38) + 0x10) + 0x10))(MEM64(MEM64(MEM64(x20 + 0x38) + 0x10)), MEM64(MEM64(x20 + 0x38) + 0x10), 0, (x29 - 0x68), (sp - ((x22 + 15) & 0x1fffffff0)), x5, x6, x7);
            x23 = (sp - ((x22 + 15) & 0x1fffffff0));
            goto L_D009EC;
            L_D009CC:
            memset(x24, 0, x22);
            memcpy(x23, x24, x22);
            L_D009EC:
            memcpy(x19, x23, x22);
            if (MEM64(x25 + 0x28) != MEM64(x25 + 0x28)) goto L_D00A28;
            return x0;
            L_D00A28:
            __stack_chk_fail(x0);
        }

        public static T GetRandom<T>(IEnumerable<T> list, Random random) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: CollectionExtensions.GetRandom<object>
        // RVA: 0xD00E88 Offset: 0xD00E88
        public static T GetRandom<T>(IEnumerable<T> list, Random random)
        {
            if (MEM64(x2 + 0x38) == 0) {
                x1 = random;
                x19 = x2;
                x20 = list;
                x21 = random;
                goto L_D00EAC;
            }
            if (list != 0) {
                x19 = x2;
                goto L_D00EB8;
            }
            goto L_D00F08;
            L_D00EAC:
            il2cpp_helper_0xAFFFA8(x19);
            if (list == 0) goto L_D00F08;
            L_D00EB8:
            t1 = System.Linq.Enumerable.Count<object>(list);
            if (t1 < 1) goto L_D00F08;
            if (random == 0) {
                x0 = t1;
                goto L_D00F18;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(random) + 0x198))(random, 0, t1, MEM64(MEM64(random) + 0x1A0), x4, x5, x6, x7);
            return System.Linq.Enumerable.ElementAt<object>(list, t2); // tail call
            L_D00F08:
            return 0;
            L_D00F18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: CollectionExtensions.GetRandom<__Il2CppFullySharedGenericType>
        // RVA: 0xD01064 Offset: 0xD01064
        public static T GetRandom<T>(IEnumerable<T> list, Random random)
        {
            local_b48 = MEM64(x26 + 0x28);
            if (MEM64(x3 + 0x38) != 0) {
                x1 = random;
                x19 = x2;
                x20 = x3;
                x21 = list;
                x22 = random;
                x8 = MEM64(x3 + 0x38);
                goto L_D010B0;
            }
            il2cpp_helper_0xAFFFA8(x3);
            x19 = x2;
            x20 = x3;
            x8 = MEM64(x3 + 0x38);
            L_D010B0:
            if ((MEM8(MEM64(x8 + 0x18) + 0x132) & 1) != 0) {
                x0 = MEM64(x8 + 0x18);
                goto L_D010C0;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x8 + 0x18));
            L_D010C0:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_D010D0;
            x23 = 8;
            goto L_D010D8;
            L_D010D0:
            il2cpp_helper_0xB0EEE8(x0);
            x23 = (x0 - 0x10);
            L_D010D8:
            memset((sp - ((x23 + 15) & 0x1fffffff0)), 0, x23);
            if (list == 0) {
                x24 = (sp - ((x23 + 15) & 0x1fffffff0));
                x25 = (sp - ((x23 + 15) & 0x1fffffff0));
                goto L_D0118C;
            }
            local_b68 = list;
            t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(x20 + 0x38) + 0x8) + 0x10))(MEM64(MEM64(MEM64(x20 + 0x38) + 0x8)), MEM64(MEM64(x20 + 0x38) + 0x8), 0, (x29 - 0x68), (x29 - 0x4c), x5, x6, x7);
            if (local_b4c < 1) {
                x24 = (sp - ((x23 + 15) & 0x1fffffff0));
                x25 = (sp - ((x23 + 15) & 0x1fffffff0));
                goto L_D0118C;
            }
            if (random == 0) {
                x0 = t1;
                x2 = local_b4c;
                goto L_D011EC;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(random) + 0x198))(random, 0, local_b4c, MEM64(MEM64(random) + 0x1A0), x4, x5, x6, x7);
            local_b4c = t2;
            local_b68 = list;
            local_b60 = (x29 - 0x4c);
            local_b58 = (sp - ((x23 + 15) & 0x1fffffff0));
            t3 = INDIRECT_CALL(MEM64(MEM64(MEM64(x20 + 0x38) + 0x10) + 0x10))(MEM64(MEM64(MEM64(x20 + 0x38) + 0x10)), MEM64(MEM64(x20 + 0x38) + 0x10), 0, (x29 - 0x68), (sp - ((x23 + 15) & 0x1fffffff0)), x5, x6, x7);
            x24 = (sp - ((x23 + 15) & 0x1fffffff0));
            goto L_D011AC;
            L_D0118C:
            memset(x25, 0, x23);
            memcpy(x24, x25, x23);
            L_D011AC:
            memcpy(x19, x24, x23);
            if (MEM64(x26 + 0x28) != MEM64(x26 + 0x28)) goto L_D011E8;
            return x0;
            L_D011E8:
            t4 = __stack_chk_fail(x0);
            x0 = t4;
            L_D011EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public static T GetIEnumerableRandom<T>(IEnumerable<T> collection) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: CollectionExtensions.GetIEnumerableRandom<object>
        // RVA: 0xCFEE38 Offset: 0xCFEE38
        public static T GetIEnumerableRandom<T>(IEnumerable<T> collection)
        {
            if (MEM64(x1 + 0x38) != 0) {
                x19 = collection;
                x20 = x1;
                goto L_CFEE78;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            if (MEM64(x1 + 0x38) == 0) {
                x20 = x1;
                goto L_CFEF00;
            }
            x20 = x1;
            L_CFEE78:
            if (collection == 0) goto L_CFF0A8;
            L_CFEE7C:
            t1 = System.Linq.Enumerable.Count<object>(collection);
            if (t1 < 1) goto L_CFF0A8;
            t2 = UnityEngine.Random.Range(0, t1);
            if ((MEM8(MEM64(MEM64(x20 + 0x38)) + 0x132) & 1) != 0) {
                x0 = t2;
                x1 = MEM64(MEM64(x20 + 0x38));
                x21 = t2;
                goto L_CFEEC4;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38)));
            x1 = x0;
            x21 = t2;
            L_CFEEC4:
            if (MEM16(MEM64(collection) + 0x12A) == 0) goto L_CFEEF0;
            x10 = (MEM64(MEM64(collection) + 0xB0) + 8);
            x8 = MEM64(collection);
            x9 = MEM16(MEM64(collection) + 0x12A);
            L_CFEED8:
            if (MEM64(x10 - 0x8) == x1) goto L_CFEF10;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_CFEED8;
            }
            L_CFEEF0:
            il2cpp_helper_0xB00148(collection);
            goto L_CFEF1C;
            L_CFEF00:
            il2cpp_helper_0xAFFFA8(x20);
            if (collection != 0) goto L_CFEE7C;
            goto L_CFF0A8;
            L_CFEF10:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_CFEF1C:
            t3 = INDIRECT_CALL(MEM64(x0))(collection, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t3 == 0) {
                x0 = t3;
                x19 = t3;
                goto L_CFF0C4;
            }
            x0 = t3;
            x19 = t3;
            x23 = 0;
            x24 = &slot(typeof(System.Collections.IEnumerator));
            L_CFEF3C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_CFEF6C;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_CFEF54:
            if (MEM64(x10 - 0x8) == x1) goto L_CFEF7C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_CFEF54;
            }
            L_CFEF6C:
            il2cpp_helper_0xB00148(x19);
            goto L_CFEF88;
            L_CFEF7C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_CFEF88:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_CFF028;
            }
            if ((MEM8(MEM64(MEM64(x20 + 0x38) + 0x18) + 0x132) & 1) != 0) {
                x0 = t4;
                x1 = MEM64(MEM64(x20 + 0x38) + 0x18);
                goto L_CFEFB4;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38) + 0x18));
            x1 = x0;
            L_CFEFB4:
            if (MEM16(MEM64(x19) + 0x12A) == 0) goto L_CFEFE0;
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_CFEFC8:
            if (MEM64(x10 - 0x8) == x1) goto L_CFEFF0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_CFEFC8;
            }
            L_CFEFE0:
            il2cpp_helper_0xB00148(x19);
            goto L_CFEFFC;
            L_CFEFF0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_CFEFFC:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x21 != x23) {
                x0 = t5;
                x23 = (x23 + 1);
                goto L_CFEF3C;
            }
            if (x19 != 0) {
                x0 = t5;
                x20 = 0;
                x21 = 6;
                x22 = t5;
                goto L_CFF038;
            }
            x20 = 0;
            x21 = 6;
            x22 = t5;
            goto L_CFF098;
            L_CFF028:
            if (x19 == 0) {
                x20 = 0;
                x21 = 2;
                x22 = 0;
                goto L_CFF098;
            }
            x20 = 0;
            x21 = 2;
            x22 = 0;
            L_CFF038:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_CFF070;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_CFF058:
            if (MEM64(x10 - 0x8) == x1) goto L_CFF080;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_CFF058;
            }
            L_CFF070:
            il2cpp_helper_0xB00148(x19);
            goto L_CFF08C;
            L_CFF080:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_CFF08C:
            t6 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_CFF098:
            if (x20 != 0) goto L_CFF0C8;
            if ((x21 | 2) != 2) goto L_CFF0AC;
            L_CFF0A8:
            x22 = 0;
            L_CFF0AC:
            return x22;
            L_CFF0C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_CFF0C8:
            il2cpp_helper_0xAF5570(x20);
            goto L_CFF0D8;
            L_CFF0D8:
            if (x1 != 1) {
                x21 = x0;
                goto L_CFF104;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            if (x19 != 0) {
                x0 = t8;
                x20 = MEM64(t7);
                x21 = 0;
                x22 = 0;
                goto L_CFF038;
            }
            x20 = MEM64(t7);
            x21 = 0;
            x22 = 0;
            goto L_CFF098;
            L_CFF104:
            if (x19 == 0) {
                x20 = 0;
                goto L_CFF16C;
            }
            x20 = 0;
            L_CFF10C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_CFF144;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_CFF12C:
            if (MEM64(x10 - 0x8) == x1) goto L_CFF154;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_CFF12C;
            }
            L_CFF144:
            il2cpp_helper_0xB00148(x19);
            goto L_CFF160;
            L_CFF154:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_CFF160:
            t9 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_CFF16C:
            if (x20 != 0) goto L_CFF178;
            _Unwind_Resume(x21);
            L_CFF178:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x21 = x0;
                goto L_CFF10C;
            }
            x21 = x0;
            goto L_CFF16C;
        }

        // GenericInstMethod: CollectionExtensions.GetIEnumerableRandom<__Il2CppFullySharedGenericType>
        // RVA: 0xCFF190 Offset: 0xCFF190
        public static T GetIEnumerableRandom<T>(IEnumerable<T> collection)
        {
            local_b58 = MEM64(x27 + 0x28);
            if (MEM64(x2 + 0x38) != 0) {
                x24 = x2;
                x25 = collection;
                x28 = x1;
                x8 = MEM64(x2 + 0x38);
                goto L_CFF1FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            if (MEM64(x2 + 0x38) != 0) {
                x24 = x2;
                x28 = x1;
                x8 = MEM64(x2 + 0x38);
                goto L_CFF1FC;
            }
            il2cpp_helper_0xAFFFA8(x2);
            x24 = x2;
            x28 = x1;
            x8 = MEM64(x2 + 0x38);
            L_CFF1FC:
            if ((MEM8(MEM64(x8 + 0x28) + 0x132) & 1) != 0) {
                x0 = MEM64(x8 + 0x28);
                goto L_CFF20C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x8 + 0x28));
            L_CFF20C:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_CFF21C;
            x8 = 8;
            goto L_CFF224;
            L_CFF21C:
            il2cpp_helper_0xB0EEE8(x0);
            x8 = (x0 - 0x10);
            L_CFF224:
            memset((sp - ((x8 + 15) & 0x1fffffff0)), 0, x8);
            memset((sp - ((x8 + 15) & 0x1fffffff0)), 0, x8);
            memset((sp - ((x8 + 15) & 0x1fffffff0)), 0, x8);
            if (collection == 0) {
                x20 = x8;
                x21 = (sp - ((x8 + 15) & 0x1fffffff0));
                x23 = (sp - ((x8 + 15) & 0x1fffffff0));
                goto L_CFF518;
            }
            local_b60 = collection;
            t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(x24 + 0x38) + 0x8) + 0x10))(MEM64(MEM64(MEM64(x24 + 0x38) + 0x8)), MEM64(MEM64(x24 + 0x38) + 0x8), 0, (x29 - 0x60), (x29 - 0x64), x5, x6, x7);
            if (local_b64 < 1) {
                x20 = x8;
                x21 = (sp - ((x8 + 15) & 0x1fffffff0));
                x23 = (sp - ((x8 + 15) & 0x1fffffff0));
                goto L_CFF518;
            }
            local_b70 = x27;
            t2 = UnityEngine.Random.Range(0, local_b64);
            if ((MEM8(MEM64(MEM64(x24 + 0x38)) + 0x132) & 1) != 0) {
                x0 = t2;
                x1 = MEM64(MEM64(x24 + 0x38));
                x20 = x8;
                x21 = (sp - ((x8 + 15) & 0x1fffffff0));
                x22 = (sp - ((x8 + 15) & 0x1fffffff0));
                x23 = (sp - ((x8 + 15) & 0x1fffffff0));
                x26 = (sp - ((x8 + 15) & 0x1fffffff0));
                x27 = t2;
                goto L_CFF2F4;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x24 + 0x38)));
            x1 = x0;
            x20 = x8;
            x21 = (sp - ((x8 + 15) & 0x1fffffff0));
            x22 = (sp - ((x8 + 15) & 0x1fffffff0));
            x23 = (sp - ((x8 + 15) & 0x1fffffff0));
            x26 = (sp - ((x8 + 15) & 0x1fffffff0));
            x27 = t2;
            L_CFF2F4:
            if (MEM16(MEM64(collection) + 0x12A) == 0) goto L_CFF320;
            x10 = (MEM64(MEM64(collection) + 0xB0) + 8);
            x8 = MEM64(collection);
            x9 = MEM16(MEM64(collection) + 0x12A);
            L_CFF308:
            if (MEM64(x10 - 0x8) == x1) goto L_CFF330;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_CFF308;
            }
            L_CFF320:
            il2cpp_helper_0xB00148(collection);
            goto L_CFF33C;
            L_CFF330:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_CFF33C:
            local_b78 = x28;
            t3 = INDIRECT_CALL(MEM64(MEM64(x0 + 0x8) + 0x10))(MEM64(MEM64(x0 + 0x8) + 0x8), MEM64(x0 + 0x8), collection, 0, (x29 - 0x60), x5, x6, x7);
            if (collection == 0) {
                x0 = t3;
                goto L_CFF580;
            }
            x0 = t3;
            x19 = 0;
            x28 = &slot(typeof(System.Collections.IEnumerator));
            L_CFF36C:
            if (MEM16(MEM64(collection) + 0x12A) == 0) {
                x1 = MEM64(x28);
                goto L_CFF39C;
            }
            x1 = MEM64(x28);
            x10 = (MEM64(MEM64(collection) + 0xB0) + 8);
            x8 = MEM64(collection);
            x9 = MEM16(MEM64(collection) + 0x12A);
            L_CFF384:
            if (MEM64(x10 - 0x8) == x1) goto L_CFF3AC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_CFF384;
            }
            L_CFF39C:
            il2cpp_helper_0xB00148(collection);
            goto L_CFF3B8;
            L_CFF3AC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_CFF3B8:
            t4 = INDIRECT_CALL(MEM64(x0))(collection, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_CFF490;
            }
            if ((MEM8(MEM64(MEM64(x24 + 0x38) + 0x18) + 0x132) & 1) != 0) {
                x0 = t4;
                x1 = MEM64(MEM64(x24 + 0x38) + 0x18);
                goto L_CFF3E4;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x24 + 0x38) + 0x18));
            x1 = x0;
            L_CFF3E4:
            if (MEM16(MEM64(collection) + 0x12A) == 0) goto L_CFF410;
            x10 = (MEM64(MEM64(collection) + 0xB0) + 8);
            x8 = MEM64(collection);
            x9 = MEM16(MEM64(collection) + 0x12A);
            L_CFF3F8:
            if (MEM64(x10 - 0x8) == x1) goto L_CFF420;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_CFF3F8;
            }
            L_CFF410:
            il2cpp_helper_0xB00148(collection);
            goto L_CFF42C;
            L_CFF420:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_CFF42C:
            local_b60 = x21;
            t5 = INDIRECT_CALL(MEM64(MEM64(x0 + 0x8) + 0x10))(MEM64(MEM64(x0 + 0x8) + 0x8), MEM64(x0 + 0x8), collection, (x29 - 0x60), x21, x5, x6, x7);
            memcpy(x26, x21, x20);
            if (x27 != x19) {
                x19 = (x19 + 1);
                goto L_CFF36C;
            }
            memcpy(x21, x26, x20);
            memcpy(x22, x21, x20);
            x19 = 6;
            x24 = 0;
            goto L_CFF498;
            L_CFF490:
            x19 = 2;
            x24 = 0;
            L_CFF498:
            if (collection == 0) goto L_CFF500;
            if (MEM16(MEM64(collection) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_CFF4D8;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(collection) + 0xB0) + 8);
            x8 = MEM64(collection);
            x9 = MEM16(MEM64(collection) + 0x12A);
            L_CFF4C0:
            if (MEM64(x10 - 0x8) == x1) goto L_CFF4E8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_CFF4C0;
            }
            L_CFF4D8:
            il2cpp_helper_0xB00148(collection);
            goto L_CFF4F4;
            L_CFF4E8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_CFF4F4:
            t6 = INDIRECT_CALL(MEM64(x0))(collection, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t6;
            L_CFF500:
            if (x24 != 0) goto L_CFF584;
            if (x19 == 0) goto L_CFF518;
            if (x19 == 6) goto L_CFF52C;
            if (x19 != 2) goto L_CFF54C;
            L_CFF518:
            memset(x23, 0, x20);
            x22 = x23;
            L_CFF52C:
            memcpy(x21, x22, x20);
            memcpy(x28, x21, x20);
            L_CFF54C:
            if (MEM64(x27 + 0x28) != MEM64(x27 + 0x28)) goto L_CFF57C;
            return x0;
            L_CFF57C:
            t7 = __stack_chk_fail(x0);
            x0 = t7;
            L_CFF580:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_CFF584:
            il2cpp_helper_0xAF5570(x24);
            goto L_CFF594;
            L_CFF594:
            if (x1 != 1) {
                x26 = x0;
                goto L_CFF5B8;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            x0 = t9;
            x19 = 0;
            x24 = MEM64(t8);
            goto L_CFF498;
            L_CFF5B8:
            if (collection == 0) {
                x24 = 0;
                goto L_CFF620;
            }
            x24 = 0;
            L_CFF5C0:
            if (MEM16(MEM64(collection) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_CFF5F8;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(collection) + 0xB0) + 8);
            x8 = MEM64(collection);
            x9 = MEM16(MEM64(collection) + 0x12A);
            L_CFF5E0:
            if (MEM64(x10 - 0x8) == x1) goto L_CFF608;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_CFF5E0;
            }
            L_CFF5F8:
            il2cpp_helper_0xB00148(collection);
            goto L_CFF614;
            L_CFF608:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_CFF614:
            t10 = INDIRECT_CALL(MEM64(x0))(collection, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_CFF620:
            if (x24 != 0) goto L_CFF62C;
            _Unwind_Resume(x26);
            L_CFF62C:
            il2cpp_helper_0xAF5570(x24);
            if (collection != 0) {
                x26 = x0;
                goto L_CFF5C0;
            }
            x26 = x0;
            goto L_CFF620;
        }

        public static T GetRandom<T>(IList<T> list) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: CollectionExtensions.GetRandom<Color>
        // RVA: 0xD002FC Offset: 0xD002FC
        public static T GetRandom<T>(IList<T> list)
        {
            if (MEM64(x1 + 0x38) != 0) {
                x0 = list;
                x19 = list;
                x20 = x1;
                goto L_D00320;
            }
            il2cpp_helper_0xAFFFA8(x1);
            x20 = x1;
            L_D00320:
            if (list == 0) {
                f8 = 0;
                goto L_D00380;
            }
            if ((MEM8(MEM64(MEM64(x20 + 0x38) + 0x8) + 0x132) & 1) != 0) {
                f8 = 0;
                x1 = MEM64(MEM64(x20 + 0x38) + 0x8);
                goto L_D00344;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38) + 0x8));
            f8 = 0;
            x1 = x0;
            L_D00344:
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_D00370;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_D00358:
            if (MEM64(x10 - 0x8) == x1) goto L_D00390;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D00358;
            }
            L_D00370:
            il2cpp_helper_0xB00148(list);
            goto L_D0039C;
            L_D00380:
            goto L_D004B8;
            L_D00390:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D0039C:
            t1 = INDIRECT_CALL(MEM64(x0))(list, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x0 = t1;
                goto L_D004B8;
            }
            if ((MEM8(MEM64(MEM64(x20 + 0x38) + 0x8) + 0x132) & 1) != 0) {
                x0 = t1;
                x1 = MEM64(MEM64(x20 + 0x38) + 0x8);
                goto L_D003D8;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38) + 0x8));
            x1 = x0;
            L_D003D8:
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_D00404;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_D003EC:
            if (MEM64(x10 - 0x8) == x1) goto L_D00414;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D003EC;
            }
            L_D00404:
            il2cpp_helper_0xB00148(list);
            goto L_D00420;
            L_D00414:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D00420:
            t2 = INDIRECT_CALL(MEM64(x0))(list, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            t3 = UnityEngine.Random.Range(0, t2);
            if ((MEM8(MEM64(MEM64(x20 + 0x38)) + 0x132) & 1) != 0) {
                x0 = t3;
                x1 = MEM64(MEM64(x20 + 0x38));
                x20 = t3;
                goto L_D0045C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38)));
            x1 = x0;
            x20 = t3;
            L_D0045C:
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_D00488;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_D00470:
            if (MEM64(x10 - 0x8) == x1) goto L_D00498;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D00470;
            }
            L_D00488:
            il2cpp_helper_0xB00148(list);
            goto L_D004A4;
            L_D00498:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D004A4:
            t4 = INDIRECT_CALL(MEM64(x0))(list, x20, MEM64(x0 + 0x8), x3, x4, x5, x6, x7);
            f8 = f0;
            x0 = t4;
            L_D004B8:
            return x0;
        }

        // GenericInstMethod: CollectionExtensions.GetRandom<int>
        // RVA: 0xD004CC Offset: 0xD004CC
        public static T GetRandom<T>(IList<T> list)
        {
            if (MEM64(x1 + 0x38) == 0) {
                x19 = list;
                x20 = x1;
                goto L_D004EC;
            }
            if (list != 0) {
                x0 = list;
                x20 = x1;
                goto L_D004F8;
            }
            goto L_D005C8;
            L_D004EC:
            il2cpp_helper_0xAFFFA8(x20);
            if (list == 0) goto L_D005C8;
            L_D004F8:
            if ((MEM8(MEM64(MEM64(x20 + 0x38) + 0x8) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x20 + 0x38) + 0x8);
                goto L_D00514;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38) + 0x8));
            x1 = x0;
            L_D00514:
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_D00540;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_D00528:
            if (MEM64(x10 - 0x8) == x1) goto L_D00550;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D00528;
            }
            L_D00540:
            il2cpp_helper_0xB00148(list);
            goto L_D0055C;
            L_D00550:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D0055C:
            t1 = INDIRECT_CALL(MEM64(x0))(list, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_D005C8;
            if ((MEM8(MEM64(MEM64(x20 + 0x38) + 0x8) + 0x132) & 1) != 0) {
                x0 = t1;
                x1 = MEM64(MEM64(x20 + 0x38) + 0x8);
                goto L_D0058C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38) + 0x8));
            x1 = x0;
            L_D0058C:
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_D005B8;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_D005A0:
            if (MEM64(x10 - 0x8) == x1) goto L_D005D8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D005A0;
            }
            L_D005B8:
            il2cpp_helper_0xB00148(list);
            goto L_D005E4;
            L_D005C8:
            return 0;
            L_D005D8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D005E4:
            t2 = INDIRECT_CALL(MEM64(x0))(list, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            t3 = UnityEngine.Random.Range(0, t2);
            if ((MEM8(MEM64(MEM64(x20 + 0x38)) + 0x132) & 1) != 0) {
                x0 = t3;
                x1 = MEM64(MEM64(x20 + 0x38));
                x20 = t3;
                goto L_D00620;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38)));
            x1 = x0;
            x20 = t3;
            L_D00620:
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_D0064C;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_D00634:
            if (MEM64(x10 - 0x8) == x1) goto L_D0065C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D00634;
            }
            L_D0064C:
            il2cpp_helper_0xB00148(list);
            goto L_D00668;
            L_D0065C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D00668:
            goto MEM64(x0); // indirect jump / switch
        }

        // GenericInstMethod: CollectionExtensions.GetRandom<object>
        // RVA: 0xD00700 Offset: 0xD00700
        public static T GetRandom<T>(IList<T> list)
        {
            if (MEM64(x1 + 0x38) == 0) {
                x19 = list;
                x20 = x1;
                goto L_D00720;
            }
            if (list != 0) {
                x0 = list;
                x20 = x1;
                goto L_D0072C;
            }
            goto L_D007FC;
            L_D00720:
            il2cpp_helper_0xAFFFA8(x20);
            if (list == 0) goto L_D007FC;
            L_D0072C:
            if ((MEM8(MEM64(MEM64(x20 + 0x38) + 0x8) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x20 + 0x38) + 0x8);
                goto L_D00748;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38) + 0x8));
            x1 = x0;
            L_D00748:
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_D00774;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_D0075C:
            if (MEM64(x10 - 0x8) == x1) goto L_D00784;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D0075C;
            }
            L_D00774:
            il2cpp_helper_0xB00148(list);
            goto L_D00790;
            L_D00784:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D00790:
            t1 = INDIRECT_CALL(MEM64(x0))(list, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_D007FC;
            if ((MEM8(MEM64(MEM64(x20 + 0x38) + 0x8) + 0x132) & 1) != 0) {
                x0 = t1;
                x1 = MEM64(MEM64(x20 + 0x38) + 0x8);
                goto L_D007C0;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38) + 0x8));
            x1 = x0;
            L_D007C0:
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_D007EC;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_D007D4:
            if (MEM64(x10 - 0x8) == x1) goto L_D0080C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D007D4;
            }
            L_D007EC:
            il2cpp_helper_0xB00148(list);
            goto L_D00818;
            L_D007FC:
            return 0;
            L_D0080C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D00818:
            t2 = INDIRECT_CALL(MEM64(x0))(list, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            t3 = UnityEngine.Random.Range(0, t2);
            if ((MEM8(MEM64(MEM64(x20 + 0x38)) + 0x132) & 1) != 0) {
                x0 = t3;
                x1 = MEM64(MEM64(x20 + 0x38));
                x20 = t3;
                goto L_D00854;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38)));
            x1 = x0;
            x20 = t3;
            L_D00854:
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_D00880;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_D00868:
            if (MEM64(x10 - 0x8) == x1) goto L_D00890;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D00868;
            }
            L_D00880:
            il2cpp_helper_0xB00148(list);
            goto L_D0089C;
            L_D00890:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D0089C:
            goto MEM64(x0); // indirect jump / switch
        }

        // GenericInstMethod: CollectionExtensions.GetRandom<__Il2CppFullySharedGenericType>
        // RVA: 0xD00A2C Offset: 0xD00A2C
        public static T GetRandom<T>(IList<T> list)
        {
            local_b48 = MEM64(x25 + 0x28);
            if (MEM64(x2 + 0x38) != 0) {
                x19 = x1;
                x20 = list;
                x23 = x2;
                x8 = MEM64(x2 + 0x38);
                goto L_D00A74;
            }
            il2cpp_helper_0xAFFFA8(x2);
            x19 = x1;
            x23 = x2;
            x8 = MEM64(x2 + 0x38);
            L_D00A74:
            if ((MEM8(MEM64(x8 + 0x20) + 0x132) & 1) != 0) {
                x0 = MEM64(x8 + 0x20);
                goto L_D00A84;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x8 + 0x20));
            L_D00A84:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_D00A94;
            x21 = 8;
            goto L_D00A9C;
            L_D00A94:
            il2cpp_helper_0xB0EEE8(x0);
            x21 = (x0 - 0x10);
            L_D00A9C:
            memset((sp - ((x21 + 15) & 0x1fffffff0)), 0, x21);
            if (list == 0) {
                x22 = (sp - ((x21 + 15) & 0x1fffffff0));
                x24 = (sp - ((x21 + 15) & 0x1fffffff0));
                goto L_D00BB0;
            }
            if ((MEM8(MEM64(MEM64(x23 + 0x38) + 0x8) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x23 + 0x38) + 0x8);
                x22 = (sp - ((x21 + 15) & 0x1fffffff0));
                x24 = (sp - ((x21 + 15) & 0x1fffffff0));
                goto L_D00AEC;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x23 + 0x38) + 0x8));
            x1 = x0;
            x22 = (sp - ((x21 + 15) & 0x1fffffff0));
            x24 = (sp - ((x21 + 15) & 0x1fffffff0));
            L_D00AEC:
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_D00B18;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_D00B00:
            if (MEM64(x10 - 0x8) == x1) goto L_D00B28;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D00B00;
            }
            L_D00B18:
            il2cpp_helper_0xB00148(list);
            goto L_D00B34;
            L_D00B28:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D00B34:
            t1 = INDIRECT_CALL(MEM64(MEM64(x0 + 0x8) + 0x10))(MEM64(MEM64(x0 + 0x8) + 0x8), MEM64(x0 + 0x8), list, 0, (x29 - 0x60), x5, x6, x7);
            if (local_b60 < 1) goto L_D00BB0;
            if ((MEM8(MEM64(MEM64(x23 + 0x38) + 0x8) + 0x132) & 1) != 0) {
                x0 = t1;
                x1 = MEM64(MEM64(x23 + 0x38) + 0x8);
                goto L_D00B74;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x23 + 0x38) + 0x8));
            x1 = x0;
            L_D00B74:
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_D00BA0;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_D00B88:
            if (MEM64(x10 - 0x8) == x1) goto L_D00BD4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D00B88;
            }
            L_D00BA0:
            il2cpp_helper_0xB00148(list);
            goto L_D00BE0;
            L_D00BB0:
            memset(x24, 0, x21);
            memcpy(x22, x24, x21);
            goto L_D00C94;
            L_D00BD4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D00BE0:
            t2 = INDIRECT_CALL(MEM64(MEM64(x0 + 0x8) + 0x10))(MEM64(MEM64(x0 + 0x8) + 0x8), MEM64(x0 + 0x8), list, 0, (x29 - 0x60), x5, x6, x7);
            t3 = UnityEngine.Random.Range(0, local_b60);
            if ((MEM8(MEM64(MEM64(x23 + 0x38)) + 0x132) & 1) != 0) {
                x0 = t3;
                x1 = MEM64(MEM64(x23 + 0x38));
                x23 = t3;
                goto L_D00C28;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x23 + 0x38)));
            x1 = x0;
            x23 = t3;
            L_D00C28:
            local_b4c = x23;
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_D00C58;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_D00C40:
            if (MEM64(x10 - 0x8) == x1) goto L_D00C68;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D00C40;
            }
            L_D00C58:
            il2cpp_helper_0xB00148(list);
            goto L_D00C74;
            L_D00C68:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            x8 = (x8 + MEM64(x10));
            L_D00C74:
            local_b60 = (x29 - 0x4c);
            local_b58 = x22;
            t4 = INDIRECT_CALL(MEM64(MEM64(x0 + 0x8) + 0x10))(MEM64(MEM64(x0 + 0x8) + 0x8), MEM64(x0 + 0x8), list, (x29 - 0x60), x22, x5, x6, x7);
            L_D00C94:
            memcpy(x19, x22, x21);
            if (MEM64(x25 + 0x28) != MEM64(x25 + 0x28)) goto L_D00CD0;
            return x0;
            L_D00CD0:
            __stack_chk_fail(x0);
        }

        // GenericInstMethod: CollectionExtensions.GetRandom<SectorFinder.SectorResult>
        // RVA: 0xD00CD4 Offset: 0xD00CD4
        public static T GetRandom<T>(IList<T> list)
        {
            if (MEM64(x1 + 0x38) == 0) {
                x19 = list;
                x20 = x1;
                goto L_D00CF4;
            }
            if (list != 0) {
                x0 = list;
                x20 = x1;
                goto L_D00D00;
            }
            goto L_D00DD0;
            L_D00CF4:
            il2cpp_helper_0xAFFFA8(x20);
            if (list == 0) goto L_D00DD0;
            L_D00D00:
            if ((MEM8(MEM64(MEM64(x20 + 0x38) + 0x8) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x20 + 0x38) + 0x8);
                goto L_D00D1C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38) + 0x8));
            x1 = x0;
            L_D00D1C:
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_D00D48;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_D00D30:
            if (MEM64(x10 - 0x8) == x1) goto L_D00D58;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D00D30;
            }
            L_D00D48:
            il2cpp_helper_0xB00148(list);
            goto L_D00D64;
            L_D00D58:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D00D64:
            t1 = INDIRECT_CALL(MEM64(x0))(list, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_D00DD0;
            if ((MEM8(MEM64(MEM64(x20 + 0x38) + 0x8) + 0x132) & 1) != 0) {
                x0 = t1;
                x1 = MEM64(MEM64(x20 + 0x38) + 0x8);
                goto L_D00D94;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38) + 0x8));
            x1 = x0;
            L_D00D94:
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_D00DC0;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_D00DA8:
            if (MEM64(x10 - 0x8) == x1) goto L_D00DDC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D00DA8;
            }
            L_D00DC0:
            il2cpp_helper_0xB00148(list);
            goto L_D00DE8;
            L_D00DD0:
            x0 = 0;
            goto L_D00E7C;
            L_D00DDC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D00DE8:
            t2 = INDIRECT_CALL(MEM64(x0))(list, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            t3 = UnityEngine.Random.Range(0, t2);
            if ((MEM8(MEM64(MEM64(x20 + 0x38)) + 0x132) & 1) != 0) {
                x0 = t3;
                x1 = MEM64(MEM64(x20 + 0x38));
                x20 = t3;
                goto L_D00E24;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38)));
            x1 = x0;
            x20 = t3;
            L_D00E24:
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_D00E50;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_D00E38:
            if (MEM64(x10 - 0x8) == x1) goto L_D00E60;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D00E38;
            }
            L_D00E50:
            il2cpp_helper_0xB00148(list);
            goto L_D00E6C;
            L_D00E60:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D00E6C:
            t4 = INDIRECT_CALL(MEM64(x0))(list, x20, MEM64(x0 + 0x8), x3, x4, x5, x6, x7);
            x0 = t4;
            L_D00E7C:
            return x0;
        }

        public static T GetRandom<T>(IList<T> list, int max) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: CollectionExtensions.GetRandom<object>
        // RVA: 0xD00F1C Offset: 0xD00F1C
        public static T GetRandom<T>(IList<T> list, int max)
        {
            if (MEM64(x2 + 0x38) == 0) {
                x1 = max;
                x19 = list;
                x20 = x2;
                x21 = max;
                goto L_D00F40;
            }
            if (list != 0) {
                x0 = list;
                x20 = x2;
                goto L_D00F4C;
            }
            goto L_D01030;
            L_D00F40:
            il2cpp_helper_0xAFFFA8(x20);
            if (list == 0) goto L_D01030;
            L_D00F4C:
            if ((MEM8(MEM64(MEM64(x20 + 0x38) + 0x8) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x20 + 0x38) + 0x8);
                goto L_D00F68;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38) + 0x8));
            x1 = x0;
            L_D00F68:
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_D00F94;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_D00F7C:
            if (MEM64(x10 - 0x8) == x1) goto L_D00FA4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D00F7C;
            }
            L_D00F94:
            il2cpp_helper_0xB00148(list);
            goto L_D00FB0;
            L_D00FA4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D00FB0:
            t1 = INDIRECT_CALL(MEM64(x0))(list, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_D01030;
            t2 = UnityEngine.Random.Range(0, max);
            if ((MEM8(MEM64(MEM64(x20 + 0x38)) + 0x132) & 1) != 0) {
                x0 = t2;
                x1 = MEM64(MEM64(x20 + 0x38));
                x20 = t2;
                goto L_D00FF4;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38)));
            x1 = x0;
            x20 = t2;
            L_D00FF4:
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_D01020;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_D01008:
            if (MEM64(x10 - 0x8) == x1) goto L_D01040;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D01008;
            }
            L_D01020:
            il2cpp_helper_0xB00148(list);
            goto L_D0104C;
            L_D01030:
            return 0;
            L_D01040:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D0104C:
            goto MEM64(x0); // indirect jump / switch
        }

        // GenericInstMethod: CollectionExtensions.GetRandom<__Il2CppFullySharedGenericType>
        // RVA: 0xD011F0 Offset: 0xD011F0
        public static T GetRandom<T>(IList<T> list, int max)
        {
            local_b48 = MEM64(x26 + 0x28);
            if (MEM64(x3 + 0x38) != 0) {
                x1 = max;
                x19 = x2;
                x20 = list;
                x23 = x3;
                x24 = max;
                x8 = MEM64(x3 + 0x38);
                goto L_D0123C;
            }
            il2cpp_helper_0xAFFFA8(x3);
            x19 = x2;
            x23 = x3;
            x8 = MEM64(x3 + 0x38);
            L_D0123C:
            if ((MEM8(MEM64(x8 + 0x20) + 0x132) & 1) != 0) {
                x0 = MEM64(x8 + 0x20);
                goto L_D0124C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x8 + 0x20));
            L_D0124C:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_D0125C;
            x21 = 8;
            goto L_D01264;
            L_D0125C:
            il2cpp_helper_0xB0EEE8(x0);
            x21 = (x0 - 0x10);
            L_D01264:
            memset((sp - ((x21 + 15) & 0x1fffffff0)), 0, x21);
            if (list == 0) {
                x22 = (sp - ((x21 + 15) & 0x1fffffff0));
                x25 = (sp - ((x21 + 15) & 0x1fffffff0));
                goto L_D01390;
            }
            if ((MEM8(MEM64(MEM64(x23 + 0x38) + 0x8) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x23 + 0x38) + 0x8);
                x22 = (sp - ((x21 + 15) & 0x1fffffff0));
                x25 = (sp - ((x21 + 15) & 0x1fffffff0));
                goto L_D012B4;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x23 + 0x38) + 0x8));
            x1 = x0;
            x22 = (sp - ((x21 + 15) & 0x1fffffff0));
            x25 = (sp - ((x21 + 15) & 0x1fffffff0));
            L_D012B4:
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_D012E0;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_D012C8:
            if (MEM64(x10 - 0x8) == x1) goto L_D012F0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D012C8;
            }
            L_D012E0:
            il2cpp_helper_0xB00148(list);
            goto L_D012FC;
            L_D012F0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D012FC:
            t1 = INDIRECT_CALL(MEM64(MEM64(x0 + 0x8) + 0x10))(MEM64(MEM64(x0 + 0x8) + 0x8), MEM64(x0 + 0x8), list, 0, (x29 - 0x60), x5, x6, x7);
            if (local_b60 < 1) goto L_D01390;
            t2 = UnityEngine.Random.Range(0, max);
            if ((MEM8(MEM64(MEM64(x23 + 0x38)) + 0x132) & 1) != 0) {
                x0 = t2;
                x1 = MEM64(MEM64(x23 + 0x38));
                x23 = t2;
                goto L_D01350;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x23 + 0x38)));
            x1 = x0;
            x23 = t2;
            L_D01350:
            local_b4c = x23;
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_D01380;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_D01368:
            if (MEM64(x10 - 0x8) == x1) goto L_D013B4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D01368;
            }
            L_D01380:
            il2cpp_helper_0xB00148(list);
            goto L_D013C0;
            L_D01390:
            memset(x25, 0, x21);
            memcpy(x22, x25, x21);
            goto L_D013E0;
            L_D013B4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            x8 = (x8 + MEM64(x10));
            L_D013C0:
            local_b60 = (x29 - 0x4c);
            local_b58 = x22;
            t3 = INDIRECT_CALL(MEM64(MEM64(x0 + 0x8) + 0x10))(MEM64(MEM64(x0 + 0x8) + 0x8), MEM64(x0 + 0x8), list, (x29 - 0x60), x22, x5, x6, x7);
            L_D013E0:
            memcpy(x19, x22, x21);
            if (MEM64(x26 + 0x28) != MEM64(x26 + 0x28)) goto L_D0141C;
            return x0;
            L_D0141C:
            __stack_chk_fail(x0);
        }

        public static int IndexOf<T>(IList<T> list, T item) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: CollectionExtensions.IndexOf<int>
        // RVA: 0xD034C4 Offset: 0xD034C4
        public static int IndexOf<T>(IList<T> list, T item)
        {
            if (MEM64(x2 + 0x38) != 0) {
                x0 = list;
                x1 = item;
                x19 = x2;
                x20 = item;
                x21 = list;
                goto L_D034F0;
            }
            il2cpp_helper_0xAFFFA8(x2);
            x19 = x2;
            L_D034F0:
            if (list == 0) goto L_D0366C;
            x22 = 0;
            L_D034F8:
            if ((MEM8(MEM64(MEM64(x19 + 0x38) + 0x18) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x19 + 0x38) + 0x18);
                goto L_D03514;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x19 + 0x38) + 0x18));
            x1 = x0;
            L_D03514:
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_D03540;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_D03528:
            if (MEM64(x10 - 0x8) == x1) goto L_D03550;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D03528;
            }
            L_D03540:
            il2cpp_helper_0xB00148(list);
            goto L_D0355C;
            L_D03550:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D0355C:
            t1 = INDIRECT_CALL(MEM64(x0))(list, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x22 >= t1) goto L_D03650;
            if ((MEM8(MEM64(MEM64(x19 + 0x38)) + 0x132) & 1) != 0) {
                x0 = t1;
                x1 = MEM64(MEM64(x19 + 0x38));
                goto L_D0358C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x19 + 0x38)));
            x1 = x0;
            L_D0358C:
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_D035B8;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_D035A0:
            if (MEM64(x10 - 0x8) == x1) goto L_D035C8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D035A0;
            }
            L_D035B8:
            il2cpp_helper_0xB00148(list);
            goto L_D035D4;
            L_D035C8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D035D4:
            t2 = INDIRECT_CALL(MEM64(x0))(list, x22, MEM64(x0 + 0x8), x3, x4, x5, x6, x7);
            local_c = t2;
            if ((MEM8(MEM64(MEM64(x19 + 0x38) + 0x10) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x19 + 0x38) + 0x10);
                goto L_D035FC;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x19 + 0x38) + 0x10));
            L_D035FC:
            il2cpp_helper_0xB0EA88(x0);
            local_8 = item;
            if ((MEM8(MEM64(MEM64(x19 + 0x38) + 0x10) + 0x132) & 1) != 0) {
                x23 = x0;
                x8 = MEM64(MEM64(x19 + 0x38) + 0x10);
                goto L_D03628;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x19 + 0x38) + 0x10));
            x23 = x0;
            x8 = x0;
            L_D03628:
            il2cpp_helper_0xB0EA88(x8);
            t3 = System.Object.Equals(x23, x0);
            if ((t3 & 1) != 0) goto L_D03654;
            x0 = t3;
            x22 = (x22 + 1);
            goto L_D034F8;
            L_D03650:
            x22 = -1;
            L_D03654:
            return x22;
            L_D0366C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: CollectionExtensions.IndexOf<object>
        // RVA: 0xD03670 Offset: 0xD03670
        public static int IndexOf<T>(IList<T> list, T item)
        {
            if (MEM64(x2 + 0x38) != 0) {
                x0 = list;
                x1 = item;
                x19 = x2;
                x20 = item;
                x21 = list;
                goto L_D03698;
            }
            il2cpp_helper_0xAFFFA8(x2);
            x19 = x2;
            L_D03698:
            if (list == 0) goto L_D037BC;
            x22 = 0;
            L_D036A0:
            if ((MEM8(MEM64(MEM64(x19 + 0x38) + 0x18) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x19 + 0x38) + 0x18);
                goto L_D036BC;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x19 + 0x38) + 0x18));
            x1 = x0;
            L_D036BC:
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_D036E8;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_D036D0:
            if (MEM64(x10 - 0x8) == x1) goto L_D036F8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D036D0;
            }
            L_D036E8:
            il2cpp_helper_0xB00148(list);
            goto L_D03704;
            L_D036F8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D03704:
            t1 = INDIRECT_CALL(MEM64(x0))(list, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x22 >= t1) goto L_D037A4;
            if ((MEM8(MEM64(MEM64(x19 + 0x38)) + 0x132) & 1) != 0) {
                x0 = t1;
                x1 = MEM64(MEM64(x19 + 0x38));
                goto L_D03734;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x19 + 0x38)));
            x1 = x0;
            L_D03734:
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_D03760;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_D03748:
            if (MEM64(x10 - 0x8) == x1) goto L_D03770;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D03748;
            }
            L_D03760:
            il2cpp_helper_0xB00148(list);
            goto L_D0377C;
            L_D03770:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D0377C:
            t2 = INDIRECT_CALL(MEM64(x0))(list, x22, MEM64(x0 + 0x8), x3, x4, x5, x6, x7);
            t3 = System.Object.Equals(t2, item);
            if ((t3 & 1) != 0) goto L_D037A8;
            x0 = t3;
            x22 = (x22 + 1);
            goto L_D036A0;
            L_D037A4:
            x22 = -1;
            L_D037A8:
            return x22;
            L_D037BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: CollectionExtensions.IndexOf<Resolution>
        // RVA: 0xD037C0 Offset: 0xD037C0
        public static int IndexOf<T>(IList<T> list, T item)
        {
            if (MEM64(x3 + 0x38) != 0) {
                x0 = list;
                x1 = item;
                x19 = x3;
                x20 = x2;
                x21 = item;
                x22 = list;
                goto L_D037F4;
            }
            il2cpp_helper_0xAFFFA8(x3);
            x19 = x3;
            x20 = x2;
            L_D037F4:
            if (list == 0) goto L_D0397C;
            x23 = 0;
            L_D037FC:
            if ((MEM8(MEM64(MEM64(x19 + 0x38) + 0x18) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x19 + 0x38) + 0x18);
                goto L_D03818;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x19 + 0x38) + 0x18));
            x1 = x0;
            L_D03818:
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_D03844;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_D0382C:
            if (MEM64(x10 - 0x8) == x1) goto L_D03854;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D0382C;
            }
            L_D03844:
            il2cpp_helper_0xB00148(list);
            goto L_D03860;
            L_D03854:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D03860:
            t1 = INDIRECT_CALL(MEM64(x0))(list, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x23 >= t1) goto L_D0395C;
            if ((MEM8(MEM64(MEM64(x19 + 0x38)) + 0x132) & 1) != 0) {
                x0 = t1;
                x1 = MEM64(MEM64(x19 + 0x38));
                goto L_D03890;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x19 + 0x38)));
            x1 = x0;
            L_D03890:
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_D038BC;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_D038A4:
            if (MEM64(x10 - 0x8) == x1) goto L_D038CC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D038A4;
            }
            L_D038BC:
            il2cpp_helper_0xB00148(list);
            goto L_D038D8;
            L_D038CC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D038D8:
            t2 = INDIRECT_CALL(MEM64(x0))(list, x23, MEM64(x0 + 0x8), x3, x4, x5, x6, x7);
            local_10 = t2;
            local_18 = x1;
            if ((MEM8(MEM64(MEM64(x19 + 0x38) + 0x10) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x19 + 0x38) + 0x10);
                goto L_D03904;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x19 + 0x38) + 0x10));
            L_D03904:
            il2cpp_helper_0xB0EA88(x0);
            local_0 = item;
            local_8 = x20;
            if ((MEM8(MEM64(MEM64(x19 + 0x38) + 0x10) + 0x132) & 1) != 0) {
                x24 = x0;
                x8 = MEM64(MEM64(x19 + 0x38) + 0x10);
                goto L_D03934;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x19 + 0x38) + 0x10));
            x24 = x0;
            x8 = x0;
            L_D03934:
            il2cpp_helper_0xB0EA88(x8);
            t3 = System.Object.Equals(x24, x0);
            if ((t3 & 1) != 0) goto L_D03960;
            x0 = t3;
            x23 = (x23 + 1);
            goto L_D037FC;
            L_D0395C:
            x23 = -1;
            L_D03960:
            return x23;
            L_D0397C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: CollectionExtensions.IndexOf<__Il2CppFullySharedGenericType>
        // RVA: 0xD03980 Offset: 0xD03980
        public static int IndexOf<T>(IList<T> list, T item)
        {
            local_b80 = x8;
            local_b58 = MEM64(x8 + 0x28);
            local_b78 = item;
            if (MEM64(x2 + 0x38) != 0) {
                x1 = item;
                x19 = x2;
                x20 = item;
                x21 = list;
                x8 = MEM64(x2 + 0x38);
                goto L_D039D4;
            }
            il2cpp_helper_0xAFFFA8(x2);
            x19 = x2;
            x8 = MEM64(x2 + 0x38);
            L_D039D4:
            if ((MEM8(MEM64(x8 + 0x10) + 0x132) & 1) != 0) {
                x0 = MEM64(x8 + 0x10);
                goto L_D039E4;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x8 + 0x10));
            L_D039E4:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_D039F4;
            x22 = 8;
            goto L_D039FC;
            L_D039F4:
            il2cpp_helper_0xB0EEE8(x0);
            x22 = (x0 - 0x10);
            L_D039FC:
            if (list == 0) goto L_D03C00;
            x23 = 0;
            x24 = (sp - ((x22 + 15) & 0x1fffffff0));
            x25 = (sp - ((x22 + 15) & 0x1fffffff0));
            x27 = (x29 - 0x78);
            L_D03A28:
            if ((MEM8(MEM64(MEM64(x19 + 0x38) + 0x18) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x19 + 0x38) + 0x18);
                goto L_D03A44;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x19 + 0x38) + 0x18));
            x1 = x0;
            L_D03A44:
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_D03A70;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_D03A58:
            if (MEM64(x10 - 0x8) == x1) goto L_D03A80;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D03A58;
            }
            L_D03A70:
            il2cpp_helper_0xB00148(list);
            goto L_D03A8C;
            L_D03A80:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D03A8C:
            t1 = INDIRECT_CALL(MEM64(MEM64(x0 + 0x8) + 0x10))(MEM64(MEM64(x0 + 0x8) + 0x8), MEM64(x0 + 0x8), list, 0, (x29 - 0x70), x5, x6, x7);
            if (x23 >= local_b70) {
                x0 = t1;
                goto L_D03BC4;
            }
            if ((MEM8(MEM64(MEM64(x19 + 0x38)) + 0x132) & 1) != 0) {
                x0 = t1;
                x1 = MEM64(MEM64(x19 + 0x38));
                goto L_D03ACC;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x19 + 0x38)));
            x1 = x0;
            L_D03ACC:
            local_b5c = x23;
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_D03AFC;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_D03AE4:
            if (MEM64(x10 - 0x8) == x1) goto L_D03B0C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D03AE4;
            }
            L_D03AFC:
            il2cpp_helper_0xB00148(list);
            goto L_D03B18;
            L_D03B0C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            x8 = (x8 + MEM64(x10));
            L_D03B18:
            local_b70 = (x29 - 0x5c);
            local_b68 = x24;
            t2 = INDIRECT_CALL(MEM64(MEM64(x0 + 0x8) + 0x10))(MEM64(MEM64(x0 + 0x8) + 0x8), MEM64(x0 + 0x8), list, (x29 - 0x70), x24, x5, x6, x7);
            if ((MEM8(MEM64(MEM64(x19 + 0x38) + 0x10) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x19 + 0x38) + 0x10);
                goto L_D03B4C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x19 + 0x38) + 0x10));
            L_D03B4C:
            il2cpp_helper_0xB0EA88(x0);
            if ((MEM8(MEM64(MEM64(x19 + 0x38) + 0x10) + 0x132) & 1) != 0) {
                x26 = x0;
                x28 = MEM64(x19 + 0x38);
                x8 = MEM64(MEM64(x19 + 0x38) + 0x10);
                goto L_D03B78;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x19 + 0x38) + 0x10));
            x26 = x0;
            x28 = MEM64(x19 + 0x38);
            x8 = x0;
            L_D03B78:
            memcpy(x25, (MEM32(x8 + 0x28) < 0 ? item : x27), x22);
            if ((MEM8(MEM64(x28 + 0x10) + 0x132) & 1) != 0) {
                x0 = MEM64(x28 + 0x10);
                goto L_D03BA0;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x28 + 0x10));
            L_D03BA0:
            il2cpp_helper_0xB0EA88(x0);
            t3 = System.Object.Equals(x26, x0);
            if ((t3 & 1) != 0) {
                x0 = t3;
                goto L_D03BC8;
            }
            x0 = t3;
            x23 = (x23 + 1);
            goto L_D03A28;
            L_D03BC4:
            x23 = -1;
            L_D03BC8:
            if (MEM64(x8 + 0x28) != MEM64(x8 + 0x28)) goto L_D03C04;
            return x23;
            L_D03C00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_D03C04:
            __stack_chk_fail(x0);
        }

        public static void Shuffle<T>(IList<T> list) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: CollectionExtensions.Shuffle<object>
        // RVA: 0xD03F68 Offset: 0xD03F68
        public static void Shuffle<T>(IList<T> list)
        {
            if (MEM64(x1 + 0x38) != 0) {
                x19 = x1;
                x20 = list;
                x8 = MEM64(x1 + 0x38);
                goto L_D03F94;
            }
            il2cpp_helper_0xAFFFA8(x1);
            x19 = x1;
            x8 = MEM64(x1 + 0x38);
            L_D03F94:
            t1 = System.Linq.Enumerable.ToList<object>(list);
            if (list == 0) {
                x0 = t1;
                goto L_D04108;
            }
            if ((MEM8(MEM64(MEM64(x19 + 0x38) + 0x20) + 0x132) & 1) != 0) {
                x0 = t1;
                x1 = MEM64(MEM64(x19 + 0x38) + 0x20);
                x21 = t1;
                goto L_D03FC4;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x19 + 0x38) + 0x20));
            x1 = x0;
            x21 = t1;
            L_D03FC4:
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_D03FF0;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_D03FD8:
            if (MEM64(x10 - 0x8) == x1) goto L_D04000;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D03FD8;
            }
            L_D03FF0:
            il2cpp_helper_0xB00148(list);
            goto L_D0400C;
            L_D04000:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D0400C:
            t2 = INDIRECT_CALL(MEM64(x0))(list, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 < 1) goto L_D040F4;
            if (x21 == 0) {
                x0 = t2;
                goto L_D04108;
            }
            x22 = t2;
            x23 = 0;
            L_D0402C:
            t3 = UnityEngine.Random.Range(0, MEM32(x21 + 0x18));
            t4 = System.Collections.Generic.List<object>.get_Item(x21, t3);
            if ((MEM8(MEM64(MEM64(x19 + 0x38)) + 0x132) & 1) != 0) {
                x0 = t4;
                x1 = MEM64(MEM64(x19 + 0x38));
                x24 = t3;
                x25 = t4;
                goto L_D04074;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x19 + 0x38)));
            x1 = x0;
            x24 = t3;
            x25 = t4;
            L_D04074:
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_D040A0;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_D04088:
            if (MEM64(x10 - 0x8) == x1) goto L_D040B0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D04088;
            }
            L_D040A0:
            il2cpp_helper_0xB00148(list);
            goto L_D040C0;
            L_D040B0:
            x0 = ((x8 + (MEM32(x10) + 1)) + 0x138);
            L_D040C0:
            t5 = INDIRECT_CALL(MEM64(x0))(list, x23, x25, MEM64(x0 + 0x8), x4, x5, x6, x7);
            System.Collections.Generic.List<object>.RemoveAt(x21, x24);
            if ((x23 + 1) != x22) {
                x23 = (x23 + 1);
                goto L_D0402C;
            }
            L_D040F4:
            return;
            L_D04108:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: CollectionExtensions.Shuffle<__Il2CppFullySharedGenericType>
        // RVA: 0xD0410C Offset: 0xD0410C
        public static void Shuffle<T>(IList<T> list)
        {
            local_b58 = MEM64(x23 + 0x28);
            if (MEM64(x1 + 0x38) != 0) {
                x19 = x1;
                x20 = list;
                x8 = MEM64(x1 + 0x38);
                goto L_D04154;
            }
            il2cpp_helper_0xAFFFA8(x1);
            x19 = x1;
            x8 = MEM64(x1 + 0x38);
            L_D04154:
            if ((MEM8(MEM64(x8 + 0x40) + 0x132) & 1) != 0) {
                x0 = MEM64(x8 + 0x40);
                goto L_D04164;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x8 + 0x40));
            L_D04164:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_D04174;
            x8 = 8;
            goto L_D0417C;
            L_D04174:
            il2cpp_helper_0xB0EEE8(x0);
            x8 = (x0 - 0x10);
            L_D0417C:
            local_b70 = list;
            t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(x19 + 0x38) + 0x8) + 0x10))(MEM64(MEM64(MEM64(x19 + 0x38) + 0x8)), MEM64(MEM64(x19 + 0x38) + 0x8), 0, (x29 - 0x70), (x29 - 0x68), x5, x6, x7);
            if (list == 0) {
                x0 = t1;
                goto L_D043CC;
            }
            local_b78 = x23;
            if ((MEM8(MEM64(MEM64(x19 + 0x38) + 0x20) + 0x132) & 1) != 0) {
                x0 = t1;
                x1 = MEM64(MEM64(x19 + 0x38) + 0x20);
                x21 = (sp - ((x8 + 15) & 0x1fffffff0));
                x22 = local_b68;
                goto L_D041DC;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x19 + 0x38) + 0x20));
            x1 = x0;
            x21 = (sp - ((x8 + 15) & 0x1fffffff0));
            x22 = local_b68;
            L_D041DC:
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_D04208;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_D041F0:
            if (MEM64(x10 - 0x8) == x1) goto L_D04218;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D041F0;
            }
            L_D04208:
            il2cpp_helper_0xB00148(list);
            goto L_D04224;
            L_D04218:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D04224:
            t2 = INDIRECT_CALL(MEM64(MEM64(x0 + 0x8) + 0x10))(MEM64(MEM64(x0 + 0x8) + 0x8), MEM64(x0 + 0x8), list, 0, (x29 - 0x68), x5, x6, x7);
            if (local_b68 < 1) {
                x0 = t2;
                goto L_D04398;
            }
            if (x22 == 0) {
                x0 = t2;
                goto L_D043CC;
            }
            x26 = (x29 - 0x70);
            x27 = local_b68;
            x28 = 0;
            L_D04254:
            t3 = INDIRECT_CALL(MEM64(MEM64(MEM64(x19 + 0x38) + 0x30) + 0x10))(MEM64(MEM64(MEM64(x19 + 0x38) + 0x30)), MEM64(MEM64(x19 + 0x38) + 0x30), x22, 0, (x29 - 0x68), x5, x6, x7);
            t4 = UnityEngine.Random.Range(0, local_b68);
            local_b70 = t4;
            local_b68 = x26;
            local_b60 = x21;
            t5 = INDIRECT_CALL(MEM64(MEM64(MEM64(x19 + 0x38) + 0x38) + 0x10))(MEM64(MEM64(MEM64(x19 + 0x38) + 0x38)), MEM64(MEM64(x19 + 0x38) + 0x38), x22, (x29 - 0x68), x21, x5, x6, x7);
            if ((MEM8(MEM64(MEM64(x19 + 0x38)) + 0x132) & 1) != 0) {
                x23 = t4;
                x24 = MEM64(MEM64(x19 + 0x38));
                x8 = MEM64(x19 + 0x38);
                goto L_D042D0;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x19 + 0x38)));
            x23 = t4;
            x24 = x0;
            x8 = MEM64(x19 + 0x38);
            L_D042D0:
            if ((MEM8(MEM64(x8 + 0x40) + 0x132) & 1) != 0) {
                x0 = MEM64(x8 + 0x40);
                goto L_D042E0;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x8 + 0x40));
            L_D042E0:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) {
                x25 = x21;
                goto L_D042F0;
            }
            x25 = MEM64(x21);
            L_D042F0:
            local_b70 = x28;
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_D04320;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_D04308:
            if (MEM64(x10 - 0x8) == x24) goto L_D04334;
            if (MEM64(x10 - 0x8) != x24) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D04308;
            }
            L_D04320:
            il2cpp_helper_0xB00148(list);
            goto L_D04344;
            L_D04334:
            x0 = ((x8 + (MEM32(x10) + 1)) + 0x138);
            L_D04344:
            local_b68 = x26;
            local_b60 = x25;
            t6 = INDIRECT_CALL(MEM64(MEM64(x0 + 0x8) + 0x10))(MEM64(MEM64(x0 + 0x8) + 0x8), MEM64(x0 + 0x8), list, (x29 - 0x68), x25, x5, x6, x7);
            local_b68 = x23;
            local_b70 = (x29 - 0x68);
            t7 = INDIRECT_CALL(MEM64(MEM64(MEM64(x19 + 0x38) + 0x50) + 0x10))(MEM64(MEM64(MEM64(x19 + 0x38) + 0x50)), MEM64(MEM64(x19 + 0x38) + 0x50), x22, (x29 - 0x70), (x29 - 0x68), x5, x6, x7);
            if ((x28 + 1) != x27) {
                x28 = (x28 + 1);
                goto L_D04254;
            }
            x0 = t7;
            L_D04398:
            if (MEM64(x23 + 0x28) != MEM64(x23 + 0x28)) goto L_D043D0;
            return;
            L_D043CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_D043D0:
            __stack_chk_fail(x0);
        }

        public static void Shuffle<T>(IList<T> list, Random random) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: CollectionExtensions.Shuffle<int>
        // RVA: 0xD043D4 Offset: 0xD043D4
        public static void Shuffle<T>(IList<T> list, Random random)
        {
            if (MEM64(x2 + 0x38) != 0) {
                x19 = x2;
                x20 = random;
                x21 = list;
                x8 = MEM64(x2 + 0x38);
                goto L_D04408;
            }
            il2cpp_helper_0xAFFFA8(x2);
            x19 = x2;
            x8 = MEM64(x2 + 0x38);
            L_D04408:
            t1 = System.Linq.Enumerable.ToList<int>(list);
            if (list == 0) {
                x0 = t1;
                goto L_D0458C;
            }
            if ((MEM8(MEM64(MEM64(x19 + 0x38) + 0x20) + 0x132) & 1) != 0) {
                x0 = t1;
                x1 = MEM64(MEM64(x19 + 0x38) + 0x20);
                x22 = t1;
                goto L_D04438;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x19 + 0x38) + 0x20));
            x1 = x0;
            x22 = t1;
            L_D04438:
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_D04464;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_D0444C:
            if (MEM64(x10 - 0x8) == x1) goto L_D04474;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D0444C;
            }
            L_D04464:
            il2cpp_helper_0xB00148(list);
            goto L_D04480;
            L_D04474:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D04480:
            t2 = INDIRECT_CALL(MEM64(x0))(list, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 < 1) goto L_D04574;
            if (x22 == 0) {
                x0 = t2;
                goto L_D0458C;
            }
            if (random == 0) {
                x0 = t2;
                goto L_D0458C;
            }
            x23 = t2;
            x24 = 0;
            L_D044A4:
            t3 = INDIRECT_CALL(MEM64(MEM64(random) + 0x198))(random, 0, MEM32(x22 + 0x18), MEM64(MEM64(random) + 0x1A0), x4, x5, x6, x7);
            t4 = System.Collections.Generic.List<int>.get_Item(x22, t3);
            if ((MEM8(MEM64(MEM64(x19 + 0x38)) + 0x132) & 1) != 0) {
                x0 = t4;
                x1 = MEM64(MEM64(x19 + 0x38));
                x25 = t3;
                x26 = t4;
                goto L_D044F4;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x19 + 0x38)));
            x1 = x0;
            x25 = t3;
            x26 = t4;
            L_D044F4:
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_D04520;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_D04508:
            if (MEM64(x10 - 0x8) == x1) goto L_D04530;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D04508;
            }
            L_D04520:
            il2cpp_helper_0xB00148(list);
            goto L_D04540;
            L_D04530:
            x0 = ((x8 + (MEM32(x10) + 1)) + 0x138);
            L_D04540:
            t5 = INDIRECT_CALL(MEM64(x0))(list, x24, x26, MEM64(x0 + 0x8), x4, x5, x6, x7);
            System.Collections.Generic.List<int>.RemoveAt(x22, x25);
            if ((x24 + 1) != x23) {
                x24 = (x24 + 1);
                goto L_D044A4;
            }
            L_D04574:
            return;
            L_D0458C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: CollectionExtensions.Shuffle<__Il2CppFullySharedGenericType>
        // RVA: 0xD04590 Offset: 0xD04590
        public static void Shuffle<T>(IList<T> list, Random random)
        {
            local_b58 = MEM64(x24 + 0x28);
            if (MEM64(x2 + 0x38) != 0) {
                x1 = random;
                x19 = x2;
                x20 = random;
                x21 = list;
                x8 = MEM64(x2 + 0x38);
                goto L_D045DC;
            }
            il2cpp_helper_0xAFFFA8(x2);
            x19 = x2;
            x8 = MEM64(x2 + 0x38);
            L_D045DC:
            if ((MEM8(MEM64(x8 + 0x40) + 0x132) & 1) != 0) {
                x0 = MEM64(x8 + 0x40);
                goto L_D045EC;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x8 + 0x40));
            L_D045EC:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_D045FC;
            x8 = 8;
            goto L_D04604;
            L_D045FC:
            il2cpp_helper_0xB0EEE8(x0);
            x8 = (x0 - 0x10);
            L_D04604:
            local_b70 = list;
            t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(x19 + 0x38) + 0x8) + 0x10))(MEM64(MEM64(MEM64(x19 + 0x38) + 0x8)), MEM64(MEM64(x19 + 0x38) + 0x8), 0, (x29 - 0x70), (x29 - 0x68), x5, x6, x7);
            if (list == 0) {
                x0 = t1;
                goto L_D04864;
            }
            if ((MEM8(MEM64(MEM64(x19 + 0x38) + 0x20) + 0x132) & 1) != 0) {
                x0 = t1;
                x1 = MEM64(MEM64(x19 + 0x38) + 0x20);
                x22 = (sp - ((x8 + 15) & 0x1fffffff0));
                x23 = local_b68;
                goto L_D04660;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x19 + 0x38) + 0x20));
            x1 = x0;
            x22 = (sp - ((x8 + 15) & 0x1fffffff0));
            x23 = local_b68;
            L_D04660:
            local_b78 = x24;
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_D04690;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_D04678:
            if (MEM64(x10 - 0x8) == x1) goto L_D046A0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D04678;
            }
            L_D04690:
            il2cpp_helper_0xB00148(list);
            goto L_D046AC;
            L_D046A0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D046AC:
            t2 = INDIRECT_CALL(MEM64(MEM64(x0 + 0x8) + 0x10))(MEM64(MEM64(x0 + 0x8) + 0x8), MEM64(x0 + 0x8), list, 0, (x29 - 0x68), x5, x6, x7);
            if (local_b68 < 1) {
                x0 = t2;
                goto L_D04830;
            }
            if (x23 == 0) {
                x0 = t2;
                goto L_D04864;
            }
            x25 = (x29 - 0x70);
            x27 = 0;
            x28 = local_b68;
            L_D046DC:
            t3 = INDIRECT_CALL(MEM64(MEM64(MEM64(x19 + 0x38) + 0x30) + 0x10))(MEM64(MEM64(MEM64(x19 + 0x38) + 0x30)), MEM64(MEM64(x19 + 0x38) + 0x30), x23, 0, (x29 - 0x68), x5, x6, x7);
            if (random == 0) {
                x0 = t3;
                goto L_D04864;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(random) + 0x198))(random, 0, local_b68, MEM64(MEM64(random) + 0x1A0), x4, x5, x6, x7);
            local_b70 = t4;
            local_b68 = x25;
            local_b60 = x22;
            t5 = INDIRECT_CALL(MEM64(MEM64(MEM64(x19 + 0x38) + 0x38) + 0x10))(MEM64(MEM64(MEM64(x19 + 0x38) + 0x38)), MEM64(MEM64(x19 + 0x38) + 0x38), x23, (x29 - 0x68), x22, x5, x6, x7);
            if ((MEM8(MEM64(MEM64(x19 + 0x38)) + 0x132) & 1) != 0) {
                x24 = t4;
                x25 = MEM64(MEM64(x19 + 0x38));
                x8 = MEM64(x19 + 0x38);
                goto L_D04764;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x19 + 0x38)));
            x24 = t4;
            x25 = x0;
            x8 = MEM64(x19 + 0x38);
            L_D04764:
            if ((MEM8(MEM64(x8 + 0x40) + 0x132) & 1) != 0) {
                x0 = MEM64(x8 + 0x40);
                goto L_D04774;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x8 + 0x40));
            L_D04774:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) {
                x26 = x22;
                goto L_D04784;
            }
            x26 = MEM64(x22);
            L_D04784:
            local_b70 = x27;
            if (MEM16(MEM64(list) + 0x12A) == 0) goto L_D047B4;
            x10 = (MEM64(MEM64(list) + 0xB0) + 8);
            x8 = MEM64(list);
            x9 = MEM16(MEM64(list) + 0x12A);
            L_D0479C:
            if (MEM64(x10 - 0x8) == x25) goto L_D047C8;
            if (MEM64(x10 - 0x8) != x25) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D0479C;
            }
            L_D047B4:
            il2cpp_helper_0xB00148(list);
            goto L_D047D8;
            L_D047C8:
            x0 = ((x8 + (MEM32(x10) + 1)) + 0x138);
            L_D047D8:
            local_b68 = (x29 - 0x70);
            local_b60 = x26;
            t6 = INDIRECT_CALL(MEM64(MEM64(x0 + 0x8) + 0x10))(MEM64(MEM64(x0 + 0x8) + 0x8), MEM64(x0 + 0x8), list, (x29 - 0x68), x26, x5, x6, x7);
            local_b68 = x24;
            local_b70 = (x29 - 0x68);
            t7 = INDIRECT_CALL(MEM64(MEM64(MEM64(x19 + 0x38) + 0x50) + 0x10))(MEM64(MEM64(MEM64(x19 + 0x38) + 0x50)), MEM64(MEM64(x19 + 0x38) + 0x50), x23, (x29 - 0x70), (x29 - 0x68), x5, x6, x7);
            if ((x27 + 1) != x28) {
                x25 = (x29 - 0x70);
                x27 = (x27 + 1);
                goto L_D046DC;
            }
            x0 = t7;
            L_D04830:
            if (MEM64(x24 + 0x28) != MEM64(x24 + 0x28)) goto L_D04868;
            return;
            L_D04864:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_D04868:
            __stack_chk_fail(x0);
        }

        public static T GetRandomWeighted<T>(IList<T> arr, int count = -1) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: CollectionExtensions.GetRandomWeighted<object>
        // RVA: 0xD01420 Offset: 0xD01420
        public static T GetRandomWeighted<T>(IList<T> arr, int count = -1)
        {
            if (MEM64(x2 + 0x38) != 0) {
                x19 = count;
                x20 = arr;
                x8 = MEM64(x2 + 0x38);
                goto L_D01448;
            }
            il2cpp_helper_0xAFFFA8(x2);
            x8 = MEM64(x2 + 0x38);
            L_D01448:
            return Pixelfactor.Unity.Utils.CollectionExtensions.GetRandomWeightedIndex<object>(arr, count); // tail call
        }

        // GenericInstMethod: CollectionExtensions.GetRandomWeighted<__Il2CppFullySharedGenericType>
        // RVA: 0xD01460 Offset: 0xD01460
        public static T GetRandomWeighted<T>(IList<T> arr, int count = -1)
        {
            local_b48 = MEM64(x25 + 0x28);
            if (MEM64(x3 + 0x38) != 0) {
                x1 = count;
                x19 = x2;
                x20 = count;
                x21 = x3;
                x22 = arr;
                x8 = MEM64(x3 + 0x38);
                goto L_D014AC;
            }
            il2cpp_helper_0xAFFFA8(x3);
            x19 = x2;
            x21 = x3;
            x8 = MEM64(x3 + 0x38);
            L_D014AC:
            if ((MEM8(MEM64(x8 + 0x10) + 0x132) & 1) != 0) {
                x0 = MEM64(x8 + 0x10);
                goto L_D014BC;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x8 + 0x10));
            L_D014BC:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_D014CC;
            x23 = 8;
            goto L_D014D4;
            L_D014CC:
            il2cpp_helper_0xB0EEE8(x0);
            x23 = (x0 - 0x10);
            L_D014D4:
            local_b4c = count;
            local_b68 = arr;
            local_b60 = (x29 - 0x4c);
            local_b58 = (sp - ((x23 + 15) & 0x1fffffff0));
            t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(x21 + 0x38) + 0x8) + 0x10))(MEM64(MEM64(MEM64(x21 + 0x38) + 0x8)), MEM64(MEM64(x21 + 0x38) + 0x8), 0, (x29 - 0x68), (sp - ((x23 + 15) & 0x1fffffff0)), x5, x6, x7);
            memcpy(x19, (sp - ((x23 + 15) & 0x1fffffff0)), x23);
            if (MEM64(x25 + 0x28) != MEM64(x25 + 0x28)) goto L_D01554;
            return x0;
            L_D01554:
            __stack_chk_fail(x0);
        }

        // GenericInstMethod: CollectionExtensions.GetRandomWeighted<AbandonedShipsSeeder.NewDerilectShipItem>
        // RVA: 0xD01558 Offset: 0xD01558
        public static T GetRandomWeighted<T>(IList<T> arr, int count = -1)
        {
            if (MEM64(x2 + 0x38) != 0) {
                x19 = count;
                x20 = arr;
                x8 = MEM64(x2 + 0x38);
                goto L_D01580;
            }
            il2cpp_helper_0xAFFFA8(x2);
            x8 = MEM64(x2 + 0x38);
            L_D01580:
            return Pixelfactor.Unity.Utils.CollectionExtensions.GetRandomWeightedIndex<AbandonedShipsSeeder.NewDerilectShipItem>(arr, count); // tail call
        }

        public static T GetRandomWeightedIndex<T>(IList<T> arr, int count = -1) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: CollectionExtensions.GetRandomWeightedIndex<object>
        // RVA: 0xD01734 Offset: 0xD01734
        public static T GetRandomWeightedIndex<T>(IList<T> arr, int count = -1)
        {
            if (MEM64(x2 + 0x38) != 0) {
                x0 = arr;
                x1 = count;
                x19 = arr;
                x20 = x2;
                x21 = count;
                goto L_D01770;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.Unity.Utils.IWeighted));
            if (MEM64(x2 + 0x38) == 0) {
                x20 = x2;
                goto L_D0177C;
            }
            x20 = x2;
            L_D01770:
            if (((count >> 31) & 1) != 0) goto L_D01788;
            L_D01774:
            if (arr != 0) goto L_D01804;
            goto L_D01868;
            L_D0177C:
            il2cpp_helper_0xAFFFA8(x20);
            if (((count >> 31) & 1) == 0) goto L_D01774;
            L_D01788:
            if (arr == 0) goto L_D01C08;
            if ((MEM8(MEM64(MEM64(x20 + 0x38) + 0x8) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x20 + 0x38) + 0x8);
                goto L_D017A8;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38) + 0x8));
            x1 = x0;
            L_D017A8:
            if (MEM16(MEM64(arr) + 0x12A) == 0) goto L_D017D4;
            x10 = (MEM64(MEM64(arr) + 0xB0) + 8);
            x8 = MEM64(arr);
            x9 = MEM16(MEM64(arr) + 0x12A);
            L_D017BC:
            if (MEM64(x10 - 0x8) == x1) goto L_D017E4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D017BC;
            }
            L_D017D4:
            il2cpp_helper_0xB00148(arr);
            goto L_D017F0;
            L_D017E4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D017F0:
            t1 = INDIRECT_CALL(MEM64(x0))(arr, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (arr == 0) goto L_D01868;
            x0 = t1;
            x21 = t1;
            L_D01804:
            if (MEM64(x10 - 0x8) < x1) goto L_D01868;
            if (MEM64(x10 - 0x8) != x1) {
                x24 = (x21 - 1);
                goto L_D01884;
            }
            if ((MEM8(MEM64(MEM64(x20 + 0x38)) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x20 + 0x38));
                goto L_D0182C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38)));
            x1 = x0;
            L_D0182C:
            if (MEM16(MEM64(arr) + 0x12A) == 0) goto L_D01858;
            x10 = (MEM64(MEM64(arr) + 0xB0) + 8);
            x8 = MEM64(arr);
            x9 = MEM16(MEM64(arr) + 0x12A);
            L_D01840:
            if (MEM64(x10 - 0x8) == x1) goto L_D01BBC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D01840;
            }
            L_D01858:
            il2cpp_helper_0xB00148(arr);
            goto L_D01BC8;
            L_D01868:
            return 0;
            L_D01884:
            f8 = 0;
            x22 = 0;
            x25 = &slot(typeof(Pixelfactor.Unity.Utils.IWeighted));
            L_D01894:
            if ((MEM8(MEM64(MEM64(x20 + 0x38)) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x20 + 0x38));
                goto L_D018B0;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38)));
            x1 = x0;
            L_D018B0:
            if (MEM16(MEM64(arr) + 0x12A) == 0) goto L_D018DC;
            x10 = (MEM64(MEM64(arr) + 0xB0) + 8);
            x8 = MEM64(arr);
            x9 = MEM16(MEM64(arr) + 0x12A);
            L_D018C4:
            if (MEM64(x10 - 0x8) == x1) goto L_D018EC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D018C4;
            }
            L_D018DC:
            il2cpp_helper_0xB00148(arr);
            goto L_D018F8;
            L_D018EC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D018F8:
            t2 = INDIRECT_CALL(MEM64(x0))(arr, x22, MEM64(x0 + 0x8), x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                goto L_D01C08;
            }
            if (MEM16(MEM64(t2) + 0x12A) == 0) {
                x1 = MEM64(x25);
                x23 = t2;
                goto L_D01940;
            }
            x0 = t2;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(t2) + 0xB0) + 8);
            x23 = t2;
            x8 = MEM64(t2);
            x9 = MEM16(MEM64(t2) + 0x12A);
            L_D01928:
            if (MEM64(x10 - 0x8) == x1) goto L_D01950;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D01928;
            }
            L_D01940:
            il2cpp_helper_0xB00148(x23);
            goto L_D0195C;
            L_D01950:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D0195C:
            t3 = INDIRECT_CALL(MEM64(x0))(x23, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((x22 + 1) != x21) {
                f8 = (f8 + f0);
                x0 = t3;
                x22 = (x22 + 1);
                goto L_D01894;
            }
            t4 = UnityEngine.Random.get_value();
            if (x24 < 1) goto L_D01B60;
            f8 = ((f8 + f0) * t4);
            f9 = 0;
            x21 = 0;
            L_D01994:
            if ((MEM8(MEM64(MEM64(x20 + 0x38)) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x20 + 0x38));
                goto L_D019B0;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38)));
            x1 = x0;
            L_D019B0:
            if (MEM16(MEM64(arr) + 0x12A) == 0) goto L_D019DC;
            x10 = (MEM64(MEM64(arr) + 0xB0) + 8);
            x8 = MEM64(arr);
            x9 = MEM16(MEM64(arr) + 0x12A);
            L_D019C4:
            if (MEM64(x10 - 0x8) == x1) goto L_D019EC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D019C4;
            }
            L_D019DC:
            il2cpp_helper_0xB00148(arr);
            goto L_D019F8;
            L_D019EC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D019F8:
            t5 = INDIRECT_CALL(MEM64(x0))(arr, x21, MEM64(x0 + 0x8), x3, x4, x5, x6, x7);
            if (t5 == 0) {
                x0 = t5;
                goto L_D01C08;
            }
            if (MEM16(MEM64(t5) + 0x12A) == 0) {
                x1 = MEM64(x25);
                x22 = t5;
                goto L_D01A40;
            }
            x0 = t5;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(t5) + 0xB0) + 8);
            x22 = t5;
            x8 = MEM64(t5);
            x9 = MEM16(MEM64(t5) + 0x12A);
            L_D01A28:
            if (MEM64(x10 - 0x8) == x1) goto L_D01A50;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D01A28;
            }
            L_D01A40:
            il2cpp_helper_0xB00148(x22);
            goto L_D01A5C;
            L_D01A50:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D01A5C:
            t6 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (f8 <= (f9 + f0)) {
                x0 = t6;
                goto L_D01B64;
            }
            if ((MEM8(MEM64(MEM64(x20 + 0x38)) + 0x132) & 1) != 0) {
                x0 = t6;
                x1 = MEM64(MEM64(x20 + 0x38));
                goto L_D01A90;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38)));
            x1 = x0;
            L_D01A90:
            if (MEM16(MEM64(arr) + 0x12A) == 0) goto L_D01ABC;
            x10 = (MEM64(MEM64(arr) + 0xB0) + 8);
            x8 = MEM64(arr);
            x9 = MEM16(MEM64(arr) + 0x12A);
            L_D01AA4:
            if (MEM64(x10 - 0x8) == x1) goto L_D01ACC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D01AA4;
            }
            L_D01ABC:
            il2cpp_helper_0xB00148(arr);
            goto L_D01AD8;
            L_D01ACC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D01AD8:
            t7 = INDIRECT_CALL(MEM64(x0))(arr, x21, MEM64(x0 + 0x8), x3, x4, x5, x6, x7);
            if (t7 == 0) {
                x0 = t7;
                goto L_D01C08;
            }
            if (MEM16(MEM64(t7) + 0x12A) == 0) {
                x1 = MEM64(x25);
                x22 = t7;
                goto L_D01B20;
            }
            x0 = t7;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(t7) + 0xB0) + 8);
            x22 = t7;
            x8 = MEM64(t7);
            x9 = MEM16(MEM64(t7) + 0x12A);
            L_D01B08:
            if (MEM64(x10 - 0x8) == x1) goto L_D01B30;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D01B08;
            }
            L_D01B20:
            il2cpp_helper_0xB00148(x22);
            goto L_D01B3C;
            L_D01B30:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D01B3C:
            t8 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((x21 + 1) != x24) {
                f9 = (f9 + f0);
                x0 = t8;
                x21 = (x21 + 1);
                goto L_D01994;
            }
            x0 = t8;
            x21 = x24;
            goto L_D01B64;
            L_D01B60:
            x21 = 0;
            L_D01B64:
            if ((MEM8(MEM64(MEM64(x20 + 0x38)) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x20 + 0x38));
                goto L_D01B80;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38)));
            x1 = x0;
            L_D01B80:
            if (MEM16(MEM64(arr) + 0x12A) == 0) goto L_D01BAC;
            x10 = (MEM64(MEM64(arr) + 0xB0) + 8);
            x8 = MEM64(arr);
            x9 = MEM16(MEM64(arr) + 0x12A);
            L_D01B94:
            if (MEM64(x10 - 0x8) == x1) goto L_D01BD8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D01B94;
            }
            L_D01BAC:
            il2cpp_helper_0xB00148(arr);
            goto L_D01BE4;
            L_D01BBC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D01BC8:
            goto L_D01BF0;
            L_D01BD8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D01BE4:
            L_D01BF0:
            goto MEM64(x0); // indirect jump / switch
            L_D01C08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: CollectionExtensions.GetRandomWeightedIndex<__Il2CppFullySharedGenericType>
        // RVA: 0xD01C0C Offset: 0xD01C0C
        public static T GetRandomWeightedIndex<T>(IList<T> arr, int count = -1)
        {
            local_b68 = MEM64(x24 + 0x28);
            if (MEM64(x3 + 0x38) != 0) {
                x1 = count;
                x20 = arr;
                x21 = x3;
                x22 = x2;
                x27 = count;
                x8 = MEM64(x3 + 0x38);
                goto L_D01C60;
            }
            il2cpp_helper_0xAFFFA8(x3);
            x21 = x3;
            x22 = x2;
            x8 = MEM64(x3 + 0x38);
            L_D01C60:
            if ((MEM8(MEM64(x8 + 0x20) + 0x132) & 1) != 0) {
                x0 = MEM64(x8 + 0x20);
                goto L_D01C70;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x8 + 0x20));
            L_D01C70:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_D01C80;
            x19 = 8;
            goto L_D01C88;
            L_D01C80:
            il2cpp_helper_0xB0EEE8(x0);
            x19 = (x0 - 0x10);
            L_D01C88:
            if ((MEM8(MEM64(MEM64(x21 + 0x38) + 0x20) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x21 + 0x38) + 0x20);
                goto L_D01C9C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x21 + 0x38) + 0x20));
            L_D01C9C:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_D01CAC;
            x0 = 0x18;
            goto L_D01CB0;
            L_D01CAC:
            il2cpp_helper_0xB0EEE8(x0);
            L_D01CB0:
            if ((MEM8(MEM64(MEM64(x21 + 0x38) + 0x20) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x21 + 0x38) + 0x20);
                x28 = (sp - ((x0 + 15) & 0x1fffffff0));
                goto L_D01CDC;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x21 + 0x38) + 0x20));
            x28 = (sp - ((x0 + 15) & 0x1fffffff0));
            L_D01CDC:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_D01CEC;
            x0 = 0x18;
            goto L_D01CF0;
            L_D01CEC:
            il2cpp_helper_0xB0EEE8(x0);
            L_D01CF0:
            local_b98 = (sp - ((x0 + 15) & 0x1fffffff0));
            if ((MEM8(MEM64(MEM64(x21 + 0x38) + 0x20) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x21 + 0x38) + 0x20);
                goto L_D01D20;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x21 + 0x38) + 0x20));
            L_D01D20:
            local_b90 = x22;
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_D01D34;
            x0 = 0x18;
            goto L_D01D38;
            L_D01D34:
            il2cpp_helper_0xB0EEE8(x0);
            L_D01D38:
            memset((sp - ((x19 + 15) & 0x1fffffff0)), 0, x19);
            if (((count >> 31) & 1) != 0) {
                x22 = x19;
                x23 = (sp - ((x19 + 15) & 0x1fffffff0));
                x25 = (sp - ((x0 + 15) & 0x1fffffff0));
                x26 = (sp - ((x19 + 15) & 0x1fffffff0));
                goto L_D01D90;
            }
            if (arr != 0) {
                x22 = x19;
                x23 = (sp - ((x19 + 15) & 0x1fffffff0));
                x25 = (sp - ((x0 + 15) & 0x1fffffff0));
                x26 = (sp - ((x19 + 15) & 0x1fffffff0));
                goto L_D01E18;
            }
            x22 = x19;
            x23 = (sp - ((x19 + 15) & 0x1fffffff0));
            x26 = (sp - ((x19 + 15) & 0x1fffffff0));
            goto L_D01E7C;
            L_D01D90:
            if (arr == 0) goto L_D02248;
            if ((MEM8(MEM64(MEM64(x21 + 0x38) + 0x8) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x21 + 0x38) + 0x8);
                goto L_D01DB0;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x21 + 0x38) + 0x8));
            x1 = x0;
            L_D01DB0:
            if (MEM16(MEM64(arr) + 0x12A) == 0) goto L_D01DDC;
            x10 = (MEM64(MEM64(arr) + 0xB0) + 8);
            x8 = MEM64(arr);
            x9 = MEM16(MEM64(arr) + 0x12A);
            L_D01DC4:
            if (MEM64(x10 - 0x8) == x1) goto L_D01DEC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D01DC4;
            }
            L_D01DDC:
            il2cpp_helper_0xB00148(arr);
            goto L_D01DF8;
            L_D01DEC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D01DF8:
            t1 = INDIRECT_CALL(MEM64(MEM64(x0 + 0x8) + 0x10))(MEM64(MEM64(x0 + 0x8) + 0x8), MEM64(x0 + 0x8), arr, 0, (x29 - 0x80), x5, x6, x7);
            if (arr == 0) goto L_D01E7C;
            x0 = t1;
            x27 = local_b80;
            L_D01E18:
            local_b84 = (x27 - 1);
            if (MEM64(x10 - 0x8) < x1) goto L_D01E7C;
            if (MEM64(x10 - 0x8) != x1) goto L_D01EA4;
            if ((MEM8(MEM64(MEM64(x21 + 0x38)) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x21 + 0x38));
                goto L_D01E44;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x21 + 0x38)));
            x1 = x0;
            L_D01E44:
            local_b6c = 0;
            if (MEM16(MEM64(arr) + 0x12A) == 0) {
                x19 = x22;
                goto L_D021C4;
            }
            x10 = (MEM64(MEM64(arr) + 0xB0) + 8);
            x19 = x22;
            x8 = MEM64(arr);
            x9 = MEM16(MEM64(arr) + 0x12A);
            L_D01E60:
            if (MEM64(x10 - 0x8) == x1) goto L_D021D4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D01E60;
            }
            goto L_D021C4;
            L_D01E7C:
            memset(x26, 0, x22);
            memcpy(x23, x26, x22);
            x19 = x22;
            goto L_D02200;
            L_D01EA4:
            local_ba0 = x24;
            f8 = 0;
            x19 = (x29 - 0x6c);
            x24 = 0;
            L_D01EB4:
            if ((MEM8(MEM64(MEM64(x21 + 0x38)) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x21 + 0x38));
                goto L_D01ED0;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x21 + 0x38)));
            x1 = x0;
            L_D01ED0:
            local_b6c = x24;
            if (MEM16(MEM64(arr) + 0x12A) == 0) goto L_D01F00;
            x10 = (MEM64(MEM64(arr) + 0xB0) + 8);
            x8 = MEM64(arr);
            x9 = MEM16(MEM64(arr) + 0x12A);
            L_D01EE8:
            if (MEM64(x10 - 0x8) == x1) goto L_D01F10;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D01EE8;
            }
            L_D01F00:
            il2cpp_helper_0xB00148(arr);
            goto L_D01F1C;
            L_D01F10:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D01F1C:
            local_b80 = x19;
            local_b78 = x23;
            t2 = INDIRECT_CALL(MEM64(MEM64(x0 + 0x8) + 0x10))(MEM64(MEM64(x0 + 0x8) + 0x8), MEM64(x0 + 0x8), arr, (x29 - 0x80), x23, x5, x6, x7);
            memcpy(x26, x23, x22);
            if ((MEM8(MEM64(MEM64(x21 + 0x38) + 0x20) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x21 + 0x38) + 0x20);
                x8 = MEM64(x21 + 0x38);
                goto L_D01F60;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x21 + 0x38) + 0x20));
            x8 = MEM64(x21 + 0x38);
            L_D01F60:
            il2cpp_helper_0xB0F3D4(x0);
            if ((x24 + 1) != x27) {
                f8 = (f8 + x19);
                x24 = (x24 + 1);
                goto L_D01EB4;
            }
            t3 = UnityEngine.Random.get_value();
            if ((x27 - 1) < 1) goto L_D0216C;
            f8 = ((f8 + x19) * t3);
            f9 = 0;
            x19 = (sp - ((x0 + 15) & 0x1fffffff0));
            x27 = 0;
            x28 = (x29 - 0x6c);
            L_D01FB4:
            if ((MEM8(MEM64(MEM64(x21 + 0x38)) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x21 + 0x38));
                goto L_D01FD0;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x21 + 0x38)));
            x1 = x0;
            L_D01FD0:
            local_b6c = x27;
            if (MEM16(MEM64(arr) + 0x12A) == 0) goto L_D02000;
            x10 = (MEM64(MEM64(arr) + 0xB0) + 8);
            x8 = MEM64(arr);
            x9 = MEM16(MEM64(arr) + 0x12A);
            L_D01FE8:
            if (MEM64(x10 - 0x8) == x1) goto L_D02010;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D01FE8;
            }
            L_D02000:
            il2cpp_helper_0xB00148(arr);
            goto L_D0201C;
            L_D02010:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D0201C:
            local_b80 = x28;
            local_b78 = x23;
            t4 = INDIRECT_CALL(MEM64(MEM64(x0 + 0x8) + 0x10))(MEM64(MEM64(x0 + 0x8) + 0x8), MEM64(x0 + 0x8), arr, (x29 - 0x80), x23, x5, x6, x7);
            memcpy(x26, x23, x22);
            if ((MEM8(MEM64(MEM64(x21 + 0x38) + 0x20) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x21 + 0x38) + 0x20);
                x8 = MEM64(x21 + 0x38);
                goto L_D02060;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x21 + 0x38) + 0x20));
            x8 = MEM64(x21 + 0x38);
            L_D02060:
            il2cpp_helper_0xB0F3D4(x0);
            if (f8 <= (f9 + x28)) goto L_D02174;
            if ((MEM8(MEM64(MEM64(x21 + 0x38)) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x21 + 0x38));
                goto L_D020A4;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x21 + 0x38)));
            x1 = x0;
            L_D020A4:
            local_b6c = x27;
            if (MEM16(MEM64(arr) + 0x12A) == 0) goto L_D020D4;
            x10 = (MEM64(MEM64(arr) + 0xB0) + 8);
            x8 = MEM64(arr);
            x9 = MEM16(MEM64(arr) + 0x12A);
            L_D020BC:
            if (MEM64(x10 - 0x8) == x1) goto L_D020E4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D020BC;
            }
            L_D020D4:
            il2cpp_helper_0xB00148(arr);
            goto L_D020F0;
            L_D020E4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D020F0:
            local_b80 = x28;
            local_b78 = x23;
            t5 = INDIRECT_CALL(MEM64(MEM64(x0 + 0x8) + 0x10))(MEM64(MEM64(x0 + 0x8) + 0x8), MEM64(x0 + 0x8), arr, (x29 - 0x80), x23, x5, x6, x7);
            memcpy(x26, x23, x22);
            if ((MEM8(MEM64(MEM64(x21 + 0x38) + 0x20) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x21 + 0x38) + 0x20);
                x8 = MEM64(x21 + 0x38);
                goto L_D02134;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x21 + 0x38) + 0x20));
            x8 = MEM64(x21 + 0x38);
            L_D02134:
            il2cpp_helper_0xB0F3D4(x0);
            if ((x27 + 1) != (x27 - 1)) {
                f9 = (f9 + x28);
                x27 = (x27 + 1);
                goto L_D01FB4;
            }
            x27 = (x27 - 1);
            goto L_D02174;
            L_D0216C:
            x27 = 0;
            L_D02174:
            if ((MEM8(MEM64(MEM64(x21 + 0x38)) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x21 + 0x38));
                x19 = x22;
                goto L_D02194;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x21 + 0x38)));
            x1 = x0;
            x19 = x22;
            L_D02194:
            local_b6c = x27;
            if (MEM16(MEM64(arr) + 0x12A) == 0) goto L_D021C4;
            x10 = (MEM64(MEM64(arr) + 0xB0) + 8);
            x8 = MEM64(arr);
            x9 = MEM16(MEM64(arr) + 0x12A);
            L_D021AC:
            if (MEM64(x10 - 0x8) == x1) goto L_D021D4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D021AC;
            }
            L_D021C4:
            il2cpp_helper_0xB00148(arr);
            goto L_D021E0;
            L_D021D4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            x8 = (x8 + MEM64(x10));
            L_D021E0:
            local_b80 = (x29 - 0x6c);
            local_b78 = x23;
            t6 = INDIRECT_CALL(MEM64(MEM64(x0 + 0x8) + 0x10))(MEM64(MEM64(x0 + 0x8) + 0x8), MEM64(x0 + 0x8), arr, (x29 - 0x80), x23, x5, x6, x7);
            L_D02200:
            memcpy(x19, x23, x22);
            if (MEM64(x24 + 0x28) != MEM64(x24 + 0x28)) goto L_D02244;
            return x0;
            L_D02244:
            t7 = __stack_chk_fail(x0);
            x0 = t7;
            L_D02248:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: CollectionExtensions.GetRandomWeightedIndex<AbandonedShipsSeeder.NewDerilectShipItem>
        // RVA: 0xD0224C Offset: 0xD0224C
        public static T GetRandomWeightedIndex<T>(IList<T> arr, int count = -1)
        {
            if (MEM64(x2 + 0x38) == 0) {
                x1 = count;
                x19 = arr;
                x20 = x2;
                x21 = count;
                goto L_D022D0;
            }
            if (((count >> 31) & 1) == 0) {
                x20 = x2;
                goto L_D022FC;
            }
            x0 = arr;
            x20 = x2;
            L_D02274:
            if (arr == 0) goto L_D025DC;
            if ((MEM8(MEM64(MEM64(x20 + 0x38) + 0x8) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x20 + 0x38) + 0x8);
                goto L_D02294;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38) + 0x8));
            x1 = x0;
            L_D02294:
            if (MEM16(MEM64(arr) + 0x12A) == 0) goto L_D022C0;
            x10 = (MEM64(MEM64(arr) + 0xB0) + 8);
            x8 = MEM64(arr);
            x9 = MEM16(MEM64(arr) + 0x12A);
            L_D022A8:
            if (MEM64(x10 - 0x8) == x1) goto L_D022E0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D022A8;
            }
            L_D022C0:
            il2cpp_helper_0xB00148(arr);
            goto L_D022EC;
            L_D022D0:
            il2cpp_helper_0xAFFFA8(x20);
            if (((count >> 31) & 1) == 0) goto L_D022FC;
            goto L_D02274;
            L_D022E0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D022EC:
            t1 = INDIRECT_CALL(MEM64(x0))(arr, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x21 = t1;
            L_D022FC:
            if (arr == 0) {
                x0 = 0;
                goto L_D0236C;
            }
            if (MEM64(x10 - 0x8) < x1) {
                x0 = 0;
                goto L_D025C8;
            }
            if (MEM64(x10 - 0x8) != x1) {
                x0 = 0;
                x23 = (x21 - 1);
                goto L_D02374;
            }
            if ((MEM8(MEM64(MEM64(x20 + 0x38)) + 0x132) & 1) != 0) {
                x0 = 0;
                x1 = MEM64(MEM64(x20 + 0x38));
                goto L_D02330;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38)));
            x1 = x0;
            L_D02330:
            if (MEM16(MEM64(arr) + 0x12A) == 0) goto L_D0235C;
            x10 = (MEM64(MEM64(arr) + 0xB0) + 8);
            x8 = MEM64(arr);
            x9 = MEM16(MEM64(arr) + 0x12A);
            L_D02344:
            if (MEM64(x10 - 0x8) == x1) goto L_D02590;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D02344;
            }
            L_D0235C:
            il2cpp_helper_0xB00148(arr);
            goto L_D0259C;
            L_D0236C:
            goto L_D025C8;
            L_D02374:
            f8 = 0;
            x22 = 0;
            L_D0237C:
            if ((MEM8(MEM64(MEM64(x20 + 0x38)) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x20 + 0x38));
                goto L_D02398;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38)));
            x1 = x0;
            L_D02398:
            if (MEM16(MEM64(arr) + 0x12A) == 0) goto L_D023C4;
            x10 = (MEM64(MEM64(arr) + 0xB0) + 8);
            x8 = MEM64(arr);
            x9 = MEM16(MEM64(arr) + 0x12A);
            L_D023AC:
            if (MEM64(x10 - 0x8) == x1) goto L_D023D4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D023AC;
            }
            L_D023C4:
            il2cpp_helper_0xB00148(arr);
            goto L_D023E0;
            L_D023D4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D023E0:
            t2 = INDIRECT_CALL(MEM64(x0))(arr, x22, MEM64(x0 + 0x8), x3, x4, x5, x6, x7);
            if ((x22 + 1) != x21) {
                f8 = (f8 + x1);
                x0 = t2;
                x22 = (x22 + 1);
                goto L_D0237C;
            }
            t3 = UnityEngine.Random.get_value();
            if (x23 < 1) goto L_D02534;
            f8 = ((f8 + x1) * t3);
            f9 = 0;
            x21 = 0;
            L_D02420:
            if ((MEM8(MEM64(MEM64(x20 + 0x38)) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x20 + 0x38));
                goto L_D0243C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38)));
            x1 = x0;
            L_D0243C:
            if (MEM16(MEM64(arr) + 0x12A) == 0) goto L_D02468;
            x10 = (MEM64(MEM64(arr) + 0xB0) + 8);
            x8 = MEM64(arr);
            x9 = MEM16(MEM64(arr) + 0x12A);
            L_D02450:
            if (MEM64(x10 - 0x8) == x1) goto L_D02478;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D02450;
            }
            L_D02468:
            il2cpp_helper_0xB00148(arr);
            goto L_D02484;
            L_D02478:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D02484:
            t4 = INDIRECT_CALL(MEM64(x0))(arr, x21, MEM64(x0 + 0x8), x3, x4, x5, x6, x7);
            if (f8 <= (f9 + x1)) {
                x0 = t4;
                goto L_D02538;
            }
            if ((MEM8(MEM64(MEM64(x20 + 0x38)) + 0x132) & 1) != 0) {
                x0 = t4;
                x1 = MEM64(MEM64(x20 + 0x38));
                goto L_D024C0;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38)));
            x1 = x0;
            L_D024C0:
            if (MEM16(MEM64(arr) + 0x12A) == 0) goto L_D024EC;
            x10 = (MEM64(MEM64(arr) + 0xB0) + 8);
            x8 = MEM64(arr);
            x9 = MEM16(MEM64(arr) + 0x12A);
            L_D024D4:
            if (MEM64(x10 - 0x8) == x1) goto L_D024FC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D024D4;
            }
            L_D024EC:
            il2cpp_helper_0xB00148(arr);
            goto L_D02508;
            L_D024FC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D02508:
            t5 = INDIRECT_CALL(MEM64(x0))(arr, x21, MEM64(x0 + 0x8), x3, x4, x5, x6, x7);
            if ((x21 + 1) != x23) {
                f9 = (f9 + x1);
                x0 = t5;
                x21 = (x21 + 1);
                goto L_D02420;
            }
            x0 = t5;
            x21 = x23;
            goto L_D02538;
            L_D02534:
            x21 = 0;
            L_D02538:
            if ((MEM8(MEM64(MEM64(x20 + 0x38)) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x20 + 0x38));
                goto L_D02554;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38)));
            x1 = x0;
            L_D02554:
            if (MEM16(MEM64(arr) + 0x12A) == 0) goto L_D02580;
            x10 = (MEM64(MEM64(arr) + 0xB0) + 8);
            x8 = MEM64(arr);
            x9 = MEM16(MEM64(arr) + 0x12A);
            L_D02568:
            if (MEM64(x10 - 0x8) == x1) goto L_D025AC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D02568;
            }
            L_D02580:
            il2cpp_helper_0xB00148(arr);
            goto L_D025B8;
            L_D02590:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D0259C:
            x0 = arr;
            x1 = 0;
            x2 = MEM64(x0 + 0x8);
            x8 = MEM64(x0);
            goto L_D025C4;
            L_D025AC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D025B8:
            x0 = arr;
            x1 = x21;
            x2 = MEM64(x0 + 0x8);
            x8 = MEM64(x0);
            L_D025C4:
            t6 = INDIRECT_CALL(x8)(arr, x1, x2, x3, x4, x5, x6, x7);
            x0 = t6;
            L_D025C8:
            return x0;
            L_D025DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public static T GetRandomWeighted<T>(IList<T> arr, Random random, int count = -1) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: CollectionExtensions.GetRandomWeighted<object>
        // RVA: 0xD01598 Offset: 0xD01598
        public static T GetRandomWeighted<T>(IList<T> arr, Random random, int count = -1)
        {
            if (MEM64(x3 + 0x38) != 0) {
                x19 = count;
                x20 = random;
                x21 = arr;
                x8 = MEM64(x3 + 0x38);
                goto L_D015C8;
            }
            il2cpp_helper_0xAFFFA8(x3);
            x8 = MEM64(x3 + 0x38);
            L_D015C8:
            return Pixelfactor.Unity.Utils.CollectionExtensions.GetRandomWeightedIndex<object>(arr, random, count); // tail call
        }

        // GenericInstMethod: CollectionExtensions.GetRandomWeighted<__Il2CppFullySharedGenericType>
        // RVA: 0xD015E8 Offset: 0xD015E8
        public static T GetRandomWeighted<T>(IList<T> arr, Random random, int count = -1)
        {
            local_b48 = MEM64(x26 + 0x28);
            if (MEM64(x4 + 0x38) != 0) {
                x1 = random;
                x19 = x3;
                x2 = count;
                x20 = count;
                x21 = random;
                x22 = x4;
                x23 = arr;
                x8 = MEM64(x4 + 0x38);
                goto L_D01638;
            }
            il2cpp_helper_0xAFFFA8(x4);
            x19 = x3;
            x22 = x4;
            x8 = MEM64(x4 + 0x38);
            L_D01638:
            if ((MEM8(MEM64(x8 + 0x10) + 0x132) & 1) != 0) {
                x0 = MEM64(x8 + 0x10);
                goto L_D01648;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x8 + 0x10));
            L_D01648:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_D01658;
            x24 = 8;
            goto L_D01660;
            L_D01658:
            il2cpp_helper_0xB0EEE8(x0);
            x24 = (x0 - 0x10);
            L_D01660:
            local_b4c = count;
            local_b70 = arr;
            local_b68 = random;
            local_b60 = (x29 - 0x4c);
            local_b58 = (sp - ((x24 + 15) & 0x1fffffff0));
            t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(x22 + 0x38) + 0x8) + 0x10))(MEM64(MEM64(MEM64(x22 + 0x38) + 0x8)), MEM64(MEM64(x22 + 0x38) + 0x8), 0, (x29 - 0x70), (sp - ((x24 + 15) & 0x1fffffff0)), x5, x6, x7);
            memcpy(x19, (sp - ((x24 + 15) & 0x1fffffff0)), x24);
            if (MEM64(x26 + 0x28) != MEM64(x26 + 0x28)) goto L_D016E0;
            return x0;
            L_D016E0:
            __stack_chk_fail(x0);
        }

        // GenericInstMethod: CollectionExtensions.GetRandomWeighted<WorldBlueprintSectorGenerator.WeightedNode>
        // RVA: 0xD016E4 Offset: 0xD016E4
        public static T GetRandomWeighted<T>(IList<T> arr, Random random, int count = -1)
        {
            if (MEM64(x3 + 0x38) != 0) {
                x19 = count;
                x20 = random;
                x21 = arr;
                x8 = MEM64(x3 + 0x38);
                goto L_D01714;
            }
            il2cpp_helper_0xAFFFA8(x3);
            x8 = MEM64(x3 + 0x38);
            L_D01714:
            return Pixelfactor.Unity.Utils.CollectionExtensions.GetRandomWeightedIndex<WorldBlueprintSectorGenerator.WeightedNode>(arr, random, count); // tail call
        }

        public static T GetRandomWeightedIndex<T>(IList<T> arr, Random random, int count = -1) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: CollectionExtensions.GetRandomWeightedIndex<object>
        // RVA: 0xD025E0 Offset: 0xD025E0
        public static T GetRandomWeightedIndex<T>(IList<T> arr, Random random, int count = -1)
        {
            if (MEM64(x3 + 0x38) != 0) {
                x0 = arr;
                x1 = random;
                x19 = arr;
                x2 = count;
                x20 = x3;
                x21 = random;
                x22 = count;
                goto L_D02624;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.Unity.Utils.IWeighted));
            if (MEM64(x3 + 0x38) == 0) {
                x20 = x3;
                goto L_D02630;
            }
            x20 = x3;
            L_D02624:
            if (((count >> 31) & 1) != 0) goto L_D0263C;
            L_D02628:
            if (arr != 0) goto L_D026B8;
            goto L_D0271C;
            L_D02630:
            il2cpp_helper_0xAFFFA8(x20);
            if (((count >> 31) & 1) == 0) goto L_D02628;
            L_D0263C:
            if (arr == 0) goto L_D02AD4;
            if ((MEM8(MEM64(MEM64(x20 + 0x38) + 0x8) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x20 + 0x38) + 0x8);
                goto L_D0265C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38) + 0x8));
            x1 = x0;
            L_D0265C:
            if (MEM16(MEM64(arr) + 0x12A) == 0) goto L_D02688;
            x10 = (MEM64(MEM64(arr) + 0xB0) + 8);
            x8 = MEM64(arr);
            x9 = MEM16(MEM64(arr) + 0x12A);
            L_D02670:
            if (MEM64(x10 - 0x8) == x1) goto L_D02698;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D02670;
            }
            L_D02688:
            il2cpp_helper_0xB00148(arr);
            goto L_D026A4;
            L_D02698:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D026A4:
            t1 = INDIRECT_CALL(MEM64(x0))(arr, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (arr == 0) goto L_D0271C;
            x0 = t1;
            x22 = t1;
            L_D026B8:
            if (MEM64(x10 - 0x8) < x1) goto L_D0271C;
            if (MEM64(x10 - 0x8) != x1) {
                x25 = (x22 - 1);
                goto L_D0273C;
            }
            if ((MEM8(MEM64(MEM64(x20 + 0x38)) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x20 + 0x38));
                goto L_D026E0;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38)));
            x1 = x0;
            L_D026E0:
            if (MEM16(MEM64(arr) + 0x12A) == 0) goto L_D0270C;
            x10 = (MEM64(MEM64(arr) + 0xB0) + 8);
            x8 = MEM64(arr);
            x9 = MEM16(MEM64(arr) + 0x12A);
            L_D026F4:
            if (MEM64(x10 - 0x8) == x1) goto L_D02A84;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D026F4;
            }
            L_D0270C:
            il2cpp_helper_0xB00148(arr);
            goto L_D02A90;
            L_D0271C:
            return 0;
            L_D0273C:
            f8 = 0;
            x23 = 0;
            x26 = &slot(typeof(Pixelfactor.Unity.Utils.IWeighted));
            L_D0274C:
            if ((MEM8(MEM64(MEM64(x20 + 0x38)) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x20 + 0x38));
                goto L_D02768;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38)));
            x1 = x0;
            L_D02768:
            if (MEM16(MEM64(arr) + 0x12A) == 0) goto L_D02794;
            x10 = (MEM64(MEM64(arr) + 0xB0) + 8);
            x8 = MEM64(arr);
            x9 = MEM16(MEM64(arr) + 0x12A);
            L_D0277C:
            if (MEM64(x10 - 0x8) == x1) goto L_D027A4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D0277C;
            }
            L_D02794:
            il2cpp_helper_0xB00148(arr);
            goto L_D027B0;
            L_D027A4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D027B0:
            t2 = INDIRECT_CALL(MEM64(x0))(arr, x23, MEM64(x0 + 0x8), x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                goto L_D02AD4;
            }
            if (MEM16(MEM64(t2) + 0x12A) == 0) {
                x1 = MEM64(x26);
                x24 = t2;
                goto L_D027F8;
            }
            x0 = t2;
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(t2) + 0xB0) + 8);
            x24 = t2;
            x8 = MEM64(t2);
            x9 = MEM16(MEM64(t2) + 0x12A);
            L_D027E0:
            if (MEM64(x10 - 0x8) == x1) goto L_D02808;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D027E0;
            }
            L_D027F8:
            il2cpp_helper_0xB00148(x24);
            goto L_D02814;
            L_D02808:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D02814:
            t3 = INDIRECT_CALL(MEM64(x0))(x24, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((x23 + 1) != x22) {
                f8 = (f8 + f0);
                x0 = t3;
                x23 = (x23 + 1);
                goto L_D0274C;
            }
            if (random == 0) {
                x0 = t3;
                goto L_D02AD4;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(random) + 0x1B8))(random, MEM64(MEM64(random) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (x25 < 1) {
                x0 = t4;
                goto L_D02A28;
            }
            f8 = ((f8 + f0) * ((int)(f0)));
            f9 = 0;
            x0 = t4;
            x21 = 0;
            L_D0285C:
            if ((MEM8(MEM64(MEM64(x20 + 0x38)) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x20 + 0x38));
                goto L_D02878;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38)));
            x1 = x0;
            L_D02878:
            if (MEM16(MEM64(arr) + 0x12A) == 0) goto L_D028A4;
            x10 = (MEM64(MEM64(arr) + 0xB0) + 8);
            x8 = MEM64(arr);
            x9 = MEM16(MEM64(arr) + 0x12A);
            L_D0288C:
            if (MEM64(x10 - 0x8) == x1) goto L_D028B4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D0288C;
            }
            L_D028A4:
            il2cpp_helper_0xB00148(arr);
            goto L_D028C0;
            L_D028B4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D028C0:
            t5 = INDIRECT_CALL(MEM64(x0))(arr, x21, MEM64(x0 + 0x8), x3, x4, x5, x6, x7);
            if (t5 == 0) {
                x0 = t5;
                goto L_D02AD4;
            }
            if (MEM16(MEM64(t5) + 0x12A) == 0) {
                x1 = MEM64(x26);
                x22 = t5;
                goto L_D02908;
            }
            x0 = t5;
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(t5) + 0xB0) + 8);
            x22 = t5;
            x8 = MEM64(t5);
            x9 = MEM16(MEM64(t5) + 0x12A);
            L_D028F0:
            if (MEM64(x10 - 0x8) == x1) goto L_D02918;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D028F0;
            }
            L_D02908:
            il2cpp_helper_0xB00148(x22);
            goto L_D02924;
            L_D02918:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D02924:
            t6 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (f8 <= (f9 + f0)) {
                x0 = t6;
                goto L_D02A2C;
            }
            if ((MEM8(MEM64(MEM64(x20 + 0x38)) + 0x132) & 1) != 0) {
                x0 = t6;
                x1 = MEM64(MEM64(x20 + 0x38));
                goto L_D02958;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38)));
            x1 = x0;
            L_D02958:
            if (MEM16(MEM64(arr) + 0x12A) == 0) goto L_D02984;
            x10 = (MEM64(MEM64(arr) + 0xB0) + 8);
            x8 = MEM64(arr);
            x9 = MEM16(MEM64(arr) + 0x12A);
            L_D0296C:
            if (MEM64(x10 - 0x8) == x1) goto L_D02994;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D0296C;
            }
            L_D02984:
            il2cpp_helper_0xB00148(arr);
            goto L_D029A0;
            L_D02994:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D029A0:
            t7 = INDIRECT_CALL(MEM64(x0))(arr, x21, MEM64(x0 + 0x8), x3, x4, x5, x6, x7);
            if (t7 == 0) {
                x0 = t7;
                goto L_D02AD4;
            }
            if (MEM16(MEM64(t7) + 0x12A) == 0) {
                x1 = MEM64(x26);
                x22 = t7;
                goto L_D029E8;
            }
            x0 = t7;
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(t7) + 0xB0) + 8);
            x22 = t7;
            x8 = MEM64(t7);
            x9 = MEM16(MEM64(t7) + 0x12A);
            L_D029D0:
            if (MEM64(x10 - 0x8) == x1) goto L_D029F8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D029D0;
            }
            L_D029E8:
            il2cpp_helper_0xB00148(x22);
            goto L_D02A04;
            L_D029F8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D02A04:
            t8 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((x21 + 1) != x25) {
                f9 = (f9 + f0);
                x0 = t8;
                x21 = (x21 + 1);
                goto L_D0285C;
            }
            x0 = t8;
            x21 = x25;
            goto L_D02A2C;
            L_D02A28:
            x21 = 0;
            L_D02A2C:
            if ((MEM8(MEM64(MEM64(x20 + 0x38)) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x20 + 0x38));
                goto L_D02A48;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38)));
            x1 = x0;
            L_D02A48:
            if (MEM16(MEM64(arr) + 0x12A) == 0) goto L_D02A74;
            x10 = (MEM64(MEM64(arr) + 0xB0) + 8);
            x8 = MEM64(arr);
            x9 = MEM16(MEM64(arr) + 0x12A);
            L_D02A5C:
            if (MEM64(x10 - 0x8) == x1) goto L_D02AA0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D02A5C;
            }
            L_D02A74:
            il2cpp_helper_0xB00148(arr);
            goto L_D02AAC;
            L_D02A84:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D02A90:
            goto L_D02AB8;
            L_D02AA0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D02AAC:
            L_D02AB8:
            goto MEM64(x0); // indirect jump / switch
            L_D02AD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: CollectionExtensions.GetRandomWeightedIndex<__Il2CppFullySharedGenericType>
        // RVA: 0xD02AD8 Offset: 0xD02AD8
        public static T GetRandomWeightedIndex<T>(IList<T> arr, Random random, int count = -1)
        {
            local_b68 = MEM64(x24 + 0x28);
            if (MEM64(x4 + 0x38) != 0) {
                x1 = random;
                x19 = random;
                x2 = count;
                x20 = arr;
                x21 = x4;
                x27 = x3;
                x28 = count;
                x8 = MEM64(x4 + 0x38);
                goto L_D02B30;
            }
            il2cpp_helper_0xAFFFA8(x4);
            x21 = x4;
            x27 = x3;
            x8 = MEM64(x4 + 0x38);
            L_D02B30:
            if ((MEM8(MEM64(x8 + 0x20) + 0x132) & 1) != 0) {
                x0 = MEM64(x8 + 0x20);
                goto L_D02B40;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x8 + 0x20));
            L_D02B40:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_D02B50;
            x22 = 8;
            goto L_D02B58;
            L_D02B50:
            il2cpp_helper_0xB0EEE8(x0);
            x22 = (x0 - 0x10);
            L_D02B58:
            if ((MEM8(MEM64(MEM64(x21 + 0x38) + 0x20) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x21 + 0x38) + 0x20);
                goto L_D02B6C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x21 + 0x38) + 0x20));
            L_D02B6C:
            local_b98 = random;
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_D02B80;
            x0 = 0x18;
            goto L_D02B84;
            L_D02B80:
            il2cpp_helper_0xB0EEE8(x0);
            L_D02B84:
            if ((MEM8(MEM64(MEM64(x21 + 0x38) + 0x20) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x21 + 0x38) + 0x20);
                x19 = (sp - ((x0 + 15) & 0x1fffffff0));
                goto L_D02BB0;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x21 + 0x38) + 0x20));
            x19 = (sp - ((x0 + 15) & 0x1fffffff0));
            L_D02BB0:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_D02BC0;
            x0 = 0x18;
            goto L_D02BC4;
            L_D02BC0:
            il2cpp_helper_0xB0EEE8(x0);
            L_D02BC4:
            local_b90 = (sp - ((x0 + 15) & 0x1fffffff0));
            if ((MEM8(MEM64(MEM64(x21 + 0x38) + 0x20) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x21 + 0x38) + 0x20);
                goto L_D02BF4;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x21 + 0x38) + 0x20));
            L_D02BF4:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_D02C04;
            x0 = 0x18;
            goto L_D02C08;
            L_D02C04:
            il2cpp_helper_0xB0EEE8(x0);
            L_D02C08:
            memset((sp - ((x22 + 15) & 0x1fffffff0)), 0, x22);
            if (((count >> 31) & 1) != 0) {
                x23 = (sp - ((x22 + 15) & 0x1fffffff0));
                x25 = (sp - ((x0 + 15) & 0x1fffffff0));
                x26 = (sp - ((x22 + 15) & 0x1fffffff0));
                goto L_D02C60;
            }
            if (arr != 0) {
                x23 = (sp - ((x22 + 15) & 0x1fffffff0));
                x25 = (sp - ((x0 + 15) & 0x1fffffff0));
                x26 = (sp - ((x22 + 15) & 0x1fffffff0));
                goto L_D02CE8;
            }
            x23 = (sp - ((x22 + 15) & 0x1fffffff0));
            x26 = (sp - ((x22 + 15) & 0x1fffffff0));
            goto L_D02D48;
            L_D02C60:
            if (arr == 0) goto L_D03110;
            if ((MEM8(MEM64(MEM64(x21 + 0x38) + 0x8) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x21 + 0x38) + 0x8);
                goto L_D02C80;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x21 + 0x38) + 0x8));
            x1 = x0;
            L_D02C80:
            if (MEM16(MEM64(arr) + 0x12A) == 0) goto L_D02CAC;
            x10 = (MEM64(MEM64(arr) + 0xB0) + 8);
            x8 = MEM64(arr);
            x9 = MEM16(MEM64(arr) + 0x12A);
            L_D02C94:
            if (MEM64(x10 - 0x8) == x1) goto L_D02CBC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D02C94;
            }
            L_D02CAC:
            il2cpp_helper_0xB00148(arr);
            goto L_D02CC8;
            L_D02CBC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D02CC8:
            t1 = INDIRECT_CALL(MEM64(MEM64(x0 + 0x8) + 0x10))(MEM64(MEM64(x0 + 0x8) + 0x8), MEM64(x0 + 0x8), arr, 0, (x29 - 0x80), x5, x6, x7);
            if (arr == 0) goto L_D02D48;
            x0 = t1;
            x28 = local_b80;
            L_D02CE8:
            local_b84 = (x28 - 1);
            if (MEM64(x10 - 0x8) < x1) goto L_D02D48;
            if (MEM64(x10 - 0x8) != x1) goto L_D02D6C;
            if ((MEM8(MEM64(MEM64(x21 + 0x38)) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x21 + 0x38));
                goto L_D02D14;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x21 + 0x38)));
            x1 = x0;
            L_D02D14:
            local_b6c = 0;
            if (MEM16(MEM64(arr) + 0x12A) == 0) goto L_D0308C;
            x10 = (MEM64(MEM64(arr) + 0xB0) + 8);
            x8 = MEM64(arr);
            x9 = MEM16(MEM64(arr) + 0x12A);
            L_D02D2C:
            if (MEM64(x10 - 0x8) == x1) goto L_D0309C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D02D2C;
            }
            goto L_D0308C;
            L_D02D48:
            memset(x26, 0, x22);
            memcpy(x23, x26, x22);
            goto L_D030C8;
            L_D02D6C:
            local_ba8 = x27;
            local_ba0 = x24;
            f9 = 0;
            x24 = 0;
            x27 = (x29 - 0x6c);
            L_D02D7C:
            if ((MEM8(MEM64(MEM64(x21 + 0x38)) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x21 + 0x38));
                goto L_D02D98;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x21 + 0x38)));
            x1 = x0;
            L_D02D98:
            local_b6c = x24;
            if (MEM16(MEM64(arr) + 0x12A) == 0) goto L_D02DC8;
            x10 = (MEM64(MEM64(arr) + 0xB0) + 8);
            x8 = MEM64(arr);
            x9 = MEM16(MEM64(arr) + 0x12A);
            L_D02DB0:
            if (MEM64(x10 - 0x8) == x1) goto L_D02DD8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D02DB0;
            }
            L_D02DC8:
            il2cpp_helper_0xB00148(arr);
            goto L_D02DE4;
            L_D02DD8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D02DE4:
            local_b80 = x27;
            local_b78 = x23;
            t2 = INDIRECT_CALL(MEM64(MEM64(x0 + 0x8) + 0x10))(MEM64(MEM64(x0 + 0x8) + 0x8), MEM64(x0 + 0x8), arr, (x29 - 0x80), x23, x5, x6, x7);
            memcpy(x26, x23, x22);
            if ((MEM8(MEM64(MEM64(x21 + 0x38) + 0x20) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x21 + 0x38) + 0x20);
                x8 = MEM64(x21 + 0x38);
                goto L_D02E28;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x21 + 0x38) + 0x20));
            x8 = MEM64(x21 + 0x38);
            L_D02E28:
            il2cpp_helper_0xB0F3D4(x0);
            if ((x24 + 1) != x28) {
                f9 = (f9 + x27);
                x24 = (x24 + 1);
                goto L_D02D7C;
            }
            if (random == 0) {
                x0 = random;
                goto L_D03110;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(random) + 0x1B8))(random, MEM64(MEM64(random) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if ((x28 - 1) < 1) {
                x0 = t3;
                x19 = 0;
                goto L_D03040;
            }
            f8 = 0;
            f9 = ((f9 + x27) * ((int)(f0)));
            x0 = t3;
            x19 = 0;
            x28 = (x29 - 0x6c);
            L_D02E8C:
            if ((MEM8(MEM64(MEM64(x21 + 0x38)) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x21 + 0x38));
                goto L_D02EA8;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x21 + 0x38)));
            x1 = x0;
            L_D02EA8:
            local_b6c = x19;
            if (MEM16(MEM64(arr) + 0x12A) == 0) goto L_D02ED8;
            x10 = (MEM64(MEM64(arr) + 0xB0) + 8);
            x8 = MEM64(arr);
            x9 = MEM16(MEM64(arr) + 0x12A);
            L_D02EC0:
            if (MEM64(x10 - 0x8) == x1) goto L_D02EE8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D02EC0;
            }
            L_D02ED8:
            il2cpp_helper_0xB00148(arr);
            goto L_D02EF4;
            L_D02EE8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D02EF4:
            local_b80 = x28;
            local_b78 = x23;
            t4 = INDIRECT_CALL(MEM64(MEM64(x0 + 0x8) + 0x10))(MEM64(MEM64(x0 + 0x8) + 0x8), MEM64(x0 + 0x8), arr, (x29 - 0x80), x23, x5, x6, x7);
            memcpy(x26, x23, x22);
            if ((MEM8(MEM64(MEM64(x21 + 0x38) + 0x20) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x21 + 0x38) + 0x20);
                x8 = MEM64(x21 + 0x38);
                goto L_D02F38;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x21 + 0x38) + 0x20));
            x8 = MEM64(x21 + 0x38);
            L_D02F38:
            il2cpp_helper_0xB0F3D4(x0);
            if (f9 <= (f8 + x28)) goto L_D03040;
            if ((MEM8(MEM64(MEM64(x21 + 0x38)) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x21 + 0x38));
                goto L_D02F7C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x21 + 0x38)));
            x1 = x0;
            L_D02F7C:
            local_b6c = x19;
            if (MEM16(MEM64(arr) + 0x12A) == 0) goto L_D02FAC;
            x10 = (MEM64(MEM64(arr) + 0xB0) + 8);
            x8 = MEM64(arr);
            x9 = MEM16(MEM64(arr) + 0x12A);
            L_D02F94:
            if (MEM64(x10 - 0x8) == x1) goto L_D02FBC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D02F94;
            }
            L_D02FAC:
            il2cpp_helper_0xB00148(arr);
            goto L_D02FC8;
            L_D02FBC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D02FC8:
            local_b80 = x28;
            local_b78 = x23;
            t5 = INDIRECT_CALL(MEM64(MEM64(x0 + 0x8) + 0x10))(MEM64(MEM64(x0 + 0x8) + 0x8), MEM64(x0 + 0x8), arr, (x29 - 0x80), x23, x5, x6, x7);
            memcpy(x26, x23, x22);
            if ((MEM8(MEM64(MEM64(x21 + 0x38) + 0x20) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x21 + 0x38) + 0x20);
                x8 = MEM64(x21 + 0x38);
                goto L_D0300C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x21 + 0x38) + 0x20));
            x8 = MEM64(x21 + 0x38);
            L_D0300C:
            il2cpp_helper_0xB0F3D4(x0);
            if ((x19 + 1) != (x28 - 1)) {
                f8 = (f8 + x28);
                x19 = (x19 + 1);
                goto L_D02E8C;
            }
            x19 = (x28 - 1);
            L_D03040:
            if ((MEM8(MEM64(MEM64(x21 + 0x38)) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x21 + 0x38));
                goto L_D0305C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x21 + 0x38)));
            x1 = x0;
            L_D0305C:
            local_b6c = x19;
            if (MEM16(MEM64(arr) + 0x12A) == 0) goto L_D0308C;
            x10 = (MEM64(MEM64(arr) + 0xB0) + 8);
            x8 = MEM64(arr);
            x9 = MEM16(MEM64(arr) + 0x12A);
            L_D03074:
            if (MEM64(x10 - 0x8) == x1) goto L_D0309C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D03074;
            }
            L_D0308C:
            il2cpp_helper_0xB00148(arr);
            goto L_D030A8;
            L_D0309C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            x8 = (x8 + MEM64(x10));
            L_D030A8:
            local_b80 = (x29 - 0x6c);
            local_b78 = x23;
            t6 = INDIRECT_CALL(MEM64(MEM64(x0 + 0x8) + 0x10))(MEM64(MEM64(x0 + 0x8) + 0x8), MEM64(x0 + 0x8), arr, (x29 - 0x80), x23, x5, x6, x7);
            L_D030C8:
            memcpy(x27, x23, x22);
            if (MEM64(x24 + 0x28) != MEM64(x24 + 0x28)) goto L_D0310C;
            return x0;
            L_D0310C:
            t7 = __stack_chk_fail(x0);
            x0 = t7;
            L_D03110:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: CollectionExtensions.GetRandomWeightedIndex<WorldBlueprintSectorGenerator.WeightedNode>
        // RVA: 0xD03114 Offset: 0xD03114
        public static T GetRandomWeightedIndex<T>(IList<T> arr, Random random, int count = -1)
        {
            if (MEM64(x3 + 0x38) == 0) {
                x1 = random;
                x19 = arr;
                x2 = count;
                x20 = x3;
                x21 = random;
                x22 = count;
                goto L_D031A0;
            }
            if (((count >> 31) & 1) == 0) {
                x20 = x3;
                goto L_D031CC;
            }
            x0 = arr;
            x20 = x3;
            L_D03144:
            if (arr == 0) goto L_D034C0;
            if ((MEM8(MEM64(MEM64(x20 + 0x38) + 0x8) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x20 + 0x38) + 0x8);
                goto L_D03164;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38) + 0x8));
            x1 = x0;
            L_D03164:
            if (MEM16(MEM64(arr) + 0x12A) == 0) goto L_D03190;
            x10 = (MEM64(MEM64(arr) + 0xB0) + 8);
            x8 = MEM64(arr);
            x9 = MEM16(MEM64(arr) + 0x12A);
            L_D03178:
            if (MEM64(x10 - 0x8) == x1) goto L_D031B0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D03178;
            }
            L_D03190:
            il2cpp_helper_0xB00148(arr);
            goto L_D031BC;
            L_D031A0:
            il2cpp_helper_0xAFFFA8(x20);
            if (((count >> 31) & 1) == 0) goto L_D031CC;
            goto L_D03144;
            L_D031B0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D031BC:
            t1 = INDIRECT_CALL(MEM64(x0))(arr, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x22 = t1;
            L_D031CC:
            if (arr == 0) {
                x0 = 0;
                goto L_D0323C;
            }
            if (MEM64(x10 - 0x8) < x1) {
                x0 = 0;
                goto L_D034A8;
            }
            if (MEM64(x10 - 0x8) != x1) {
                x0 = 0;
                x24 = (x22 - 1);
                goto L_D03244;
            }
            if ((MEM8(MEM64(MEM64(x20 + 0x38)) + 0x132) & 1) != 0) {
                x0 = 0;
                x1 = MEM64(MEM64(x20 + 0x38));
                goto L_D03200;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38)));
            x1 = x0;
            L_D03200:
            if (MEM16(MEM64(arr) + 0x12A) == 0) goto L_D0322C;
            x10 = (MEM64(MEM64(arr) + 0xB0) + 8);
            x8 = MEM64(arr);
            x9 = MEM16(MEM64(arr) + 0x12A);
            L_D03214:
            if (MEM64(x10 - 0x8) == x1) goto L_D03470;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D03214;
            }
            L_D0322C:
            il2cpp_helper_0xB00148(arr);
            goto L_D0347C;
            L_D0323C:
            goto L_D034A8;
            L_D03244:
            f8 = 0;
            x23 = 0;
            L_D0324C:
            if ((MEM8(MEM64(MEM64(x20 + 0x38)) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x20 + 0x38));
                goto L_D03268;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38)));
            x1 = x0;
            L_D03268:
            if (MEM16(MEM64(arr) + 0x12A) == 0) goto L_D03294;
            x10 = (MEM64(MEM64(arr) + 0xB0) + 8);
            x8 = MEM64(arr);
            x9 = MEM16(MEM64(arr) + 0x12A);
            L_D0327C:
            if (MEM64(x10 - 0x8) == x1) goto L_D032A4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D0327C;
            }
            L_D03294:
            il2cpp_helper_0xB00148(arr);
            goto L_D032B0;
            L_D032A4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D032B0:
            t2 = INDIRECT_CALL(MEM64(x0))(arr, x23, MEM64(x0 + 0x8), x3, x4, x5, x6, x7);
            if ((x23 + 1) != x22) {
                f8 = (f8 + x1);
                x0 = t2;
                x23 = (x23 + 1);
                goto L_D0324C;
            }
            if (random == 0) {
                x0 = t2;
                goto L_D034C0;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(random) + 0x1B8))(random, MEM64(MEM64(random) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (x24 < 1) {
                x0 = t3;
                goto L_D03414;
            }
            f8 = ((f8 + x1) * ((int)(f0)));
            f9 = 0;
            x0 = t3;
            x21 = 0;
            L_D03300:
            if ((MEM8(MEM64(MEM64(x20 + 0x38)) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x20 + 0x38));
                goto L_D0331C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38)));
            x1 = x0;
            L_D0331C:
            if (MEM16(MEM64(arr) + 0x12A) == 0) goto L_D03348;
            x10 = (MEM64(MEM64(arr) + 0xB0) + 8);
            x8 = MEM64(arr);
            x9 = MEM16(MEM64(arr) + 0x12A);
            L_D03330:
            if (MEM64(x10 - 0x8) == x1) goto L_D03358;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D03330;
            }
            L_D03348:
            il2cpp_helper_0xB00148(arr);
            goto L_D03364;
            L_D03358:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D03364:
            t4 = INDIRECT_CALL(MEM64(x0))(arr, x21, MEM64(x0 + 0x8), x3, x4, x5, x6, x7);
            if (f8 <= (f9 + x1)) {
                x0 = t4;
                goto L_D03418;
            }
            if ((MEM8(MEM64(MEM64(x20 + 0x38)) + 0x132) & 1) != 0) {
                x0 = t4;
                x1 = MEM64(MEM64(x20 + 0x38));
                goto L_D033A0;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38)));
            x1 = x0;
            L_D033A0:
            if (MEM16(MEM64(arr) + 0x12A) == 0) goto L_D033CC;
            x10 = (MEM64(MEM64(arr) + 0xB0) + 8);
            x8 = MEM64(arr);
            x9 = MEM16(MEM64(arr) + 0x12A);
            L_D033B4:
            if (MEM64(x10 - 0x8) == x1) goto L_D033DC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D033B4;
            }
            L_D033CC:
            il2cpp_helper_0xB00148(arr);
            goto L_D033E8;
            L_D033DC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D033E8:
            t5 = INDIRECT_CALL(MEM64(x0))(arr, x21, MEM64(x0 + 0x8), x3, x4, x5, x6, x7);
            if ((x21 + 1) != x24) {
                f9 = (f9 + x1);
                x0 = t5;
                x21 = (x21 + 1);
                goto L_D03300;
            }
            x0 = t5;
            x21 = x24;
            goto L_D03418;
            L_D03414:
            x21 = 0;
            L_D03418:
            if ((MEM8(MEM64(MEM64(x20 + 0x38)) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x20 + 0x38));
                goto L_D03434;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38)));
            x1 = x0;
            L_D03434:
            if (MEM16(MEM64(arr) + 0x12A) == 0) goto L_D03460;
            x10 = (MEM64(MEM64(arr) + 0xB0) + 8);
            x8 = MEM64(arr);
            x9 = MEM16(MEM64(arr) + 0x12A);
            L_D03448:
            if (MEM64(x10 - 0x8) == x1) goto L_D0348C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_D03448;
            }
            L_D03460:
            il2cpp_helper_0xB00148(arr);
            goto L_D03498;
            L_D03470:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D0347C:
            x0 = arr;
            x1 = 0;
            x2 = MEM64(x0 + 0x8);
            x8 = MEM64(x0);
            goto L_D034A4;
            L_D0348C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_D03498:
            x0 = arr;
            x1 = x21;
            x2 = MEM64(x0 + 0x8);
            x8 = MEM64(x0);
            L_D034A4:
            t6 = INDIRECT_CALL(x8)(arr, x1, x2, x3, x4, x5, x6, x7);
            x0 = t6;
            L_D034A8:
            return x0;
            L_D034C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21FF528 Offset: 0x21FF528
        public static int GetRandomWeightedIndex(IList<float> arr)
        {
            if ((*(0x3B0C662) & 1) != 0) {
                x0 = arr;
                x19 = arr;
                goto L_21FF568;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.ICollection<float>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IList<float>));
            *(0x3B0C662) = 1;
            L_21FF568:
            if (arr == 0) goto L_21FF614;
            if (MEM16(MEM64(arr) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.ICollection<float>);
                x21 = &slot(typeof(System.Collections.Generic.ICollection<float>));
                goto L_21FF5A4;
            }
            x1 = typeof(System.Collections.Generic.ICollection<float>);
            x10 = (MEM64(MEM64(arr) + 0xB0) + 8);
            x21 = &slot(typeof(System.Collections.Generic.ICollection<float>));
            x8 = MEM64(arr);
            x9 = MEM16(MEM64(arr) + 0x12A);
            L_21FF58C:
            if (MEM64(x10 - 0x8) == x1) goto L_21FF5B4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21FF58C;
            }
            L_21FF5A4:
            il2cpp_helper_0xB00148(arr);
            goto L_21FF5C0;
            L_21FF5B4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21FF5C0:
            t1 = INDIRECT_CALL(MEM64(x0))(arr, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_21FF614;
            if (MEM16(MEM64(arr) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_21FF604;
            }
            x0 = t1;
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(arr) + 0xB0) + 8);
            x8 = MEM64(arr);
            x9 = MEM16(MEM64(arr) + 0x12A);
            L_21FF5EC:
            if (MEM64(x10 - 0x8) == x1) goto L_21FF61C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21FF5EC;
            }
            L_21FF604:
            il2cpp_helper_0xB00148(arr);
            goto L_21FF628;
            L_21FF614:
            x20 = -1;
            goto L_21FF864;
            L_21FF61C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21FF628:
            t2 = INDIRECT_CALL(MEM64(x0))(arr, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 != 1) {
                x0 = t2;
                goto L_21FF644;
            }
            x20 = 0;
            goto L_21FF864;
            L_21FF644:
            f8 = 0;
            x20 = 0;
            x22 = &slot(typeof(System.Collections.Generic.IList<float>));
            L_21FF654:
            if (MEM16(MEM64(arr) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_21FF684;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(arr) + 0xB0) + 8);
            x8 = MEM64(arr);
            x9 = MEM16(MEM64(arr) + 0x12A);
            L_21FF66C:
            if (MEM64(x10 - 0x8) == x1) goto L_21FF694;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21FF66C;
            }
            L_21FF684:
            il2cpp_helper_0xB00148(arr);
            goto L_21FF6A0;
            L_21FF694:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21FF6A0:
            t3 = INDIRECT_CALL(MEM64(x0))(arr, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x20 >= t3) goto L_21FF71C;
            if (MEM16(MEM64(arr) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21FF6E4;
            }
            x0 = t3;
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(arr) + 0xB0) + 8);
            x8 = MEM64(arr);
            x9 = MEM16(MEM64(arr) + 0x12A);
            L_21FF6CC:
            if (MEM64(x10 - 0x8) == x1) goto L_21FF6F4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21FF6CC;
            }
            L_21FF6E4:
            il2cpp_helper_0xB00148(arr);
            goto L_21FF700;
            L_21FF6F4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21FF700:
            t4 = INDIRECT_CALL(MEM64(x0))(arr, x20, MEM64(x0 + 0x8), x3, x4, x5, x6, x7);
            f8 = (f8 + f0);
            x0 = t4;
            x20 = (x20 + 1);
            goto L_21FF654;
            L_21FF71C:
            t5 = UnityEngine.Random.get_value();
            f8 = (f8 * t5);
            f9 = 0;
            x20 = 0;
            L_21FF730:
            if (MEM16(MEM64(arr) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_21FF760;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(arr) + 0xB0) + 8);
            x8 = MEM64(arr);
            x9 = MEM16(MEM64(arr) + 0x12A);
            L_21FF748:
            if (MEM64(x10 - 0x8) == x1) goto L_21FF770;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21FF748;
            }
            L_21FF760:
            il2cpp_helper_0xB00148(arr);
            goto L_21FF77C;
            L_21FF770:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21FF77C:
            t6 = INDIRECT_CALL(MEM64(x0))(arr, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x20 >= (t6 - 1)) goto L_21FF864;
            if (MEM16(MEM64(arr) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21FF7C4;
            }
            x0 = t6;
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(arr) + 0xB0) + 8);
            x8 = MEM64(arr);
            x9 = MEM16(MEM64(arr) + 0x12A);
            L_21FF7AC:
            if (MEM64(x10 - 0x8) == x1) goto L_21FF7D4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21FF7AC;
            }
            L_21FF7C4:
            il2cpp_helper_0xB00148(arr);
            goto L_21FF7E0;
            L_21FF7D4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21FF7E0:
            t7 = INDIRECT_CALL(MEM64(x0))(arr, x20, MEM64(x0 + 0x8), x3, x4, x5, x6, x7);
            if (f8 <= (f9 + f0)) goto L_21FF864;
            if (MEM16(MEM64(arr) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21FF82C;
            }
            x0 = t7;
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(arr) + 0xB0) + 8);
            x8 = MEM64(arr);
            x9 = MEM16(MEM64(arr) + 0x12A);
            L_21FF814:
            if (MEM64(x10 - 0x8) == x1) goto L_21FF83C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21FF814;
            }
            L_21FF82C:
            il2cpp_helper_0xB00148(arr);
            goto L_21FF848;
            L_21FF83C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21FF848:
            t8 = INDIRECT_CALL(MEM64(x0))(arr, x20, MEM64(x0 + 0x8), x3, x4, x5, x6, x7);
            f9 = (f9 + f0);
            x0 = t8;
            x20 = (x20 + 1);
            goto L_21FF730;
            L_21FF864:
            return x20;
        }

        // RVA: 0x21FF87C Offset: 0x21FF87C
        public static int GetRandomWeightedIndex(float[] arr)
        {
            if (arr == 0) goto L_21FF8C0;
            if (MEM64(arr + 0x18) == 0) goto L_21FF8C0;
            if (MEM64(arr + 0x18) == 1) goto L_21FF924;
            if (MEM64(arr + 0x18) < 1) {
                x19 = arr;
                goto L_21FF8C8;
            }
            f8 = 0;
            x8 = (MEM64(arr + 0x18) & 0xffffffff);
            x9 = (arr + 0x20);
            L_21FF8AC:
            if (MEM64(arr + 0x18) != 1) {
                f8 = (f8 + f0);
                x8 = (x8 - 1);
                goto L_21FF8AC;
            }
            f8 = (f8 + f0);
            goto L_21FF8CC;
            L_21FF8C0:
            x0 = -1;
            goto L_21FF928;
            L_21FF8C8:
            f8 = 0;
            L_21FF8CC:
            t1 = UnityEngine.Random.get_value();
            if ((MEM64(arr + 0x18) - 1) < 1) goto L_21FF924;
            f0 = (f8 * t1);
            f1 = 0;
            x0 = 0;
            x10 = (arr + 0x20);
            x8 = (MEM64(arr + 0x18) & 0xffffffff);
            x9 = (int)((MEM64(arr + 0x18) - 1));
            L_21FF8FC:
            if (x0 >= x8) goto L_21FF934;
            if (f0 <= (f1 + MEM32(x10[x0]))) goto L_21FF928;
            if ((x0 + 1) < x9) {
                f1 = (f1 + MEM32(x10[x0]));
                x0 = (x0 + 1);
                goto L_21FF8FC;
            }
            x0 = (x0 + 1);
            goto L_21FF928;
            L_21FF924:
            x0 = 0;
            L_21FF928:
            return x0;
            L_21FF934:
            il2cpp_helper_0xB0EBC8(x0);
        }
    }
}
