// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.IO
// TypeDefIndex: 1039
// ============================================================================
namespace Pixelfactor.IP.IO
{
    public static class FileImporter
    {
        // ---- Fields ----
        private static Nullable<bool> importMultipleFilesSupported; // 0x0

        // ---- Methods ----

        // RVA: 0x1F04784 Offset: 0x1F04784
        public static bool IsImportFileSupported()
        {
            return 1;
        }

        // RVA: 0x1F0478C Offset: 0x1F0478C
        public static bool IsMultiFileImportSupported()
        {
            if ((*(0x3B0AAB0) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.IO.FileImporter));
                goto L_1F047E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.IO.FileImporter));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<bool>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<bool>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<bool>.get_Value()));
            *(0x3B0AAB0) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.IO.FileImporter));
            L_1F047E4:
            if (MEM8(MEM64(MEM64(x19) + 0xB8)) == 0) {
                x20 = &slot(methodof(System.Nullable<bool>.get_Value()));
                goto L_1F04810;
            }
            return System.Nullable<bool>.get_Value(MEM64(MEM64(x19) + 0xB8)); // tail call
            L_1F04810:
            t1 = NativeFilePicker.CanPickMultipleFiles();
            local_c = 0;
            System.Nullable<bool>.ctor((sp + 12), (t1 & 1));
            MEM16(MEM64(MEM64(x19) + 0xB8)) = 0;
            t2 = System.Nullable<bool>.get_Value(MEM64(MEM64(x19) + 0xB8));
            return (t2 & 1);
        }

        // RVA: 0x1F04868 Offset: 0x1F04868
        private static bool GetIsMultiFileImportSupported()
        {
            return NativeFilePicker.CanPickMultipleFiles(); // tail call
        }

        // RVA: 0x1F04870 Offset: 0x1F04870
        private static IEnumerator ShowFileBrowserDialogCoroutine(Action<string> callback)
        {
            if ((*(0x3B0AAB1) & 1) != 0) {
                x19 = callback;
                x21 = &slot(typeof(Pixelfactor.IP.IO.FileImporter.<ShowFileBrowserDialogCoroutine>d__4));
                goto L_1F048A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.IO.FileImporter.<ShowFileBrowserDialogCoroutine>d__4));
            *(0x3B0AAB1) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.IO.FileImporter.<ShowFileBrowserDialogCoroutine>d__4));
            L_1F048A4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F048E0;
            System.Object.ctor(x0);
            MEM32(x0 + 0x10) = 0;
            MEM64(x0 + 0x20) = callback;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), callback);
            return x0;
            L_1F048E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F0490C Offset: 0x1F0490C
        private static void TryGetFileFromBrowserNative(Action<string> callback)
        {
            if ((*(0x3B0AAB2) & 1) != 0) {
                x19 = callback;
                x21 = &slot(typeof(Pixelfactor.IP.IO.FileImporter.<>c__DisplayClass5_0));
                goto L_1F04964;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(NativeFilePicker.FilePickedCallback));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string[]));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.IO.FileImporter.<>c__DisplayClass5_0.<TryGetFileFromBrowserNative>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.IO.FileImporter.<>c__DisplayClass5_0));
            *(0x3B0AAB2) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.IO.FileImporter.<>c__DisplayClass5_0));
            L_1F04964:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F04B20;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = callback;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), callback);
            t1 = Pixelfactor.IP.IO.IOHelper.GetBinaryFileType();
            il2cpp_helper_0xB0EBB0(typeof(NativeFilePicker.FilePickedCallback));
            if (x0 == 0) goto L_1F04A3C;
            NativeFilePicker.FilePickedCallback.ctor(x0, x0, methodof(Pixelfactor.IP.IO.FileImporter.<>c__DisplayClass5_0.<TryGetFileFromBrowserNative>b__0()));
            il2cpp_helper_0xB0E9F0(typeof(string[]));
            if (x0 == 0) goto L_1F04A40;
            if (t1 == 0) {
                x19 = x0;
                x20 = t1;
                x21 = x0;
                goto L_1F04A00;
            }
            il2cpp_helper_0xB0EA84(t1);
            if (x0 == 0) goto L_1F04A48;
            x19 = x0;
            x20 = t1;
            x21 = x0;
            L_1F04A00:
            if (MEM32(x21 + 0x18) == 0) goto L_1F04A44;
            MEM64(x21 + 0x20) = x20;
            IL2CPP_WRITE_BARRIER((x21 + 0x20), x20);
            t2 = NativeFilePicker.PickFile(x19, x21);
            if (t2 != 0) goto L_1F04A30;
            Pixelfactor.IP.IO.FileImporter.ShowBrowseForFilesPermissionError();
            L_1F04A30:
            return;
            L_1F04A3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F04A40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F04A44:
            il2cpp_helper_0xB0EBC8(x0);
            L_1F04A48:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            goto L_1F04A64;
            L_1F04A64:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F04B4C;
            }
            t3 = __cxa_begin_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EEE4(x0);
            if ((x0 & 1) == 0) {
                x19 = t3;
                goto L_1F04B24;
            }
            __cxa_end_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(UnityEngine.Debug));
            if (MEM32(x0 + 0xE0) != 0) {
                x19 = MEM64(t3);
                goto L_1F04AB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x19 = MEM64(t3);
            L_1F04AB8:
            UnityEngine.Debug.LogException(x19);
            if (*(0x3B067FC) != 0) goto L_1F04AE4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1F04AE4:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x19 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_1F04B20;
            }
            il2cpp_helper_0xB0E95C("An error occured attempting to browse for files" /* string literal */);
            Pixelfactor.IP.UI.UIController.ShowError(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), x0); // tail call
            return;
            L_1F04B20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F04B24:
            t4 = __cxa_allocate_exception(8);
            MEM64(t4) = MEM64(x19);
            t5 = __cxa_throw(t4);
            __cxa_end_catch(t5);
            x19 = t5;
            L_1F04B4C:
            t6 = _Unwind_Resume(x19);
            il2cpp_helper_0x8B290C(t6);
        }

        // RVA: 0x1F04C44 Offset: 0x1F04C44
        public static void TryGetFilesFromBrowser(MonoBehaviour caller, Action<string[]> callback)
        {
        }

        // RVA: 0x1F04E98 Offset: 0x1F04E98
        private static void TryGetFilesFromBrowserStandalone(MonoBehaviour caller, Action<string[]> callback)
        {
            Pixelfactor.IP.IO.FileImporter.InitStandaloneFileBrowserForSavedGameFiles();
            t1 = Pixelfactor.IP.IO.FileImporter.ShowMultiFileBrowserDialogCoroutine(callback);
            if (caller == 0) {
                x0 = t1;
                goto L_1F04ED0;
            }
            return UnityEngine.MonoBehaviour.StartCoroutine(caller, t1); // tail call
            L_1F04ED0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F05060 Offset: 0x1F05060
        private static IEnumerator ShowMultiFileBrowserDialogCoroutine(Action<string[]> callback)
        {
            if ((*(0x3B0AAB3) & 1) != 0) {
                x19 = callback;
                x21 = &slot(typeof(Pixelfactor.IP.IO.FileImporter.<ShowMultiFileBrowserDialogCoroutine>d__8));
                goto L_1F05094;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.IO.FileImporter.<ShowMultiFileBrowserDialogCoroutine>d__8));
            *(0x3B0AAB3) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.IO.FileImporter.<ShowMultiFileBrowserDialogCoroutine>d__8));
            L_1F05094:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F050D0;
            System.Object.ctor(x0);
            MEM32(x0 + 0x10) = 0;
            MEM64(x0 + 0x20) = callback;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), callback);
            return x0;
            L_1F050D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F04C4C Offset: 0x1F04C4C
        private static void TryGetFilesFromBrowserNative(Action<string[]> callback)
        {
            if ((*(0x3B0AAB4) & 1) != 0) {
                x19 = callback;
                x21 = &slot(typeof(Pixelfactor.IP.IO.FileImporter.<>c__DisplayClass9_0));
                goto L_1F04CA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(NativeFilePicker.MultipleFilesPickedCallback));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string[]));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.IO.FileImporter.<>c__DisplayClass9_0.<TryGetFilesFromBrowserNative>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.IO.FileImporter.<>c__DisplayClass9_0));
            *(0x3B0AAB4) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.IO.FileImporter.<>c__DisplayClass9_0));
            L_1F04CA4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F04E60;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = callback;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), callback);
            t1 = Pixelfactor.IP.IO.IOHelper.GetBinaryFileType();
            il2cpp_helper_0xB0EBB0(typeof(NativeFilePicker.MultipleFilesPickedCallback));
            if (x0 == 0) goto L_1F04D7C;
            NativeFilePicker.MultipleFilesPickedCallback.ctor(x0, x0, methodof(Pixelfactor.IP.IO.FileImporter.<>c__DisplayClass9_0.<TryGetFilesFromBrowserNative>b__0()));
            il2cpp_helper_0xB0E9F0(typeof(string[]));
            if (x0 == 0) goto L_1F04D80;
            if (t1 == 0) {
                x19 = x0;
                x20 = t1;
                x21 = x0;
                goto L_1F04D40;
            }
            il2cpp_helper_0xB0EA84(t1);
            if (x0 == 0) goto L_1F04D88;
            x19 = x0;
            x20 = t1;
            x21 = x0;
            L_1F04D40:
            if (MEM32(x21 + 0x18) == 0) goto L_1F04D84;
            MEM64(x21 + 0x20) = x20;
            IL2CPP_WRITE_BARRIER((x21 + 0x20), x20);
            t2 = NativeFilePicker.PickMultipleFiles(x19, x21);
            if (t2 != 0) goto L_1F04D70;
            Pixelfactor.IP.IO.FileImporter.ShowBrowseForFilesPermissionError();
            L_1F04D70:
            return;
            L_1F04D7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F04D80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F04D84:
            il2cpp_helper_0xB0EBC8(x0);
            L_1F04D88:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            goto L_1F04DA4;
            L_1F04DA4:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F04E8C;
            }
            t3 = __cxa_begin_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EEE4(x0);
            if ((x0 & 1) == 0) {
                x19 = t3;
                goto L_1F04E64;
            }
            __cxa_end_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(UnityEngine.Debug));
            if (MEM32(x0 + 0xE0) != 0) {
                x19 = MEM64(t3);
                goto L_1F04DF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x19 = MEM64(t3);
            L_1F04DF8:
            UnityEngine.Debug.LogException(x19);
            if (*(0x3B067FC) != 0) goto L_1F04E24;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1F04E24:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x19 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_1F04E60;
            }
            il2cpp_helper_0xB0E95C("An error occured attempting to browse for files" /* string literal */);
            Pixelfactor.IP.UI.UIController.ShowError(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), x0); // tail call
            return;
            L_1F04E60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F04E64:
            t4 = __cxa_allocate_exception(8);
            MEM64(t4) = MEM64(x19);
            t5 = __cxa_throw(t4);
            __cxa_end_catch(t5);
            x19 = t5;
            L_1F04E8C:
            t6 = _Unwind_Resume(x19);
            il2cpp_helper_0x8B290C(t6);
        }

        // RVA: 0x1F04BA4 Offset: 0x1F04BA4
        public static void ShowBrowseForFilesPermissionError()
        {
            if ((*(0x3B0AAB5) & 1) != 0) goto L_1F04BD4;
            IL2CPP_RUNTIME_CLASS_INIT("No permission" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Permission to browse for files was denied. Please check application permissions." /* string literal */);
            *(0x3B0AAB5) = 1;
            L_1F04BD4:
            if (*(0x3B067FC) != 0) goto L_1F04BF4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1F04BF4:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_1F04C40;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), "Permission to browse for files was denied. Please check application permissions." /* string literal */, 1, 0, 1, "No permission" /* string literal */, 0x202); // tail call
            return;
            L_1F04C40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F05104 Offset: 0x1F05104
        public static void TryGetFileFromBrowser(MonoBehaviour caller, Action<string> callback)
        {
            Pixelfactor.IP.IO.FileImporter.TryGetFileFromBrowserNative(callback); // tail call
            return;
        }

        // RVA: 0x1F0510C Offset: 0x1F0510C
        private static void TryGetFileFromBrowserStandalone(MonoBehaviour caller, Action<string> callback)
        {
            Pixelfactor.IP.IO.FileImporter.InitStandaloneFileBrowserForSavedGameFiles();
            t1 = Pixelfactor.IP.IO.FileImporter.ShowFileBrowserDialogCoroutine(callback);
            if (caller == 0) {
                x0 = t1;
                goto L_1F05144;
            }
            return UnityEngine.MonoBehaviour.StartCoroutine(caller, t1); // tail call
            L_1F05144:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F04ED4 Offset: 0x1F04ED4
        private static void InitStandaloneFileBrowserForSavedGameFiles()
        {
            if ((*(0x3B0AAB6) & 1) != 0) {
                x19 = &slot(typeof(SimpleFileBrowser.FileBrowser.Filter[]));
                x22 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
                goto L_1F04F4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(SimpleFileBrowser.FileBrowser));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(SimpleFileBrowser.FileBrowser.Filter[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(SimpleFileBrowser.FileBrowser.Filter));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
            IL2CPP_RUNTIME_CLASS_INIT("Data" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("." /* string literal */);
            *(0x3B0AAB6) = 1;
            x19 = &slot(typeof(SimpleFileBrowser.FileBrowser.Filter[]));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
            L_1F04F4C:
            il2cpp_helper_0xB0E9F0(MEM64(x19));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = x0;
                x20 = &slot(typeof(SimpleFileBrowser.FileBrowser.Filter));
                x23 = &slot("." /* string literal */);
                x8 = MEM64(x22);
                goto L_1F04F84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = x0;
            x20 = &slot(typeof(SimpleFileBrowser.FileBrowser.Filter));
            x23 = &slot("." /* string literal */);
            x8 = MEM64(x22);
            L_1F04F84:
            t1 = System.String.Concat(MEM64(x23), MEM64(MEM64(x8 + 0xB8) + 0x8));
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1F0504C;
            SimpleFileBrowser.FileBrowser.Filter.ctor(x0, "Data" /* string literal */, t1);
            if (x19 == 0) goto L_1F0504C;
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) goto L_1F05050;
            if (MEM32(x19 + 0x18) == 0) goto L_1F0505C;
            MEM64(x19 + 0x20) = x0;
            IL2CPP_WRITE_BARRIER((x19 + 0x20), x0);
            if (MEM32(typeof(SimpleFileBrowser.FileBrowser) + 0xE0) != 0) goto L_1F05010;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(SimpleFileBrowser.FileBrowser));
            L_1F05010:
            SimpleFileBrowser.FileBrowser.SetFilters(1, x19);
            System.String.Concat(MEM64(x23), MEM64(MEM64(MEM64(x22) + 0xB8) + 0x8));
            return SimpleFileBrowser.FileBrowser.SetDefaultFilter(x0); // tail call
            L_1F0504C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F05050:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            L_1F0505C:
            il2cpp_helper_0xB0EBC8(x0);
        }
    }
}
