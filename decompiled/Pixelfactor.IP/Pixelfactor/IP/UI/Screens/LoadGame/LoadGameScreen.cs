// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.LoadGame
// TypeDefIndex: 878
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.LoadGame
{
    public class LoadGameScreen : ScreenBase
    {
        // ---- Fields ----
        public Button ExportFileButton; // 0xA8
        public Button RenameFileButton; // 0xB0
        public Button ImportFileButton; // 0xB8
        public Button DeleteGameConfirmButton; // 0xC0
        public GameObject GameInfoRoot; // 0xC8
        public Transform MultipleItemsSelectedRoot; // 0xD0
        public LoadGameItemsUI ItemsList; // 0xD8
        public Button LoadGameButton; // 0xE0
        public Text ScenarioAuthorLabel; // 0xE8
        public Text ScenarioAuthoringToolLabel; // 0xF0
        public Text SaveGameCreditsLabel; // 0xF8
        public Text SaveGameNetWorthLabel; // 0x100
        public Text SaveGameDateLabel; // 0x108
        public Text SaveGameNameLabel; // 0x110
        public Text SaveGamePilotLabel; // 0x118
        public Text SaveGameFactionLabel; // 0x120
        public Text SaveGameVersion; // 0x128
        public Text SaveGameCreatedVersion; // 0x130
        public Text SaveGameFilename; // 0x138
        public Text SaveGameFilesize; // 0x140
        public Text SaveGameSectorLabel; // 0x148
        public Text SaveGamePermadeathLabel; // 0x150
        public Text SaveGameScenarioDateLabel; // 0x158
        public GameObject IncompatibleSaveIndicator; // 0x160
        private static string[] fileSizeSuffixes; // 0x0

        // ---- Methods ----

        // RVA: 0x1EAE1B0 Offset: 0x1EAE1B0
        public EngineSaveGameHeader get_FirstSelectedItem()
        {
            if ((*(0x3B0A74B) & 1) != 0) {
                x19 = this;
                goto L_1EAE1DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<EngineSaveGameHeader>.get_FirstSelectedItem()));
            *(0x3B0A74B) = 1;
            L_1EAE1DC:
            if (this.ItemsList == 0) {
                x0 = this.ItemsList;
                goto L_1EAE1FC;
            }
            return Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemsList); // tail call
            L_1EAE1FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EAE200 Offset: 0x1EAE200
        public void set_FirstSelectedItem(EngineSaveGameHeader value)
        {
            if ((*(0x3B0A74C) & 1) != 0) {
                x1 = value;
                x19 = value;
                x20 = this;
                goto L_1EAE230;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<EngineSaveGameHeader>.set_FirstSelectedItem()));
            *(0x3B0A74C) = 1;
            L_1EAE230:
            if (this.ItemsList == 0) {
                x0 = this.ItemsList;
                goto L_1EAE254;
            }
            Pixelfactor.IP.UI.ScrollList<object>.set_FirstSelectedItem(this.ItemsList, value); // tail call
            return;
            L_1EAE254:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EAE258 Offset: 0x1EAE258
        public void LoadCurrentItem()
        {
            if ((*(0x3B0A74D) & 1) != 0) {
                x19 = this;
                goto L_1EAE2C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<EngineSaveGameHeader>.get_SingleSelectedItem()));
            IL2CPP_RUNTIME_CLASS_INIT("Loading saved game #: " /* string literal */);
            *(0x3B0A74D) = 1;
            L_1EAE2C4:
            if (this.ItemsList == 0) {
                x0 = this.ItemsList;
                goto L_1EAE4B4;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_SingleSelectedItem(this.ItemsList);
            if (t1 == 0) goto L_1EAE4A4;
            if (this.ItemsList == 0) {
                x0 = this.ItemsList;
                goto L_1EAE4B4;
            }
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_SingleSelectedItem(this.ItemsList);
            if (t2 == 0) {
                x0 = t2;
                goto L_1EAE4B4;
            }
            t3 = Pixelfactor.IP.Engine.EngineSaveGameHeader.get_CanBeLoaded(t2);
            if ((t3 & 1) == 0) goto L_1EAE4A4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<EngineSaveGameHeader>.get_SingleSelectedItem()));
                goto L_1EAE318;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<EngineSaveGameHeader>.get_SingleSelectedItem()));
            L_1EAE318:
            if (*(0x3B067FB) != 0) goto L_1EAE338;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EAE338:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1EAE354;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x22 = &slot(typeof(UnityEngine.Object));
            L_1EAE354:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EAE370;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            L_1EAE370:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1EAE3B8;
            if (x20 == 0) {
                x0 = t4;
                goto L_1EAE4B4;
            }
            t5 = UnityEngine.Component.get_gameObject(x20);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t5;
                goto L_1EAE3AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t5;
            L_1EAE3AC:
            UnityEngine.Object.DestroyImmediate(x20);
            L_1EAE3B8:
            if (this.ItemsList == 0) {
                x0 = this.ItemsList;
                goto L_1EAE4B4;
            }
            t6 = Pixelfactor.IP.UI.ScrollList<object>.get_SingleSelectedItem(this.ItemsList);
            if (t6 == 0) {
                x0 = t6;
                goto L_1EAE4B4;
            }
            t7 = System.Int32.ToString((t6 + 0x48));
            t8 = System.String.Concat("Loading saved game #: " /* string literal */, t7);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = t8;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1EAE41C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = t8;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1EAE41C:
            UnityEngine.Debug.Log(x20);
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1EAE438;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1EAE438:
            if (*(0x3B07B16) != 0) goto L_1EAE458;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1EAE458:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EAE46C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EAE46C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EAE4B4;
            t9 = Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.get_FirstSelectedItem(this);
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x378) == 0) {
                x0 = t9;
                goto L_1EAE4B4;
            }
            return Pixelfactor.IP.UI.ScenarioLoaderUI.TryLoadScenario(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x378), t9); // tail call
            L_1EAE4A4:
            return;
            L_1EAE4B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EAE4B8 Offset: 0x1EAE4B8
        protected override void awake()
        {
            if ((*(0x3B0A74E) & 1) != 0) {
                x19 = this;
                goto L_1EAE53C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.DeleteGameButton_Activated()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.ExportFileButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.ImportFileButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.ItemsList_SelectedItemsChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.LoadGameButton_Pressed()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.RenameFileButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Controls.ScrollListBase.SelectedItemsChangedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0A74E) = 1;
            L_1EAE53C:
            Pixelfactor.IP.UI.Screens.ScreenBase.awake(this);
            if (this.LoadGameButton == 0) goto L_1EAE704;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1EAE704;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.LoadGameButton_Pressed()));
            if (MEM64(this.LoadGameButton + 0xF8) == 0) goto L_1EAE704;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.LoadGameButton + 0xF8), x0);
            if (this.DeleteGameConfirmButton == 0) goto L_1EAE704;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1EAE704;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.DeleteGameButton_Activated()));
            if (MEM64(this.DeleteGameConfirmButton + 0xF8) == 0) goto L_1EAE704;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.DeleteGameConfirmButton + 0xF8), x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Controls.ScrollListBase.SelectedItemsChangedHandler));
            if (x0 == 0) goto L_1EAE704;
            Pixelfactor.IP.UI.Controls.ScrollListBase.SelectedItemsChangedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.ItemsList_SelectedItemsChanged()));
            if (this.ItemsList == 0) goto L_1EAE704;
            Pixelfactor.IP.UI.Controls.ScrollListBase.add_SelectedItemsChanged(this.ItemsList, x0);
            if (this.ImportFileButton == 0) goto L_1EAE704;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1EAE704;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.ImportFileButtonClick()));
            if (MEM64(this.ImportFileButton + 0xF8) == 0) goto L_1EAE704;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ImportFileButton + 0xF8), x0);
            if (this.RenameFileButton == 0) goto L_1EAE704;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1EAE704;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.RenameFileButtonClick()));
            if (MEM64(this.RenameFileButton + 0xF8) == 0) goto L_1EAE704;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.RenameFileButton + 0xF8), x0);
            if (this.ExportFileButton == 0) goto L_1EAE704;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1EAE704;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.ExportFileButtonClick()));
            if (MEM64(this.ExportFileButton + 0xF8) == 0) goto L_1EAE704;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ExportFileButton + 0xF8), x0); // tail call
            return;
            L_1EAE704:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EAE8AC Offset: 0x1EAE8AC
        protected override void refresh()
        {
            if ((*(0x3B0A74F) & 1) != 0) {
                x19 = this;
                goto L_1EAE8D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<EngineSaveGameHeader>.Refresh()));
            *(0x3B0A74F) = 1;
            L_1EAE8D8:
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            if (this.ItemsList == 0) {
                x0 = this.ItemsList;
                goto L_1EAE90C;
            }
            Pixelfactor.IP.UI.ScrollList<object>.Refresh(this.ItemsList);
            Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.RefreshItemData(this); // tail call
            return;
            L_1EAE90C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EAEB08 Offset: 0x1EAEB08
        private void ExportFileButtonClick()
        {
            if ((*(0x3B0A750) & 1) != 0) {
                x19 = this;
                goto L_1EAEB4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<EngineSaveGameHeader>.get_SelectedItems()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<EngineSaveGameHeader>.get_SingleSelectedItem()));
            *(0x3B0A750) = 1;
            L_1EAEB4C:
            t1 = Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.ShouldShowExportFileButton(this);
            if ((t1 & 1) == 0) goto L_1EAEBC0;
            if (this.ItemsList == 0) {
                x0 = this.ItemsList;
                goto L_1EAEBE8;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.ItemsList) + 0x198))(this.ItemsList, MEM64(MEM64(this.ItemsList) + 0x1A0), x2, x3, x4, x5, x6, x7);
            if (t2 < 1) goto L_1EAEBC0;
            if (this.ItemsList == 0) {
                x0 = this.ItemsList;
                goto L_1EAEBE8;
            }
            t3 = Pixelfactor.IP.UI.ScrollList<object>.get_SingleSelectedItem(this.ItemsList);
            if (t3 == 0) {
                x0 = t3;
                goto L_1EAEBCC;
            }
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen) + 0xE0) != 0) {
                x20 = t3;
                goto L_1EAEBAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen));
            x20 = t3;
            L_1EAEBAC:
            Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.ExportVariant(this, x20); // tail call
            return;
            L_1EAEBC0:
            return;
            L_1EAEBCC:
            if (this.ItemsList == 0) goto L_1EAEBE8;
            Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.ExportMultipleVariants(this, MEM64(this.ItemsList + 0xB8)); // tail call
            return;
            L_1EAEBE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EAED48 Offset: 0x1EAED48
        private void ExportMultipleVariants(IEnumerable<EngineSaveGameHeader> headers)
        {
            if ((*(0x3B0A751) & 1) != 0) {
                x1 = headers;
                x19 = this;
                x20 = headers;
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.<>c));
                goto L_1EAEDC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<EngineSaveGameHeader, string>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<EngineSaveGameHeader, string>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.<>c.<ExportMultipleVariants>b__31_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.<>c.<ExportMultipleVariants>b__31_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.<>c));
            *(0x3B0A751) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.<>c));
            L_1EAEDC0:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1EAEDD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1EAEDD4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1EAEE3C;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<EngineSaveGameHeader, string>));
                goto L_1EAEDF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<EngineSaveGameHeader, string>));
            L_1EAEDF8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1EAEEFC;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.<>c.<ExportMultipleVariants>b__31_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_1EAEE3C:
            t1 = System.Linq.Enumerable.Select<object, object>(headers, x21);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t1;
                x8 = MEM64(x23);
                goto L_1EAEE70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t1;
            x8 = MEM64(x23);
            L_1EAEE70:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_1EAEEDC;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Action<bool>));
                goto L_1EAEE98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x21 = &slot(typeof(System.Action<bool>));
            x8 = MEM64(x23);
            L_1EAEE98:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1EAEEFC;
            System.Action<bool>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.<>c.<ExportMultipleVariants>b__31_1()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x10), x0);
            x21 = x0;
            L_1EAEEDC:
            Pixelfactor.IP.IO.FileExporter.TryExportFiles(this, x20, x21); // tail call
            return;
            L_1EAEEFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EAEC4C Offset: 0x1EAEC4C
        private static void ExportVariant(MonoBehaviour caller, EngineSaveGameHeader singleSelectedItem)
        {
            if ((*(0x3B0A752) & 1) != 0) {
                x0 = caller;
                x1 = singleSelectedItem;
                x19 = caller;
                x20 = singleSelectedItem;
                goto L_1EAEC98;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.<>c.<ExportVariant>b__32_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.<>c));
            *(0x3B0A752) = 1;
            L_1EAEC98:
            if (singleSelectedItem == 0) goto L_1EAED44;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.<>c);
                x20 = MEM64(singleSelectedItem + 0x20);
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.<>c));
                goto L_1EAECBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.<>c);
            x20 = MEM64(singleSelectedItem + 0x20);
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.<>c));
            L_1EAECBC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x18) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x18);
                goto L_1EAED24;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Action<bool>));
                goto L_1EAECE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Action<bool>));
            L_1EAECE0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1EAED44;
            System.Action<bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.<>c.<ExportVariant>b__32_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x18), x0);
            x21 = x0;
            L_1EAED24:
            Pixelfactor.IP.IO.FileExporter.TryExportFile(caller, x20, x21); // tail call
            return;
            L_1EAED44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EAEF00 Offset: 0x1EAEF00
        private void ImportFileButtonClick()
        {
            if ((*(0x3B0A753) & 1) != 0) {
                x19 = this;
                goto L_1EAEF38;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<IEnumerable<EngineSaveGameHeader>>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.<ImportFileButtonClick>b__33_0()));
            *(0x3B0A753) = 1;
            L_1EAEF38:
            t1 = Pixelfactor.IP.IO.FileImporter.IsImportFileSupported();
            if ((t1 & 1) == 0) goto L_1EAEF88;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<IEnumerable<EngineSaveGameHeader>>));
            if (x0 == 0) goto L_1EAEF94;
            System.Action<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.<ImportFileButtonClick>b__33_0()));
            Pixelfactor.IP.UI.Screens.LoadGame.LoadGameHelper.GetSaveGameHeaders(this, x0); // tail call
            return;
            L_1EAEF88:
            return;
            L_1EAEF94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EAF090 Offset: 0x1EAF090
        private void DeleteGameButton_Activated()
        {
            if (this.ItemsList == 0) {
                x0 = this.ItemsList;
                goto L_1EAF0C8;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.ItemsList) + 0x198))(this.ItemsList, MEM64(MEM64(this.ItemsList) + 0x1A0), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1EAF0C0;
            Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.AttemptDeleteSelectedGames(this); // tail call
            return;
            L_1EAF0C0:
            return;
            L_1EAF0C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EAF274 Offset: 0x1EAF274
        private void AttemptDeleteAllGames()
        {
            if ((*(0x3B0A754) & 1) != 0) {
                x19 = this;
                goto L_1EAF2B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.DeleteAllGamesConfirm()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
            IL2CPP_RUNTIME_CLASS_INIT("Are you sure you want to delete ALL saved games?" /* string literal */);
            *(0x3B0A754) = 1;
            L_1EAF2B8:
            if (*(0x3B067FC) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
                goto L_1EAF2E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
            L_1EAF2E0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1EAF354;
            Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.DeleteAllGamesConfirm()));
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1EAF354;
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), "Are you sure you want to delete ALL saved games?" /* string literal */, 2, x0, 4, 0, 0x202); // tail call
            return;
            L_1EAF354:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EAF0F8 Offset: 0x1EAF0F8
        private void AttemptDeleteSelectedGames()
        {
            if ((*(0x3B0A755) & 1) != 0) {
                x19 = this;
                goto L_1EAF158;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.DeleteSelectedGamesConfirm()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
            IL2CPP_RUNTIME_CLASS_INIT("Are you sure you want to delete the {0} selected games?" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Are you sure you want to delete this game?" /* string literal */);
            *(0x3B0A755) = 1;
            L_1EAF158:
            if (this.ItemsList == 0) {
                x0 = this.ItemsList;
                goto L_1EAF270;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.ItemsList) + 0x198))(this.ItemsList, MEM64(MEM64(this.ItemsList) + 0x1A0), x2, x3, x4, x5, x6, x7);
            if (t1 != 1) goto L_1EAF184;
            x20 = "Are you sure you want to delete this game?" /* string literal */;
            goto L_1EAF1D4;
            L_1EAF184:
            if (this.ItemsList == 0) {
                x0 = this.ItemsList;
                goto L_1EAF270;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.ItemsList) + 0x198))(this.ItemsList, MEM64(MEM64(this.ItemsList) + 0x1A0), x2, x3, x4, x5, x6, x7);
            local_c = t2;
            il2cpp_helper_0xB0EA88(typeof(int));
            t3 = System.String.Format("Are you sure you want to delete the {0} selected games?" /* string literal */, x0);
            x20 = t3;
            L_1EAF1D4:
            if (*(0x3B067FC) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
                goto L_1EAF1FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
            L_1EAF1FC:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1EAF270;
            Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.DeleteSelectedGamesConfirm()));
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1EAF270;
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), x20, 2, x0, 4, 0, 0x202);
            return;
            L_1EAF270:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EAF358 Offset: 0x1EAF358
        private void DeleteAllGamesConfirm(MessageBoxScreen sender, MessageBoxResult result)
        {
            if (result != 1) goto L_1EAF364;
            Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.DeleteAllGames(this); // tail call
            return;
            L_1EAF364:
            return;
        }

        // RVA: 0x1EAF3B4 Offset: 0x1EAF3B4
        private void DeleteSelectedGamesConfirm(MessageBoxScreen sender, MessageBoxResult result)
        {
            if ((*(0x3B0A756) & 1) != 0) {
                x0 = this;
                x1 = sender;
                x19 = this;
                x2 = result;
                x20 = result;
                goto L_1EAF3E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<EngineSaveGameHeader>.get_SelectedItems()));
            *(0x3B0A756) = 1;
            L_1EAF3E4:
            if (result != 1) goto L_1EAF408;
            if (this.ItemsList == 0) goto L_1EAF414;
            Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.DeleteGames(this, MEM64(this.ItemsList + 0xB8)); // tail call
            return;
            L_1EAF408:
            return;
            L_1EAF414:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EAF368 Offset: 0x1EAF368
        private void DeleteAllGames()
        {
            if ((*(0x3B0A757) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1EAF394;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<EngineSaveGameHeader>.get_ActiveItems()));
            *(0x3B0A757) = 1;
            L_1EAF394:
            if (this.ItemsList == 0) goto L_1EAF3B0;
            Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.DeleteGames(this, MEM64(this.ItemsList + 0x40)); // tail call
            return;
            L_1EAF3B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EAF418 Offset: 0x1EAF418
        private void DeleteGames(IEnumerable<EngineSaveGameHeader> headers)
        {
            if ((*(0x3B0A758) & 1) != 0) {
                x0 = this;
                x1 = headers;
                x19 = this;
                x20 = headers;
                x21 = 0x3b0a000;
                goto L_1EAF470;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<EngineSaveGameHeader>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<EngineSaveGameHeader>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            *(0x3B0A758) = 1;
            x21 = 0x3b0a000;
            L_1EAF470:
            if (headers == 0) goto L_1EAF630;
            if (MEM16(MEM64(headers) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<EngineSaveGameHeader>);
                goto L_1EAF4AC;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<EngineSaveGameHeader>);
            x10 = (MEM64(MEM64(headers) + 0xB0) + 8);
            x8 = MEM64(headers);
            x9 = MEM16(MEM64(headers) + 0x12A);
            L_1EAF494:
            if (MEM64(x10 - 0x8) == x1) goto L_1EAF4BC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1EAF494;
            }
            L_1EAF4AC:
            il2cpp_helper_0xB00148(headers);
            goto L_1EAF4C8;
            L_1EAF4BC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1EAF4C8:
            t1 = INDIRECT_CALL(MEM64(x0))(headers, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x20 = t1;
                x23 = &slot(typeof(System.IDisposable));
                goto L_1EAF634;
            }
            x0 = t1;
            x20 = t1;
            x21 = &slot(typeof(System.Collections.IEnumerator));
            x22 = &slot(typeof(System.Collections.Generic.IEnumerator<EngineSaveGameHeader>));
            x23 = &slot(typeof(System.IDisposable));
            L_1EAF4F4:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_1EAF524;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1EAF50C:
            if (MEM64(x10 - 0x8) == x1) goto L_1EAF534;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1EAF50C;
            }
            L_1EAF524:
            il2cpp_helper_0xB00148(x20);
            goto L_1EAF540;
            L_1EAF534:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1EAF540:
            t2 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1EAF5B4;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1EAF580;
            }
            x0 = t2;
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1EAF568:
            if (MEM64(x10 - 0x8) == x1) goto L_1EAF590;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1EAF568;
            }
            L_1EAF580:
            il2cpp_helper_0xB00148(x20);
            goto L_1EAF59C;
            L_1EAF590:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1EAF59C:
            t3 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            t4 = Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.TryDeleteItem(t3, t3);
            if ((t4 & 1) != 0) {
                x0 = t4;
                goto L_1EAF4F4;
            }
            x0 = t4;
            L_1EAF5B4:
            x21 = 0;
            L_1EAF5B8:
            if (x20 == 0) goto L_1EAF614;
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1EAF5EC;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1EAF5D4:
            if (MEM64(x10 - 0x8) == x1) goto L_1EAF5FC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1EAF5D4;
            }
            L_1EAF5EC:
            il2cpp_helper_0xB00148(x20);
            goto L_1EAF608;
            L_1EAF5FC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1EAF608:
            t5 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1EAF614:
            if (x21 != 0) goto L_1EAF638;
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
            L_1EAF630:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EAF634:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EAF638:
            il2cpp_helper_0xAF5570(x21);
            goto L_1EAF64C;
            L_1EAF64C:
            if (x1 != 1) {
                x22 = x0;
                goto L_1EAF66C;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            x0 = t7;
            x21 = MEM64(t6);
            goto L_1EAF5B8;
            L_1EAF66C:
            if (x20 == 0) {
                x21 = 0;
                goto L_1EAF6CC;
            }
            x21 = 0;
            L_1EAF674:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1EAF6A4;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1EAF68C:
            if (MEM64(x10 - 0x8) == x1) goto L_1EAF6B4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1EAF68C;
            }
            L_1EAF6A4:
            il2cpp_helper_0xB00148(x20);
            goto L_1EAF6C0;
            L_1EAF6B4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1EAF6C0:
            t8 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1EAF6CC:
            if (x21 != 0) goto L_1EAF6D8;
            _Unwind_Resume(x22);
            L_1EAF6D8:
            il2cpp_helper_0xAF5570(x21);
            if (x20 != 0) {
                x22 = x0;
                goto L_1EAF674;
            }
            x22 = x0;
            goto L_1EAF6CC;
        }

        // RVA: 0x1EAF6F0 Offset: 0x1EAF6F0
        private bool TryDeleteItem(EngineSaveGameHeader item)
        {
            if (item == 0) {
                x0 = this;
                x1 = item;
                x19 = item;
                goto L_1EAF724;
            }
            System.IO.File.Delete(MEM64(item + 0x20));
            x0 = 1;
            L_1EAF714:
            return x0;
            L_1EAF724:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EAF72C:
            if (x1 != 1) {
                x20 = x0;
                goto L_1EAF8B0;
            }
            t1 = __cxa_begin_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EEE4(x0);
            if ((x0 & 1) == 0) {
                x20 = t1;
                goto L_1EAF888;
            }
            t2 = __cxa_end_catch(x0);
            if (item == 0) {
                x0 = t2;
                x20 = MEM64(t1);
                goto L_1EAF884;
            }
            il2cpp_helper_0xB0E95C("Failed to delete save game " /* string literal */);
            t3 = System.String.Concat(x0, MEM64(item + 0x20));
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EBB0(x0);
            if (x0 == 0) {
                x20 = MEM64(t1);
                goto L_1EAF884;
            }
            System.Exception.ctor(x0, t3, MEM64(t1));
            il2cpp_helper_0xB0E95C(typeof(UnityEngine.Debug));
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = x0;
                goto L_1EAF7CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x21 = x0;
            L_1EAF7CC:
            UnityEngine.Debug.LogException(x21);
            if (*(0x3B067FC) != 0) goto L_1EAF7F8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1EAF7F8:
            il2cpp_helper_0xB0E95C(typeof(System.IO.Path));
            if (MEM32(x0 + 0xE0) != 0) {
                x19 = MEM64(item + 0x20);
                x20 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_1EAF828;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x19 = MEM64(item + 0x20);
            x20 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
            L_1EAF828:
            t4 = System.IO.Path.GetFileName(x19);
            il2cpp_helper_0xB0E95C("An error occured whilte attempting to delete the file \"" /* string literal */);
            il2cpp_helper_0xB0E95C("\"" /* string literal */);
            t5 = System.String.Concat(x0, t4, x0);
            if (x20 == 0) {
                x0 = t5;
                goto L_1EAF884;
            }
            Pixelfactor.IP.UI.UIController.ShowError(x20, t5);
            x0 = 0;
            goto L_1EAF714;
            L_1EAF884:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EAF888:
            t6 = __cxa_allocate_exception(8);
            MEM64(t6) = MEM64(x20);
            t7 = __cxa_throw(t6);
            __cxa_end_catch(t7);
            x20 = t7;
            L_1EAF8B0:
            t8 = _Unwind_Resume(x20);
            il2cpp_helper_0x8B290C(t8);
        }

        // RVA: 0x1EAF8BC Offset: 0x1EAF8BC
        private void ItemsList_SelectedItemsChanged(ScrollListBase sender)
        {
            Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.RefreshItemData(this); // tail call
            return;
        }

        // RVA: 0x1EAF8C0 Offset: 0x1EAF8C0
        private void LoadGameButton_Pressed()
        {
            t1 = Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.ShouldShowLoadGameButton(this);
            if ((t1 & 1) == 0) goto L_1EAF8DC;
            Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.LoadCurrentItem(this); // tail call
            return;
            L_1EAF8DC:
            return;
        }

        // RVA: 0x1EAE910 Offset: 0x1EAE910
        private void RefreshItemData()
        {
            if ((*(0x3B0A759) & 1) != 0) {
                x19 = this;
                goto L_1EAE93C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<EngineSaveGameHeader>.get_SingleSelectedItem()));
            *(0x3B0A759) = 1;
            L_1EAE93C:
            if (this.ExportFileButton == 0) {
                x0 = this.ExportFileButton;
                goto L_1EAEB04;
            }
            t1 = UnityEngine.Component.get_gameObject(this.ExportFileButton);
            t2 = Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.ShouldShowExportFileButton(this);
            if (t1 == 0) {
                x0 = t2;
                goto L_1EAEB04;
            }
            UnityEngine.GameObject.SetActive(t1, (t2 & 1));
            if (this.ImportFileButton == 0) {
                x0 = this.ImportFileButton;
                goto L_1EAEB04;
            }
            t3 = UnityEngine.Component.get_gameObject(this.ImportFileButton);
            t4 = Pixelfactor.IP.IO.FileImporter.IsImportFileSupported();
            if (t3 == 0) {
                x0 = t4;
                goto L_1EAEB04;
            }
            UnityEngine.GameObject.SetActive(t3, (t4 & 1));
            if (this.GameInfoRoot == 0) {
                x0 = this.GameInfoRoot;
                goto L_1EAEB04;
            }
            t5 = UnityEngine.GameObject.get_gameObject(this.GameInfoRoot);
            if (this.ItemsList == 0) {
                x0 = t5;
                goto L_1EAEB04;
            }
            t6 = Pixelfactor.IP.UI.ScrollList<object>.get_SingleSelectedItem(this.ItemsList);
            if (t5 == 0) {
                x0 = t6;
                goto L_1EAEB04;
            }
            UnityEngine.GameObject.SetActive(t5, (t6 != 0 ? 1 : 0));
            if (this.MultipleItemsSelectedRoot == 0) {
                x0 = this.MultipleItemsSelectedRoot;
                goto L_1EAEB04;
            }
            t7 = UnityEngine.Component.get_gameObject(this.MultipleItemsSelectedRoot);
            if (this.ItemsList == 0) {
                x0 = t7;
                goto L_1EAEB04;
            }
            t8 = INDIRECT_CALL(MEM64(MEM64(this.ItemsList) + 0x198))(this.ItemsList, MEM64(MEM64(this.ItemsList) + 0x1A0), x2, x3, x4, x5, x6, x7);
            if (t7 == 0) {
                x0 = t8;
                goto L_1EAEB04;
            }
            UnityEngine.GameObject.SetActive(t7, (t8 > 1 ? 1 : 0));
            if (this.LoadGameButton == 0) {
                x0 = this.LoadGameButton;
                goto L_1EAEB04;
            }
            t9 = UnityEngine.Component.get_gameObject(this.LoadGameButton);
            t10 = Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.ShouldShowLoadGameButton(this);
            if (t9 == 0) {
                x0 = t10;
                goto L_1EAEB04;
            }
            UnityEngine.GameObject.SetActive(t9, (t10 & 1));
            if (this.DeleteGameConfirmButton == 0) {
                x0 = this.DeleteGameConfirmButton;
                goto L_1EAEB04;
            }
            t11 = UnityEngine.Component.get_gameObject(this.DeleteGameConfirmButton);
            if (this.ItemsList == 0) {
                x0 = t11;
                goto L_1EAEB04;
            }
            t12 = INDIRECT_CALL(MEM64(MEM64(this.ItemsList) + 0x198))(this.ItemsList, MEM64(MEM64(this.ItemsList) + 0x1A0), x2, x3, x4, x5, x6, x7);
            if (t11 == 0) {
                x0 = t12;
                goto L_1EAEB04;
            }
            UnityEngine.GameObject.SetActive(t11, (t12 > 0 ? 1 : 0));
            if (this.ItemsList == 0) {
                x0 = this.ItemsList;
                goto L_1EAEB04;
            }
            t13 = Pixelfactor.IP.UI.ScrollList<object>.get_SingleSelectedItem(this.ItemsList);
            if (t13 == 0) goto L_1EAEACC;
            if (this.ItemsList == 0) {
                x0 = this.ItemsList;
                goto L_1EAEB04;
            }
            t14 = Pixelfactor.IP.UI.ScrollList<object>.get_SingleSelectedItem(this.ItemsList);
            Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.RefreshSingleSelectedItemInfo(this, t14);
            L_1EAEACC:
            if (this.RenameFileButton == 0) {
                x0 = this.RenameFileButton;
                goto L_1EAEB04;
            }
            t15 = UnityEngine.Component.get_gameObject(this.RenameFileButton);
            t16 = Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.ShouldShowRenameButton(this);
            if (t15 == 0) {
                x0 = t16;
                goto L_1EAEB04;
            }
            UnityEngine.GameObject.SetActive(t15, (t16 & 1)); // tail call
            return;
            L_1EAEB04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EAF0CC Offset: 0x1EAF0CC
        private bool ShouldShowDeleteGamesButton()
        {
            if (this.ItemsList == 0) {
                x0 = this.ItemsList;
                goto L_1EAF0F4;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.ItemsList) + 0x198))(this.ItemsList, MEM64(MEM64(this.ItemsList) + 0x1A0), x2, x3, x4, x5, x6, x7);
            return (t1 > 0 ? 1 : 0);
            L_1EAF0F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB0194 Offset: 0x1EB0194
        private bool ShouldShowRenameButton()
        {
            if ((*(0x3B0A75A) & 1) != 0) {
                x19 = this;
                goto L_1EB01C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<EngineSaveGameHeader>.get_SingleSelectedItem()));
            *(0x3B0A75A) = 1;
            L_1EB01C0:
            if (this.ItemsList == 0) {
                x0 = this.ItemsList;
                goto L_1EB0208;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_SingleSelectedItem(this.ItemsList);
            if (t1 == 0) {
                x0 = t1;
                goto L_1EB01FC;
            }
            if (this.ItemsList == 0) {
                x0 = this.ItemsList;
                goto L_1EB0208;
            }
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_SingleSelectedItem(this.ItemsList);
            if (t2 == 0) {
                x0 = t2;
                goto L_1EB0208;
            }
            x0 = (MEM8(t2 + 0x34) == 0 ? 1 : 0);
            L_1EB01FC:
            return x0;
            L_1EB0208:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EAF8E4 Offset: 0x1EAF8E4
        private bool ShouldShowLoadGameButton()
        {
            if ((*(0x3B0A75B) & 1) != 0) {
                x19 = this;
                goto L_1EAF910;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<EngineSaveGameHeader>.get_SingleSelectedItem()));
            *(0x3B0A75B) = 1;
            L_1EAF910:
            if (this.ItemsList == 0) {
                x0 = this.ItemsList;
                goto L_1EAF95C;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_SingleSelectedItem(this.ItemsList);
            if (t1 == 0) {
                x0 = t1;
                goto L_1EAF950;
            }
            if (this.ItemsList == 0) {
                x0 = this.ItemsList;
                goto L_1EAF95C;
            }
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_SingleSelectedItem(this.ItemsList);
            if (t2 == 0) {
                x0 = t2;
                goto L_1EAF95C;
            }
            return Pixelfactor.IP.Engine.EngineSaveGameHeader.get_CanBeLoaded(t2); // tail call
            L_1EAF950:
            return x0;
            L_1EAF95C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EAF960 Offset: 0x1EAF960
        private void RefreshSingleSelectedItemInfo(EngineSaveGameHeader selectedItem)
        {
            if ((*(0x3B0A75C) & 1) != 0) {
                x1 = selectedItem;
                x19 = this;
                x20 = selectedItem;
                goto L_1EAFA6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.DateTime));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IO.Path));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Version));
            IL2CPP_RUNTIME_CLASS_INIT("dd-MMM-yyyy H:mm" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Cannot display saved game item. Has no scenario" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0} (Day {1})" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Disabled" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" - Auto" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" - " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Enabled" /* string literal */);
            *(0x3B0A75C) = 1;
            L_1EAFA6C:
            local_8 = 0;
            if (this.IncompatibleSaveIndicator == 0) {
                x0 = this.IncompatibleSaveIndicator;
                goto L_1EB0190;
            }
            t1 = UnityEngine.GameObject.get_gameObject(this.IncompatibleSaveIndicator);
            if (selectedItem == 0) {
                x0 = t1;
                goto L_1EB0190;
            }
            t2 = Pixelfactor.IP.Engine.EngineSaveGameHeader.get_CanBeLoaded(selectedItem);
            if (t1 == 0) {
                x0 = t2;
                goto L_1EB0190;
            }
            UnityEngine.GameObject.SetActive(t1, ((-t2) & 1));
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1EAFAC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1EAFAC4:
            if (*(0x3B07B16) != 0) goto L_1EAFAE4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1EAFAE4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1EAFAF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1EAFAF8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1EB0190;
            }
            t3 = Pixelfactor.IP.Engine.GameController.GetScenarioInfoById(MEM64(MEM64(x0 + 0xB8) + 0x8), MEM32(selectedItem + 0x60));
            t4 = Pixelfactor.IP.UI.LoadGameItemUI.GetActualTitle(MEM64(selectedItem + 0x90), t3);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t3;
                x22 = t4;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1EAFB48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t3;
            x22 = t4;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1EAFB48:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) goto L_1EAFB88;
            if (MEM8(selectedItem + 0x34) == 0) {
                x0 = t5;
                x21 = this.SaveGameNameLabel;
                goto L_1EAFBBC;
            }
            t6 = System.String.Concat(x22, " - Auto" /* string literal */);
            if (this.SaveGameNameLabel != 0) {
                x0 = t6;
                x21 = this.SaveGameNameLabel;
                goto L_1EAFBFC;
            }
            x0 = t6;
            goto L_1EB0190;
            L_1EAFB88:
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Cannot display saved game item. Has no scenario" /* string literal */);
                goto L_1EAFBA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Cannot display saved game item. Has no scenario" /* string literal */);
            L_1EAFBA8:
            UnityEngine.Debug.LogWarning(MEM64(x20), this);
            goto L_1EB0174;
            L_1EAFBBC:
            t7 = System.Int32.ToString((x20 + 0x48));
            if (t7 == 0) {
                x0 = t7;
                goto L_1EB0190;
            }
            t8 = System.String.PadLeft(t7, 3, 0x30);
            t9 = System.String.Concat(x22, " - " /* string literal */, t8);
            if (x21 == 0) {
                x0 = t9;
                goto L_1EB0190;
            }
            x0 = t9;
            L_1EAFBFC:
            t10 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x5E8))(x21, x0, MEM64(MEM64(x21) + 0x5F0), x3, x4, x5, x6, x7);
            if (this.SaveGamePilotLabel == 0) {
                x0 = this.SaveGamePilotLabel;
                goto L_1EB0190;
            }
            t11 = INDIRECT_CALL(MEM64(MEM64(this.SaveGamePilotLabel) + 0x5E8))(this.SaveGamePilotLabel, MEM64(x20 + 0x38), MEM64(MEM64(this.SaveGamePilotLabel) + 0x5F0), x3, x4, x5, x6, x7);
            t12 = System.String.IsNullOrWhiteSpace(MEM64(x20 + 0x40));
            if (this.SaveGameFactionLabel == 0) {
                x0 = t12;
                goto L_1EB0190;
            }
            t13 = INDIRECT_CALL(MEM64(MEM64(this.SaveGameFactionLabel) + 0x5E8))(this.SaveGameFactionLabel, MEM64(((t12 & 1) != 0 ? &slot("-" /* string literal */) : (x20 + 0x40))), MEM64(MEM64(this.SaveGameFactionLabel) + 0x5F0), x3, x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x21 = this.SaveGameCreditsLabel;
                x22 = MEM64(x20 + 0x10);
                x24 = &slot("-" /* string literal */);
                x25 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
                goto L_1EAFC90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x21 = this.SaveGameCreditsLabel;
            x22 = MEM64(x20 + 0x10);
            x24 = &slot("-" /* string literal */);
            x25 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            L_1EAFC90:
            t14 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCredits(x22, 0);
            if (x21 == 0) {
                x0 = t14;
                goto L_1EB0190;
            }
            t15 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x5E8))(x21, t14, MEM64(MEM64(x21) + 0x5F0), x3, x4, x5, x6, x7);
            if (MEM64(x20 + 0x18) <= 0) {
                x0 = t15;
                x21 = this.SaveGameNetWorthLabel;
                goto L_1EAFCF8;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = this.SaveGameNetWorthLabel;
                x22 = MEM64(x20 + 0x18);
                goto L_1EAFCDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = this.SaveGameNetWorthLabel;
            x22 = MEM64(x20 + 0x18);
            L_1EAFCDC:
            t16 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCredits(x22, 0);
            if (x21 != 0) {
                x1 = t16;
                goto L_1EAFD00;
            }
            x0 = t16;
            x1 = t16;
            goto L_1EB0190;
            L_1EAFCF8:
            if (x21 == 0) {
                x1 = MEM64(x24);
                goto L_1EB0190;
            }
            x1 = MEM64(x24);
            L_1EAFD00:
            t17 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x5E8))(x21, x1, MEM64(MEM64(x21) + 0x5F0), x3, x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EAFD2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EAFD2C:
            if (*(0x3B067FB) != 0) {
                x26 = 0x3b06000;
                goto L_1EAFD4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x26 = 0x3b06000;
            L_1EAFD4C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1EAFD60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1EAFD60:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EAFD7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            L_1EAFD7C:
            t18 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t18 & 1) == 0) {
                x25 = &slot("dd-MMM-yyyy H:mm" /* string literal */);
                goto L_1EAFEE8;
            }
            if (MEM32(typeof(System.DateTime) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x88);
                x25 = &slot("dd-MMM-yyyy H:mm" /* string literal */);
                goto L_1EAFDB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.DateTime));
            x21 = MEM64(x20 + 0x88);
            x25 = &slot("dd-MMM-yyyy H:mm" /* string literal */);
            L_1EAFDB4:
            t19 = System.DateTime.op_Inequality(x21, 0);
            if ((t19 & 1) == 0) goto L_1EAFEE8;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1EAFDD8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1EAFDD8:
            if (MEM8(x26 + 0x7FB) != 0) goto L_1EAFDF4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x26 + 0x7FB) = 1;
            L_1EAFDF4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1EAFE08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1EAFE08:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EB0190;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x718) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x718);
                goto L_1EB0190;
            }
            t20 = Pixelfactor.IP.Engine.DateAndTimeUtils.GetGameWorldDay(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x718), 0);
            if (MEM8(x26 + 0x7FB) != 0) {
                x21 = t20;
                goto L_1EAFE48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x26 + 0x7FB) = 1;
            x21 = t20;
            L_1EAFE48:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1EAFE5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1EAFE5C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EB0190;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x718) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x718);
                goto L_1EB0190;
            }
            t21 = Pixelfactor.IP.Engine.DateAndTimeUtils.GetGameWorldDateTimeFromElapsedRealSeconds(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x718), MEM64(x20 + 0x88), 0);
            local_8 = t21;
            t22 = System.DateTime.ToString((sp + 8), MEM64(x25));
            local_4 = x21;
            il2cpp_helper_0xB0EA88(typeof(int));
            t23 = System.String.Format("{0} (Day {1})" /* string literal */, t22, x0);
            if (this.SaveGameScenarioDateLabel == 0) {
                x0 = t23;
                goto L_1EB0190;
            }
            x0 = this.SaveGameScenarioDateLabel;
            x1 = t23;
            x8 = MEM64(this.SaveGameScenarioDateLabel);
            goto L_1EAFEF8;
            L_1EAFEE8:
            if (this.SaveGameScenarioDateLabel == 0) {
                x0 = this.SaveGameScenarioDateLabel;
                goto L_1EB0190;
            }
            x0 = this.SaveGameScenarioDateLabel;
            x1 = MEM64(x24);
            x8 = MEM64(this.SaveGameScenarioDateLabel);
            L_1EAFEF8:
            t24 = INDIRECT_CALL(MEM64(x8 + 0x5E8))(x0, x1, MEM64(x8 + 0x5F0), x3, x4, x5, x6, x7);
            if (MEM64(x20 + 0x50) == 0) {
                x0 = MEM64(x20 + 0x50);
                goto L_1EB0190;
            }
            t25 = INDIRECT_CALL(MEM64(MEM64(MEM64(x20 + 0x50)) + 0x168))(MEM64(x20 + 0x50), MEM64(MEM64(MEM64(x20 + 0x50)) + 0x170), x2, x3, x4, x5, x6, x7);
            if (this.SaveGameVersion == 0) {
                x0 = t25;
                goto L_1EB0190;
            }
            t26 = INDIRECT_CALL(MEM64(MEM64(this.SaveGameVersion) + 0x5E8))(this.SaveGameVersion, t25, MEM64(MEM64(this.SaveGameVersion) + 0x5F0), x3, x4, x5, x6, x7);
            t27 = System.DateTime.ToString((x20 + 0x70), MEM64(x25));
            if (this.SaveGameDateLabel == 0) {
                x0 = t27;
                goto L_1EB0190;
            }
            t28 = INDIRECT_CALL(MEM64(MEM64(this.SaveGameDateLabel) + 0x5E8))(this.SaveGameDateLabel, t27, MEM64(MEM64(this.SaveGameDateLabel) + 0x5F0), x3, x4, x5, x6, x7);
            t29 = System.Version.op_Inequality(MEM64(x20 + 0x58), 0);
            if ((t29 & 1) == 0) {
                x0 = t29;
                x21 = this.SaveGameCreatedVersion;
                goto L_1EAFFE4;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Version));
            if (x0 == 0) goto L_1EB0190;
            System.Version.ctor(x0, 1, 0, 0);
            t30 = System.Version.op_Inequality(MEM64(x20 + 0x58), x0);
            if ((t30 & 1) == 0) {
                x0 = t30;
                x21 = this.SaveGameCreatedVersion;
                goto L_1EAFFE4;
            }
            if (MEM64(x20 + 0x58) == 0) {
                x0 = MEM64(x20 + 0x58);
                goto L_1EB0190;
            }
            t31 = INDIRECT_CALL(MEM64(MEM64(MEM64(x20 + 0x58)) + 0x168))(MEM64(x20 + 0x58), MEM64(MEM64(MEM64(x20 + 0x58)) + 0x170), x2, x3, x4, x5, x6, x7);
            if (this.SaveGameCreatedVersion != 0) {
                x1 = t31;
                x21 = this.SaveGameCreatedVersion;
                goto L_1EAFFEC;
            }
            x0 = t31;
            x1 = t31;
            goto L_1EB0190;
            L_1EAFFE4:
            if (x21 == 0) {
                x1 = MEM64(x24);
                goto L_1EB0190;
            }
            x1 = MEM64(x24);
            L_1EAFFEC:
            t32 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x5E8))(x21, x1, MEM64(MEM64(x21) + 0x5F0), x3, x4, x5, x6, x7);
            if (this.SaveGamePermadeathLabel == 0) {
                x0 = this.SaveGamePermadeathLabel;
                goto L_1EB0190;
            }
            t33 = INDIRECT_CALL(MEM64(MEM64(this.SaveGamePermadeathLabel) + 0x5E8))(this.SaveGamePermadeathLabel, MEM64((MEM8(x20 + 0x78) == 0 ? &slot("Disabled" /* string literal */) : &slot("Enabled" /* string literal */))), MEM64(MEM64(this.SaveGamePermadeathLabel) + 0x5F0), x3, x4, x5, x6, x7);
            if (MEM32(typeof(System.IO.Path) + 0xE0) != 0) {
                x21 = this.SaveGameFilename;
                x22 = MEM64(x20 + 0x20);
                goto L_1EB0058;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.IO.Path));
            x21 = this.SaveGameFilename;
            x22 = MEM64(x20 + 0x20);
            L_1EB0058:
            t34 = System.IO.Path.GetFileName(x22);
            if (x21 == 0) {
                x0 = t34;
                goto L_1EB0190;
            }
            t35 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x5E8))(x21, t34, MEM64(MEM64(x21) + 0x5F0), x3, x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen) + 0xE0) != 0) {
                x21 = this.SaveGameFilesize;
                x22 = MEM64(x20 + 0x28);
                goto L_1EB00A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen));
            x21 = this.SaveGameFilesize;
            x22 = MEM64(x20 + 0x28);
            L_1EB00A0:
            t36 = Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.BytesToString(x22);
            if (x21 == 0) {
                x0 = t36;
                goto L_1EB0190;
            }
            t37 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x5E8))(x21, t36, MEM64(MEM64(x21) + 0x5F0), x3, x4, x5, x6, x7);
            t38 = System.String.IsNullOrWhiteSpace(MEM64(x20 + 0x98));
            if (this.ScenarioAuthorLabel == 0) {
                x0 = t38;
                goto L_1EB0190;
            }
            t39 = INDIRECT_CALL(MEM64(MEM64(this.ScenarioAuthorLabel) + 0x5E8))(this.ScenarioAuthorLabel, MEM64(((t38 & 1) != 0 ? x24 : (x20 + 0x98))), MEM64(MEM64(this.ScenarioAuthorLabel) + 0x5F0), x3, x4, x5, x6, x7);
            t40 = System.String.IsNullOrWhiteSpace(MEM64(x20 + 0xA0));
            if (this.ScenarioAuthoringToolLabel == 0) {
                x0 = t40;
                goto L_1EB0190;
            }
            t41 = INDIRECT_CALL(MEM64(MEM64(this.ScenarioAuthoringToolLabel) + 0x5E8))(this.ScenarioAuthoringToolLabel, MEM64(((t40 & 1) != 0 ? x24 : (x20 + 0xA0))), MEM64(MEM64(this.ScenarioAuthoringToolLabel) + 0x5F0), x3, x4, x5, x6, x7);
            t42 = System.String.IsNullOrEmpty(MEM64(x20 + 0x68));
            if ((t42 & 1) == 0) {
                x0 = t42;
                x8 = this.SaveGameSectorLabel;
                goto L_1EB0158;
            }
            if (this.SaveGameSectorLabel == 0) {
                x0 = t42;
                goto L_1EB0190;
            }
            x1 = MEM64(x24);
            x8 = this.SaveGameSectorLabel;
            x9 = MEM64(this.SaveGameSectorLabel);
            goto L_1EB0164;
            L_1EB0158:
            if (x8 == 0) goto L_1EB0190;
            x1 = MEM64(x20 + 0x68);
            x9 = MEM64(x8);
            L_1EB0164:
            t43 = INDIRECT_CALL(MEM64(x9 + 0x5E8))(x8, x1, MEM64(x9 + 0x5F0), x3, x4, x5, x6, x7);
            L_1EB0174:
            return;
            L_1EB0190:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB020C Offset: 0x1EB020C
        private static string BytesToString(long byteCount)
        {
            if ((*(0x3B0A75D) & 1) != 0) {
                x19 = byteCount;
                goto L_1EB0274;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Convert));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            IL2CPP_RUNTIME_CLASS_INIT("0 " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" " /* string literal */);
            *(0x3B0A75D) = 1;
            L_1EB0274:
            local_8 = 0;
            if (byteCount == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen));
                goto L_1EB03C8;
            }
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x20 = &slot(typeof(System.Convert));
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen));
                x22 = &slot(typeof(System.Math));
                goto L_1EB02A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            x20 = &slot(typeof(System.Convert));
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen));
            x22 = &slot(typeof(System.Math));
            L_1EB02A4:
            t1 = System.Math.Log(0, x1);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                f8 = (float)((byteCount < 0 ? -byteCount : byteCount));
                f9 = ((int)(t1));
                goto L_1EB02D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            f8 = (float)((byteCount < 0 ? -byteCount : byteCount));
            f9 = ((int)(t1));
            L_1EB02D8:
            t2 = System.Convert.ToInt32(0);
            t3 = System.Math.Pow(0, x1);
            if (*(0x3B07B5A) != 0) {
                f9 = t3;
                x20 = t2;
                goto L_1EB0320;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B07B5A) = 1;
            f9 = t3;
            x20 = t2;
            L_1EB0320:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                f8 = (f8 / f9);
                goto L_1EB0334;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            f8 = (f8 / f9);
            L_1EB0334:
            t4 = System.Math.Round(1, 0, 0);
            t5 = System.Math.Sign(byteCount);
            local_8 = (t4 * (float)(t5));
            t6 = System.Double.ToString((sp + 8));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = t6;
                x19 = t6;
                x8 = MEM64(x21);
                goto L_1EB038C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t6;
            x8 = MEM64(x21);
            L_1EB038C:
            if (MEM64(MEM64(x8 + 0xB8)) == 0) goto L_1EB0420;
            if (x20 >= MEM32(MEM64(MEM64(x8 + 0xB8)) + 0x18)) goto L_1EB0424;
            t7 = System.String.Concat(x19, " " /* string literal */, MEM64((MEM64(MEM64(x8 + 0xB8)) + x20) + 0x20));
            x0 = t7;
            goto L_1EB0408;
            L_1EB03C8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EB03DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EB03DC:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_1EB0420;
            if (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) == 0) goto L_1EB0424;
            t8 = System.String.Concat("0 " /* string literal */, MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x20));
            x0 = t8;
            L_1EB0408:
            return x0;
            L_1EB0420:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EB0424:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1EAEBEC Offset: 0x1EAEBEC
        private bool ShouldShowExportFileButton()
        {
            if (this.ItemsList == 0) {
                x0 = this.ItemsList;
                goto L_1EAEC48;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.ItemsList) + 0x198))(this.ItemsList, MEM64(MEM64(this.ItemsList) + 0x1A0), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                goto L_1EAEC34;
            }
            if (this.ItemsList == 0) {
                x0 = this.ItemsList;
                goto L_1EAEC48;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.ItemsList) + 0x198))(this.ItemsList, MEM64(MEM64(this.ItemsList) + 0x1A0), x2, x3, x4, x5, x6, x7);
            if (t2 != 1) goto L_1EAEC3C;
            return Pixelfactor.IP.IO.FileExporter.IsExportFileSupported(); // tail call
            L_1EAEC34:
            return x0;
            L_1EAEC3C:
            return Pixelfactor.IP.IO.FileExporter.IsMultiFileExportSupported(); // tail call
            L_1EAEC48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EAEF98 Offset: 0x1EAEF98
        private bool ShouldShowImportFileButton()
        {
            return Pixelfactor.IP.IO.FileImporter.IsImportFileSupported(); // tail call
        }

        // RVA: 0x1EB0428 Offset: 0x1EB0428
        private void RenameFileButtonClick()
        {
            if ((*(0x3B0A75E) & 1) != 0) {
                x19 = this;
                goto L_1EB0454;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<EngineSaveGameHeader>.get_SingleSelectedItem()));
            *(0x3B0A75E) = 1;
            L_1EB0454:
            t1 = Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.ShouldShowRenameButton(this);
            if ((t1 & 1) == 0) goto L_1EB048C;
            if (this.ItemsList == 0) {
                x0 = this.ItemsList;
                goto L_1EB0498;
            }
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_SingleSelectedItem(this.ItemsList);
            Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.TryRenameItem(this, t2); // tail call
            return;
            L_1EB048C:
            return;
            L_1EB0498:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB049C Offset: 0x1EB049C
        private void TryRenameItem(EngineSaveGameHeader item)
        {
            if ((*(0x3B0A75F) & 1) != 0) {
                x1 = item;
                x20 = this;
                x21 = item;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.<>c__DisplayClass54_0));
                goto L_1EB04F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<RenameUnitScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.<>c__DisplayClass54_0.<TryRenameItem>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.<>c__DisplayClass54_0));
            *(0x3B0A75F) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.<>c__DisplayClass54_0));
            L_1EB04F0:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1EB05B0;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = item;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), item);
            MEM64(x0 + 0x18) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), this);
            if (*(0x3B067FC) != 0) {
                x19 = x0;
                goto L_1EB0548;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x19 = x0;
            L_1EB0548:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1EB05B0;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<RenameUnitScreen>));
            if (x0 == 0) goto L_1EB05B0;
            System.Action<object>.ctor(x0, x19, methodof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen.<>c__DisplayClass54_0.<TryRenameItem>b__0()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowRenameScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), x0); // tail call
            return;
            L_1EB05B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB05BC Offset: 0x1EB05BC
        public void .ctor()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.ctor(this); // tail call
            return;
        }

        // RVA: 0x1EB05C4 Offset: 0x1EB05C4
        private static void .cctor()
        {
            if ((*(0x3B0A760) & 1) != 0) {
                x20 = &slot(typeof(string[]));
                goto L_1EB0654;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string[]));
            IL2CPP_RUNTIME_CLASS_INIT("Mb" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Pb" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Tb" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("B" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Kb" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Eb" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Gb" /* string literal */);
            *(0x3B0A760) = 1;
            x20 = &slot(typeof(string[]));
            L_1EB0654:
            il2cpp_helper_0xB0E9F0(MEM64(x20));
            if (x0 == 0) goto L_1EB08D0;
            if ("B" /* string literal */ == 0) {
                x1 = "B" /* string literal */;
                x19 = x0;
                goto L_1EB069C;
            }
            il2cpp_helper_0xB0EA84("B" /* string literal */);
            if (x0 == 0) goto L_1EB08C4;
            x1 = "B" /* string literal */;
            x19 = x0;
            x8 = "B" /* string literal */;
            goto L_1EB06A0;
            L_1EB069C:
            x8 = 0;
            L_1EB06A0:
            if (MEM32(x19 + 0x18) == 0) goto L_1EB08C0;
            MEM64(x19 + 0x20) = x8;
            IL2CPP_WRITE_BARRIER((x19 + 0x20), x1);
            if ("Kb" /* string literal */ == 0) {
                x1 = "Kb" /* string literal */;
                goto L_1EB06E8;
            }
            il2cpp_helper_0xB0EA84("Kb" /* string literal */);
            if (x0 == 0) goto L_1EB08C4;
            x1 = "Kb" /* string literal */;
            x8 = "Kb" /* string literal */;
            goto L_1EB06EC;
            L_1EB06E8:
            x8 = 0;
            L_1EB06EC:
            if (MEM32(x19 + 0x18) <= 1) goto L_1EB08C0;
            MEM64(x19 + 0x28) = x8;
            IL2CPP_WRITE_BARRIER((x19 + 0x28), x1);
            if ("Mb" /* string literal */ == 0) {
                x1 = "Mb" /* string literal */;
                goto L_1EB0738;
            }
            il2cpp_helper_0xB0EA84("Mb" /* string literal */);
            if (x0 == 0) goto L_1EB08C4;
            x1 = "Mb" /* string literal */;
            x8 = "Mb" /* string literal */;
            goto L_1EB073C;
            L_1EB0738:
            x8 = 0;
            L_1EB073C:
            if (MEM32(x19 + 0x18) <= 2) goto L_1EB08C0;
            MEM64(x19 + 0x30) = x8;
            IL2CPP_WRITE_BARRIER((x19 + 0x30), x1);
            if ("Gb" /* string literal */ == 0) {
                x1 = "Gb" /* string literal */;
                goto L_1EB0788;
            }
            il2cpp_helper_0xB0EA84("Gb" /* string literal */);
            if (x0 == 0) goto L_1EB08C4;
            x1 = "Gb" /* string literal */;
            x8 = "Gb" /* string literal */;
            goto L_1EB078C;
            L_1EB0788:
            x8 = 0;
            L_1EB078C:
            if (MEM32(x19 + 0x18) <= 3) goto L_1EB08C0;
            MEM64(x19 + 0x38) = x8;
            IL2CPP_WRITE_BARRIER((x19 + 0x38), x1);
            if ("Tb" /* string literal */ == 0) {
                x1 = "Tb" /* string literal */;
                goto L_1EB07D8;
            }
            il2cpp_helper_0xB0EA84("Tb" /* string literal */);
            if (x0 == 0) goto L_1EB08C4;
            x1 = "Tb" /* string literal */;
            x8 = "Tb" /* string literal */;
            goto L_1EB07DC;
            L_1EB07D8:
            x8 = 0;
            L_1EB07DC:
            if (MEM32(x19 + 0x18) <= 4) goto L_1EB08C0;
            MEM64(x19 + 0x40) = x8;
            IL2CPP_WRITE_BARRIER((x19 + 0x40), x1);
            if ("Pb" /* string literal */ == 0) {
                x1 = "Pb" /* string literal */;
                goto L_1EB0828;
            }
            il2cpp_helper_0xB0EA84("Pb" /* string literal */);
            if (x0 == 0) goto L_1EB08C4;
            x1 = "Pb" /* string literal */;
            x8 = "Pb" /* string literal */;
            goto L_1EB082C;
            L_1EB0828:
            x8 = 0;
            L_1EB082C:
            if (MEM32(x19 + 0x18) <= 5) goto L_1EB08C0;
            MEM64(x19 + 0x48) = x8;
            IL2CPP_WRITE_BARRIER((x19 + 0x48), x1);
            if ("Eb" /* string literal */ == 0) {
                x1 = "Eb" /* string literal */;
                goto L_1EB0878;
            }
            il2cpp_helper_0xB0EA84("Eb" /* string literal */);
            if (x0 == 0) goto L_1EB08C4;
            x1 = "Eb" /* string literal */;
            x8 = "Eb" /* string literal */;
            goto L_1EB087C;
            L_1EB0878:
            x8 = 0;
            L_1EB087C:
            if (MEM32(x19 + 0x18) <= 6) goto L_1EB08C0;
            MEM64(x19 + 0x50) = x8;
            IL2CPP_WRITE_BARRIER((x19 + 0x50), x1);
            MEM64(MEM64(typeof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen) + 0xB8)) = x19;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen) + 0xB8), x19); // tail call
            return;
            L_1EB08C0:
            il2cpp_helper_0xB0EBC8(x0);
            L_1EB08C4:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            L_1EB08D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB08D4 Offset: 0x1EB08D4
        private void <ImportFileButtonClick>b__33_0(IEnumerable<EngineSaveGameHeader> importedSaveGames)
        {
            if ((*(0x3B0A761) & 1) != 0) {
                x19 = this;
                x20 = importedSaveGames;
                goto L_1EB0968;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<EngineSaveGameHeader>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<EngineSaveGameHeader>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<EngineSaveGameHeader>.AddRange()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<EngineSaveGameHeader>.ScrollToSelected()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<EngineSaveGameHeader>.SetSelectedItems()));
            IL2CPP_RUNTIME_CLASS_INIT("The file was imported successfully." /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("An error occured while attempting to copy files locally" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0} files were imported successfully." /* string literal */);
            *(0x3B0A761) = 1;
            L_1EB0968:
            if (importedSaveGames == 0) goto L_1EB0B24;
            t1 = System.Linq.Enumerable.Any<object>(importedSaveGames);
            if ((t1 & 1) == 0) goto L_1EB0B24;
            t2 = Pixelfactor.IP.UI.Screens.LoadGame.LoadGameHelper.TryImportSaveGameHeaders(importedSaveGames);
            if ((t2 & 1) == 0) goto L_1EB0A48;
            if (this.ItemsList == 0) {
                x0 = this.ItemsList;
                goto L_1EB0B34;
            }
            Pixelfactor.IP.UI.ScrollList<object>.AddRange(this.ItemsList, importedSaveGames);
            if (this.ItemsList == 0) {
                x0 = this.ItemsList;
                goto L_1EB0B34;
            }
            Pixelfactor.IP.UI.ScrollList<object>.SetSelectedItems(this.ItemsList, importedSaveGames);
            if (this.ItemsList == 0) {
                x0 = this.ItemsList;
                goto L_1EB0B34;
            }
            Pixelfactor.IP.UI.ScrollList<object>.ScrollToSelected(this.ItemsList);
            t3 = System.Linq.Enumerable.Count<object>(importedSaveGames);
            if (t3 <= 1) goto L_1EB0AC0;
            t4 = System.Linq.Enumerable.Count<object>(importedSaveGames);
            local_c = t4;
            il2cpp_helper_0xB0EA88(typeof(int));
            t5 = System.String.Format("{0} files were imported successfully." /* string literal */, x0);
            x19 = t5;
            goto L_1EB0ACC;
            L_1EB0A48:
            if (*(0x3B067FC) != 0) goto L_1EB0A68;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1EB0A68:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_1EB0B34;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), "An error occured while attempting to copy files locally" /* string literal */, 1, 0, 2, 0, 0x202);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(x19); // tail call
            return;
            L_1EB0AC0:
            x19 = "The file was imported successfully." /* string literal */;
            L_1EB0ACC:
            if (*(0x3B067FC) != 0) goto L_1EB0AEC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1EB0AEC:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_1EB0B34;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), x19, 1, 0, 3, 0, 0x202);
            L_1EB0B24:
            return;
            L_1EB0B34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
