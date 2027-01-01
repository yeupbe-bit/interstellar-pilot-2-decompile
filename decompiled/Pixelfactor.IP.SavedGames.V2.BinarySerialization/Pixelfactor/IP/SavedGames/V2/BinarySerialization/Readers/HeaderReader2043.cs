// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.BinarySerialization.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers
// TypeDefIndex: 7769
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers
{
    public class HeaderReader2043 : ISavedGameHeaderReader
    {
        // ---- Methods ----

        // RVA: 0x1D9C5BC Offset: 0x1D9C5BC
        public ISavedGameHeader Read(BinaryReader reader)
        {
            if ((*(0x3B09E41) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelHeader));
                goto L_1D9C62C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Globalization.CultureInfo));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.DateTime));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelHeader));
            IL2CPP_RUNTIME_CLASS_INIT("en-GB" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("yyyy-MM-dd HH-mm-ss" /* string literal */);
            *(0x3B09E41) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelHeader));
            L_1D9C62C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1D9C93C;
            Pixelfactor.IP.SavedGames.V2.Model.ModelHeader.ctor(x0);
            t1 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadVersion(reader);
            MEM64(x0 + 0x10) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t1);
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadVersion(reader);
            MEM64(x0 + 0x20) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), t2);
            if (reader == 0) goto L_1D9C93C;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x28) = (t3 & 1);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            il2cpp_helper_0xB0EBB0(typeof(System.Globalization.CultureInfo));
            if (x0 == 0) goto L_1D9C93C;
            System.Globalization.CultureInfo.ctor(x0, "en-GB" /* string literal */);
            if (MEM32(typeof(System.DateTime) + 0xE0) != 0) {
                x20 = x0;
                x21 = t4;
                x22 = x0;
                x23 = &slot(typeof(System.Globalization.CultureInfo));
                x24 = &slot("yyyy-MM-dd HH-mm-ss" /* string literal */);
                x25 = &slot("en-GB" /* string literal */);
                goto L_1D9C6F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.DateTime));
            x20 = x0;
            x21 = t4;
            x22 = x0;
            x23 = &slot(typeof(System.Globalization.CultureInfo));
            x24 = &slot("yyyy-MM-dd HH-mm-ss" /* string literal */);
            x25 = &slot("en-GB" /* string literal */);
            L_1D9C6F8:
            t5 = System.DateTime.ParseExact(x21, MEM64(x24), x22);
            MEM64(x20 + 0x30) = t5;
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x20 + 0x38) = t6;
            t7 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x20 + 0x3C) = t7;
            t8 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x20 + 0x40) = t8;
            t9 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x20 + 0x44) = (t9 & 1);
            t10 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x20 + 0x48) = t10;
            IL2CPP_WRITE_BARRIER((x20 + 0x48), t10);
            t11 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x20 + 0x50) = t11;
            IL2CPP_WRITE_BARRIER((x20 + 0x50), t11);
            t12 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x248))(reader, MEM64(MEM64(reader) + 0x250), x2, x3, x4, x5, x6, x7);
            MEM64(x20 + 0x58) = t12;
            t13 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x20 + 0x68) = t13;
            IL2CPP_WRITE_BARRIER((x20 + 0x68), t13);
            t14 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x248))(reader, MEM64(MEM64(reader) + 0x250), x2, x3, x4, x5, x6, x7);
            MEM64((x20 + 0x68) - 0x8) = t14;
            t15 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8((x20 + 0x68) + 0x8) = (t15 & 1);
            t16 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            MEM64((x20 + 0x68) + 0x18) = f0;
            t17 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1D9C93C;
            System.Globalization.CultureInfo.ctor(x0, MEM64(x25));
            t18 = System.DateTime.ParseExact(t17, MEM64(x24), x0);
            MEM64(x20 + 0x78) = t18;
            t19 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x20 + 0x88) = t19;
            IL2CPP_WRITE_BARRIER((x20 + 0x88), t19);
            t20 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x20 + 0x90) = t20;
            IL2CPP_WRITE_BARRIER((x20 + 0x90), t20);
            t21 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x20 + 0x98) = t21;
            IL2CPP_WRITE_BARRIER((x20 + 0x98), t21);
            t22 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x20 + 0xA0) = t22;
            IL2CPP_WRITE_BARRIER((x20 + 0xA0), t22);
            return x20;
            L_1D9C93C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D9C940 Offset: 0x1D9C940
        public static Version ReadVersionOnly(BinaryReader reader)
        {
            return Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadVersion(reader); // tail call
        }

        // RVA: 0x1D9C944 Offset: 0x1D9C944
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
