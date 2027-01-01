// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.SaveGame
// TypeDefIndex: 1688
// ============================================================================
namespace Pixelfactor.IP.Engine.SaveGame
{
    public static class EngineIO
    {
        // ---- Fields ----
        public static Version SaveVersion; // 0x0
        public static Version MinCompatibleSaveVersion; // 0x8

        // ---- Methods ----

        // RVA: 0x2028BFC Offset: 0x2028BFC
        public static void AutoSave(EngineASX engine)
        {
            if ((*(0x3B0B538) & 1) != 0) {
                x19 = engine;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO));
                x21 = 0x3b0b000;
                goto L_2028C6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT("AutoSave" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Autosave failed" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("autosave_num" /* string literal */);
            *(0x3B0B538) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO));
            x21 = 0x3b0b000;
            L_2028C6C:
            local_c = 0;
            local_0 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_2028C84;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_2028C84:
            Pixelfactor.IP.Engine.SaveGame.EngineIO.TryDeletePreviousSaveFileWhenPermadeath(engine);
            if (engine == 0) goto L_2028EE4;
            if (MEM64(engine + 0x678) == 0) {
                x0 = MEM64(engine + 0x678);
                goto L_2028EE4;
            }
            t1 = Pixelfactor.IP.Engine.WorldBase.get_ScenarioOptions(MEM64(engine + 0x678));
            if (t1 == 0) {
                x0 = t1;
                goto L_2028EE4;
            }
            if (MEM8(t1 + 0x24) == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x22 = 0x3b07000;
                x24 = &slot("Autosave failed" /* string literal */);
                goto L_2028D70;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.GetSaveFileName(engine);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t2;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x22 = 0x3b07000;
                x24 = &slot("Autosave failed" /* string literal */);
                goto L_2028CE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t2;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x22 = 0x3b07000;
            x24 = &slot("Autosave failed" /* string literal */);
            L_2028CE4:
            t3 = Pixelfactor.IP.Engine.SaveGame.EngineIO.SaveWithValidation(engine, x20, 0, sp);
            if ((t3 & 1) != 0) goto L_2028ECC;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2028D0C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2028D0C:
            if (MEM8(x22 + 0xB16) != 0) goto L_2028D28;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_2028D28:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2028D3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2028D3C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2028EE8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x160) == 0) goto L_2028EEC;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x160) + 0x60) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x160) + 0x60);
                goto L_2028EF0;
            }
            Pixelfactor.IP.UI.HudQuickMsg.AddMessage(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x160) + 0x60), MEM64(x24), 0, 0);
            goto L_2028ECC;
            L_2028D70:
            t4 = UnityEngine.PlayerPrefs.GetInt("autosave_num" /* string literal */, 0);
            local_c = t4;
            t5 = System.Int32.ToString((sp + 12));
            t6 = System.String.Concat("AutoSave" /* string literal */, t5);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t6;
                x23 = &slot("autosave_num" /* string literal */);
                goto L_2028DCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t6;
            x23 = &slot("autosave_num" /* string literal */);
            L_2028DCC:
            t7 = Pixelfactor.IP.Engine.SaveGame.EngineIO.SaveWithValidation(engine, x20, 1, sp);
            if ((t7 & 1) != 0) goto L_2028E54;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2028DF4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2028DF4:
            if (MEM8(x22 + 0xB16) != 0) goto L_2028E10;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_2028E10:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2028E24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2028E24:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2028EF4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x160) == 0) goto L_2028EF8;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x160) + 0x60) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x160) + 0x60);
                goto L_2028EFC;
            }
            Pixelfactor.IP.UI.HudQuickMsg.AddMessage(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x160) + 0x60), MEM64(x24), 0, 0);
            L_2028E54:
            local_c = (t4 + 1);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = (t4 + 1);
                goto L_2028E70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = (t4 + 1);
            L_2028E70:
            if (MEM8(x22 + 0xB16) != 0) goto L_2028E8C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_2028E8C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2028EA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2028EA0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2028EE4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_2028EE4;
            UnityEngine.PlayerPrefs.SetInt(MEM64(x23), (x19 - ((x19 / MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x224)) * MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x224))));
            L_2028ECC:
            return;
            L_2028EE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2028EE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2028EEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2028EF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2028EF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2028EF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2028EFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2028F14;
            L_2028F14:
            if (x1 != 1) {
                x19 = x0;
                goto L_2028FE8;
            }
            t8 = __cxa_begin_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(object));
            il2cpp_helper_0xB0EEE4(x0);
            if ((x0 & 1) == 0) {
                x19 = t8;
                goto L_2028F50;
            }
            __cxa_end_catch(x0);
            x19 = t8;
            goto L_2028E54;
            L_2028F50:
            t9 = __cxa_allocate_exception(8);
            MEM64(t9) = MEM64(x19);
            t10 = __cxa_throw(t9);
            x0 = t10;
            goto L_2028FE0;
            L_2028FE0:
            __cxa_end_catch(x0);
            x19 = x0;
            L_2028FE8:
            t11 = _Unwind_Resume(x19);
            il2cpp_helper_0x8B290C(t11);
        }

        // RVA: 0x20295CC Offset: 0x20295CC
        public static bool Save(EngineASX engine, out string errorMessage)
        {
            if ((*(0x3B0B539) & 1) != 0) {
                x1 = errorMessage;
                x19 = errorMessage;
                x20 = engine;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO));
                goto L_2029608;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO));
            *(0x3B0B539) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO));
            L_2029608:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2029618;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2029618:
            Pixelfactor.IP.Engine.SaveGame.EngineIO.TryDeletePreviousSaveFileWhenPermadeath(engine);
            if (engine == 0) goto L_2029664;
            if (MEM64(engine + 0x678) == 0) goto L_2029664;
            MEM32(MEM64(engine + 0x678) + 0x12C) = (MEM32(MEM64(engine + 0x678) + 0x12C) + 1);
            t1 = Pixelfactor.IP.Engine.EngineASX.GetSaveFileName(engine);
            return Pixelfactor.IP.Engine.SaveGame.EngineIO.SaveWithValidation(engine, t1, 0, errorMessage); // tail call
            L_2029664:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2029668 Offset: 0x2029668
        private static void SaveToFile(EngineASX engine, SavedGame savedGame, string saveFileName, bool isAutoSave, out string savePath)
        {
            if ((*(0x3B0B53A) & 1) != 0) {
                x19 = savedGame;
                x2 = saveFileName;
                x20 = savePath;
                x21 = engine;
                x22 = saveFileName;
                x23 = isAutoSave;
                x24 = 0x3b0b000;
                x3 = isAutoSave;
                x4 = savePath;
                goto L_202970C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IO.BinaryWriter));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.HeaderWriter));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter));
            IL2CPP_RUNTIME_CLASS_INIT("Start save game to: " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saving complete..." /* string literal */);
            *(0x3B0B53A) = 1;
            x24 = 0x3b0b000;
            L_202970C:
            MEM64(savePath) = 0;
            IL2CPP_WRITE_BARRIER(savePath, 0);
            if (engine == 0) goto L_2029AB0;
            if (MEM64(engine + 0x678) == 0) goto L_2029AB0;
            MEM8(MEM64(engine + 0x678) + 0xB0) = 1;
            if (MEM32(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO);
                x24 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
                goto L_2029750;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO));
            x24 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
            L_2029750:
            Pixelfactor.IP.Engine.SaveGame.EngineIO.CreateSaveDirectoryIfRequired();
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_2029764;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_2029764:
            t1 = Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities.GetSavePath(saveFileName, ((-isAutoSave) & 1));
            MEM64(savePath) = t1;
            IL2CPP_WRITE_BARRIER(savePath, t1);
            t2 = System.IO.File.Exists(MEM64(savePath));
            if ((t2 & 1) == 0) goto L_20297B8;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = MEM64(savePath);
                goto L_20297AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = MEM64(savePath);
            L_20297AC:
            Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities.BackupSaveFile(x22);
            L_20297B8:
            t3 = System.String.Concat("Start save game to: " /* string literal */, MEM64(savePath));
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x22 = t3;
                x23 = &slot(typeof(UnityEngine.Debug));
                goto L_20297F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x22 = t3;
            x23 = &slot(typeof(UnityEngine.Debug));
            L_20297F0:
            UnityEngine.Debug.Log(x22);
            if (MEM64(engine + 0x678) == 0) goto L_2029AB0;
            if (MEM64(MEM64(engine + 0x678) + 0x100) == 0) {
                x0 = MEM64(MEM64(engine + 0x678) + 0x100);
                goto L_2029AB0;
            }
            MEM64(MEM64(MEM64(engine + 0x678) + 0x100) + 0x10) = MEM64(savePath);
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(engine + 0x678) + 0x100) + 0x10), MEM64(savePath));
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.HeaderWriter));
            if (x0 == 0) goto L_2029AB0;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.HeaderWriter.ctor(x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter));
            if (x0 == 0) {
                x22 = x0;
                goto L_2029AB0;
            }
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.ctor(x0, x0);
            t4 = System.IO.File.OpenWrite(MEM64(savePath));
            il2cpp_helper_0xB0EBB0(typeof(System.IO.BinaryWriter));
            if (x0 == 0) {
                x22 = t4;
                x24 = &slot(typeof(System.IO.BinaryWriter));
                goto L_2029AB0;
            }
            System.IO.BinaryWriter.ctor(x0, t4);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.Write(x0, x0, savedGame, 0);
            if (MEM16(MEM64(x0) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                x19 = 0;
                x20 = x0;
                x21 = 5;
                x24 = &slot(typeof(System.IDisposable));
                goto L_20298EC;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x0) + 0xB0) + 8);
            x19 = 0;
            x20 = x0;
            x21 = 5;
            x24 = &slot(typeof(System.IDisposable));
            x8 = MEM64(x0);
            x9 = MEM16(MEM64(x0) + 0x12A);
            L_20298D4:
            if (MEM64(x10 - 0x8) == x1) goto L_20298FC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20298D4;
            }
            L_20298EC:
            il2cpp_helper_0xB00148(x20);
            goto L_2029908;
            L_20298FC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2029908:
            t5 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x19 != 0) goto L_202996C;
            if (x21 == 5) goto L_2029924;
            if (x21 != 0) goto L_2029958;
            L_2029924:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x19 = &slot("Saving complete..." /* string literal */);
                goto L_202993C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x19 = &slot("Saving complete..." /* string literal */);
            L_202993C:
            UnityEngine.Debug.Log(MEM64(x19)); // tail call
            return;
            L_2029958:
            return;
            L_202996C:
            il2cpp_helper_0xAF5570(x19);
            goto L_2029A14;
            L_20299A0:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_20299D0;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_20299B8:
            if (MEM64(x10 - 0x8) == x1) goto L_20299E0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20299B8;
            }
            L_20299D0:
            il2cpp_helper_0xB00148(x20);
            goto L_20299EC;
            L_20299E0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20299EC:
            t6 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x19 != 0) goto L_2029A04;
            L_20299FC:
            _Unwind_Resume(x22);
            L_2029A04:
            il2cpp_helper_0xAF5570(x19);
            x22 = x0;
            goto L_20299A0;
            L_2029A14:
            if (x1 != 1) {
                x22 = x0;
                goto L_20299FC;
            }
            t7 = __cxa_begin_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EEE4(x0);
            if ((x0 & 1) == 0) {
                x22 = t7;
                goto L_2029AB4;
            }
            __cxa_end_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EBB0(x0);
            if (x0 == 0) {
                x22 = t7;
                goto L_2029AB0;
            }
            il2cpp_helper_0xB0E95C("An error occured while attempting to backup previous save file" /* string literal */);
            System.Exception.ctor(x0, x0, MEM64(t7));
            il2cpp_helper_0xB0E95C(typeof(UnityEngine.Debug));
            if (MEM32(x0 + 0xE0) != 0) {
                x22 = x0;
                goto L_2029AA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x22 = x0;
            L_2029AA0:
            UnityEngine.Debug.LogException(x22);
            goto L_20297B8;
            L_2029AB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2029AB4:
            t8 = __cxa_allocate_exception(8);
            MEM64(t8) = MEM64(x22);
            t9 = __cxa_throw(t8);
            __cxa_end_catch(t9);
            x22 = t9;
            goto L_20299FC;
        }

        // RVA: 0x2029AE4 Offset: 0x2029AE4
        private static void CreateSaveDirectoryIfRequired()
        {
            if ((*(0x3B0B53B) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
                goto L_2029B14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
            *(0x3B0B53B) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
            L_2029B14:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_2029B24;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_2029B24:
            t1 = Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities.GetSaveDirectory();
            t2 = System.IO.Directory.Exists(t1);
            if ((t2 & 1) == 0) {
                x19 = t1;
                goto L_2029B48;
            }
            return;
            L_2029B48:
            return System.IO.Directory.CreateDirectory(x19); // tail call
        }

        // RVA: 0x2029B5C Offset: 0x2029B5C
        public static bool TryCreateSaveDirectoryIfRequired()
        {
            if ((*(0x3B0B53C) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
                goto L_2029B8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
            *(0x3B0B53C) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
            L_2029B8C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_2029B9C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_2029B9C:
            t1 = Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities.GetSaveDirectory();
            t2 = System.IO.Directory.Exists(t1);
            if ((t2 & 1) != 0) goto L_2029BC0;
            System.IO.Directory.CreateDirectory(t1);
            L_2029BC0:
            return 1;
        }

        // RVA: 0x2028FF4 Offset: 0x2028FF4
        public static void TryDeletePreviousSaveFileWhenPermadeath(EngineASX engine)
        {
            if (engine == 0) {
                x0 = engine;
                goto L_202907C;
            }
            if (MEM64(engine + 0x678) == 0) {
                x0 = MEM64(engine + 0x678);
                goto L_202907C;
            }
            t1 = Pixelfactor.IP.Engine.WorldBase.get_ScenarioOptions(MEM64(engine + 0x678));
            if (t1 == 0) {
                x0 = t1;
                goto L_202907C;
            }
            if (MEM8(t1 + 0x24) == 0) goto L_2029074;
            if (MEM64(engine + 0x678) == 0) {
                x0 = t1;
                goto L_202907C;
            }
            if (MEM64(MEM64(engine + 0x678) + 0x100) == 0) {
                x0 = t1;
                goto L_202907C;
            }
            t2 = System.String.IsNullOrWhiteSpace(MEM64(MEM64(MEM64(engine + 0x678) + 0x100) + 0x10));
            if ((t2 & 1) != 0) goto L_2029074;
            if (MEM64(engine + 0x678) == 0) {
                x0 = t2;
                goto L_2029080;
            }
            if (MEM64(MEM64(engine + 0x678) + 0x100) == 0) {
                x0 = t2;
                goto L_2029084;
            }
            System.IO.File.Delete(MEM64(MEM64(MEM64(engine + 0x678) + 0x100) + 0x10));
            if (MEM64(engine + 0x678) == 0) goto L_2029088;
            if (MEM64(MEM64(engine + 0x678) + 0x100) == 0) {
                x0 = MEM64(MEM64(engine + 0x678) + 0x100);
                goto L_202908C;
            }
            MEM64(MEM64(MEM64(engine + 0x678) + 0x100) + 0x10) = 0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(engine + 0x678) + 0x100) + 0x10), 0);
            L_2029074:
            return;
            L_202907C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2029080:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2029084:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2029088:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_202908C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20290A0;
            L_20290A0:
            if (x1 != 1) {
                x19 = x0;
                goto L_202912C;
            }
            t3 = __cxa_begin_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EEE4(x0);
            if ((x0 & 1) == 0) {
                x19 = t3;
                goto L_2029104;
            }
            __cxa_end_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(UnityEngine.Debug));
            if (MEM32(x0 + 0xE0) != 0) {
                x19 = MEM64(t3);
                goto L_20290F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x19 = MEM64(t3);
            L_20290F4:
            UnityEngine.Debug.LogException(x19); // tail call
            return;
            L_2029104:
            t4 = __cxa_allocate_exception(8);
            MEM64(t4) = MEM64(x19);
            t5 = __cxa_throw(t4);
            __cxa_end_catch(t5);
            x19 = t5;
            L_202912C:
            t6 = _Unwind_Resume(x19);
            il2cpp_helper_0x8B290C(t6);
        }

        // RVA: 0x2029C78 Offset: 0x2029C78
        public static bool Validate(EngineASX engine, out string errorMessage)
        {
            if ((*(0x3B0B53D) & 1) != 0) {
                x19 = errorMessage;
                x20 = engine;
                goto L_2029CC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Cannot save without world scenario info" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("No world assigned" /* string literal */);
            *(0x3B0B53D) = 1;
            L_2029CC4:
            MEM64(errorMessage) = 0;
            IL2CPP_WRITE_BARRIER(errorMessage, 0);
            if (engine == 0) goto L_2029D7C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(engine + 0x678);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2029CF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(engine + 0x678);
            x22 = &slot(typeof(UnityEngine.Object));
            L_2029CF4:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_2029D44;
            if (MEM64(engine + 0x678) == 0) {
                x0 = t1;
                goto L_2029D7C;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(MEM64(engine + 0x678) + 0x130);
                goto L_2029D24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(MEM64(engine + 0x678) + 0x130);
            L_2029D24:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t2 & 1) == 0) goto L_2029D68;
            x8 = &slot("Cannot save without world scenario info" /* string literal */);
            goto L_2029D4C;
            L_2029D44:
            x8 = &slot("No world assigned" /* string literal */);
            L_2029D4C:
            MEM64(errorMessage) = MEM64(x8);
            IL2CPP_WRITE_BARRIER(errorMessage, MEM64(x8));
            x0 = 0;
            goto L_2029D6C;
            L_2029D68:
            x0 = 1;
            L_2029D6C:
            return x0;
            L_2029D7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2029138 Offset: 0x2029138
        public static bool SaveWithValidation(EngineASX engine, string saveFileName, bool isAutoSave, out string errorMessage)
        {
            if ((*(0x3B0B53E) & 1) != 0) {
                x19 = errorMessage;
                x2 = isAutoSave;
                x20 = saveFileName;
                x21 = engine;
                x22 = isAutoSave;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO));
                x3 = errorMessage;
                goto L_20291C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(" for further assistance." /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("An internal error occured. Please contact " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Cannot save game. Validation failed: " /* string literal */);
            *(0x3B0B53E) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO));
            L_20291C0:
            local_18 = 0;
            local_0 = 0;
            local_8 = 0;
            MEM64(errorMessage) = 0;
            IL2CPP_WRITE_BARRIER(errorMessage, 0);
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_20291E8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_20291E8:
            t1 = Pixelfactor.IP.Engine.SaveGame.EngineIO.Validate(engine, (sp + 0x18));
            if ((t1 & 1) == 0) goto L_2029254;
            local_8 = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_202920C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_202920C:
            t2 = Pixelfactor.IP.Engine.SaveGame.EngineIO.TryExportSavedGame((isAutoSave & 1), sp, errorMessage);
            if ((t2 & 1) == 0) goto L_2029324;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_2029234;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_2029234:
            Pixelfactor.IP.Engine.SaveGame.EngineIO.SaveToFile(engine, x23, saveFileName, (isAutoSave & 1), (sp + 8));
            x0 = 1;
            goto L_2029328;
            L_2029254:
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_202926C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_202926C:
            if (*(0x3B07B16) != 0) {
                x21 = 0x3b07000;
                goto L_202928C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x21 = 0x3b07000;
            L_202928C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20292A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20292A0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20294FC;
            t3 = System.String.Concat("An internal error occured. Please contact " /* string literal */, MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x30), " for further assistance." /* string literal */);
            MEM64(errorMessage) = t3;
            IL2CPP_WRITE_BARRIER(errorMessage, t3);
            t4 = System.String.Concat("Cannot save game. Validation failed: " /* string literal */, 0);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = t4;
                goto L_2029318;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = t4;
            L_2029318:
            UnityEngine.Debug.LogError(x19);
            L_2029324:
            x0 = 0;
            L_2029328:
            return x0;
            L_20294FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            t5 = __cxa_allocate_exception(8);
            MEM64(t5) = MEM64(x21);
            t6 = __cxa_throw(t5);
            x0 = t6;
            L_2029520:
            L_2029524:
            if (x1 != x20) {
                x21 = x0;
                goto L_20295C0;
            }
            t7 = __cxa_begin_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EEE4(x0);
            if ((x0 & 1) == 0) {
                x19 = t7;
                goto L_2029588;
            }
            __cxa_end_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(UnityEngine.Debug));
            if (MEM32(x0 + 0xE0) != 0) {
                x19 = MEM64(t7);
                goto L_2029578;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x19 = MEM64(t7);
            L_2029578:
            UnityEngine.Debug.LogException(x19);
            goto L_2029324;
            L_2029588:
            t8 = __cxa_allocate_exception(8);
            MEM64(t8) = MEM64(x19);
            t9 = __cxa_throw(t8);
            x0 = t9;
            goto L_2029520;
            L_20295C0:
            t10 = _Unwind_Resume(x21);
            il2cpp_helper_0x8B290C(t10);
        }

        // RVA: 0x2029D80 Offset: 0x2029D80
        private static bool TryExportSavedGame(bool isAutoSave, out SavedGame savedGame, out string errorMessage)
        {
            if ((*(0x3B0B53F) & 1) != 0) {
                x19 = errorMessage;
                x2 = errorMessage;
                x20 = isAutoSave;
                x21 = savedGame;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter));
                goto L_2029DE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.SavedGame));
            *(0x3B0B53F) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter));
            L_2029DE8:
            MEM64(errorMessage) = 0;
            IL2CPP_WRITE_BARRIER(errorMessage, 0);
            MEM64(savedGame) = 0;
            IL2CPP_WRITE_BARRIER(savedGame, 0);
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_2029FB4;
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ctor(x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x22 = x0;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2029E38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = x0;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2029E38:
            if (*(0x3B067FB) != 0) {
                x24 = 0x3b06000;
                goto L_2029E58;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x24 = 0x3b06000;
            L_2029E58:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_2029E6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_2029E6C:
            t1 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.Export(x22, MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x8 = t1;
                goto L_2029EF0;
            }
            if (MEM8(MEM64(t1) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.SavedGame) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.SavedGame);
                x8 = t1;
                goto L_2029FAC;
            }
            if (MEM64((MEM64(MEM64(t1) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.SavedGame) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.SavedGame)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.SavedGame);
                x8 = t1;
                goto L_2029FAC;
            }
            MEM64(savedGame) = t1;
            if (MEM8(MEM64(t1) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.SavedGame) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.SavedGame);
                x8 = t1;
                goto L_2029EE8;
            }
            if (MEM64((MEM64(MEM64(t1) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.SavedGame) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.SavedGame)) {
                x8 = t1;
                goto L_2029EF4;
            }
            x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.SavedGame);
            x8 = t1;
            L_2029EE8:
            il2cpp_helper_0xB0EE7C(x8);
            L_2029EF0:
            MEM64(savedGame) = 0;
            L_2029EF4:
            IL2CPP_WRITE_BARRIER(savedGame, x8);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(savedGame);
                goto L_2029F14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(savedGame);
            L_2029F14:
            if (MEM8(x24 + 0x7FB) != 0) goto L_2029F30;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_2029F30:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_2029F44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_2029F44:
            if (MEM32(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO) + 0xE0) != 0) {
                x22 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                x8 = typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO);
                goto L_2029F6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO));
            x22 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            x8 = typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO);
            L_2029F6C:
            t2 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportHeader(x0, x22, MEM64(MEM64(x8 + 0xB8)), (isAutoSave & 1));
            if (x21 == 0) {
                x0 = t2;
                x1 = t2;
                goto L_2029FB8;
            }
            MEM64(x21 + 0x10) = t2;
            IL2CPP_WRITE_BARRIER((x21 + 0x10), t2);
            x0 = 1;
            L_2029F98:
            return x0;
            L_2029FAC:
            il2cpp_helper_0xB0EE7C(x8);
            L_2029FB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2029FB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2029FCC;
            L_2029FCC:
            if (x1 != 1) {
                x20 = x0;
                x21 = x1;
                goto L_202A0AC;
            }
            t3 = __cxa_begin_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EEE4(x0);
            if ((x0 & 1) == 0) {
                x20 = t3;
                goto L_202A028;
            }
            __cxa_end_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameExportException));
            il2cpp_helper_0xB0EBB0(x0);
            if (x0 != 0) {
                x20 = MEM64(t3);
                x21 = x0;
                goto L_202A04C;
            }
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x20 = MEM64(t3);
            L_202A028:
            t4 = __cxa_allocate_exception(8);
            MEM64(t4) = MEM64(x20);
            t5 = __cxa_throw(t4);
            x0 = t5;
            goto L_202A2B8;
            L_202A04C:
            il2cpp_helper_0xB0E95C("Failed to export header" /* string literal */);
            Pixelfactor.IP.Engine.SaveGame.SaveGameExportException.ctor(x21, x0, 0x1, x20);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Engine.SaveGame.EngineIO.TryExportSavedGame()));
            il2cpp_helper_0xB0EA70(x21);
            goto L_202A0A4;
            L_202A0A4:
            x20 = x0;
            x21 = x1;
            L_202A0AC:
            if (x21 != 1) goto L_202A2C0;
            t6 = __cxa_begin_catch(x20);
            il2cpp_helper_0xB0E95C(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameExportException));
            il2cpp_helper_0xB0EEE4(x0);
            if ((x0 & 1) == 0) {
                x20 = t6;
                goto L_202A198;
            }
            __cxa_end_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(UnityEngine.Debug));
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = MEM64(t6);
                goto L_202A0FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x20 = MEM64(t6);
            L_202A0FC:
            UnityEngine.Debug.LogException(x20);
            il2cpp_helper_0xB0E95C(typeof(Pixelfactor.IP.Engine.GameController));
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_202A124;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_202A124:
            if (*(0x3B07B16) != 0) goto L_202A144;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_202A144:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_202A158;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_202A158:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_202A294;
            if (x20 == 0) goto L_202A294;
            local_c = MEM32(x20 + 0x8C);
            il2cpp_helper_0xB0E95C(typeof(int));
            il2cpp_helper_0xB0EA88(x0);
            x0 = &slot("An internal error occured while creating save file. Please contact {0} for further assistance. ErrorCode: {1}" /* string literal */);
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x30);
            x21 = x0;
            goto L_202A268;
            L_202A198:
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EEE4(x0);
            if ((x0 & 1) == 0) goto L_202A298;
            __cxa_end_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(UnityEngine.Debug));
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = MEM64(x20);
                goto L_202A1D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x20 = MEM64(x20);
            L_202A1D4:
            UnityEngine.Debug.LogException(x20);
            il2cpp_helper_0xB0E95C(typeof(Pixelfactor.IP.Engine.GameController));
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_202A1FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_202A1FC:
            if (*(0x3B07B16) != 0) goto L_202A21C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_202A21C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_202A230;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_202A230:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_202A294;
            local_8 = -1;
            il2cpp_helper_0xB0E95C(typeof(int));
            il2cpp_helper_0xB0EA88(x0);
            x0 = &slot("An error occured while creating save file. Please contact {0} for further assistance. ErrorCode: {1}" /* string literal */);
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x30);
            x21 = x0;
            L_202A268:
            il2cpp_helper_0xB0E95C(x0);
            t7 = System.String.Format(x0, x20, x21);
            MEM64(errorMessage) = t7;
            IL2CPP_WRITE_BARRIER(errorMessage, t7);
            x0 = 0;
            goto L_2029F98;
            L_202A294:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_202A298:
            t8 = __cxa_allocate_exception(8);
            MEM64(t8) = MEM64(x20);
            t9 = __cxa_throw(t8);
            x0 = t9;
            L_202A2B8:
            __cxa_end_catch(x0);
            x20 = x0;
            L_202A2C0:
            t10 = _Unwind_Resume(x20);
            il2cpp_helper_0x8B290C(t10);
        }

        // RVA: 0x202B4EC Offset: 0x202B4EC
        public static bool IsSaveVersionCompatible(Version version)
        {
            if ((*(0x3B0B540) & 1) != 0) {
                x19 = version;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO));
                goto L_202B520;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO));
            *(0x3B0B540) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO));
            L_202B520:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_202B534;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_202B534:
            t1 = System.Version.op_GreaterThanOrEqual(version, MEM64(MEM64(x0 + 0xB8) + 0x8));
            if ((t1 & 1) == 0) goto L_202B57C;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_202B560;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_202B560:
            return System.Version.op_LessThanOrEqual(version, MEM64(MEM64(x0 + 0xB8))); // tail call
            L_202B57C:
            return 0;
        }

        // RVA: 0x202B58C Offset: 0x202B58C
        private static ISaveGameReader GetSaveGameReader(Version version)
        {
            if ((*(0x3B0B541) & 1) != 0) {
                x19 = version;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO));
                goto L_202B5CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader));
            *(0x3B0B541) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO));
            L_202B5CC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_202B5E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_202B5E0:
            t1 = System.Version.op_GreaterThanOrEqual(version, MEM64(MEM64(x0 + 0xB8) + 0x8));
            if ((t1 & 1) == 0) {
                x20 = 0;
                goto L_202B698;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_202B610;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_202B610:
            t2 = System.Version.op_LessThanOrEqual(version, MEM64(MEM64(x0 + 0xB8)));
            if ((t2 & 1) == 0) {
                x20 = 0;
                goto L_202B698;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_202B640;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_202B640:
            t3 = System.Version.op_LessThan(version, MEM64(MEM64(x0 + 0xB8)));
            if ((t3 & 1) == 0) goto L_202B678;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_202B668;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_202B668:
            return Pixelfactor.IP.Engine.SaveGame.EngineIO.GetBackwardsCompatibleReader(version); // tail call
            L_202B678:
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader));
            if (x0 == 0) goto L_202B6A8;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ctor(x0);
            x20 = x0;
            L_202B698:
            return x20;
            L_202B6A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x202BB6C Offset: 0x202BB6C
        private static ISaveGameImporter GetSaveGameImporter(Version version)
        {
            if ((*(0x3B0B542) & 1) != 0) {
                x19 = version;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO));
                goto L_202BBAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170));
            *(0x3B0B542) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO));
            L_202BBAC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_202BBC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_202BBC0:
            t1 = System.Version.op_GreaterThanOrEqual(version, MEM64(MEM64(x0 + 0xB8) + 0x8));
            if ((t1 & 1) == 0) {
                x20 = 0;
                goto L_202BC78;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_202BBF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_202BBF0:
            t2 = System.Version.op_LessThanOrEqual(version, MEM64(MEM64(x0 + 0xB8)));
            if ((t2 & 1) == 0) {
                x20 = 0;
                goto L_202BC78;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_202BC20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_202BC20:
            t3 = System.Version.op_LessThan(version, MEM64(MEM64(x0 + 0xB8)));
            if ((t3 & 1) == 0) goto L_202BC58;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_202BC48;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_202BC48:
            return Pixelfactor.IP.Engine.SaveGame.EngineIO.GetBackwardsCompatibleImporter(version); // tail call
            L_202BC58:
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170));
            if (x0 == 0) goto L_202BC88;
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ctor(x0);
            x20 = x0;
            L_202BC78:
            return x20;
            L_202BC88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x202BC8C Offset: 0x202BC8C
        private static ISaveGameImporter GetBackwardsCompatibleImporter(Version version)
        {
            if ((*(0x3B0B543) & 1) != 0) {
                x19 = version;
                x21 = &slot(typeof(System.Version));
                goto L_202BCCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Version));
            *(0x3B0B543) = 1;
            x21 = &slot(typeof(System.Version));
            L_202BCCC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_202BD38;
            System.Version.ctor(x0, 1, 7, 5);
            t1 = System.Version.op_GreaterThanOrEqual(version, x0);
            if ((t1 & 1) == 0) {
                x19 = 0;
                goto L_202BD28;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170));
            if (x0 == 0) goto L_202BD38;
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ctor(x0);
            x19 = x0;
            L_202BD28:
            return x19;
            L_202BD38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x202B6AC Offset: 0x202B6AC
        private static ISaveGameReader GetBackwardsCompatibleReader(Version version)
        {
            if ((*(0x3B0B544) & 1) != 0) {
                x19 = version;
                x21 = &slot(typeof(System.Version));
                goto L_202B764;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader1721));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader1725));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader1726));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2000));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2004));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2019));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2043));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Version));
            *(0x3B0B544) = 1;
            x21 = &slot(typeof(System.Version));
            L_202B764:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_202BB68;
            System.Version.ctor(x0, 2, 0, 0x32);
            t1 = System.Version.op_GreaterThan(version, x0);
            if ((t1 & 1) == 0) goto L_202B7C0;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051));
            if (x0 == 0) goto L_202BB68;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ctor(x0);
            x19 = x0;
            goto L_202BB58;
            L_202B7C0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_202BB68;
            System.Version.ctor(x0, 2, 0, 0x2b);
            t2 = System.Version.op_GreaterThanOrEqual(x19, x0);
            if ((t2 & 1) == 0) goto L_202B81C;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2043));
            if (x0 == 0) goto L_202BB68;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2043.ctor(x0);
            x19 = x0;
            goto L_202BB58;
            L_202B81C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_202BB68;
            System.Version.ctor(x0, 2, 0, 0x12);
            t3 = System.Version.op_GreaterThanOrEqual(x19, x0);
            if ((t3 & 1) == 0) goto L_202B878;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2019));
            if (x0 == 0) goto L_202BB68;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2019.ctor(x0);
            x19 = x0;
            goto L_202BB58;
            L_202B878:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_202BB68;
            System.Version.ctor(x0, 2, 0, 0x11);
            t4 = System.Version.op_GreaterThanOrEqual(x19, x0);
            if ((t4 & 1) == 0) goto L_202B8D4;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017));
            if (x0 == 0) goto L_202BB68;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ctor(x0);
            x19 = x0;
            goto L_202BB58;
            L_202B8D4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_202BB68;
            System.Version.ctor(x0, 2, 0, 11);
            t5 = System.Version.op_GreaterThanOrEqual(x19, x0);
            if ((t5 & 1) == 0) goto L_202B930;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016));
            if (x0 == 0) goto L_202BB68;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ctor(x0);
            x19 = x0;
            goto L_202BB58;
            L_202B930:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_202BB68;
            System.Version.ctor(x0, 2, 0, 4);
            t6 = System.Version.op_GreaterThanOrEqual(x19, x0);
            if ((t6 & 1) == 0) goto L_202B98C;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2004));
            if (x0 == 0) goto L_202BB68;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2004.ctor(x0);
            x19 = x0;
            goto L_202BB58;
            L_202B98C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_202BB68;
            System.Version.ctor(x0, 2, 0, 3);
            t7 = System.Version.op_GreaterThanOrEqual(x19, x0);
            if ((t7 & 1) == 0) goto L_202B9E8;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003));
            if (x0 == 0) goto L_202BB68;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ctor(x0);
            x19 = x0;
            goto L_202BB58;
            L_202B9E8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_202BB68;
            System.Version.ctor(x0, 1, 7, 0x1e);
            t8 = System.Version.op_GreaterThanOrEqual(x19, x0);
            if ((t8 & 1) == 0) goto L_202BA44;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2000));
            if (x0 == 0) goto L_202BB68;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2000.ctor(x0);
            x19 = x0;
            goto L_202BB58;
            L_202BA44:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_202BB68;
            System.Version.ctor(x0, 1, 7, 0x1a);
            t9 = System.Version.op_GreaterThanOrEqual(x19, x0);
            if ((t9 & 1) == 0) goto L_202BAA0;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader1726));
            if (x0 == 0) goto L_202BB68;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader1726.ctor(x0);
            x19 = x0;
            goto L_202BB58;
            L_202BAA0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_202BB68;
            System.Version.ctor(x0, 1, 7, 0x19);
            t10 = System.Version.op_GreaterThanOrEqual(x19, x0);
            if ((t10 & 1) == 0) goto L_202BAFC;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader1725));
            if (x0 == 0) goto L_202BB68;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader1725.ctor(x0);
            x19 = x0;
            goto L_202BB58;
            L_202BAFC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_202BB68;
            System.Version.ctor(x0, 1, 7, 0x15);
            t11 = System.Version.op_GreaterThanOrEqual(x19, x0);
            if ((t11 & 1) == 0) {
                x19 = 0;
                goto L_202BB58;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader1721));
            if (x0 == 0) goto L_202BB68;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader1721.ctor(x0);
            x19 = x0;
            L_202BB58:
            return x19;
            L_202BB68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x202BD3C Offset: 0x202BD3C
        public static ISavedGame LoadOnly(string savePath, out Version version)
        {
            if ((*(0x3B0B545) & 1) != 0) {
                x19 = savePath;
                x20 = version;
                x21 = &slot("Loading gamedata from \"{0}\"" /* string literal */);
                x23 = &slot(typeof(UnityEngine.Debug));
                goto L_202BDCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IO.BinaryReader));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Common.ISaveGameReader));
            IL2CPP_RUNTIME_CLASS_INIT("Loading gamedata from \"{0}\"" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loading complete..." /* string literal */);
            *(0x3B0B545) = 1;
            x21 = &slot("Loading gamedata from \"{0}\"" /* string literal */);
            x23 = &slot(typeof(UnityEngine.Debug));
            L_202BDCC:
            t1 = System.String.Format(MEM64(x21), savePath);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t1;
                x22 = &slot(typeof(System.IO.BinaryReader));
                goto L_202BDFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t1;
            x22 = &slot(typeof(System.IO.BinaryReader));
            L_202BDFC:
            UnityEngine.Debug.Log(x21);
            t2 = System.IO.File.OpenRead(savePath);
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_202BFB0;
            System.IO.BinaryReader.ctor(x0, t2);
            if (MEM32(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO) + 0xE0) != 0) {
                x19 = x0;
                x22 = &slot(typeof(System.IDisposable));
                goto L_202BE58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO));
            x19 = x0;
            x22 = &slot(typeof(System.IDisposable));
            L_202BE58:
            t3 = Pixelfactor.IP.Engine.SaveGame.EngineIO.ReadVersion(x19);
            MEM64(version) = t3;
            IL2CPP_WRITE_BARRIER(version, t3);
            t4 = Pixelfactor.IP.Engine.SaveGame.EngineIO.GetSaveGameReader(MEM64(version));
            if (t4 == 0) goto L_202BFB4;
            t5 = INDIRECT_CALL(MEM64(MEM64(x19) + 0x188))(x19, MEM64(MEM64(x19) + 0x190), x2, x3, x4, x5, x6, x7);
            if (t5 == 0) {
                x0 = t5;
                x20 = t4;
                goto L_202BFD0;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(t5) + 0x318))(t5, 0, 0, MEM64(MEM64(t5) + 0x320), x4, x5, x6, x7);
            if (MEM16(MEM64(t4) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.Common.ISaveGameReader);
                x20 = t4;
                goto L_202BEE4;
            }
            x0 = t6;
            x1 = typeof(Pixelfactor.IP.Common.ISaveGameReader);
            x10 = (MEM64(MEM64(t4) + 0xB0) + 8);
            x20 = t4;
            x8 = MEM64(t4);
            x9 = MEM16(MEM64(t4) + 0x12A);
            L_202BECC:
            if (MEM64(x10 - 0x8) == x1) goto L_202BEF4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_202BECC;
            }
            L_202BEE4:
            il2cpp_helper_0xB00148(x20);
            goto L_202BF00;
            L_202BEF4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_202BF00:
            t7 = INDIRECT_CALL(MEM64(x0))(x20, x19, MEM64(x0 + 0x8), x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t7;
                goto L_202BF24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t7;
            L_202BF24:
            UnityEngine.Debug.Log("Loading complete..." /* string literal */);
            x20 = 0;
            L_202BF3C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_202BF6C;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_202BF54:
            if (MEM64(x10 - 0x8) == x1) goto L_202BF7C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_202BF54;
            }
            L_202BF6C:
            il2cpp_helper_0xB00148(x19);
            goto L_202BF88;
            L_202BF7C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_202BF88:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x20 != 0) goto L_202BFD4;
            return x21;
            L_202BFB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_202BFB4:
            il2cpp_helper_0xB0E95C(typeof(Pixelfactor.IP.Engine.SaveGame.EngineLoadException));
            il2cpp_helper_0xB0EBB0(x0);
            if (x0 != 0) {
                x20 = x0;
                goto L_202BFDC;
            }
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x20 = x0;
            L_202BFD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_202BFD4:
            il2cpp_helper_0xAF5570(x20);
            L_202BFDC:
            il2cpp_helper_0xB0E95C("Unable to load saved game. No compatible reader found" /* string literal */);
            Pixelfactor.IP.Engine.SaveGame.EngineLoadException.ctor(x20, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Engine.SaveGame.EngineIO.LoadOnly()));
            il2cpp_helper_0xB0EA70(x20);
            goto L_202C024;
            L_202C024:
            if (x1 != 1) {
                x21 = x0;
                goto L_202C048;
            }
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            x0 = t10;
            x20 = MEM64(t9);
            x21 = 0;
            goto L_202BF3C;
            L_202C048:
            x20 = 0;
            L_202C04C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_202C07C;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_202C064:
            if (MEM64(x10 - 0x8) == x1) goto L_202C08C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_202C064;
            }
            L_202C07C:
            il2cpp_helper_0xB00148(x19);
            goto L_202C098;
            L_202C08C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_202C098:
            t11 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x20 != 0) goto L_202C0B0;
            _Unwind_Resume(x21);
            L_202C0B0:
            il2cpp_helper_0xAF5570(x20);
            x21 = x0;
            goto L_202C04C;
        }

        // RVA: 0x202C1F0 Offset: 0x202C1F0
        public static void LoadAndImport(string savePath, EngineASX engine)
        {
            if ((*(0x3B0B546) & 1) != 0) {
                x1 = engine;
                x19 = engine;
                x20 = savePath;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO));
                goto L_202C260;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.ISaveGameImporter));
            IL2CPP_RUNTIME_CLASS_INIT("Import complete." /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loading complete. Now importing..." /* string literal */);
            *(0x3B0B546) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO));
            L_202C260:
            local_8 = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_202C274;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_202C274:
            t1 = Pixelfactor.IP.Engine.SaveGame.EngineIO.LoadOnly(savePath, (sp + 8));
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = t1;
                x22 = &slot(typeof(UnityEngine.Debug));
                x23 = &slot("Loading complete. Now importing..." /* string literal */);
                goto L_202C2A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = t1;
            x22 = &slot(typeof(UnityEngine.Debug));
            x23 = &slot("Loading complete. Now importing..." /* string literal */);
            L_202C2A4:
            UnityEngine.Debug.Log(MEM64(x23));
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_202C2C4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_202C2C4:
            t2 = Pixelfactor.IP.Engine.SaveGame.EngineIO.GetSaveGameImporter(x21);
            if (t2 == 0) goto L_202C374;
            if (MEM16(MEM64(t2) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.Engine.SaveGame.ISaveGameImporter);
                x21 = t2;
                goto L_202C30C;
            }
            x0 = t2;
            x1 = typeof(Pixelfactor.IP.Engine.SaveGame.ISaveGameImporter);
            x10 = (MEM64(MEM64(t2) + 0xB0) + 8);
            x21 = t2;
            x8 = MEM64(t2);
            x9 = MEM16(MEM64(t2) + 0x12A);
            L_202C2F4:
            if (MEM64(x10 - 0x8) == x1) goto L_202C31C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_202C2F4;
            }
            L_202C30C:
            il2cpp_helper_0xB00148(x21);
            goto L_202C328;
            L_202C31C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_202C328:
            t3 = INDIRECT_CALL(MEM64(x0))(x21, x20, engine, MEM64(x0 + 0x8), x4, x5, x6, x7);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = &slot("Import complete." /* string literal */);
                goto L_202C354;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = &slot("Import complete." /* string literal */);
            L_202C354:
            UnityEngine.Debug.Log(MEM64(x19));
            return;
            L_202C374:
            il2cpp_helper_0xB0E95C(typeof(Pixelfactor.IP.Engine.SaveGame.EngineLoadException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("No compatible importer found" /* string literal */);
            Pixelfactor.IP.Engine.SaveGame.EngineLoadException.ctor(x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Engine.SaveGame.EngineIO.LoadAndImport()));
            il2cpp_helper_0xB0EA70(x0);
            L_202C3C0:
            if (x1 != 1) {
                x19 = x0;
                goto L_202C574;
            }
            t4 = __cxa_begin_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(System.IO.IOException));
            il2cpp_helper_0xB0EEE4(x0);
            if ((x0 & 1) == 0) {
                x19 = t4;
                goto L_202C420;
            }
            __cxa_end_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(Pixelfactor.IP.Engine.SaveGame.EngineLoadException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            x0 = &slot("An IO error occured while reading game data" /* string literal */);
            x19 = MEM64(t4);
            x20 = x0;
            goto L_202C520;
            L_202C420:
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EEE4(x0);
            if ((x0 & 1) == 0) goto L_202C468;
            __cxa_end_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(Pixelfactor.IP.Engine.SaveGame.EngineLoadException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            x0 = &slot("An error occured while reading game data" /* string literal */);
            x19 = MEM64(x19);
            x20 = x0;
            goto L_202C520;
            L_202C468:
            t5 = __cxa_allocate_exception(8);
            MEM64(t5) = MEM64(x19);
            t6 = __cxa_throw(t5);
            x0 = t6;
            goto L_202C56C;
            L_202C520:
            il2cpp_helper_0xB0E95C(x0);
            Pixelfactor.IP.Engine.SaveGame.EngineLoadException.ctor(x20, x0, x19);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Engine.SaveGame.EngineIO.LoadAndImport()));
            il2cpp_helper_0xB0EA70(x20);
            t7 = __cxa_allocate_exception(8);
            MEM64(t7) = MEM64(x19);
            t8 = __cxa_throw(t7);
            x0 = t8;
            L_202C56C:
            __cxa_end_catch(x0);
            x19 = x0;
            L_202C574:
            t9 = _Unwind_Resume(x19);
            il2cpp_helper_0x8B290C(t9);
        }

        // RVA: 0x202C0C4 Offset: 0x202C0C4
        public static Version ReadVersion(BinaryReader reader)
        {
            if ((*(0x3B0B547) & 1) != 0) {
                x0 = reader;
                x19 = reader;
                goto L_202C0F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Version));
            *(0x3B0B547) = 1;
            L_202C0F4:
            if (reader == 0) goto L_202C184;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            il2cpp_helper_0xB0EBB0(typeof(System.Version));
            if (x0 == 0) goto L_202C184;
            System.Version.ctor(x0, t1, t2, t3);
            return x0;
            L_202C184:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x202C5F0 Offset: 0x202C5F0
        private static void .cctor()
        {
            if ((*(0x3B0B548) & 1) != 0) {
                x20 = &slot(typeof(System.Version));
                goto L_202C62C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Version));
            *(0x3B0B548) = 1;
            x20 = &slot(typeof(System.Version));
            L_202C62C:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_202C6B4;
            System.Version.ctor(x0, 2, 0, 0x3b);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO) + 0xB8), x0);
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_202C6B4;
            System.Version.ctor(x0, 1, 7, 0x15);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO) + 0xB8) + 0x8), x0); // tail call
            return;
            L_202C6B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
