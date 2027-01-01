// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.LoadGame
// TypeDefIndex: 882
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.LoadGame
{
    public static class LoadGameHelper
    {
        // ---- Methods ----

        // RVA: 0x1EB0B38 Offset: 0x1EB0B38
        public static bool TryImportSaveGameHeaders(IEnumerable<EngineSaveGameHeader> headers)
        {
            if ((*(0x3B0A767) & 1) != 0) {
                x19 = headers;
                x20 = 0x3b0a000;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO));
                goto L_1EB0BC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<EngineSaveGameHeader>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<EngineSaveGameHeader>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IO.Path));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
            *(0x3B0A767) = 1;
            x20 = 0x3b0a000;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO));
            L_1EB0BC0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1EB0BD0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1EB0BD0:
            t1 = Pixelfactor.IP.Engine.SaveGame.EngineIO.TryCreateSaveDirectoryIfRequired();
            if (headers == 0) {
                x0 = t1;
                goto L_1EB0E20;
            }
            if (MEM16(MEM64(headers) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<EngineSaveGameHeader>);
                goto L_1EB0C14;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<EngineSaveGameHeader>);
            x10 = (MEM64(MEM64(headers) + 0xB0) + 8);
            x8 = MEM64(headers);
            x9 = MEM16(MEM64(headers) + 0x12A);
            L_1EB0BFC:
            if (MEM64(x10 - 0x8) == x1) goto L_1EB0C24;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1EB0BFC;
            }
            L_1EB0C14:
            il2cpp_helper_0xB00148(headers);
            goto L_1EB0C30;
            L_1EB0C24:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1EB0C30:
            t2 = INDIRECT_CALL(MEM64(x0))(headers, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                x22 = &slot(typeof(System.IDisposable));
                goto L_1EB0E24;
            }
            x0 = t2;
            x19 = t2;
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<EngineSaveGameHeader>));
            x25 = &slot(typeof(System.IO.Path));
            x26 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
            L_1EB0C6C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1EB0C9C;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1EB0C84:
            if (MEM64(x10 - 0x8) == x1) goto L_1EB0CAC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1EB0C84;
            }
            L_1EB0C9C:
            il2cpp_helper_0xB00148(x19);
            goto L_1EB0CB8;
            L_1EB0CAC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1EB0CB8:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1EB0D94;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_1EB0CF8;
            }
            x0 = t3;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1EB0CE0:
            if (MEM64(x10 - 0x8) == x1) goto L_1EB0D08;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1EB0CE0;
            }
            L_1EB0CF8:
            il2cpp_helper_0xB00148(x19);
            goto L_1EB0D14;
            L_1EB0D08:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1EB0D14:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                x20 = t4;
                goto L_1EB0E1C;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = (t4 + 0x20);
                x21 = MEM64(t4 + 0x20);
                goto L_1EB0D3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = (t4 + 0x20);
            x21 = MEM64(t4 + 0x20);
            L_1EB0D3C:
            t5 = System.IO.Path.GetFileNameWithoutExtension(x21);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x21 = t5;
                goto L_1EB0D5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x21 = t5;
            L_1EB0D5C:
            t6 = Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities.GetSavePath(x21, 1);
            System.IO.File.Move(MEM64(x20), t6);
            MEM64(x20) = t6;
            IL2CPP_WRITE_BARRIER(x20, t6);
            goto L_1EB0C6C;
            L_1EB0D94:
            if (x19 == 0) {
                x20 = 0;
                x21 = 6;
                goto L_1EB0DF8;
            }
            x20 = 0;
            x21 = 6;
            L_1EB0DA0:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1EB0DD0;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1EB0DB8:
            if (MEM64(x10 - 0x8) == x1) goto L_1EB0DE0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1EB0DB8;
            }
            L_1EB0DD0:
            il2cpp_helper_0xB00148(x19);
            goto L_1EB0DEC;
            L_1EB0DE0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1EB0DEC:
            t7 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1EB0DF8:
            if (x20 != 0) goto L_1EB0E28;
            return (x21 != 5 ? 1 : 0);
            L_1EB0E1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EB0E20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EB0E24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EB0E28:
            il2cpp_helper_0xAF5570(x20);
            goto L_1EB0F30;
            L_1EB0F30:
            if (x1 != 1) goto L_1EB0F54;
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            if (x19 != 0) {
                x0 = t9;
                x20 = MEM64(t8);
                x21 = 0;
                goto L_1EB0DA0;
            }
            x20 = MEM64(t8);
            x21 = 0;
            goto L_1EB0DF8;
            L_1EB0F54:
            local_8 = x0;
            if (x19 == 0) {
                x20 = 0;
                goto L_1EB0FB8;
            }
            x20 = 0;
            L_1EB0F60:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1EB0F90;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1EB0F78:
            if (MEM64(x10 - 0x8) == x1) goto L_1EB0FA0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1EB0F78;
            }
            L_1EB0F90:
            il2cpp_helper_0xB00148(x19);
            goto L_1EB0FAC;
            L_1EB0FA0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1EB0FAC:
            t10 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1EB0FB8:
            if (x20 != 0) goto L_1EB0FC4;
            _Unwind_Resume(x0);
            L_1EB0FC4:
            il2cpp_helper_0xAF5570(x20);
            local_8 = x0;
            if (x19 != 0) goto L_1EB0F60;
            goto L_1EB0FB8;
        }

        // RVA: 0x1EAEFA0 Offset: 0x1EAEFA0
        public static void GetSaveGameHeaders(MonoBehaviour caller, Action<IEnumerable<EngineSaveGameHeader>> successfulCallback)
        {
            if ((*(0x3B0A768) & 1) != 0) {
                x1 = successfulCallback;
                x19 = caller;
                x20 = successfulCallback;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameHelper.<>c__DisplayClass1_0));
                goto L_1EAEFF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<EngineSaveGameHeader>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameHelper.<>c__DisplayClass1_0.<GetSaveGameHeaders>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameHelper.<>c__DisplayClass1_0));
            *(0x3B0A768) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameHelper.<>c__DisplayClass1_0));
            L_1EAEFF4:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1EAF08C;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = successfulCallback;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), successfulCallback);
            t1 = Pixelfactor.IP.IO.FileImporter.IsMultiFileImportSupported();
            if ((t1 & 1) == 0) {
                x21 = x0;
                goto L_1EAF044;
            }
            Pixelfactor.IP.UI.Screens.LoadGame.LoadGameHelper.GetMultipleSaveGameHeaders(caller, MEM64((x0 + 0x10))); // tail call
            return;
            L_1EAF044:
            il2cpp_helper_0xB0EBB0(typeof(System.Action<EngineSaveGameHeader>));
            if (x0 == 0) goto L_1EAF08C;
            System.Action<object>.ctor(x0, x21, methodof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameHelper.<>c__DisplayClass1_0.<GetSaveGameHeaders>b__0()));
            Pixelfactor.IP.UI.Screens.LoadGame.LoadGameHelper.GetSaveGameHeader(caller, x0); // tail call
            return;
            L_1EAF08C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB16A4 Offset: 0x1EB16A4
        private static void GetSaveGameHeader(MonoBehaviour caller, Action<EngineSaveGameHeader> successfulCallback)
        {
            if ((*(0x3B0A769) & 1) != 0) {
                x1 = successfulCallback;
                x19 = caller;
                x20 = successfulCallback;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameHelper.<>c__DisplayClass2_0));
                goto L_1EB16F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<string>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameHelper.<>c__DisplayClass2_0.<GetSaveGameHeader>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameHelper.<>c__DisplayClass2_0));
            *(0x3B0A769) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameHelper.<>c__DisplayClass2_0));
            L_1EB16F8:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1EB176C;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = successfulCallback;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), successfulCallback);
            il2cpp_helper_0xB0EBB0(typeof(System.Action<string>));
            if (x0 == 0) goto L_1EB176C;
            System.Action<object>.ctor(x0, x0, methodof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameHelper.<>c__DisplayClass2_0.<GetSaveGameHeader>b__0()));
            Pixelfactor.IP.IO.FileImporter.TryGetFileFromBrowser(caller, x0); // tail call
            return;
            L_1EB176C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB15D8 Offset: 0x1EB15D8
        private static void GetMultipleSaveGameHeaders(MonoBehaviour caller, Action<IEnumerable<EngineSaveGameHeader>> successfulCallback)
        {
            if ((*(0x3B0A76A) & 1) != 0) {
                x1 = successfulCallback;
                x19 = caller;
                x20 = successfulCallback;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameHelper.<>c__DisplayClass3_0));
                goto L_1EB162C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<string[]>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameHelper.<>c__DisplayClass3_0.<GetMultipleSaveGameHeaders>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameHelper.<>c__DisplayClass3_0));
            *(0x3B0A76A) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameHelper.<>c__DisplayClass3_0));
            L_1EB162C:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1EB16A0;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = successfulCallback;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), successfulCallback);
            il2cpp_helper_0xB0EBB0(typeof(System.Action<string[]>));
            if (x0 == 0) goto L_1EB16A0;
            System.Action<object>.ctor(x0, x0, methodof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameHelper.<>c__DisplayClass3_0.<GetMultipleSaveGameHeaders>b__0()));
            Pixelfactor.IP.IO.FileImporter.TryGetFilesFromBrowser(caller, x0); // tail call
            return;
            L_1EB16A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB1780 Offset: 0x1EB1780
        private static EngineSaveGameHeader GetSaveGameHeaderFromFilePath(string path)
        {
            if ((*(0x3B0A76B) & 1) != 0) {
                x19 = path;
                x20 = &slot(typeof(UnityEngine.Debug));
                goto L_1EB1804;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IO.Path));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
            IL2CPP_RUNTIME_CLASS_INIT("Load save file" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Cannot load the selected save file \"{0}\" as it was created in incompatible version {1}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Attempting to load header from custom path..." /* string literal */);
            *(0x3B0A76B) = 1;
            x20 = &slot(typeof(UnityEngine.Debug));
            L_1EB1804:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
                x21 = &slot("Attempting to load header from custom path..." /* string literal */);
                goto L_1EB1824;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
            x21 = &slot("Attempting to load header from custom path..." /* string literal */);
            L_1EB1824:
            UnityEngine.Debug.Log(MEM64(x21));
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.UI.UIController));
                x23 = 0x3b06000;
                goto L_1EB184C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x22 = &slot(typeof(Pixelfactor.IP.UI.UIController));
            x23 = 0x3b06000;
            L_1EB184C:
            t1 = Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities.LoadHeader(path);
            if (t1 == 0) {
                x0 = t1;
                goto L_1EB194C;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO);
                x20 = t1;
                x21 = MEM64(t1 + 0x50);
                goto L_1EB1880;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO));
            x0 = typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO);
            x20 = t1;
            x21 = MEM64(t1 + 0x50);
            L_1EB1880:
            t2 = System.Version.op_LessThan(x21, MEM64(MEM64(x0 + 0xB8) + 0x8));
            if ((t2 & 1) == 0) goto L_1EB1934;
            if (MEM8(x23 + 0x7FC) != 0) goto L_1EB18B4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            MEM8(x23 + 0x7FC) = 1;
            L_1EB18B4:
            if (MEM32(typeof(System.IO.Path) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(x22) + 0xB8));
                goto L_1EB18D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.IO.Path));
            x21 = MEM64(MEM64(MEM64(x22) + 0xB8));
            L_1EB18D8:
            t3 = System.IO.Path.GetFileName(path);
            t4 = System.String.Format("Cannot load the selected save file \"{0}\" as it was created in incompatible version {1}" /* string literal */, t3, MEM64(x20 + 0x50));
            if (x21 == 0) {
                x0 = t4;
                x1 = t4;
                goto L_1EB1950;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(x21, t4, 1, 0, 2, "Load save file" /* string literal */, 0x202);
            x20 = 0;
            L_1EB1934:
            return x20;
            L_1EB194C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EB1950:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1EB1974;
            L_1EB1974:
            if (x1 != 1) {
                x20 = x0;
                goto L_1EB1B90;
            }
            t5 = __cxa_begin_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EEE4(x0);
            if ((x0 & 1) == 0) {
                x20 = t5;
                goto L_1EB1B68;
            }
            __cxa_end_catch(x0);
            il2cpp_helper_0xB0E95C("Failed to read save game header at path \"" /* string literal */);
            il2cpp_helper_0xB0E95C("\"" /* string literal */);
            t6 = System.String.Concat(x0, path, x0);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EBB0(x0);
            if (x0 == 0) {
                x20 = MEM64(t5);
                goto L_1EB1B64;
            }
            System.Exception.ctor(x0, t6, MEM64(t5));
            il2cpp_helper_0xB0E95C(typeof(UnityEngine.Debug));
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = x0;
                goto L_1EB1A24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x21 = x0;
            L_1EB1A24:
            UnityEngine.Debug.LogException(x21);
            if (*(0x3B067FC) != 0) goto L_1EB1A54;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1EB1A54:
            il2cpp_helper_0xB0E95C(typeof(System.IO.Path));
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_1EB1A80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x20 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
            L_1EB1A80:
            t7 = System.IO.Path.GetFileName(path);
            il2cpp_helper_0xB0E95C(typeof(Pixelfactor.IP.Engine.GameController));
            if (MEM32(x0 + 0xE0) != 0) {
                x19 = t7;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1EB1AAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x19 = t7;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1EB1AAC:
            if (*(0x3B07B16) != 0) goto L_1EB1ACC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1EB1ACC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EB1AE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EB1AE0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EB1B64;
            il2cpp_helper_0xB0E95C("It was not possible to load the file \"" /* string literal */);
            il2cpp_helper_0xB0E95C("\". Please ensure that a valid save file was selected or contact " /* string literal */);
            t8 = System.String.Concat(x0, x19, x0, MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x30));
            if (x20 == 0) {
                x0 = t8;
                goto L_1EB1B64;
            }
            il2cpp_helper_0xB0E95C("Load save file" /* string literal */);
            Pixelfactor.IP.UI.UIController.ShowMessageBox(x20, t8, 1, 0, 2, x0, 0x202);
            x20 = 0;
            goto L_1EB1934;
            L_1EB1B64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EB1B68:
            t9 = __cxa_allocate_exception(8);
            MEM64(t9) = MEM64(x20);
            t10 = __cxa_throw(t9);
            __cxa_end_catch(t10);
            x20 = t10;
            L_1EB1B90:
            t11 = _Unwind_Resume(x20);
            il2cpp_helper_0x8B290C(t11);
        }

        // RVA: 0x1EB1B9C Offset: 0x1EB1B9C
        private static void TryImportAndThenLoadGameFromCustomPath(string path)
        {
            if ((*(0x3B0A76C) & 1) != 0) {
                x19 = path;
                goto L_1EB1BC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0A76C) = 1;
            L_1EB1BC8:
            t1 = Pixelfactor.IP.UI.Screens.LoadGame.LoadGameHelper.GetSaveGameHeaderFromFilePath(path);
            if (t1 == 0) goto L_1EB1C44;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = t1;
                x20 = 0x3b07000;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1EB1BF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = t1;
            x20 = 0x3b07000;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1EB1BF4:
            if (MEM8(x20 + 0xB16) != 0) goto L_1EB1C10;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x20 + 0xB16) = 1;
            L_1EB1C10:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EB1C24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EB1C24:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EB1C50;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x378) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x378);
                goto L_1EB1C54;
            }
            Pixelfactor.IP.UI.ScenarioLoaderUI.TryLoadScenario(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x378), x19);
            L_1EB1C44:
            return;
            L_1EB1C50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EB1C54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1EB1C64;
            L_1EB1C64:
            if (x1 != 1) {
                x19 = x0;
                goto L_1EB1DE0;
            }
            t2 = __cxa_begin_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EEE4(x0);
            if ((x0 & 1) == 0) {
                x19 = t2;
                goto L_1EB1DB8;
            }
            __cxa_end_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(UnityEngine.Debug));
            if (MEM32(x0 + 0xE0) != 0) {
                x19 = MEM64(t2);
                goto L_1EB1CB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x19 = MEM64(t2);
            L_1EB1CB8:
            UnityEngine.Debug.LogException(x19);
            if (*(0x3B067FC) != 0) goto L_1EB1CE4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1EB1CE4:
            il2cpp_helper_0xB0E95C(typeof(Pixelfactor.IP.Engine.GameController));
            if (MEM32(x0 + 0xE0) != 0) {
                x19 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1EB1D14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x19 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1EB1D14:
            if (*(0x3B07B16) != 0) goto L_1EB1D38;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1EB1D38:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EB1D4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EB1D4C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EB1DB4;
            il2cpp_helper_0xB0E95C("An error occured loading the saved game. Please contact " /* string literal */);
            t3 = System.String.Concat(x0, MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x30));
            if (x19 == 0) {
                x0 = t3;
                goto L_1EB1DB4;
            }
            il2cpp_helper_0xB0E95C("Load save file" /* string literal */);
            Pixelfactor.IP.UI.UIController.ShowMessageBox(x19, t3, 1, 0, 2, x0, 0x202); // tail call
            return;
            L_1EB1DB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EB1DB8:
            t4 = __cxa_allocate_exception(8);
            MEM64(t4) = MEM64(x19);
            t5 = __cxa_throw(t4);
            __cxa_end_catch(t5);
            x19 = t5;
            L_1EB1DE0:
            t6 = _Unwind_Resume(x19);
            il2cpp_helper_0x8B290C(t6);
        }
    }
}
