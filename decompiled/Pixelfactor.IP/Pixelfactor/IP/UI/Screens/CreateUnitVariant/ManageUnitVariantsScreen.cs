// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.CreateUnitVariant
// TypeDefIndex: 798
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.CreateUnitVariant
{
    public class ManageUnitVariantsScreen : ScreenBase
    {
        // ---- Fields ----
        private CustomVariantType <VariantType>k__BackingField; // 0xA8
        public bool MultiExportSupported; // 0xAC
        public bool MultiImportSupported; // 0xAD
        public PopupMenu ContextPopupMenu; // 0xB0
        public Button ExportButton; // 0xB8
        public Button DeleteButton; // 0xC0
        public Button EditButton; // 0xC8
        public Button CreateButton; // 0xD0
        public ManageUnitVariantsList VariantsList; // 0xD8
        public Button ImportVariantButton; // 0xE0

        // ---- Methods ----

        // RVA: 0x1E93770 Offset: 0x1E93770
        public CustomVariantType get_VariantType()
        {
            return this.<VariantType>k__BackingField;
        }

        // RVA: 0x1E93778 Offset: 0x1E93778
        public void set_VariantType(CustomVariantType value)
        {
            this.<VariantType>k__BackingField = value;
            return;
        }

        // RVA: 0x1E93780 Offset: 0x1E93780
        protected override void awake()
        {
            if ((*(0x3B0A60B) & 1) != 0) {
                x19 = this;
                goto L_1E93804;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.CreateButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.DeleteButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.EditButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.ExportButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.ImportVariantButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.VariantsList_SelectedItemsChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Controls.ScrollListBase.SelectedItemsChangedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0A60B) = 1;
            L_1E93804:
            Pixelfactor.IP.UI.Screens.ScreenBase.awake(this);
            if (this.EditButton == 0) goto L_1E939D4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E939D4;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.EditButtonClick()));
            if (MEM64(this.EditButton + 0xF8) == 0) goto L_1E939D4;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.EditButton + 0xF8), x0);
            if (this.DeleteButton == 0) goto L_1E939D4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E939D4;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.DeleteButtonClick()));
            if (MEM64(this.DeleteButton + 0xF8) == 0) goto L_1E939D4;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.DeleteButton + 0xF8), x0);
            if (this.CreateButton == 0) goto L_1E939D4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E939D4;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.CreateButtonClick()));
            if (MEM64(this.CreateButton + 0xF8) == 0) goto L_1E939D4;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.CreateButton + 0xF8), x0);
            if (this.ImportVariantButton == 0) goto L_1E939D4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E939D4;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.ImportVariantButtonClick()));
            if (MEM64(this.ImportVariantButton + 0xF8) == 0) goto L_1E939D4;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ImportVariantButton + 0xF8), x0);
            if (this.ExportButton == 0) goto L_1E939D4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E939D4;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.ExportButtonClick()));
            if (MEM64(this.ExportButton + 0xF8) == 0) goto L_1E939D4;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ExportButton + 0xF8), x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Controls.ScrollListBase.SelectedItemsChangedHandler));
            if (x0 == 0) goto L_1E939D4;
            Pixelfactor.IP.UI.Controls.ScrollListBase.SelectedItemsChangedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.VariantsList_SelectedItemsChanged()));
            if (this.VariantsList == 0) goto L_1E939D4;
            Pixelfactor.IP.UI.Controls.ScrollListBase.add_SelectedItemsChanged(this.VariantsList, x0); // tail call
            return;
            L_1E939D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E939D8 Offset: 0x1E939D8
        protected override void refresh()
        {
            if ((*(0x3B0A60C) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
                goto L_1E93A5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderBy<ManageUnitVariantItemWrapper, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ThenBy<ManageUnitVariantItemWrapper, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ManageUnitVariantItemWrapper, int>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.<>c.<refresh>b__14_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.<>c.<refresh>b__14_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.<>c));
            *(0x3B0A60C) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            L_1E93A5C:
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.RefreshSelectedItemInfo(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.<VariantType>k__BackingField;
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.<>c));
                goto L_1E93A8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.<VariantType>k__BackingField;
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.<>c));
            L_1E93A8C:
            t1 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.LoadCustomVariantsWithFileName(x20);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t1;
                x8 = MEM64(x23);
                goto L_1E93AB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t1;
            x8 = MEM64(x23);
            L_1E93AB4:
            if (MEM64(MEM64(x8 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x8);
                x24 = &slot(typeof(System.Func<ManageUnitVariantItemWrapper, int>));
                goto L_1E93B20;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x24 = &slot(typeof(System.Func<ManageUnitVariantItemWrapper, int>));
                goto L_1E93ADC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x24 = &slot(typeof(System.Func<ManageUnitVariantItemWrapper, int>));
            x8 = MEM64(x23);
            L_1E93ADC:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_1E93BFC;
            System.Func<object, int>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.<>c.<refresh>b__14_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_1E93B20:
            t2 = System.Linq.Enumerable.OrderBy<object, int>(x20, x21);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t2;
                x8 = MEM64(x23);
                goto L_1E93B54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t2;
            x8 = MEM64(x23);
            L_1E93B54:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_1E93BB8;
            }
            if (MEM32(x8 + 0xE0) != 0) goto L_1E93B74;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x8 = MEM64(x23);
            L_1E93B74:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_1E93BFC;
            System.Func<object, int>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.<>c.<refresh>b__14_1()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x10), x0);
            x21 = x0;
            L_1E93BB8:
            t3 = System.Linq.Enumerable.ThenBy<object, int>(x20, x21);
            if (this.VariantsList == 0) {
                x0 = t3;
                goto L_1E93BFC;
            }
            goto MEM64(MEM64(this.VariantsList) + 0x1E8); // indirect jump / switch
            L_1E93BFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E93D34 Offset: 0x1E93D34
        private void ImportVariantButtonClick()
        {
            if ((*(0x3B0A60D) & 1) != 0) {
                x19 = this;
                goto L_1E93D84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<string>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<string[]>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.<ImportVariantButtonClick>b__15_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.<ImportVariantButtonClick>b__15_1()));
            *(0x3B0A60D) = 1;
            L_1E93D84:
            t1 = Pixelfactor.IP.IO.FileImporter.IsImportFileSupported();
            if ((t1 & 1) == 0) goto L_1E93DEC;
            t2 = Pixelfactor.IP.IO.FileImporter.IsMultiFileImportSupported();
            if ((t2 & 1) == 0) goto L_1E93DF8;
            if (this.MultiImportSupported == 0) goto L_1E93DF8;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<string[]>));
            if (x0 == 0) goto L_1E93E40;
            System.Action<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.<ImportVariantButtonClick>b__15_1()));
            Pixelfactor.IP.IO.FileImporter.TryGetFilesFromBrowser(this, x0); // tail call
            return;
            L_1E93DEC:
            return;
            L_1E93DF8:
            il2cpp_helper_0xB0EBB0(typeof(System.Action<string>));
            if (x0 == 0) goto L_1E93E40;
            System.Action<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.<ImportVariantButtonClick>b__15_0()));
            Pixelfactor.IP.IO.FileImporter.TryGetFileFromBrowser(this, x0); // tail call
            return;
            L_1E93E40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E93E7C Offset: 0x1E93E7C
        private void ImportMultipleVariantsFromPaths(string[] filePaths)
        {
            if ((*(0x3B0A60E) & 1) != 0) {
                x1 = filePaths;
                x19 = this;
                x20 = filePaths;
                x21 = &slot(typeof(System.Collections.Generic.List<CustomUnitVariant>));
                goto L_1E93F60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<ManageUnitVariantItemWrapper, CustomUnitVariant>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CustomUnitVariant>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CustomUnitVariant>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CustomUnitVariant>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ManageUnitVariantItemWrapper, CustomUnitVariant>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CustomUnitVariant>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CustomUnitVariant>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CustomUnitVariant>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<CustomUnitVariant>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.<>c.<ImportMultipleVariantsFromPaths>b__16_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("{0} custom variants were imported." /* string literal */);
            *(0x3B0A60E) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<CustomUnitVariant>));
            L_1E93F60:
            local_48 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E941BC;
            System.Collections.Generic.List<object>.ctor(x0);
            local_48 = x0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO) + 0xE0) != 0) {
                x21 = this.<VariantType>k__BackingField;
                x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.<>c));
                x26 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
                goto L_1E93FB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            x21 = this.<VariantType>k__BackingField;
            x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.<>c));
            x26 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            L_1E93FB4:
            t1 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.LoadCustomVariantsWithFileName(x21);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = t1;
                x8 = MEM64(x24);
                goto L_1E93FDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = t1;
            x8 = MEM64(x24);
            L_1E93FDC:
            if (MEM64(MEM64(x8 + 0xB8) + 0x18) != 0) {
                x22 = MEM64(MEM64(x8 + 0xB8) + 0x18);
                goto L_1E94048;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x22 = &slot(typeof(System.Func<ManageUnitVariantItemWrapper, CustomUnitVariant>));
                goto L_1E94004;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x22 = &slot(typeof(System.Func<ManageUnitVariantItemWrapper, CustomUnitVariant>));
            x8 = MEM64(x24);
            L_1E94004:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) {
                x23 = MEM64(MEM64(x8 + 0xB8));
                goto L_1E941BC;
            }
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.<>c.<ImportMultipleVariantsFromPaths>b__16_0()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x18), x0);
            x22 = x0;
            x23 = MEM64(MEM64(x8 + 0xB8));
            L_1E94048:
            t2 = System.Linq.Enumerable.Select<object, object>(x21, x22);
            t3 = Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.TryLoadCustomVariantsFromFilePaths(t2, filePaths, t2, (sp + 0x48));
            if ((t3 & 1) == 0) goto L_1E941A0;
            if (x0 == 0) goto L_1E941BC;
            t4 = System.Collections.Generic.List<object>.GetEnumerator(x0);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t4;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<CustomUnitVariant>.MoveNext()));
            x23 = &slot("{0} custom variants were imported." /* string literal */);
            x24 = &slot(typeof(int));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<CustomUnitVariant>.Dispose()));
            L_1E940C0:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1E940FC;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x21 = this.<VariantType>k__BackingField;
                goto L_1E940E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x21 = this.<VariantType>k__BackingField;
            L_1E940E8:
            Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.SaveCustomVariant(filePaths, x21);
            goto L_1E940C0;
            L_1E940FC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1E94108:
            if (*(0x3B067FC) != 0) goto L_1E94128;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E94128:
            if (x0 == 0) goto L_1E941BC;
            local_8 = MEM32(x0 + 0x18);
            il2cpp_helper_0xB0EA88(MEM64(x24));
            t6 = System.String.Format(MEM64(x23), x0);
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = t6;
                goto L_1E941BC;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), t6, 1, 0, 3, 0, 0x202);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this);
            L_1E941A0:
            return;
            L_1E941BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x21 = x0;
            x22 = x1;
            x26 = 1;
            goto L_1E94338;
            L_1E94338:
            if (x22 != x26) goto L_1E94368;
            t7 = __cxa_begin_catch(x21);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t7) == 0) goto L_1E94108;
            il2cpp_helper_0xAF5570(MEM64(t7));
            L_1E94368:
            x20 = 0;
            goto L_1E94374;
            L_1E94374:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1E9438C;
            _Unwind_Resume(x21);
            L_1E9438C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1E94398 Offset: 0x1E94398
        private bool TryLoadCustomVariantsFromFilePaths(string[] filePaths, IEnumerable<CustomUnitVariant> existingVariants, out List<CustomUnitVariant> result)
        {
            if ((*(0x3B0A60F) & 1) != 0) {
                x1 = filePaths;
                x19 = result;
                x2 = existingVariants;
                x20 = existingVariants;
                x21 = filePaths;
                x22 = &slot(typeof(System.Collections.Generic.List<CustomUnitVariant>));
                x3 = result;
                goto L_1E94404;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CustomUnitVariant>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CustomUnitVariant>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<CustomUnitVariant>));
            *(0x3B0A60F) = 1;
            x22 = &slot(typeof(System.Collections.Generic.List<CustomUnitVariant>));
            L_1E94404:
            local_8 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E9452C;
            System.Collections.Generic.List<object>.ctor(x0);
            MEM64(result) = x0;
            IL2CPP_WRITE_BARRIER(result, x0);
            if (filePaths == 0) goto L_1E9452C;
            if (MEM64(filePaths + 0x18) < 1) goto L_1E94508;
            x23 = 0;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            x25 = &slot(methodof(System.Collections.Generic.List<CustomUnitVariant>.Add()));
            x26 = (filePaths + 0x20);
            x8 = (MEM64(filePaths + 0x18) & 0xffffffff);
            L_1E94464:
            if (x23 >= x8) goto L_1E94530;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = MEM64(x26[x23]);
                goto L_1E94480;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = MEM64(x26[x23]);
            L_1E94480:
            t1 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.TryLoadValidCustomVariantOrError(x22, existingVariants, (sp + 8));
            if ((t1 & 1) == 0) goto L_1E94510;
            if (MEM64(result) == 0) {
                x0 = MEM64(result);
                goto L_1E9452C;
            }
            MEM32(MEM64(result) + 0x1C) = (MEM32(MEM64(result) + 0x1C) + 1);
            if (MEM64(MEM64(result) + 0x10) == 0) {
                x0 = MEM64(result);
                x1 = 0;
                goto L_1E9452C;
            }
            if (MEM64(MEM64(result) + 0x18) >= MEM32(MEM64(MEM64(result) + 0x10) + 0x18)) {
                x0 = MEM64(result);
                x1 = 0;
                x9 = MEM64(x25);
                goto L_1E944E8;
            }
            MEM32(MEM64(result) + 0x18) = (MEM64(MEM64(result) + 0x18) + 1);
            MEM64((MEM64(MEM64(result) + 0x10) + MEM64(MEM64(result) + 0x18)) + 0x20) = 0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(result) + 0x10) + MEM64(MEM64(result) + 0x18)) + 0x20), 0);
            goto L_1E944F8;
            L_1E944E8:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1E944F8:
            if ((x23 + 1) < MEM32(filePaths + 0x18)) {
                x23 = (x23 + 1);
                x8 = MEM32(filePaths + 0x18);
                goto L_1E94464;
            }
            L_1E94508:
            x0 = 1;
            goto L_1E94514;
            L_1E94510:
            x0 = 0;
            L_1E94514:
            return x0;
            L_1E9452C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E94530:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1E94534 Offset: 0x1E94534
        private void ImportVariantFromFilePath(string filePath)
        {
            if ((*(0x3B0A610) & 1) != 0) {
                x1 = filePath;
                x19 = this;
                x20 = filePath;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
                goto L_1E945C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<ManageUnitVariantItemWrapper, CustomUnitVariant>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ManageUnitVariantItemWrapper, CustomUnitVariant>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.<>c.<ImportVariantFromFilePath>b__18_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("\" was imported." /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("New unit variant \"" /* string literal */);
            *(0x3B0A610) = 1;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            L_1E945C0:
            local_8 = 0;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = this.<VariantType>k__BackingField;
                x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.<>c));
                goto L_1E945E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = this.<VariantType>k__BackingField;
            x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.<>c));
            L_1E945E0:
            t1 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.LoadCustomVariantsWithFileName(x21);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t1;
                x8 = MEM64(x25);
                goto L_1E94608;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t1;
            x8 = MEM64(x25);
            L_1E94608:
            if (MEM64(MEM64(x8 + 0xB8) + 0x20) != 0) {
                x22 = MEM64(MEM64(x8 + 0xB8) + 0x20);
                goto L_1E94674;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x22 = &slot(typeof(System.Func<ManageUnitVariantItemWrapper, CustomUnitVariant>));
                goto L_1E94630;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x22 = &slot(typeof(System.Func<ManageUnitVariantItemWrapper, CustomUnitVariant>));
            x8 = MEM64(x25);
            L_1E94630:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E94870;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.<>c.<ImportVariantFromFilePath>b__18_0()));
            MEM64(MEM64(MEM64(x25) + 0xB8) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x25) + 0xB8) + 0x20), x0);
            x22 = x0;
            L_1E94674:
            t2 = System.Linq.Enumerable.Select<object, object>(x21, x22);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = t2;
                goto L_1E946A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = t2;
            L_1E946A4:
            t3 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.TryLoadValidCustomVariantOrError(filePath, x21, (sp + 8));
            if ((t3 & 1) == 0) goto L_1E94780;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = this.<VariantType>k__BackingField;
                x22 = &slot(typeof(Pixelfactor.IP.UI.UIController));
                x23 = 0x3b06000;
                goto L_1E946E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = this.<VariantType>k__BackingField;
            x22 = &slot(typeof(Pixelfactor.IP.UI.UIController));
            x23 = 0x3b06000;
            L_1E946E0:
            Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.SaveCustomVariant(filePath, x21);
            if (MEM8(x23 + 0x7FC) != 0) goto L_1E9470C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            MEM8(x23 + 0x7FC) = 1;
            L_1E9470C:
            if (0 == 0) {
                x0 = 0;
                goto L_1E94798;
            }
            t4 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant.get_FullName(0);
            t5 = System.String.Concat("New unit variant \"" /* string literal */, t4, "\" was imported." /* string literal */);
            if (MEM64(MEM64(MEM64(x22) + 0xB8)) == 0) {
                x0 = t5;
                x1 = t5;
                goto L_1E9479C;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(MEM64(x22) + 0xB8)), t5, 1, 0, 3, 0, 0x202);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this);
            L_1E94780:
            return;
            L_1E94798:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E9479C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1E947B0;
            L_1E947B0:
            if (x1 != 1) {
                x19 = x0;
                goto L_1E9489C;
            }
            t6 = __cxa_begin_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EEE4(x0);
            if ((x0 & 1) == 0) {
                x19 = t6;
                goto L_1E94874;
            }
            __cxa_end_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(UnityEngine.Debug));
            if (MEM32(x0 + 0xE0) != 0) {
                x19 = MEM64(t6);
                goto L_1E94804;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x19 = MEM64(t6);
            L_1E94804:
            UnityEngine.Debug.LogException(x19);
            if (MEM8(x23 + 0x7FC) != 0) goto L_1E9482C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            MEM8(x23 + 0x7FC) = 1;
            L_1E9482C:
            if (MEM64(MEM64(MEM64(x22) + 0xB8)) == 0) {
                x19 = MEM64(MEM64(MEM64(x22) + 0xB8));
                goto L_1E94870;
            }
            il2cpp_helper_0xB0E95C("An error occured while attempting to save the imported variant" /* string literal */);
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(MEM64(x22) + 0xB8)), x0, 1, 0, 2, 0, 0x202);
            goto L_1E94780;
            L_1E94870:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E94874:
            t7 = __cxa_allocate_exception(8);
            MEM64(t7) = MEM64(x19);
            t8 = __cxa_throw(t7);
            __cxa_end_catch(t8);
            x19 = t8;
            L_1E9489C:
            t9 = _Unwind_Resume(x19);
            il2cpp_helper_0x8B290C(t9);
        }

        // RVA: 0x1E948A8 Offset: 0x1E948A8
        private void ExportButtonClick()
        {
            if ((*(0x3B0A611) & 1) != 0) {
                x19 = this;
                goto L_1E948E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ManageUnitVariantItemWrapper>.get_SelectedItems()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ManageUnitVariantItemWrapper>.get_SingleSelectedItem()));
            *(0x3B0A611) = 1;
            L_1E948E0:
            t1 = Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.ShouldEnableExportButton(this);
            if ((t1 & 1) == 0) goto L_1E9493C;
            if (this.VariantsList == 0) {
                x0 = this.VariantsList;
                goto L_1E94964;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.VariantsList) + 0x198))(this.VariantsList, MEM64(MEM64(this.VariantsList) + 0x1A0), x2, x3, x4, x5, x6, x7);
            if (t2 < 1) goto L_1E9493C;
            if (this.VariantsList == 0) {
                x0 = this.VariantsList;
                goto L_1E94964;
            }
            t3 = Pixelfactor.IP.UI.ScrollList<object>.get_SingleSelectedItem(this.VariantsList);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E94948;
            }
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.ExportVariant(this, t3, this.<VariantType>k__BackingField); // tail call
            return;
            L_1E9493C:
            return;
            L_1E94948:
            if (this.VariantsList == 0) goto L_1E94964;
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.ExportMultipleVariants(this, MEM64(this.VariantsList + 0xB8)); // tail call
            return;
            L_1E94964:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E94B40 Offset: 0x1E94B40
        private void ExportMultipleVariants(IEnumerable<ManageUnitVariantItemWrapper> variants)
        {
            if ((*(0x3B0A612) & 1) != 0) {
                x1 = variants;
                x19 = this;
                x20 = variants;
                x22 = &slot(typeof(System.Func<ManageUnitVariantItemWrapper, string>));
                goto L_1E94BDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<ManageUnitVariantItemWrapper, string>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<string, string>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ManageUnitVariantItemWrapper, string>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<string, string>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.<ExportMultipleVariants>b__20_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.<ExportMultipleVariants>b__20_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.<>c.<ExportMultipleVariants>b__20_2()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.<>c));
            *(0x3B0A612) = 1;
            x22 = &slot(typeof(System.Func<ManageUnitVariantItemWrapper, string>));
            L_1E94BDC:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E94D1C;
            System.Func<object, object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.<ExportMultipleVariants>b__20_0()));
            t1 = System.Linq.Enumerable.Select<object, object>(variants, x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<string, string>));
            if (x0 == 0) goto L_1E94D1C;
            System.Func<object, object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.<ExportMultipleVariants>b__20_1()));
            t2 = System.Linq.Enumerable.Select<object, object>(t1, x0);
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.<>c) + 0xE0) != 0) {
                x20 = t2;
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.<>c));
                x8 = typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.<>c);
                goto L_1E94C90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.<>c));
            x20 = t2;
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.<>c));
            x8 = typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.<>c);
            L_1E94C90:
            if (MEM64(MEM64(x8 + 0xB8) + 0x28) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x28);
                goto L_1E94CFC;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Action<bool>));
                goto L_1E94CB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x21 = &slot(typeof(System.Action<bool>));
            x8 = MEM64(x23);
            L_1E94CB8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E94D1C;
            System.Action<bool>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.<>c.<ExportMultipleVariants>b__20_2()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x28) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x28), x0);
            x21 = x0;
            L_1E94CFC:
            Pixelfactor.IP.IO.FileExporter.TryExportFiles(this, x20, x21); // tail call
            return;
            L_1E94D1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E949DC Offset: 0x1E949DC
        private static void ExportVariant(MonoBehaviour caller, ManageUnitVariantItemWrapper singleSelectedItem, CustomVariantType variantType)
        {
            if ((*(0x3B0A613) & 1) != 0) {
                x0 = caller;
                x1 = singleSelectedItem;
                x19 = caller;
                x2 = variantType;
                x20 = variantType;
                x21 = singleSelectedItem;
                goto L_1E94A38;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.<>c.<ExportVariant>b__21_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.<>c));
            *(0x3B0A613) = 1;
            L_1E94A38:
            if (singleSelectedItem == 0) goto L_1E94B3C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO) + 0xE0) != 0) {
                x21 = (singleSelectedItem + 0x18);
                x22 = MEM64(singleSelectedItem + 0x18);
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.<>c));
                goto L_1E94A60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            x21 = (singleSelectedItem + 0x18);
            x22 = MEM64(singleSelectedItem + 0x18);
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.<>c));
            L_1E94A60:
            t1 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.PrepareVariantForExport(x22, variantType);
            MEM64(x21) = t1;
            IL2CPP_WRITE_BARRIER(x21, t1);
            t2 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.GetFullPath(t1, variantType);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t2;
                x8 = MEM64(x23);
                goto L_1E94AB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t2;
            x8 = MEM64(x23);
            L_1E94AB0:
            if (MEM64(MEM64(x8 + 0xB8) + 0x30) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x30);
                goto L_1E94B1C;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Action<bool>));
                goto L_1E94AD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x21 = &slot(typeof(System.Action<bool>));
            x8 = MEM64(x23);
            L_1E94AD8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E94B3C;
            System.Action<bool>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.<>c.<ExportVariant>b__21_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x30) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x30), x0);
            x21 = x0;
            L_1E94B1C:
            Pixelfactor.IP.IO.FileExporter.TryExportFile(caller, x20, x21); // tail call
            return;
            L_1E94B3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E94D20 Offset: 0x1E94D20
        private void VariantsList_SelectedItemsChanged(ScrollListBase sender)
        {
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.RefreshSelectedItemInfo(this); // tail call
            return;
        }

        // RVA: 0x1E93C00 Offset: 0x1E93C00
        private void RefreshSelectedItemInfo()
        {
            if ((*(0x3B0A614) & 1) != 0) {
                x19 = this;
                goto L_1E93C38;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ManageUnitVariantItemWrapper>.get_FirstSelectedItem()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ManageUnitVariantItemWrapper>.get_SingleSelectedItem()));
            *(0x3B0A614) = 1;
            L_1E93C38:
            if (this.EditButton == 0) {
                x0 = this.EditButton;
                goto L_1E93D30;
            }
            t1 = UnityEngine.Component.get_gameObject(this.EditButton);
            if (this.VariantsList == 0) {
                x0 = t1;
                goto L_1E93D30;
            }
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_SingleSelectedItem(this.VariantsList);
            if (t1 == 0) {
                x0 = t2;
                goto L_1E93D30;
            }
            UnityEngine.GameObject.SetActive(t1, (t2 != 0 ? 1 : 0));
            if (this.DeleteButton == 0) {
                x0 = this.DeleteButton;
                goto L_1E93D30;
            }
            t3 = UnityEngine.Component.get_gameObject(this.DeleteButton);
            if (this.VariantsList == 0) {
                x0 = t3;
                goto L_1E93D30;
            }
            t4 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.VariantsList);
            if (t3 == 0) {
                x0 = t4;
                goto L_1E93D30;
            }
            UnityEngine.GameObject.SetActive(t3, (t4 != 0 ? 1 : 0));
            if (this.ExportButton == 0) {
                x0 = this.ExportButton;
                goto L_1E93D30;
            }
            t5 = UnityEngine.Component.get_gameObject(this.ExportButton);
            t6 = Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.ShouldEnableExportButton(this);
            if (t5 == 0) {
                x0 = t6;
                goto L_1E93D30;
            }
            UnityEngine.GameObject.SetActive(t5, (t6 & 1));
            if (this.ImportVariantButton == 0) {
                x0 = this.ImportVariantButton;
                goto L_1E93D30;
            }
            t7 = UnityEngine.Component.get_gameObject(this.ImportVariantButton);
            t8 = Pixelfactor.IP.IO.FileImporter.IsImportFileSupported();
            if (t7 == 0) {
                x0 = t8;
                goto L_1E93D30;
            }
            UnityEngine.GameObject.SetActive(t7, (t8 & 1)); // tail call
            return;
            L_1E93D30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E94968 Offset: 0x1E94968
        private bool ShouldEnableExportButton()
        {
            if (this.VariantsList == 0) {
                x0 = this.VariantsList;
                goto L_1E949D8;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.VariantsList) + 0x198))(this.VariantsList, MEM64(MEM64(this.VariantsList) + 0x1A0), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E949D0;
            }
            if (this.VariantsList == 0) {
                x0 = this.VariantsList;
                goto L_1E949D8;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.VariantsList) + 0x198))(this.VariantsList, MEM64(MEM64(this.VariantsList) + 0x1A0), x2, x3, x4, x5, x6, x7);
            if (t2 != 1) {
                x19 = this;
                goto L_1E949B0;
            }
            return Pixelfactor.IP.IO.FileExporter.IsExportFileSupported(); // tail call
            L_1E949B0:
            t3 = Pixelfactor.IP.IO.FileExporter.IsMultiFileExportSupported();
            if ((t3 & 1) == 0) goto L_1E949CC;
            x0 = (this.MultiExportSupported != 0 ? 1 : 0);
            goto L_1E949D0;
            L_1E949CC:
            x0 = 0;
            L_1E949D0:
            return x0;
            L_1E949D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E93E44 Offset: 0x1E93E44
        private bool ShouldEnableImportButton()
        {
            return Pixelfactor.IP.IO.FileImporter.IsImportFileSupported(); // tail call
        }

        // RVA: 0x1E93E4C Offset: 0x1E93E4C
        public bool IsMultiImportSupported()
        {
            t1 = Pixelfactor.IP.IO.FileImporter.IsMultiFileImportSupported();
            if ((t1 & 1) == 0) goto L_1E93E70;
            x0 = (this.MultiImportSupported != 0 ? 1 : 0);
            goto L_1E93E74;
            L_1E93E70:
            x0 = 0;
            L_1E93E74:
            return x0;
        }

        // RVA: 0x1E94D24 Offset: 0x1E94D24
        public bool IsMultiExportSupported()
        {
            t1 = Pixelfactor.IP.IO.FileExporter.IsMultiFileExportSupported();
            if ((t1 & 1) == 0) goto L_1E94D48;
            x0 = (this.MultiExportSupported != 0 ? 1 : 0);
            goto L_1E94D4C;
            L_1E94D48:
            x0 = 0;
            L_1E94D4C:
            return x0;
        }

        // RVA: 0x1E94D54 Offset: 0x1E94D54
        private void EditButtonClick()
        {
            if ((*(0x3B0A615) & 1) != 0) {
                x19 = this;
                goto L_1E94D84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ManageUnitVariantItemWrapper>.get_FirstSelectedItem()));
            *(0x3B0A615) = 1;
            L_1E94D84:
            if (this.VariantsList == 0) {
                x0 = this.VariantsList;
                goto L_1E94E48;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.VariantsList);
            if (t1 == 0) goto L_1E94E38;
            if (*(0x3B067FC) != 0) {
                x0 = t1;
                x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ManageUnitVariantItemWrapper>.get_FirstSelectedItem()));
                goto L_1E94DC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ManageUnitVariantItemWrapper>.get_FirstSelectedItem()));
            L_1E94DC0:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E94E48;
            if (this.VariantsList == 0) {
                x0 = this.VariantsList;
                goto L_1E94E48;
            }
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.VariantsList);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E94E48;
            }
            if (this.VariantsList == 0) {
                x0 = t2;
                goto L_1E94E48;
            }
            t3 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.VariantsList);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E94E48;
            }
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCreateCustomVariantScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), MEM64(t2 + 0x10), 0, MEM64(t3 + 0x18), this.<VariantType>k__BackingField, 0); // tail call
            return;
            L_1E94E38:
            return;
            L_1E94E48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E94E4C Offset: 0x1E94E4C
        protected override void onMadeCurrentPanel(bool navigatedForward)
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.onMadeCurrentPanel(this, (navigatedForward & 1));
            if ((navigatedForward & 1) == 0) {
                x19 = this;
                goto L_1E94E78;
            }
            return;
            L_1E94E78:
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
        }

        // RVA: 0x1E94E8C Offset: 0x1E94E8C
        private void CreateButtonClick()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E94EB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E94EB8:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E94EEC;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCreateCustomUnitVariantWizard(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), 0, this.<VariantType>k__BackingField); // tail call
            return;
            L_1E94EEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E94EF0 Offset: 0x1E94EF0
        private void DeleteButtonClick()
        {
            if ((*(0x3B0A616) & 1) != 0) {
                x19 = this;
                goto L_1E94F90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.<DeleteButtonClick>b__31_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            IL2CPP_RUNTIME_CLASS_INIT("Delete custom variant" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("selected variant" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0} selected variants" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("?" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Are you sure you want to delete the " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("s" /* string literal */);
            *(0x3B0A616) = 1;
            L_1E94F90:
            if (this.VariantsList == 0) {
                x0 = this.VariantsList;
                goto L_1E95148;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.VariantsList) + 0x198))(this.VariantsList, MEM64(MEM64(this.VariantsList) + 0x1A0), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E95134;
            if (this.VariantsList == 0) {
                x0 = this.VariantsList;
                goto L_1E95148;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.VariantsList) + 0x198))(this.VariantsList, MEM64(MEM64(this.VariantsList) + 0x1A0), x2, x3, x4, x5, x6, x7);
            if (t2 != 1) goto L_1E94FD8;
            x21 = "selected variant" /* string literal */;
            goto L_1E95028;
            L_1E94FD8:
            if (this.VariantsList == 0) {
                x0 = this.VariantsList;
                goto L_1E95148;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this.VariantsList) + 0x198))(this.VariantsList, MEM64(MEM64(this.VariantsList) + 0x1A0), x2, x3, x4, x5, x6, x7);
            local_c = t3;
            il2cpp_helper_0xB0EA88(typeof(int));
            t4 = System.String.Format("{0} selected variants" /* string literal */, x0);
            x21 = t4;
            L_1E95028:
            if (*(0x3B067FC) != 0) {
                x20 = &slot("Are you sure you want to delete the " /* string literal */);
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
                x23 = &slot("?" /* string literal */);
                goto L_1E95060;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x20 = &slot("Are you sure you want to delete the " /* string literal */);
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
            x23 = &slot("?" /* string literal */);
            L_1E95060:
            t5 = System.String.Concat(MEM64(x20), x21, MEM64(x23));
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E95148;
            Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.<DeleteButtonClick>b__31_0()));
            if (this.VariantsList == 0) {
                x0 = this.VariantsList;
                goto L_1E95148;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(this.VariantsList) + 0x198))(this.VariantsList, MEM64(MEM64(this.VariantsList) + 0x1A0), x2, x3, x4, x5, x6, x7);
            if (t6 != 1) {
                x20 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                x21 = t5;
                x22 = x0;
                x8 = "Delete custom variant" /* string literal */;
                goto L_1E950F4;
            }
            x20 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
            x21 = t5;
            x22 = x0;
            x8 = "Delete custom variant" /* string literal */;
            x9 = MEM64(typeof(string) + 0xB8);
            goto L_1E950FC;
            L_1E950F4:
            x9 = &slot("s" /* string literal */);
            L_1E950FC:
            t7 = System.String.Concat(x8, MEM64(x9));
            if (x20 == 0) {
                x0 = t7;
                goto L_1E95148;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(x20, x21, 2, x22, 1, t7, 0x202);
            L_1E95134:
            return;
            L_1E95148:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9514C Offset: 0x1E9514C
        public void .ctor()
        {
            this.MultiExportSupported = 0x101;
            Pixelfactor.IP.UI.Screens.ScreenBase.ctor(this); // tail call
            return;
        }

        // RVA: 0x1E9515C Offset: 0x1E9515C
        private void <ImportVariantButtonClick>b__15_0(string filePath)
        {
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.ImportVariantFromFilePath(this, filePath); // tail call
            return;
        }

        // RVA: 0x1E95160 Offset: 0x1E95160
        private void <ImportVariantButtonClick>b__15_1(string[] filePaths)
        {
            if (filePaths == 0) {
                x0 = this;
                x1 = filePaths;
                goto L_1E95194;
            }
            if (MEM64(filePaths + 0x18) == 0) goto L_1E95184;
            if (MEM64(filePaths + 0x18) != 1) goto L_1E9518C;
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.ImportVariantFromFilePath(this, MEM64(filePaths + 0x20)); // tail call
            return;
            L_1E95184:
            return;
            L_1E9518C:
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.ImportMultipleVariantsFromPaths(this, MEM64(filePaths + 0x20)); // tail call
            return;
            L_1E95194:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x1E95198 Offset: 0x1E95198
        private string <ExportMultipleVariants>b__20_0(ManageUnitVariantItemWrapper e)
        {
            if ((*(0x3B0A617) & 1) != 0) {
                x0 = this;
                x1 = e;
                x19 = e;
                x20 = this;
                goto L_1E951C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            *(0x3B0A617) = 1;
            L_1E951C8:
            if (e == 0) goto L_1E95220;
            if (MEM32(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO) + 0xE0) != 0) {
                x19 = (e + 0x18);
                x20 = this.<VariantType>k__BackingField;
                x21 = MEM64(e + 0x18);
                goto L_1E951EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            x19 = (e + 0x18);
            x20 = this.<VariantType>k__BackingField;
            x21 = MEM64(e + 0x18);
            L_1E951EC:
            t1 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.PrepareVariantForExport(x21, x20);
            MEM64(x19) = t1;
            IL2CPP_WRITE_BARRIER(x19, t1);
            return t1;
            L_1E95220:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E95224 Offset: 0x1E95224
        private string <ExportMultipleVariants>b__20_1(string e)
        {
            if ((*(0x3B0A618) & 1) != 0) {
                x1 = e;
                x19 = e;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
                goto L_1E95260;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            *(0x3B0A618) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            L_1E95260:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.<VariantType>k__BackingField;
                goto L_1E95274;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.<VariantType>k__BackingField;
            L_1E95274:
            return Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.GetFullPath(e, x20); // tail call
        }

        // RVA: 0x1E95290 Offset: 0x1E95290
        private void <DeleteButtonClick>b__31_0(MessageBoxScreen sender, MessageBoxResult result)
        {
            if ((*(0x3B0A619) & 1) != 0) {
                x0 = this;
                x1 = sender;
                x19 = this;
                x2 = result;
                x20 = result;
                goto L_1E95300;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<ManageUnitVariantItemWrapper, string>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ManageUnitVariantItemWrapper, string>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ManageUnitVariantItemWrapper>.get_SelectedItems()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.<>c.<DeleteButtonClick>b__31_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.<>c));
            *(0x3B0A619) = 1;
            L_1E95300:
            if (result != 1) goto L_1E953FC;
            if (this.VariantsList == 0) goto L_1E9540C;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.<>c);
                x20 = MEM64(this.VariantsList + 0xB8);
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.<>c));
                goto L_1E95330;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.<>c);
            x20 = MEM64(this.VariantsList + 0xB8);
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.<>c));
            L_1E95330:
            if (MEM64(MEM64(x0 + 0xB8) + 0x38) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x38);
                goto L_1E95398;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ManageUnitVariantItemWrapper, string>));
                goto L_1E95354;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<ManageUnitVariantItemWrapper, string>));
            L_1E95354:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E9540C;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen.<>c.<DeleteButtonClick>b__31_1()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x38) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x38), x0);
            x21 = x0;
            L_1E95398:
            t1 = System.Linq.Enumerable.Select<object, object>(x20, x21);
            if (MEM32(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO) + 0xE0) != 0) {
                x20 = this.<VariantType>k__BackingField;
                x21 = t1;
                goto L_1E953D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            x20 = this.<VariantType>k__BackingField;
            x21 = t1;
            L_1E953D4:
            Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.DeleteCustomVariants(x21, x20);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
            L_1E953FC:
            return;
            L_1E9540C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
