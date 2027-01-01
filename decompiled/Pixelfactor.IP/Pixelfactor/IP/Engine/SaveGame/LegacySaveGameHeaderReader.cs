// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.SaveGame
// TypeDefIndex: 1694
// ============================================================================
namespace Pixelfactor.IP.Engine.SaveGame
{
    public static class LegacySaveGameHeaderReader
    {
        // ---- Methods ----

        // RVA: 0x202C72C Offset: 0x202C72C
        public static bool ReadHeader162(BinaryReader reader, EngineSaveGameHeader header)
        {
            if ((*(0x3B0B54C) & 1) != 0) {
                x1 = header;
                x19 = header;
                x20 = reader;
                goto L_202C778;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Globalization.CultureInfo));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.DateTime));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
            *(0x3B0B54C) = 1;
            L_202C778:
            t1 = Pixelfactor.IP.Engine.SaveGame.BinaryReaderExtensions.ReadVersion(reader);
            if (header == 0) {
                x0 = t1;
                x1 = t1;
                goto L_202C92C;
            }
            MEM64(header + 0x50) = t1;
            IL2CPP_WRITE_BARRIER((header + 0x50), t1);
            if (reader == 0) goto L_202C930;
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(header + 0x34) = (t2 & 1);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities);
                x21 = t3;
                goto L_202C7E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
            x0 = typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities);
            x21 = t3;
            L_202C7E4:
            if (MEM32(typeof(System.Globalization.CultureInfo) + 0xE0) != 0) {
                x22 = MEM64(MEM64(x0 + 0xB8));
                goto L_202C808;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Globalization.CultureInfo));
            x22 = MEM64(MEM64(x0 + 0xB8));
            L_202C808:
            t4 = System.Globalization.CultureInfo.get_CurrentCulture();
            if (t4 == 0) {
                x0 = t4;
                goto L_202C934;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(t4) + 0x238))(t4, MEM64(MEM64(t4) + 0x240), x2, x3, x4, x5, x6, x7);
            if (MEM32(typeof(System.DateTime) + 0xE0) != 0) {
                x23 = t5;
                goto L_202C840;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.DateTime));
            x23 = t5;
            L_202C840:
            t6 = System.DateTime.ParseExact(x21, x22, x23);
            MEM64(header + 0x70) = t6;
            t7 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(header + 0x60) = t7;
            t8 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(header + 0x30) = t8;
            t9 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(header + 0x48) = t9;
            t10 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t10 & 1) == 0) goto L_202C918;
            t11 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(header + 0x68) = t11;
            IL2CPP_WRITE_BARRIER((header + 0x68), t11);
            t12 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(header + 0x38) = t12;
            IL2CPP_WRITE_BARRIER((header + 0x38), t12);
            t13 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM64(header + 0x10) = (int)(t13);
            L_202C918:
            x0 = 1;
            L_202C91C:
            return x0;
            L_202C92C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_202C930:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_202C934:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_202C974;
            L_202C974:
            if (x1 != 1) {
                x19 = x0;
                goto L_202CA08;
            }
            t14 = __cxa_begin_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EEE4(x0);
            if ((x0 & 1) == 0) {
                x19 = t14;
                goto L_202C9E0;
            }
            __cxa_end_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(UnityEngine.Debug));
            if (MEM32(x0 + 0xE0) != 0) goto L_202C9C4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_202C9C4:
            il2cpp_helper_0xB0E95C("Failed to read header" /* string literal */);
            UnityEngine.Debug.LogWarning(x0);
            x0 = 0;
            goto L_202C91C;
            L_202C9E0:
            t15 = __cxa_allocate_exception(8);
            MEM64(t15) = MEM64(x19);
            t16 = __cxa_throw(t15);
            __cxa_end_catch(t16);
            x19 = t16;
            L_202CA08:
            t17 = _Unwind_Resume(x19);
            il2cpp_helper_0x8B290C(t17);
        }

        // RVA: 0x202CA14 Offset: 0x202CA14
        public static bool ReadHeader160(BinaryReader reader, EngineSaveGameHeader header)
        {
            if ((*(0x3B0B54D) & 1) != 0) {
                x1 = header;
                x19 = header;
                x20 = reader;
                goto L_202CA48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.DateTime));
            *(0x3B0B54D) = 1;
            L_202CA48:
            t1 = Pixelfactor.IP.Engine.SaveGame.BinaryReaderExtensions.ReadVersion(reader);
            if (header == 0) {
                x0 = t1;
                x1 = t1;
                goto L_202CB94;
            }
            MEM64(header + 0x50) = t1;
            IL2CPP_WRITE_BARRIER((header + 0x50), t1);
            if (reader == 0) goto L_202CB98;
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(header + 0x34) = (t2 & 1);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            if (MEM32(typeof(System.DateTime) + 0xE0) != 0) {
                f8 = f0;
                goto L_202CAB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.DateTime));
            f8 = f0;
            L_202CAB0:
            t4 = System.DateTime.FromOADate(0);
            MEM64(header + 0x70) = t4;
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(header + 0x60) = t5;
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(header + 0x30) = t6;
            t7 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(header + 0x48) = t7;
            t8 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t8 & 1) == 0) goto L_202CB80;
            t9 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(header + 0x68) = t9;
            IL2CPP_WRITE_BARRIER((header + 0x68), t9);
            t10 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(header + 0x38) = t10;
            IL2CPP_WRITE_BARRIER((header + 0x38), t10);
            t11 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM64(header + 0x10) = (int)(t11);
            L_202CB80:
            x0 = 1;
            L_202CB84:
            return x0;
            L_202CB94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_202CB98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_202CBCC;
            L_202CBCC:
            if (x1 != 1) {
                x19 = x0;
                goto L_202CC60;
            }
            t12 = __cxa_begin_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EEE4(x0);
            if ((x0 & 1) == 0) {
                x19 = t12;
                goto L_202CC38;
            }
            __cxa_end_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(UnityEngine.Debug));
            if (MEM32(x0 + 0xE0) != 0) goto L_202CC1C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_202CC1C:
            il2cpp_helper_0xB0E95C("Failed to read header" /* string literal */);
            UnityEngine.Debug.LogWarning(x0);
            x0 = 0;
            goto L_202CB84;
            L_202CC38:
            t13 = __cxa_allocate_exception(8);
            MEM64(t13) = MEM64(x19);
            t14 = __cxa_throw(t13);
            __cxa_end_catch(t14);
            x19 = t14;
            L_202CC60:
            t15 = _Unwind_Resume(x19);
            il2cpp_helper_0x8B290C(t15);
        }
    }
}
