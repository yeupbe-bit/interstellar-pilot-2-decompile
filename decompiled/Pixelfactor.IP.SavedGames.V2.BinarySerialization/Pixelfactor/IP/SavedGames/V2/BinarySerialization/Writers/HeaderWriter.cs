// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.BinarySerialization.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers
// TypeDefIndex: 7750
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers
{
    public class HeaderWriter
    {
        // ---- Methods ----

        // RVA: 0x1D80860 Offset: 0x1D80860
        public void Write(BinaryWriter writer, ModelHeader header)
        {
            if ((*(0x3B09DAD) & 1) != 0) {
                x0 = this;
                x1 = writer;
                x19 = header;
                x2 = header;
                x20 = writer;
                goto L_1D808AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.DateTime));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Version));
            IL2CPP_RUNTIME_CLASS_INIT("yyyy-MM-dd HH-mm-ss" /* string literal */);
            *(0x3B09DAD) = 1;
            L_1D808AC:
            local_8 = 0;
            if (header == 0) goto L_1D80B1C;
            if (MEM64(header + 0x10) != 0) {
                x21 = MEM64(header + 0x10);
                x22 = &slot(typeof(System.Version));
                goto L_1D808E8;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Version));
            if (x0 == 0) goto L_1D80B1C;
            System.Version.ctor(x0, 1, 0, 0);
            x21 = x0;
            x22 = &slot(typeof(System.Version));
            L_1D808E8:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteVersion(writer, x21);
            if (MEM64(header + 0x18) != 0) {
                x21 = MEM64(header + 0x18);
                goto L_1D80920;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1D80B1C;
            System.Version.ctor(x0, 1, 0, 0);
            x21 = x0;
            L_1D80920:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteVersion(writer, x21);
            if (MEM64(header + 0x20) != 0) {
                x21 = MEM64(header + 0x20);
                goto L_1D80958;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1D80B1C;
            System.Version.ctor(x0, 1, 0, 0);
            x21 = x0;
            L_1D80958:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteVersion(writer, x21);
            if (writer == 0) goto L_1D80B1C;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(header + 0x28), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            if (MEM32(typeof(System.DateTime) + 0xE0) != 0) {
                x21 = &slot("yyyy-MM-dd HH-mm-ss" /* string literal */);
                goto L_1D8099C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.DateTime));
            x21 = &slot("yyyy-MM-dd HH-mm-ss" /* string literal */);
            L_1D8099C:
            t2 = System.DateTime.get_Now();
            local_8 = t2;
            t3 = System.DateTime.ToString((sp + 8), MEM64(x21));
            t4 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, t3, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            t5 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(header + 0x38), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(header + 0x3C), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t7 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(header + 0x40), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t8 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, 1, MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteStringOrEmpty(writer, MEM64(header + 0x48));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteStringOrEmpty(writer, MEM64(header + 0x50));
            t9 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x298))(writer, MEM64(header + 0x58), MEM64(MEM64(writer) + 0x2A0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteStringOrEmpty(writer, MEM64(header + 0x68));
            t10 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x298))(writer, MEM64(header + 0x60), MEM64(MEM64(writer) + 0x2A0), x3, x4, x5, x6, x7);
            t11 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(header + 0x70), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t12 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x248))(writer, MEM64(MEM64(writer) + 0x250), x2, x3, x4, x5, x6, x7);
            local_8 = MEM64(header + 0x78);
            t13 = System.DateTime.ToString((sp + 8), MEM64(x21));
            t14 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, t13, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteStringOrEmpty(writer, MEM64(header + 0x88));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteStringOrEmpty(writer, MEM64(header + 0x90));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteStringOrEmpty(writer, MEM64(header + 0x98));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteStringOrEmpty(writer, MEM64(header + 0xA0));
            return;
            L_1D80B1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D80B20 Offset: 0x1D80B20
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
