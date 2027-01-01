// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.IO
// TypeDefIndex: 1034
// ============================================================================
namespace Pixelfactor.IP.IO
{
    public static class FileExporter
    {
        // ---- Fields ----
        private static Nullable<bool> exportFileSupported; // 0x0
        private static Nullable<bool> exportMultipleFilesSupported; // 0x2

        // ---- Methods ----

        // RVA: 0x1F02F88 Offset: 0x1F02F88
        public static bool IsExportFileSupported()
        {
            if ((*(0x3B0AAA4) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.IO.FileExporter));
                goto L_1F02FE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.IO.FileExporter));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<bool>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<bool>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<bool>.get_Value()));
            *(0x3B0AAA4) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.IO.FileExporter));
            L_1F02FE0:
            if (MEM8(MEM64(MEM64(x19) + 0xB8)) == 0) {
                x20 = &slot(methodof(System.Nullable<bool>.get_Value()));
                goto L_1F0300C;
            }
            return System.Nullable<bool>.get_Value(MEM64(MEM64(x19) + 0xB8)); // tail call
            L_1F0300C:
            t1 = NativeFilePicker.CanExportFiles();
            local_c = 0;
            System.Nullable<bool>.ctor((sp + 12), (t1 & 1));
            MEM16(MEM64(MEM64(x19) + 0xB8)) = 0;
            t2 = System.Nullable<bool>.get_Value(MEM64(MEM64(x19) + 0xB8));
            return (t2 & 1);
        }

        // RVA: 0x1F03064 Offset: 0x1F03064
        private static bool GetIsExportFileSupported()
        {
            return NativeFilePicker.CanExportFiles(); // tail call
        }

        // RVA: 0x1F0306C Offset: 0x1F0306C
        public static bool IsMultiFileExportSupported()
        {
            if ((*(0x3B0AAA5) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.IO.FileExporter));
                goto L_1F030C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.IO.FileExporter));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<bool>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<bool>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<bool>.get_Value()));
            *(0x3B0AAA5) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.IO.FileExporter));
            L_1F030C4:
            if (MEM8(MEM64(MEM64(x19) + 0xB8) + 0x2) == 0) {
                x20 = &slot(methodof(System.Nullable<bool>.get_Value()));
                goto L_1F030F0;
            }
            return System.Nullable<bool>.get_Value((MEM64(MEM64(x19) + 0xB8) + 0x2)); // tail call
            L_1F030F0:
            t1 = NativeFilePicker.CanExportMultipleFiles();
            local_c = 0;
            System.Nullable<bool>.ctor((sp + 12), (t1 & 1));
            MEM16(MEM64(MEM64(x19) + 0xB8) + 0x2) = 0;
            t2 = System.Nullable<bool>.get_Value((MEM64(MEM64(x19) + 0xB8) + 2));
            return (t2 & 1);
        }

        // RVA: 0x1F0314C Offset: 0x1F0314C
        private static bool GetIsMultiFileExportSupported()
        {
            return NativeFilePicker.CanExportMultipleFiles(); // tail call
        }

        // RVA: 0x1F03154 Offset: 0x1F03154
        public static void TryExportFiles(MonoBehaviour caller, IEnumerable<string> paths, Action<bool> callback)
        {
        }

        // RVA: 0x1F033E4 Offset: 0x1F033E4
        private static void TryExportFilesStandalone(MonoBehaviour caller, IEnumerable<string> paths, Action<bool> callback)
        {
            if ((*(0x3B0AAA6) & 1) != 0) {
                x1 = paths;
                x19 = paths;
                x2 = callback;
                x20 = caller;
                x21 = callback;
                x23 = &slot(typeof(Pixelfactor.IP.IO.FileExporter.<>c__DisplayClass7_0));
                goto L_1F0343C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<string>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.IO.FileExporter.<>c__DisplayClass7_0.<TryExportFilesStandalone>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.IO.FileExporter.<>c__DisplayClass7_0));
            *(0x3B0AAA6) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.IO.FileExporter.<>c__DisplayClass7_0));
            L_1F0343C:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1F035C4;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = paths;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), paths);
            MEM64(x0 + 0x18) = callback;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), callback);
            il2cpp_helper_0xB0EBB0(typeof(System.Action<string>));
            if (x0 == 0) {
                x19 = (x0 + 0x18);
                goto L_1F034D8;
            }
            System.Action<object>.ctor(x0, x0, methodof(Pixelfactor.IP.IO.FileExporter.<>c__DisplayClass7_0.<TryExportFilesStandalone>b__0()));
            t1 = Pixelfactor.IP.IO.FileExporter.ShowExportFileBrowserCoroutine(x0);
            if (caller == 0) {
                x0 = t1;
                x1 = t1;
                x19 = (x0 + 0x18);
                goto L_1F034DC;
            }
            UnityEngine.MonoBehaviour.StartCoroutine(caller, t1);
            return;
            L_1F034D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F034DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F034E8;
            L_1F034E8:
            if (x1 != 1) {
                x20 = x0;
                goto L_1F035F0;
            }
            t2 = __cxa_begin_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EEE4(x0);
            if ((x0 & 1) == 0) {
                x20 = t2;
                goto L_1F035C8;
            }
            __cxa_end_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(UnityEngine.Debug));
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = MEM64(t2);
                goto L_1F0353C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x20 = MEM64(t2);
            L_1F0353C:
            UnityEngine.Debug.LogException(x20);
            if (*(0x3B067FC) != 0) goto L_1F03568;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1F03568:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x20 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_1F035C4;
            }
            il2cpp_helper_0xB0E95C("An error occured while attempting to export the files (code: 1)." /* string literal */);
            Pixelfactor.IP.UI.UIController.ShowError(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), x0);
            if (MEM64(x19) == 0) {
                x20 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_1F035C4;
            }
            goto MEM64(MEM64(x19) + 0x18); // indirect jump / switch
            L_1F035C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F035C8:
            t3 = __cxa_allocate_exception(8);
            MEM64(t3) = MEM64(x20);
            t4 = __cxa_throw(t3);
            __cxa_end_catch(t4);
            x20 = t4;
            L_1F035F0:
            t5 = _Unwind_Resume(x20);
            il2cpp_helper_0x8B290C(t5);
        }

        // RVA: 0x1F03678 Offset: 0x1F03678
        private static void ExportFilesStandalone(IEnumerable<string> paths, string exportLocation, Action<bool> callback)
        {
            if ((*(0x3B0AAA7) & 1) != 0) {
                x1 = exportLocation;
                x19 = exportLocation;
                x2 = callback;
                x21 = paths;
                x22 = callback;
                x23 = &slot(typeof(Pixelfactor.IP.IO.FileExporter.<>c__DisplayClass8_0));
                goto L_1F03744;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<string>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<string, string>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToArray<string>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<string, string>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<string, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.IO.FileExporter.<>c.<ExportFilesStandalone>b__8_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.IO.FileExporter.<>c__DisplayClass8_0.<ExportFilesStandalone>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.IO.FileExporter.<>c__DisplayClass8_0.<ExportFilesStandalone>b__2()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.IO.FileExporter.<>c__DisplayClass8_0));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.IO.FileExporter.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("Overwrite existing files?" /* string literal */);
            *(0x3B0AAA7) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.IO.FileExporter.<>c__DisplayClass8_0));
            L_1F03744:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1F039E8;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = exportLocation;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), exportLocation);
            MEM64(x0 + 0x28) = callback;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), callback);
            t1 = System.Linq.Enumerable.ToArray<object>(paths);
            MEM64(x0 + 0x18) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t1);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<string, string>));
            if (x0 == 0) goto L_1F039E8;
            System.Func<object, object>.ctor(x0, x0, methodof(Pixelfactor.IP.IO.FileExporter.<>c__DisplayClass8_0.<ExportFilesStandalone>b__0()));
            t2 = System.Linq.Enumerable.Select<object, object>(MEM64((x0 + 0x18)), x0);
            t3 = System.Linq.Enumerable.ToArray<object>(t2);
            MEM64(x0 + 0x20) = t3;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), t3);
            if (MEM32(typeof(Pixelfactor.IP.IO.FileExporter.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.IO.FileExporter.<>c);
                x19 = (x0 + 0x28);
                x20 = x0;
                x21 = (x0 + 0x18);
                x22 = (x0 + 0x20);
                x23 = MEM64((x0 + 0x20));
                x26 = &slot(typeof(Pixelfactor.IP.IO.FileExporter.<>c));
                goto L_1F03830;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.IO.FileExporter.<>c));
            x0 = typeof(Pixelfactor.IP.IO.FileExporter.<>c);
            x19 = (x0 + 0x28);
            x20 = x0;
            x21 = (x0 + 0x18);
            x22 = (x0 + 0x20);
            x23 = MEM64((x0 + 0x20));
            x26 = &slot(typeof(Pixelfactor.IP.IO.FileExporter.<>c));
            L_1F03830:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x24 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F03898;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x24 = &slot(typeof(System.Func<string, bool>));
                goto L_1F03854;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x26);
            x24 = &slot(typeof(System.Func<string, bool>));
            L_1F03854:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_1F039E8;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.IO.FileExporter.<>c.<ExportFilesStandalone>b__8_1()));
            MEM64(MEM64(MEM64(x26) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x26) + 0xB8) + 0x8), x0);
            x24 = x0;
            L_1F03898:
            t4 = System.Linq.Enumerable.Any<object>(x23, x24);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F0395C;
            }
            if (*(0x3B067FC) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
                goto L_1F038DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
            L_1F038DC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F039E8;
            Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler.ctor(x0, x20, methodof(Pixelfactor.IP.IO.FileExporter.<>c__DisplayClass8_0.<ExportFilesStandalone>b__2()));
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1F039E8;
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), "Overwrite existing files?" /* string literal */, 2, x0, 4, 0, 0x202); // tail call
            return;
            L_1F0395C:
            if (MEM64(x21) == 0) goto L_1F039E8;
            x20 = 4;
            x8 = MEM64(x21);
            L_1F03968:
            if ((x20 - 4) >= MEM32(x8 + 0x18)) goto L_1F039B8;
            if ((x20 - 4) >= MEM32(x8 + 0x18)) goto L_1F039EC;
            if (MEM64(x22) == 0) goto L_1F039E8;
            if ((x20 - 4) >= MEM32(MEM64(x22) + 0x18)) goto L_1F039EC;
            System.IO.File.Copy(MEM64(x8[x20]), MEM64(MEM64(x22)[x20]), 0);
            if (MEM64(x21) != 0) {
                x20 = (x20 + 1);
                x8 = MEM64(x21);
                goto L_1F03968;
            }
            goto L_1F039E8;
            L_1F039B8:
            if (MEM64(x19) == 0) goto L_1F039E8;
            goto MEM64(MEM64(x19) + 0x18); // indirect jump / switch
            L_1F039E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F039EC:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1F03160 Offset: 0x1F03160
        private static void TryExportFilesNative(IEnumerable<string> paths, Action<bool> callback)
        {
            if ((*(0x3B0AAA8) & 1) != 0) {
                x1 = callback;
                x19 = paths;
                x20 = callback;
                x22 = &slot(typeof(Pixelfactor.IP.IO.FileExporter.<>c__DisplayClass9_0));
                goto L_1F031D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToArray<string>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(NativeFilePicker.FilesExportedCallback));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.IO.FileExporter.<>c__DisplayClass9_0.<TryExportFilesNative>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.IO.FileExporter.<>c__DisplayClass9_0));
            IL2CPP_RUNTIME_CLASS_INIT("No permission" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Permission to access file system was denied. Please check application permissions." /* string literal */);
            *(0x3B0AAA8) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.IO.FileExporter.<>c__DisplayClass9_0));
            L_1F031D8:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1F033AC;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = callback;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), callback);
            t1 = System.Linq.Enumerable.ToArray<object>(paths);
            il2cpp_helper_0xB0EBB0(typeof(NativeFilePicker.FilesExportedCallback));
            if (x0 == 0) goto L_1F032D8;
            NativeFilePicker.FilesExportedCallback.ctor(x0, x0, methodof(Pixelfactor.IP.IO.FileExporter.<>c__DisplayClass9_0.<TryExportFilesNative>b__0()));
            t2 = NativeFilePicker.ExportMultipleFiles(t1, x0);
            if (t2 != 0) goto L_1F032C8;
            if (*(0x3B067FC) != 0) goto L_1F03280;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1F03280:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_1F032DC;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), "Permission to access file system was denied. Please check application permissions." /* string literal */, 1, 0, 1, "No permission" /* string literal */, 0x202);
            L_1F032C8:
            return;
            L_1F032D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F032DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F032EC;
            L_1F032EC:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F033D8;
            }
            t3 = __cxa_begin_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EEE4(x0);
            if ((x0 & 1) == 0) {
                x19 = t3;
                goto L_1F033B0;
            }
            __cxa_end_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(UnityEngine.Debug));
            if (MEM32(x0 + 0xE0) != 0) {
                x19 = MEM64(t3);
                goto L_1F03340;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x19 = MEM64(t3);
            L_1F03340:
            UnityEngine.Debug.LogException(x19);
            if (*(0x3B067FC) != 0) goto L_1F0336C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1F0336C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x19 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_1F033AC;
            }
            il2cpp_helper_0xB0E95C("An error occured while attempting to export file" /* string literal */);
            Pixelfactor.IP.UI.UIController.ShowError(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), x0); // tail call
            return;
            L_1F033AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F033B0:
            t4 = __cxa_allocate_exception(8);
            MEM64(t4) = MEM64(x19);
            t5 = __cxa_throw(t4);
            __cxa_end_catch(t5);
            x19 = t5;
            L_1F033D8:
            t6 = _Unwind_Resume(x19);
            il2cpp_helper_0x8B290C(t6);
        }

        // RVA: 0x1F03A00 Offset: 0x1F03A00
        public static void TryExportFile(MonoBehaviour caller, string path, Action<bool> callback)
        {
        }

        // RVA: 0x1F03C68 Offset: 0x1F03C68
        private static void TryExportFileStandalone(MonoBehaviour caller, string currentPath, Action<bool> callback)
        {
            if ((*(0x3B0AAA9) & 1) != 0) {
                x1 = currentPath;
                x19 = currentPath;
                x2 = callback;
                x20 = caller;
                x21 = callback;
                x23 = &slot(typeof(Pixelfactor.IP.IO.FileExporter.<>c__DisplayClass11_0));
                goto L_1F03CC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<string>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.IO.FileExporter.<>c__DisplayClass11_0.<TryExportFileStandalone>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.IO.FileExporter.<>c__DisplayClass11_0));
            *(0x3B0AAA9) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.IO.FileExporter.<>c__DisplayClass11_0));
            L_1F03CC0:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1F03E48;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = currentPath;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), currentPath);
            MEM64(x0 + 0x18) = callback;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), callback);
            il2cpp_helper_0xB0EBB0(typeof(System.Action<string>));
            if (x0 == 0) {
                x19 = (x0 + 0x18);
                goto L_1F03D5C;
            }
            System.Action<object>.ctor(x0, x0, methodof(Pixelfactor.IP.IO.FileExporter.<>c__DisplayClass11_0.<TryExportFileStandalone>b__0()));
            t1 = Pixelfactor.IP.IO.FileExporter.ShowExportFileBrowserCoroutine(x0);
            if (caller == 0) {
                x0 = t1;
                x1 = t1;
                x19 = (x0 + 0x18);
                goto L_1F03D60;
            }
            UnityEngine.MonoBehaviour.StartCoroutine(caller, t1);
            return;
            L_1F03D5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F03D60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F03D6C;
            L_1F03D6C:
            if (x1 != 1) {
                x20 = x0;
                goto L_1F03E74;
            }
            t2 = __cxa_begin_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EEE4(x0);
            if ((x0 & 1) == 0) {
                x20 = t2;
                goto L_1F03E4C;
            }
            __cxa_end_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(UnityEngine.Debug));
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = MEM64(t2);
                goto L_1F03DC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x20 = MEM64(t2);
            L_1F03DC0:
            UnityEngine.Debug.LogException(x20);
            if (*(0x3B067FC) != 0) goto L_1F03DEC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1F03DEC:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x20 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_1F03E48;
            }
            il2cpp_helper_0xB0E95C("An error occured while attempting to export the file (code: 1)." /* string literal */);
            Pixelfactor.IP.UI.UIController.ShowError(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), x0);
            if (MEM64(x19) == 0) {
                x20 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_1F03E48;
            }
            goto MEM64(MEM64(x19) + 0x18); // indirect jump / switch
            L_1F03E48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F03E4C:
            t3 = __cxa_allocate_exception(8);
            MEM64(t3) = MEM64(x20);
            t4 = __cxa_throw(t3);
            __cxa_end_catch(t4);
            x20 = t4;
            L_1F03E74:
            t5 = _Unwind_Resume(x20);
            il2cpp_helper_0x8B290C(t5);
        }

        // RVA: 0x1F03604 Offset: 0x1F03604
        private static IEnumerator ShowExportFileBrowserCoroutine(Action<string> callback)
        {
            if ((*(0x3B0AAAA) & 1) != 0) {
                x19 = callback;
                x21 = &slot(typeof(Pixelfactor.IP.IO.FileExporter.<ShowExportFileBrowserCoroutine>d__12));
                goto L_1F03638;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.IO.FileExporter.<ShowExportFileBrowserCoroutine>d__12));
            *(0x3B0AAAA) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.IO.FileExporter.<ShowExportFileBrowserCoroutine>d__12));
            L_1F03638:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F03674;
            System.Object.ctor(x0);
            MEM32(x0 + 0x10) = 0;
            MEM64(x0 + 0x20) = callback;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), callback);
            return x0;
            L_1F03674:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F03A0C Offset: 0x1F03A0C
        private static void TryExportFileNative(string path, Action<bool> callback)
        {
            if ((*(0x3B0AAAB) & 1) != 0) {
                x1 = callback;
                x19 = path;
                x20 = callback;
                x22 = &slot(typeof(Pixelfactor.IP.IO.FileExporter.<>c__DisplayClass13_0));
                goto L_1F03A78;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(NativeFilePicker.FilesExportedCallback));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.IO.FileExporter.<>c__DisplayClass13_0.<TryExportFileNative>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.IO.FileExporter.<>c__DisplayClass13_0));
            IL2CPP_RUNTIME_CLASS_INIT("No permission" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Permission to access file system was denied. Please check application permissions." /* string literal */);
            *(0x3B0AAAB) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.IO.FileExporter.<>c__DisplayClass13_0));
            L_1F03A78:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1F03C30;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = callback;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), callback);
            il2cpp_helper_0xB0EBB0(typeof(NativeFilePicker.FilesExportedCallback));
            if (x0 == 0) goto L_1F03B60;
            NativeFilePicker.FilesExportedCallback.ctor(x0, x0, methodof(Pixelfactor.IP.IO.FileExporter.<>c__DisplayClass13_0.<TryExportFileNative>b__0()));
            t1 = NativeFilePicker.ExportFile(path, x0);
            if (t1 != 0) goto L_1F03B50;
            if (*(0x3B067FC) != 0) goto L_1F03B08;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1F03B08:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_1F03B64;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), "Permission to access file system was denied. Please check application permissions." /* string literal */, 1, 0, 1, "No permission" /* string literal */, 0x202);
            L_1F03B50:
            return;
            L_1F03B60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F03B64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F03B70;
            L_1F03B70:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F03C5C;
            }
            t2 = __cxa_begin_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EEE4(x0);
            if ((x0 & 1) == 0) {
                x19 = t2;
                goto L_1F03C34;
            }
            __cxa_end_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(UnityEngine.Debug));
            if (MEM32(x0 + 0xE0) != 0) {
                x19 = MEM64(t2);
                goto L_1F03BC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x19 = MEM64(t2);
            L_1F03BC4:
            UnityEngine.Debug.LogException(x19);
            if (*(0x3B067FC) != 0) goto L_1F03BF0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1F03BF0:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x19 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_1F03C30;
            }
            il2cpp_helper_0xB0E95C("An error occured while attempting to export file" /* string literal */);
            Pixelfactor.IP.UI.UIController.ShowError(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), x0); // tail call
            return;
            L_1F03C30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F03C34:
            t3 = __cxa_allocate_exception(8);
            MEM64(t3) = MEM64(x19);
            t4 = __cxa_throw(t3);
            __cxa_end_catch(t4);
            x19 = t4;
            L_1F03C5C:
            t5 = _Unwind_Resume(x19);
            il2cpp_helper_0x8B290C(t5);
        }
    }
}
