// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.SaveGame
// TypeDefIndex: 1713
// ============================================================================
namespace Pixelfactor.IP.Engine.SaveGame
{
    public static class SaveGameUtilities
    {
        // ---- Fields ----
        public static string HeaderDateFormat; // 0x0
        private const string backupFileName = "backup";
        public static string Extension; // 0x8
        public static string BackupExtension; // 0x10
        private const string saveGamesPath = "SaveGames";

        // ---- Methods ----

        // RVA: 0x206141C Offset: 0x206141C
        public static EngineSaveGameHeader LoadHeader(string savePath)
        {
            if ((*(0x3B0B666) & 1) != 0) {
                x19 = savePath;
                x20 = 0x3b0b000;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineSaveGameHeader));
                goto L_20614B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IO.BinaryReader));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineSaveGameHeader));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IO.FileInfo));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.HeaderReader2019));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.HeaderReader2043));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.HeaderReader));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelHeader));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Version));
            *(0x3B0B666) = 1;
            x20 = 0x3b0b000;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineSaveGameHeader));
            L_20614B8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2061AA0;
            Pixelfactor.IP.Engine.EngineSaveGameHeader.ctor(x0);
            MEM64(x0 + 0x20) = savePath;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), savePath);
            il2cpp_helper_0xB0EBB0(typeof(System.IO.FileInfo));
            if (x0 == 0) {
                x20 = x0;
                x21 = &slot(typeof(System.IO.FileInfo));
                goto L_2061AA0;
            }
            System.IO.FileInfo.ctor(x0, savePath);
            t1 = System.IO.FileInfo.get_Length(x0);
            MEM64(x0 + 0x28) = t1;
            t2 = System.IO.File.OpenRead(savePath);
            il2cpp_helper_0xB0EBB0(typeof(System.IO.BinaryReader));
            if (x0 == 0) {
                x20 = x0;
                x21 = t2;
                x22 = &slot(typeof(System.IO.BinaryReader));
                goto L_2061AA0;
            }
            System.IO.BinaryReader.ctor(x0, t2);
            t3 = Pixelfactor.IP.Engine.SaveGame.BinaryReaderExtensions.ReadVersion(x0);
            t4 = INDIRECT_CALL(MEM64(MEM64(x0) + 0x188))(x0, MEM64(MEM64(x0) + 0x190), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                x19 = x0;
                x20 = x0;
                x21 = t3;
                x22 = &slot(typeof(System.IO.BinaryReader));
                x23 = &slot(typeof(System.IDisposable));
                goto L_2061AA4;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(t4) + 0x208))(t4, 0, MEM64(MEM64(t4) + 0x210), x3, x4, x5, x6, x7);
            il2cpp_helper_0xB0EBB0(typeof(System.Version));
            if (x0 == 0) {
                x19 = x0;
                x20 = x0;
                x21 = t3;
                x22 = x0;
                x23 = &slot(typeof(System.IDisposable));
                goto L_2061AA8;
            }
            System.Version.ctor(x0, 1, 6, 2);
            t6 = System.Version.op_LessThan(t3, x0);
            if ((t6 & 1) == 0) {
                x19 = x0;
                x20 = x0;
                x21 = t3;
                x23 = &slot(typeof(System.IDisposable));
                x25 = &slot(typeof(System.Version));
                goto L_20615E4;
            }
            t7 = Pixelfactor.IP.Engine.SaveGame.LegacySaveGameHeaderReader.ReadHeader160(x0, x0);
            x0 = t7;
            x19 = x0;
            x20 = x0;
            x21 = t3;
            x23 = &slot(typeof(System.IDisposable));
            goto L_2061630;
            L_20615E4:
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_2061AB4;
            System.Version.ctor(x0, 1, 7, 0x15);
            t8 = System.Version.op_LessThan(x21, x0);
            if ((t8 & 1) == 0) goto L_2061648;
            t9 = Pixelfactor.IP.Engine.SaveGame.LegacySaveGameHeaderReader.ReadHeader162(x19, x20);
            x0 = t9;
            L_2061630:
            if ((x0 & 1) == 0) goto L_206163C;
            L_2061634:
            x22 = 0;
            goto L_20618E8;
            L_206163C:
            x20 = 0;
            x22 = 0;
            goto L_20618E8;
            L_2061648:
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_2061AB8;
            System.Version.ctor(x0, 2, 0, 0x2b);
            t10 = System.Version.op_LessThan(x21, x0);
            if ((t10 & 1) == 0) {
                x24 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelHeader));
                goto L_2061768;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.HeaderReader2019));
            if (x0 == 0) {
                x21 = x0;
                goto L_2061AC4;
            }
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.HeaderReader2019.ctor(x0);
            t11 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.HeaderReader2019.Read(x0, x19);
            if (t11 == 0) {
                x0 = t11;
                x21 = t11;
                goto L_2061ACC;
            }
            if (MEM8(MEM64(t11) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelHeader) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelHeader);
                x21 = t11;
                goto L_2061ABC;
            }
            if (MEM64((MEM64(MEM64(t11) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelHeader) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelHeader)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelHeader);
                x21 = t11;
                goto L_2061ABC;
            }
            MEM64(x20 + 0x10) = MEM64(t11 + 0x58);
            MEM64(x20 + 0x40) = MEM64(t11 + 0x68);
            IL2CPP_WRITE_BARRIER((x20 + 0x40), MEM64(t11 + 0x68));
            MEM32(x20 + 0x30) = MEM32(t11 + 0x3C);
            MEM8(x20 + 0x34) = MEM8(t11 + 0x28);
            MEM64(x20 + 0x38) = MEM64(t11 + 0x50);
            IL2CPP_WRITE_BARRIER((x20 + 0x38), MEM64(t11 + 0x50));
            MEM64(x20 + 0x68) = MEM64(t11 + 0x48);
            IL2CPP_WRITE_BARRIER((x20 + 0x68), MEM64(t11 + 0x48));
            MEM64(x20 + 0x70) = MEM64(t11 + 0x30);
            MEM64(x20 + 0x50) = MEM64(t11 + 0x10);
            IL2CPP_WRITE_BARRIER((x20 + 0x50), MEM64(t11 + 0x10));
            MEM64(x20 + 0x58) = MEM64(t11 + 0x20);
            IL2CPP_WRITE_BARRIER((x20 + 0x58), MEM64(t11 + 0x20));
            x21 = t11;
            goto L_20618BC;
            L_2061768:
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_2061AC8;
            System.Version.ctor(x0, 2, 0, 0x3a);
            t12 = System.Version.op_LessThan(x21, x0);
            if ((t12 & 1) == 0) goto L_206195C;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.HeaderReader2043));
            if (x0 == 0) goto L_2061AE0;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.HeaderReader2043.ctor(x0);
            t13 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.HeaderReader2043.Read(x0, x19);
            if (t13 == 0) {
                x0 = t13;
                goto L_2061AE4;
            }
            if (MEM8(MEM64(t13) + 0x12C) < MEM8(MEM64(x24) + 0x12C)) {
                x1 = MEM64(x24);
                x21 = t13;
                goto L_2061AD0;
            }
            if (MEM64((MEM64(MEM64(t13) + 0xC8) + MEM8(MEM64(x24) + 0x12C)) - 0x8) != MEM64(x24)) {
                x1 = MEM64(x24);
                x21 = t13;
                goto L_2061AD0;
            }
            MEM64(x20 + 0x90) = MEM64(t13 + 0x88);
            IL2CPP_WRITE_BARRIER((x20 + 0x90), MEM64(t13 + 0x88));
            MEM64(x20 + 0x98) = MEM64(t13 + 0x90);
            IL2CPP_WRITE_BARRIER((x20 + 0x98), MEM64(t13 + 0x90));
            MEM64(x20 + 0xA0) = MEM64(t13 + 0x98);
            IL2CPP_WRITE_BARRIER((x20 + 0xA0), MEM64(t13 + 0x98));
            MEM64(x20 + 0xA8) = MEM64(t13 + 0xA0);
            IL2CPP_WRITE_BARRIER((x20 + 0xA8), MEM64(t13 + 0xA0));
            MEM64(x20 + 0x10) = MEM64(t13 + 0x58);
            MEM64(x20 + 0x40) = MEM64(t13 + 0x68);
            IL2CPP_WRITE_BARRIER((x20 + 0x40), MEM64(t13 + 0x68));
            MEM32(x20 + 0x30) = MEM32(t13 + 0x3C);
            MEM8(x20 + 0x34) = MEM8(t13 + 0x28);
            MEM64(x20 + 0x38) = MEM64(t13 + 0x50);
            IL2CPP_WRITE_BARRIER((x20 + 0x38), MEM64(t13 + 0x50));
            MEM64(x20 + 0x68) = MEM64(t13 + 0x48);
            IL2CPP_WRITE_BARRIER((x20 + 0x68), MEM64(t13 + 0x48));
            MEM64(x20 + 0x70) = MEM64(t13 + 0x30);
            MEM64(x20 + 0x50) = MEM64(t13 + 0x10);
            IL2CPP_WRITE_BARRIER((x20 + 0x50), MEM64(t13 + 0x10));
            MEM64(x20 + 0x58) = MEM64(t13 + 0x20);
            IL2CPP_WRITE_BARRIER((x20 + 0x58), MEM64(t13 + 0x20));
            x21 = t13;
            L_20618BC:
            MEM32(x20 + 0x48) = MEM32(x21 + 0x40);
            MEM32(x20 + 0x60) = MEM32(x21 + 0x38);
            MEM8(x20 + 0x78) = MEM8(x21 + 0x70);
            MEM64(x20 + 0x88) = MEM64(x21 + 0x78);
            MEM64(x20 + 0x80) = MEM64(x21 + 0x80);
            x22 = 0;
            L_20618E8:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_2061918;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2061900:
            if (MEM64(x10 - 0x8) == x1) goto L_2061928;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2061900;
            }
            L_2061918:
            il2cpp_helper_0xB00148(x19);
            goto L_2061934;
            L_2061928:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2061934:
            t14 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x22 != 0) goto L_2061AAC;
            return x20;
            L_206195C:
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.HeaderReader));
            if (x0 == 0) goto L_2061AE8;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.HeaderReader.ctor(x0);
            t15 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.HeaderReader.Read(x0, x19);
            if (t15 == 0) {
                x0 = t15;
                goto L_2061AEC;
            }
            if (MEM8(MEM64(t15) + 0x12C) < MEM8(MEM64(x24) + 0x12C)) {
                x1 = MEM64(x24);
                x21 = t15;
                goto L_2061AD8;
            }
            if (MEM64((MEM64(MEM64(t15) + 0xC8) + MEM8(MEM64(x24) + 0x12C)) - 0x8) != MEM64(x24)) {
                x1 = MEM64(x24);
                x21 = t15;
                goto L_2061AD8;
            }
            MEM64(x20 + 0x90) = MEM64(t15 + 0x88);
            IL2CPP_WRITE_BARRIER((x20 + 0x90), MEM64(t15 + 0x88));
            MEM64(x20 + 0x98) = MEM64(t15 + 0x90);
            IL2CPP_WRITE_BARRIER((x20 + 0x98), MEM64(t15 + 0x90));
            MEM64(x20 + 0xA0) = MEM64(t15 + 0x98);
            IL2CPP_WRITE_BARRIER((x20 + 0xA0), MEM64(t15 + 0x98));
            MEM64(x20 + 0xA8) = MEM64(t15 + 0xA0);
            IL2CPP_WRITE_BARRIER((x20 + 0xA8), MEM64(t15 + 0xA0));
            MEM64(x20 + 0x10) = MEM64(t15 + 0x58);
            MEM64(x20 + 0x40) = MEM64(t15 + 0x68);
            IL2CPP_WRITE_BARRIER((x20 + 0x40), MEM64(t15 + 0x68));
            MEM32(x20 + 0x30) = MEM32(t15 + 0x3C);
            MEM8(x20 + 0x34) = MEM8(t15 + 0x28);
            MEM64(x20 + 0x38) = MEM64(t15 + 0x50);
            IL2CPP_WRITE_BARRIER((x20 + 0x38), MEM64(t15 + 0x50));
            MEM64(x20 + 0x68) = MEM64(t15 + 0x48);
            IL2CPP_WRITE_BARRIER((x20 + 0x68), MEM64(t15 + 0x48));
            MEM64(x20 + 0x70) = MEM64(t15 + 0x30);
            MEM64(x20 + 0x50) = MEM64(t15 + 0x10);
            IL2CPP_WRITE_BARRIER((x20 + 0x50), MEM64(t15 + 0x10));
            MEM64(x20 + 0x58) = MEM64(t15 + 0x20);
            IL2CPP_WRITE_BARRIER((x20 + 0x58), MEM64(t15 + 0x20));
            MEM32(x20 + 0x48) = MEM32(t15 + 0x40);
            MEM32(x20 + 0x60) = MEM32(t15 + 0x38);
            MEM8(x20 + 0x78) = MEM8(t15 + 0x70);
            MEM64(x20 + 0x88) = MEM64(t15 + 0x78);
            MEM64(x20 + 0x80) = MEM64(t15 + 0x80);
            x21 = t15;
            goto L_2061634;
            L_2061AA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2061AA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2061AA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2061AAC:
            il2cpp_helper_0xAF5570(x22);
            L_2061AB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2061AB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2061ABC:
            il2cpp_helper_0xB0EE7C(x21);
            L_2061AC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2061AC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2061ACC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2061AD0:
            il2cpp_helper_0xB0EE7C(x21);
            L_2061AD8:
            il2cpp_helper_0xB0EE7C(x21);
            L_2061AE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2061AE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2061AE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2061AEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2061B9C;
            L_2061B9C:
            if (x1 != 1) {
                x21 = x0;
                goto L_2061BBC;
            }
            t16 = __cxa_begin_catch(x0);
            t17 = __cxa_end_catch(t16);
            x0 = t17;
            x21 = x0;
            x22 = MEM64(t16);
            goto L_20618E8;
            L_2061BBC:
            x22 = 0;
            L_2061BC0:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_2061BF0;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2061BD8:
            if (MEM64(x10 - 0x8) == x1) goto L_2061C00;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2061BD8;
            }
            L_2061BF0:
            il2cpp_helper_0xB00148(x19);
            goto L_2061C0C;
            L_2061C00:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2061C0C:
            t18 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x22 != 0) goto L_2061C24;
            _Unwind_Resume(x21);
            L_2061C24:
            il2cpp_helper_0xAF5570(x22);
            x21 = x0;
            goto L_2061BC0;
        }

        // RVA: 0x2061C38 Offset: 0x2061C38
        public static bool CanFindHeaders(out EngineSaveGameHeader firstHeader)
        {
            if ((*(0x3B0B667) & 1) != 0) {
                x19 = firstHeader;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
                goto L_2061C6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
            *(0x3B0B667) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
            L_2061C6C:
            MEM64(firstHeader) = 0;
            IL2CPP_WRITE_BARRIER(firstHeader, 0);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2061C8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_2061C8C:
            t1 = Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities.FindFirstValidGameHeader();
            MEM64(firstHeader) = t1;
            IL2CPP_WRITE_BARRIER(firstHeader, t1);
            return (MEM64(firstHeader) != 0 ? 1 : 0);
        }

        // RVA: 0x2061F7C Offset: 0x2061F7C
        public static EngineSaveGameHeader GetMostRecentSaveGame()
        {
            if ((*(0x3B0B668) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
                goto L_2061FEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<EngineSaveGameHeader>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderByDescending<EngineSaveGameHeader, DateTime>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<EngineSaveGameHeader, DateTime>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities.<>c.<GetMostRecentSaveGame>b__7_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities.<>c));
            *(0x3B0B668) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
            L_2061FEC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities.<>c));
                goto L_2062004;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities.<>c));
            L_2062004:
            t1 = Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities.FindSavedGameHeaders(0);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = t1;
                x8 = MEM64(x22);
                goto L_2062028;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = t1;
            x8 = MEM64(x22);
            L_2062028:
            if (MEM64(MEM64(x8 + 0xB8) + 0x8) != 0) {
                x20 = MEM64(MEM64(x8 + 0xB8) + 0x8);
                goto L_2062094;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<EngineSaveGameHeader, DateTime>));
                goto L_2062050;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x20 = &slot(typeof(System.Func<EngineSaveGameHeader, DateTime>));
            x8 = MEM64(x22);
            L_2062050:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_20620C8;
            System.Func<object, DateTime>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities.<>c.<GetMostRecentSaveGame>b__7_0()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x8), x0);
            x20 = x0;
            L_2062094:
            System.Linq.Enumerable.OrderByDescending<object, DateTime>(x19, x20);
            return System.Linq.Enumerable.FirstOrDefault<object>(x0); // tail call
            L_20620C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20620CC Offset: 0x20620CC
        public static EngineSaveGameHeader[] FindSavedGameHeaders(bool includeIncompatibleVersions = False)
        {
            if ((*(0x3B0B669) & 1) != 0) {
                x19 = &slot(typeof(System.Collections.Generic.List<EngineSaveGameHeader>));
                x20 = includeIncompatibleVersions;
                goto L_2062174;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<string>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<string>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<string>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<EngineSaveGameHeader>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<string>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<EngineSaveGameHeader>.ToArray()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<EngineSaveGameHeader>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<EngineSaveGameHeader>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
            *(0x3B0B669) = 1;
            x19 = &slot(typeof(System.Collections.Generic.List<EngineSaveGameHeader>));
            L_2062174:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_206239C;
            System.Collections.Generic.List<object>.ctor(x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities);
                x19 = x0;
                x27 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
                goto L_20621B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
            x19 = x0;
            x27 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
            L_20621B4:
            t1 = Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities.GetOrderedSaveGames();
            if (t1 == 0) {
                x0 = t1;
                goto L_206239C;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(t1);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<string>.MoveNext()));
            x22 = &slot(methodof(System.Collections.Generic.List<EngineSaveGameHeader>.Add()));
            x28 = &slot(methodof(System.Collections.Generic.List<EngineSaveGameHeader>.ToArray()));
            L_2062210:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2062360;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) goto L_2062234;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_2062234:
            t4 = Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities.LoadHeader(x26);
            if (t4 == 0) {
                x0 = t4;
                goto L_2062210;
            }
            t5 = Pixelfactor.IP.Engine.EngineSaveGameHeader.get_CanBeLoaded(t4);
            if (((t5 | includeIncompatibleVersions) & 1) == 0) {
                x0 = t5;
                goto L_2062210;
            }
            MEM32(x19 + 0x1C) = (MEM32(x19 + 0x1C) + 1);
            if (MEM64(x19 + 0x10) == 0) {
                x0 = t5;
                x25 = t4;
                goto L_2062398;
            }
            if (MEM64(x19 + 0x18) >= MEM32(MEM64(x19 + 0x10) + 0x18)) {
                x25 = t4;
                x9 = MEM64(x22);
                goto L_206229C;
            }
            MEM32(x19 + 0x18) = (MEM64(x19 + 0x18) + 1);
            MEM64((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20) = t4;
            IL2CPP_WRITE_BARRIER(((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20), t4);
            goto L_2062210;
            L_206229C:
            System.Collections.Generic.List<object>.AddWithResize(x19, x25);
            goto L_2062210;
            L_2062360:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_206236C:
            t6 = System.Collections.Generic.List<object>.ToArray(x19);
            return t6;
            L_2062398:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_206239C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            t7 = __cxa_allocate_exception(8);
            MEM64(t7) = MEM64(x25);
            t8 = __cxa_throw(t7);
            x0 = t8;
            goto L_20623CC;
            L_20623CC:
            local_0 = x0;
            t9 = __cxa_end_catch(x0);
            x0 = t9;
            x25 = x1;
            goto L_20623F0;
            L_20623F0:
            if (x25 != 1) goto L_2062420;
            t10 = __cxa_begin_catch(x0);
            t11 = __cxa_end_catch(t10);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t10) == 0) goto L_206236C;
            il2cpp_helper_0xAF5570(MEM64(t10));
            L_2062420:
            x20 = 0;
            goto L_206242C;
            L_206242C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_2062444;
            _Unwind_Resume(x0);
            L_2062444:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2061CB8 Offset: 0x2061CB8
        public static EngineSaveGameHeader FindFirstValidGameHeader()
        {
            if ((*(0x3B0B66A) & 1) != 0) {
                x27 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
                goto L_2061D2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<string>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<string>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<string>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<string>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
            *(0x3B0B66A) = 1;
            x27 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
            L_2061D2C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x0 = MEM64(x27);
                goto L_2061D44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_2061D44:
            t1 = Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities.GetOrderedSaveGames();
            if (t1 == 0) {
                x0 = t1;
                goto L_2061EC0;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(t1);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<string>.Dispose()));
            x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<string>.MoveNext()));
            L_2061DA4:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2061E7C;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) goto L_2061DC8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_2061DC8:
            t4 = Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities.LoadHeader(x23);
            if (t4 == 0) {
                x0 = t4;
                goto L_2061DA4;
            }
            x0 = t4;
            x24 = t4;
            goto L_2061E88;
            L_2061E7C:
            x19 = 7;
            x24 = 0;
            goto L_2061E8C;
            L_2061E88:
            x19 = 6;
            L_2061E8C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_2061E98:
            return (x19 == 6 ? x24 : 0);
            L_2061EC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            t5 = __cxa_allocate_exception(8);
            MEM64(t5) = MEM64(x24);
            t6 = __cxa_throw(t5);
            x0 = t6;
            goto L_2061EF8;
            L_2061EF8:
            t7 = __cxa_end_catch(x0);
            x0 = t7;
            x24 = x0;
            x25 = x1;
            goto L_2061F14;
            L_2061F14:
            if (x25 != x29) goto L_2061F44;
            t8 = __cxa_begin_catch(x24);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t8) != 0) {
                x19 = MEM64(t8);
                goto L_2061F4C;
            }
            x19 = MEM64(t8);
            x24 = 0;
            goto L_2061E98;
            L_2061F44:
            x19 = 0;
            goto L_2061F58;
            L_2061F4C:
            il2cpp_helper_0xAF5570(x19);
            x24 = x0;
            L_2061F58:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x19 != 0) goto L_2061F70;
            _Unwind_Resume(x24);
            L_2061F70:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20629B8 Offset: 0x20629B8
        public static bool TryLoadLastSavedGame(ScenarioLoaderUI loader)
        {
            if ((*(0x3B0B66B) & 1) != 0) {
                x19 = loader;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
                goto L_20629EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
            *(0x3B0B66B) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
            L_20629EC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20629FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20629FC:
            t1 = Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities.GetMostRecentSaveGame();
            if (t1 == 0) {
                x0 = t1;
                goto L_2062A20;
            }
            if (loader == 0) {
                x0 = t1;
                goto L_2062A2C;
            }
            return Pixelfactor.IP.UI.ScenarioLoaderUI.TryLoadScenario(loader, t1); // tail call
            L_2062A20:
            return x0;
            L_2062A2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2062A30 Offset: 0x2062A30
        public static string GetSaveDirectory()
        {
            if ((*(0x3B0B66C) & 1) != 0) {
                x19 = &slot(typeof(System.IO.Path));
                goto L_2062A6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IO.Path));
            IL2CPP_RUNTIME_CLASS_INIT("SaveGames" /* string literal */);
            *(0x3B0B66C) = 1;
            x19 = &slot(typeof(System.IO.Path));
            L_2062A6C:
            t1 = UnityEngine.Application.get_persistentDataPath();
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x19 = t1;
                x20 = &slot("SaveGames" /* string literal */);
                goto L_2062A94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x19 = t1;
            x20 = &slot("SaveGames" /* string literal */);
            L_2062A94:
            return System.IO.Path.Combine(x19, MEM64(x20)); // tail call
        }

        // RVA: 0x2062AAC Offset: 0x2062AAC
        public static string GetSavePath(string saveFileName, bool ensureUnique)
        {
            if ((*(0x3B0B66D) & 1) != 0) {
                x1 = ensureUnique;
                x19 = saveFileName;
                x20 = ensureUnique;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
                goto L_2062AE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
            *(0x3B0B66D) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
            L_2062AE8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2062AFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2062AFC:
        }

        // RVA: 0x2062B1C Offset: 0x2062B1C
        public static string GetSavePath(string saveFileName, string extension, bool ensureUnique)
        {
            if ((*(0x3B0B66E) & 1) != 0) {
                x19 = extension;
                x20 = saveFileName;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
                x22 = &slot("." /* string literal */);
                x23 = ensureUnique;
                goto L_2062B9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IO.Path));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
            IL2CPP_RUNTIME_CLASS_INIT("{0}({1}).{2}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("." /* string literal */);
            *(0x3B0B66E) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
            x22 = &slot("." /* string literal */);
            L_2062B9C:
            t1 = System.String.Concat(saveFileName, MEM64(x22), extension);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = t1;
                x22 = t1;
                goto L_2062BC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x22 = t1;
            L_2062BC8:
            t2 = Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities.GetSaveDirectory();
            if ((ensureUnique & 1) == 0) {
                x21 = t2;
                x24 = &slot(typeof(System.IO.Path));
                goto L_2062C7C;
            }
            if (MEM32(typeof(System.IO.Path) + 0xE0) != 0) {
                x21 = t2;
                x24 = &slot(typeof(System.IO.Path));
                goto L_2062BEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.IO.Path));
            x21 = t2;
            x24 = &slot(typeof(System.IO.Path));
            L_2062BEC:
            t3 = System.IO.Path.Combine(x21, x22);
            t4 = System.IO.File.Exists(t3);
            if ((t4 & 1) == 0) goto L_2062C7C;
            x23 = &slot(typeof(int));
            x25 = &slot("{0}({1}).{2}" /* string literal */);
            x26 = 1;
            L_2062C1C:
            local_c = x26;
            il2cpp_helper_0xB0EA88(MEM64(x23));
            t5 = System.String.Format(MEM64(x25), saveFileName, x0, extension);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = t5;
                x26 = (x26 + 1);
                goto L_2062C60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = t5;
            x26 = (x26 + 1);
            L_2062C60:
            t6 = System.IO.Path.Combine(x21, x22);
            t7 = System.IO.File.Exists(t6);
            if ((t7 & 1) != 0) goto L_2062C1C;
            L_2062C7C:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_2062C8C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_2062C8C:
            t8 = System.IO.Path.Combine(x21, x22);
            return t8;
        }

        // RVA: 0x2062CB4 Offset: 0x2062CB4
        public static void BackupSaveFile(string savePath)
        {
            if ((*(0x3B0B66F) & 1) != 0) {
                x19 = savePath;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
                x22 = &slot("{0}" /* string literal */);
                x23 = &slot("backup" /* string literal */);
                goto L_2062D2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
            IL2CPP_RUNTIME_CLASS_INIT("{0}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("backup" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Backed up old save game to: " /* string literal */);
            *(0x3B0B66F) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
            x22 = &slot("{0}" /* string literal */);
            x23 = &slot("backup" /* string literal */);
            L_2062D2C:
            t1 = System.String.Format(MEM64(x22), MEM64(x23));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t1;
                x8 = MEM64(x21);
                goto L_2062D58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t1;
            x8 = MEM64(x21);
            L_2062D58:
            t2 = Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities.GetSavePath(x20, MEM64(MEM64(x8 + 0xB8) + 0x10), 0);
            t3 = System.IO.File.Exists(t2);
            if ((t3 & 1) == 0) {
                x20 = t2;
                x21 = &slot(typeof(UnityEngine.Debug));
                x22 = &slot("Backed up old save game to: " /* string literal */);
                goto L_2062D98;
            }
            System.IO.File.Delete(t2);
            x20 = t2;
            x21 = &slot(typeof(UnityEngine.Debug));
            x22 = &slot("Backed up old save game to: " /* string literal */);
            L_2062D98:
            System.IO.File.Copy(savePath, x20);
            t4 = System.String.Concat(MEM64(x22), x20);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t4;
                goto L_2062DD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t4;
            L_2062DD0:
            UnityEngine.Debug.Log(x20);
            System.IO.File.Delete(savePath); // tail call
            return;
        }

        // RVA: 0x2062DF4 Offset: 0x2062DF4
        public static bool IsHeaderFileNameValid(string fileName)
        {
            if ((*(0x3B0B670) & 1) != 0) {
                x0 = fileName;
                x19 = fileName;
                goto L_2062E20;
            }
            IL2CPP_RUNTIME_CLASS_INIT("backup" /* string literal */);
            *(0x3B0B670) = 1;
            L_2062E20:
            if (fileName == 0) goto L_2062E50;
            t1 = System.String.Contains(fileName, "backup" /* string literal */);
            return ((-t1) & 1);
            L_2062E50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2062450 Offset: 0x2062450
        public static List<string> GetOrderedSaveGames()
        {
            if ((*(0x3B0B671) & 1) != 0) {
                x19 = 0x3b0b000;
                x20 = &slot(typeof(System.Collections.Generic.List<string>));
                goto L_206252C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderByDescending<string, DateTime>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<string, DateTime>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<string>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<string>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<string>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<string>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<string>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IO.Path));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities.<>c.<GetOrderedSaveGames>b__16_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("." /* string literal */);
            *(0x3B0B671) = 1;
            x19 = 0x3b0b000;
            x20 = &slot(typeof(System.Collections.Generic.List<string>));
            L_206252C:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_20628E0;
            System.Collections.Generic.List<object>.ctor(x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities);
                x19 = x0;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
                goto L_2062564;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
            x19 = x0;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
            L_2062564:
            t1 = Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities.GetSaveDirectory();
            t2 = System.IO.Directory.Exists(t1);
            if ((t2 & 1) == 0) goto L_20628BC;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x21 = t1;
                x22 = &slot("." /* string literal */);
                x25 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities.<>c));
                goto L_206259C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x21 = t1;
            x22 = &slot("." /* string literal */);
            x25 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities.<>c));
            L_206259C:
            t3 = System.String.Concat(MEM64(x22), MEM64(MEM64(x0 + 0xB8) + 0x8));
            t4 = System.IO.Directory.GetFiles(x21);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = t4;
                x22 = t3;
                x8 = MEM64(x25);
                goto L_20625DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = t4;
            x22 = t3;
            x8 = MEM64(x25);
            L_20625DC:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x23 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_2062648;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x23 = &slot(typeof(System.Func<string, DateTime>));
                goto L_2062604;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x23 = &slot(typeof(System.Func<string, DateTime>));
            x8 = MEM64(x25);
            L_2062604:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) {
                x24 = MEM64(MEM64(x8 + 0xB8));
                goto L_20628E0;
            }
            System.Func<object, DateTime>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities.<>c.<GetOrderedSaveGames>b__16_0()));
            MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x25) + 0xB8) + 0x10), x0);
            x23 = x0;
            x24 = MEM64(MEM64(x8 + 0xB8));
            L_2062648:
            t5 = System.Linq.Enumerable.OrderByDescending<object, DateTime>(x20, x23);
            if (t5 == 0) {
                x0 = t5;
                goto L_20628E0;
            }
            if (MEM16(MEM64(t5) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<string>);
                x20 = t5;
                goto L_20626A0;
            }
            x0 = t5;
            x1 = typeof(System.Collections.Generic.IEnumerable<string>);
            x10 = (MEM64(MEM64(t5) + 0xB0) + 8);
            x20 = t5;
            x8 = MEM64(t5);
            x9 = MEM16(MEM64(t5) + 0x12A);
            L_2062688:
            if (MEM64(x10 - 0x8) == x1) goto L_20626B0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2062688;
            }
            L_20626A0:
            il2cpp_helper_0xB00148(x20);
            goto L_20626BC;
            L_20626B0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20626BC:
            t6 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t6 == 0) {
                x0 = t6;
                x20 = t6;
                x24 = &slot(typeof(System.IDisposable));
                goto L_20628E4;
            }
            x0 = t6;
            x20 = t6;
            x24 = &slot(typeof(System.IDisposable));
            x25 = &slot(typeof(System.Collections.IEnumerator));
            x26 = &slot(typeof(System.Collections.Generic.IEnumerator<string>));
            x27 = &slot(typeof(System.IO.Path));
            x28 = &slot(methodof(System.Collections.Generic.List<string>.Add()));
            L_20626F8:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_2062728;
            }
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_2062710:
            if (MEM64(x10 - 0x8) == x1) goto L_2062738;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2062710;
            }
            L_2062728:
            il2cpp_helper_0xB00148(x20);
            goto L_2062744;
            L_2062738:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2062744:
            t7 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_2062858;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x26);
                goto L_2062784;
            }
            x0 = t7;
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_206276C:
            if (MEM64(x10 - 0x8) == x1) goto L_2062794;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_206276C;
            }
            L_2062784:
            il2cpp_helper_0xB00148(x20);
            goto L_20627A0;
            L_2062794:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20627A0:
            t8 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x23 = t8;
                goto L_20627C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x23 = t8;
            L_20627C0:
            t9 = System.IO.Path.GetExtension(x23);
            t10 = System.String.op_Equality(t9, x22);
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_20626F8;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) goto L_20627EC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_20627EC:
            t11 = System.IO.Path.Combine(x21, x23);
            MEM32(x19 + 0x1C) = (MEM32(x19 + 0x1C) + 1);
            if (MEM64(x19 + 0x10) == 0) {
                x0 = t11;
                x1 = t11;
                goto L_20628DC;
            }
            if (MEM64(x19 + 0x18) >= MEM32(MEM64(x19 + 0x10) + 0x18)) {
                x1 = t11;
                x9 = MEM64(x28);
                goto L_2062840;
            }
            MEM32(x19 + 0x18) = (MEM64(x19 + 0x18) + 1);
            MEM64((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20) = t11;
            IL2CPP_WRITE_BARRIER(((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20), t11);
            goto L_20626F8;
            L_2062840:
            System.Collections.Generic.List<object>.AddWithResize(x19, x1);
            goto L_20626F8;
            L_2062858:
            x21 = 0;
            L_206285C:
            if (x20 == 0) goto L_20628B8;
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_2062890;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_2062878:
            if (MEM64(x10 - 0x8) == x1) goto L_20628A0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2062878;
            }
            L_2062890:
            il2cpp_helper_0xB00148(x20);
            goto L_20628AC;
            L_20628A0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20628AC:
            t12 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_20628B8:
            if (x21 != 0) goto L_20628E8;
            L_20628BC:
            return x19;
            L_20628DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20628E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20628E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20628E8:
            il2cpp_helper_0xAF5570(x21);
            goto L_2062914;
            L_2062914:
            if (x1 != 1) {
                x22 = x0;
                goto L_2062934;
            }
            t13 = __cxa_begin_catch(x0);
            t14 = __cxa_end_catch(t13);
            x0 = t14;
            x21 = MEM64(t13);
            goto L_206285C;
            L_2062934:
            if (x20 == 0) {
                x21 = 0;
                goto L_2062994;
            }
            x21 = 0;
            L_206293C:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_206296C;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_2062954:
            if (MEM64(x10 - 0x8) == x1) goto L_206297C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2062954;
            }
            L_206296C:
            il2cpp_helper_0xB00148(x20);
            goto L_2062988;
            L_206297C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2062988:
            t15 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2062994:
            if (x21 != 0) goto L_20629A0;
            _Unwind_Resume(x22);
            L_20629A0:
            il2cpp_helper_0xAF5570(x21);
            if (x20 != 0) {
                x22 = x0;
                goto L_206293C;
            }
            x22 = x0;
            goto L_2062994;
        }

        // RVA: 0x2062E54 Offset: 0x2062E54
        public static Unit CreateUnit(EngineASX engine, int id, int unitClassId, int sectorId)
        {
            if ((*(0x3B0B672) & 1) != 0) {
                x0 = engine;
                x1 = id;
                x19 = sectorId;
                x2 = unitClassId;
                x20 = engine;
                x21 = id;
                x22 = unitClassId;
                x3 = sectorId;
                goto L_2062ED0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("EngineIO: Unknown unitclass UniqueID: \"{0}\"" /* string literal */);
            *(0x3B0B672) = 1;
            L_2062ED0:
            if (engine == 0) goto L_2063024;
            t1 = Pixelfactor.IP.Engine.EngineASX.GetUnitClassById(engine, unitClassId);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x23 = t1;
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_2062F04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x23 = t1;
            x24 = &slot(typeof(UnityEngine.Object));
            L_2062F04:
            t2 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t2 & 1) == 0) goto L_2062FA8;
            if (x23 == 0) {
                x0 = t2;
                goto L_2063024;
            }
            if (MEM64(x23 + 0xC8) == 0) {
                x0 = MEM64(x23 + 0xC8);
                goto L_2063024;
            }
            t3 = UnityEngine.Component.get_gameObject(MEM64(x23 + 0xC8));
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = t3;
                x23 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
                goto L_2062F4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = t3;
            x23 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            L_2062F4C:
            t4 = UnityEngine.Object.Instantiate<object>(x22);
            if (t4 == 0) {
                x0 = t4;
                goto L_2063024;
            }
            t5 = UnityEngine.GameObject.GetComponent<object>(t4);
            if (t5 == 0) {
                x0 = t5;
                goto L_2063024;
            }
            MEM32(t5 + 0xD8) = id;
            Pixelfactor.IP.Engine.Unit.Init(t5, 1);
            t6 = Pixelfactor.IP.Engine.EngineASX.GetSectorById(engine, sectorId);
            Pixelfactor.IP.Engine.SectorObject.set_Sector(t5, t6);
            x22 = t5;
            goto L_206300C;
            L_2062FA8:
            local_c = x22;
            il2cpp_helper_0xB0EA88(typeof(int));
            t7 = System.String.Format("EngineIO: Unknown unitclass UniqueID: \"{0}\"" /* string literal */, x0);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = t7;
                goto L_2062FFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = t7;
            L_2062FFC:
            UnityEngine.Debug.LogError(x19);
            x22 = 0;
            L_206300C:
            return x22;
            L_2063024:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2063028 Offset: 0x2063028
        public static FleetOrder CreateFleetOrderFromType(FleetOrderType objectiveType)
        {
            if ((*(0x3B0B673) & 1) != 0) {
                x19 = objectiveType;
                x8 = *(0x3B0B673);
                goto L_2063204;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<AttackFleetOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<AttackTargetOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<AutonomousBountyHunterOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<AutonomousRoamLocationsOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<AutonomousTradeOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<AutonomousTransportPassengersOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<BuildStationOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ClaimUnitOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<CollectCargoOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<DisposeCargoOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<DockOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<EnterWormholeOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ExploreOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ExploreSectorOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<JoinFleetOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ManualRearmOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ManualRepairFleetOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ManualSellShipOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ManualTradeOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<MineOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<MoveToNearestFriendlyStationOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<MoveToOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<MoveToSectorOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<PatrolOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<PatrolPathOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ProtectOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<RearmAtNearestOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<RepairAtNearestStationOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ReturnToBaseOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ScavengeOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<SellCargoOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<SellShipAtNearestOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<TowOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<TradeOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<UndockOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<WaitForAutoRepairOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<WaitOrder>()));
            *(0x3B0B673) = 1;
            x8 = 1;
            L_2063204:
            if ((objectiveType - 1) >= 0x26) goto L_206323C;
            if (((0x3fffffbfff >> (objectiveType - 1)) & 1) == 0) goto L_206323C;
            return Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(); // tail call
            L_206323C:
            local_c = objectiveType;
            il2cpp_helper_0xB0E95C(typeof(int));
            il2cpp_helper_0xB0EA88(x0);
            local_8 = objectiveType;
            il2cpp_helper_0xB0E95C(typeof(Pixelfactor.IP.Common.FleetOrders.FleetOrderType));
            il2cpp_helper_0xB0EA88(x0);
            il2cpp_helper_0xB0E95C("Cannot create order of type: {0} {1}" /* string literal */);
            t1 = System.String.Format(x0, x0, x0);
            il2cpp_helper_0xB0E95C(typeof(System.NotImplementedException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            System.NotImplementedException.ctor(x0, t1);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities.CreateFleetOrderFromType()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x20632D4 Offset: 0x20632D4
        public static void MatchCargoCapacityToPrefab(UnitComponentHolder unitComponents)
        {
            if ((*(0x3B0B674) & 1) != 0) {
                x0 = unitComponents;
                x19 = unitComponents;
                goto L_206330C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<UnitComponentHolder>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B674) = 1;
            L_206330C:
            if (unitComponents == 0) goto L_2063384;
            t1 = Pixelfactor.IP.Engine.UnitComponentHolder.get_UnitClass(unitComponents);
            if (t1 == 0) {
                x0 = t1;
                goto L_2063384;
            }
            if (MEM64(t1 + 0xC8) == 0) {
                x0 = MEM64(t1 + 0xC8);
                goto L_2063384;
            }
            t2 = UnityEngine.Component.GetComponent<object>(MEM64(t1 + 0xC8));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t2;
                goto L_2063358;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t2;
            L_2063358:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_2063378;
            if (x20 == 0) {
                x0 = t3;
                goto L_2063384;
            }
            MEM32(unitComponents + 0xD0) = MEM32(x20 + 0xD0);
            L_2063378:
            return;
            L_2063384:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2063388 Offset: 0x2063388
        public static TriggerBase CreateTriggerFromType(TriggerType triggerType)
        {
            local_c = triggerType;
            il2cpp_helper_0xB0E95C(typeof(Pixelfactor.IP.Common.Triggers.TriggerType));
            il2cpp_helper_0xB0EA88(x0);
            il2cpp_helper_0xB0E95C("Unknown trigger type {0}" /* string literal */);
            t1 = System.String.Format(x0, x0);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            System.Exception.ctor(x0, t1);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities.CreateTriggerFromType()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x2063408 Offset: 0x2063408
        private static void .cctor()
        {
            if ((*(0x3B0B675) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
                x20 = &slot("bak" /* string literal */);
                x21 = &slot("dat" /* string literal */);
                x22 = &slot("yyyy-MM-dd HH-mm-ss" /* string literal */);
                goto L_2063478;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
            IL2CPP_RUNTIME_CLASS_INIT("dat" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("bak" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("yyyy-MM-dd HH-mm-ss" /* string literal */);
            *(0x3B0B675) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
            x20 = &slot("bak" /* string literal */);
            x21 = &slot("dat" /* string literal */);
            x22 = &slot("yyyy-MM-dd HH-mm-ss" /* string literal */);
            L_2063478:
            MEM64(MEM64(MEM64(x19) + 0xB8)) = MEM64(x22);
            IL2CPP_WRITE_BARRIER(MEM64(MEM64(x19) + 0xB8), MEM64(x22));
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x8) = MEM64(x21);
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x8), MEM64(x21));
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x10) = MEM64(x20);
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x10), MEM64(x20)); // tail call
            return;
        }
    }
}
