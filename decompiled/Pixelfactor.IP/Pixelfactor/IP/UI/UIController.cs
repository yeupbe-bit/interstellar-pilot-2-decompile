// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 301
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class UIController : MonoBehaviour
    {
        // ---- Fields ----
        public UIHotKeyController HotKeyController; // 0x18
        public Canvas HomeCanvas; // 0x20
        public TextMeshProUGUI VersionWatermarkLabel; // 0x28
        public DockUIHeader DockUIHeader; // 0x30
        public SavingGameIcon SavingGameIcon; // 0x38
        public AudioClip NavigateForwardAudio; // 0x40
        public AudioClip NavigateBackAudio; // 0x48
        private MessageBoxScreen messageBoxScreen; // 0x50
        public ScreenNavigator ScreenNavigator; // 0x58
        public HudQuickMsg QuickMsg; // 0x60
        private static UIController instance; // 0x0
        private bool hasLoaded; // 0x68

        // ---- Methods ----

        // RVA: 0x20B7EEC Offset: 0x20B7EEC
        private void Awake()
        {
            if ((*(0x3B0B9E1) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.UIController));
                goto L_20B7F44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Versioning));
            IL2CPP_RUNTIME_CLASS_INIT("Alpha v{0}" /* string literal */);
            *(0x3B0B9E1) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.UIController));
            L_20B7F44:
            MEM64(MEM64(MEM64(x20) + 0xB8)) = this;
            IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), this);
            if (this.DockUIHeader == 0) {
                x0 = this.DockUIHeader;
                goto L_20B8058;
            }
            t1 = UnityEngine.Component.get_gameObject(this.DockUIHeader);
            if (t1 == 0) {
                x0 = t1;
                goto L_20B8058;
            }
            UnityEngine.GameObject.SetActive(t1, 0);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.VersionWatermarkLabel;
                goto L_20B7F9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.VersionWatermarkLabel;
            L_20B7F9C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_20B804C;
            if (MEM32(typeof(Pixelfactor.IP.Versioning) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Versioning);
                x20 = this.VersionWatermarkLabel;
                x21 = &slot(typeof(Pixelfactor.IP.Versioning));
                goto L_20B7FCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Versioning));
            x20 = this.VersionWatermarkLabel;
            x21 = &slot(typeof(Pixelfactor.IP.Versioning));
            L_20B7FCC:
            if (x20 == 0) goto L_20B8058;
            UnityEngine.Behaviour.set_enabled(x20, MEM8(MEM64(MEM64(x21) + 0xB8) + 0x8));
            if (MEM8(MEM64(MEM64(x21) + 0xB8) + 0x8) == 0) goto L_20B804C;
            il2cpp_helper_0x20BAD08(MEM64(x21)); // tail call
            return;
            L_20B804C:
            return;
            L_20B8058:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B805C Offset: 0x20B805C
        public void OnDeniedUIOption()
        {
            return;
        }

        // RVA: 0x20B8060 Offset: 0x20B8060
        public bool get_HasLoaded()
        {
            return this.hasLoaded;
        }

        // RVA: 0x20B8068 Offset: 0x20B8068
        private void Start()
        {
            if ((*(0x3B0B9E2) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_20B80E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.NavigatedBackHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigatedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.UIController.ScreenNavigator_NavigatedBack()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.UIController.ScreenNavigator_ScreenNavigated()));
            *(0x3B0B9E2) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_20B80E0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.ScreenNavigator;
                goto L_20B80F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.ScreenNavigator;
            L_20B80F4:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) != 0) goto L_20B83A8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20B8120;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20B8120:
            if (*(0x3B07B16) != 0) {
                x23 = 0x3b07000;
                goto L_20B8140;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x23 = 0x3b07000;
            L_20B8140:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_20B8154;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_20B8154:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20B83A4;
            MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x160) = this;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x160), this);
            t2 = UnityEngine.Component.get_transform(this);
            if (MEM8(x23 + 0xB16) != 0) {
                x20 = t2;
                goto L_20B819C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x23 + 0xB16) = 1;
            x20 = t2;
            L_20B819C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_20B81B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_20B81B0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_20B83A4;
            }
            t3 = UnityEngine.Component.get_transform(MEM64(MEM64(x0 + 0xB8) + 0x8));
            if (x20 == 0) {
                x0 = t3;
                goto L_20B83A4;
            }
            UnityEngine.Transform.SetParent(x20, t3);
            t4 = UnityEngine.Component.get_transform(this);
            if (*(0x3B0666F) != 0) {
                x0 = t4;
                x20 = t4;
                goto L_20B8208;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x20 = t4;
            L_20B8208:
            if (x20 == 0) goto L_20B83A4;
            UnityEngine.Transform.set_localPosition(x20, 0);
            t5 = Pixelfactor.IP.UI.UIController.LoadMessageBoxSceneCoroutine(this);
            UnityEngine.MonoBehaviour.StartCoroutine(this, t5);
            t6 = Pixelfactor.IP.UI.UIController.LoadPausedSceneCoroutine(this);
            UnityEngine.MonoBehaviour.StartCoroutine(this, t6);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigatedHandler));
            if (x0 == 0) goto L_20B83A4;
            Pixelfactor.IP.UI.Screens.ScreenNavigatedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.UIController.ScreenNavigator_ScreenNavigated()));
            if (this.ScreenNavigator == 0) goto L_20B83A4;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.add_ScreenNavigated(this.ScreenNavigator, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.NavigatedBackHandler));
            if (x0 == 0) goto L_20B83A4;
            Pixelfactor.IP.UI.Screens.NavigatedBackHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.UIController.ScreenNavigator_NavigatedBack()));
            if (this.ScreenNavigator == 0) goto L_20B83A4;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.add_NavigatedBack(this.ScreenNavigator, x0);
            if (MEM8(x23 + 0xB16) != 0) goto L_20B830C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x23 + 0xB16) = 1;
            L_20B830C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_20B8320;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_20B8320:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20B83A4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x158) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x158);
                goto L_20B83A4;
            }
            Pixelfactor.IP.UI.ScreenScaler.set_ScreenNavigator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x158), this.ScreenNavigator);
            if (MEM8(x23 + 0xB16) != 0) goto L_20B8358;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x23 + 0xB16) = 1;
            L_20B8358:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_20B836C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_20B836C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20B83A4;
            t7 = UnityEngine.Component.get_gameObject(this);
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x158) == 0) {
                x0 = t7;
                goto L_20B83A4;
            }
            Pixelfactor.IP.UI.ScreenScaler.ScaleScreen(t7, t7); // tail call
            return;
            L_20B83A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B83A8:
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("Screen navigator is missing" /* string literal */);
            System.Exception.ctor(x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.UI.UIController.Start()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x20B84DC Offset: 0x20B84DC
        private void ScreenNavigator_NavigatedBack(ScreenNavigator sender, ScreenBase newScreen)
        {
            if ((*(0x3B0B9E3) & 1) != 0) {
                x1 = sender;
                x19 = this;
                x2 = newScreen;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20B851C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B9E3) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20B851C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20B852C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20B852C:
            if (*(0x3B07B16) != 0) goto L_20B854C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20B854C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20B8560;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20B8560:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20B85C8;
            if (MEM8(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x340) == 0) goto L_20B85BC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.NavigateBackAudio;
                goto L_20B8590;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.NavigateBackAudio;
            L_20B8590:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20B85BC;
            return Pixelfactor.IP.AudioHelper.PlaySound(this.NavigateBackAudio, 0); // tail call
            L_20B85BC:
            return;
            L_20B85C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B85CC Offset: 0x20B85CC
        private void ScreenNavigator_ScreenNavigated(ScreenNavigator sender, ScreenBase screen)
        {
            if ((*(0x3B0B9E4) & 1) != 0) {
                x0 = this;
                x1 = sender;
                x19 = this;
                x2 = screen;
                goto L_20B8610;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ScreenBase>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B9E4) = 1;
            L_20B8610:
            if (this.ScreenNavigator == 0) goto L_20B86E0;
            if (MEM64(this.ScreenNavigator + 0x50) == 0) goto L_20B86E0;
            if (MEM32(MEM64(this.ScreenNavigator + 0x50) + 0x18) < 2) goto L_20B86D4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20B8644;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20B8644:
            if (*(0x3B07B16) != 0) goto L_20B8664;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20B8664:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20B8678;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20B8678:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20B86E0;
            if (MEM8(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x340) == 0) goto L_20B86D4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.NavigateForwardAudio;
                goto L_20B86A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.NavigateForwardAudio;
            L_20B86A8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20B86D4;
            return Pixelfactor.IP.AudioHelper.PlaySound(this.NavigateForwardAudio, 0); // tail call
            L_20B86D4:
            return;
            L_20B86E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B8468 Offset: 0x20B8468
        private IEnumerator LoadPausedSceneCoroutine()
        {
            if ((*(0x3B0B9E5) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.UI.UIController.<LoadPausedSceneCoroutine>d__19));
                goto L_20B849C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController.<LoadPausedSceneCoroutine>d__19));
            *(0x3B0B9E5) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.UIController.<LoadPausedSceneCoroutine>d__19));
            L_20B849C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_20B84D8;
            System.Object.ctor(x0);
            MEM32(x0 + 0x10) = 0;
            MEM64(x0 + 0x20) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), this);
            return x0;
            L_20B84D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B83F4 Offset: 0x20B83F4
        private IEnumerator LoadMessageBoxSceneCoroutine()
        {
            if ((*(0x3B0B9E6) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.UI.UIController.<LoadMessageBoxSceneCoroutine>d__20));
                goto L_20B8428;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController.<LoadMessageBoxSceneCoroutine>d__20));
            *(0x3B0B9E6) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.UIController.<LoadMessageBoxSceneCoroutine>d__20));
            L_20B8428:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_20B8464;
            System.Object.ctor(x0);
            MEM32(x0 + 0x10) = 0;
            MEM64(x0 + 0x20) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), this);
            return x0;
            L_20B8464:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B8734 Offset: 0x20B8734
        private void LogMessageBoxScreenLoadFailure()
        {
            if ((*(0x3B0B9E7) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Debug));
                goto L_20B8774;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT("Failed to load message box screen" /* string literal */);
            *(0x3B0B9E7) = 1;
            x20 = &slot(typeof(UnityEngine.Debug));
            L_20B8774:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot("Failed to load message box screen" /* string literal */);
                goto L_20B878C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot("Failed to load message box screen" /* string literal */);
            L_20B878C:
            UnityEngine.Debug.LogError(MEM64(x20), this); // tail call
            return;
        }

        // RVA: 0x20B87A4 Offset: 0x20B87A4
        public static UIController get_Instance()
        {
            if ((*(0x3B0B9E8) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.UI.UIController));
                goto L_20B87D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B0B9E8) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.UIController));
            L_20B87D4:
            return MEM64(MEM64(MEM64(x20) + 0xB8));
        }

        // RVA: 0x20B87EC Offset: 0x20B87EC
        public void ShowInsufficientCreditsMessageBox()
        {
            if ((*(0x3B0B9E9) & 1) != 0) {
                x19 = this;
                x21 = &slot("Insufficient Credits" /* string literal */);
                goto L_20B8820;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Insufficient Credits" /* string literal */);
            *(0x3B0B9E9) = 1;
            x21 = &slot("Insufficient Credits" /* string literal */);
            L_20B8820:
            Pixelfactor.IP.UI.UIController.ShowMessageBox(this, MEM64(x21), 1, 0, 1, 0, 0x202); // tail call
            return;
        }

        // RVA: 0x20B8848 Offset: 0x20B8848
        public void ShowMessageBox(string message)
        {
            Pixelfactor.IP.UI.UIController.ShowMessageBox(this, message, 1, 0, 5, 0, 0x202); // tail call
            return;
        }

        // RVA: 0x20B8860 Offset: 0x20B8860
        public void MessageBoxDismiss()
        {
            if (this.messageBoxScreen == 0) {
                x0 = this.messageBoxScreen;
                goto L_20B8878;
            }
            Pixelfactor.IP.UI.Screens.ScreenBase.NavigateBack(this.messageBoxScreen); // tail call
            return;
            L_20B8878:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B887C Offset: 0x20B887C
        public void ShowError(string message)
        {
            Pixelfactor.IP.UI.UIController.ShowMessageBox(this, message, 1, 0, 2, 0, 0x202); // tail call
            return;
        }

        // RVA: 0x20A54E8 Offset: 0x20A54E8
        public void ShowMessageBox(string message, MessageBoxButtons buttons, MessageBoxScreen.MessageBoxDismissedHandler callback, MessageBoxIcon icon = 5, string title, TextAlignmentOptions textAlignmentOptions = 514)
        {
            if ((*(0x3B0B9EA) & 1) != 0) {
                x1 = message;
                x19 = callback;
                x2 = buttons;
                x20 = this;
                x22 = textAlignmentOptions;
                x23 = icon;
                x24 = title;
                x25 = buttons;
                x26 = message;
                x27 = &slot(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.ShowMessageArgs));
                x3 = callback;
                x4 = icon;
                x5 = title;
                x6 = textAlignmentOptions;
                goto L_20A557C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<MessageBoxScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<MessageBoxScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<MessageBoxScreen>.set_LoadOnly()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<MessageBoxScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.ShowMessageArgs));
            *(0x3B0B9EA) = 1;
            x27 = &slot(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.ShowMessageArgs));
            L_20A557C:
            il2cpp_helper_0xB0EBB0(MEM64(x27));
            if (x0 == 0) goto L_20A56D0;
            Pixelfactor.IP.UI.Screens.MessageBoxScreen.ShowMessageArgs.ctor(x0);
            MEM64(x0 + 0x18) = message;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), message);
            MEM64(x0 + 0x20) = title;
            MEM32((x0 + 0x20) - 0xC) = buttons;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), title);
            MEM32((x0 + 0x20) - 0x10) = icon;
            MEM32((x0 + 0x20) + 0x8) = textAlignmentOptions;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = x0;
                x22 = (this + 0x50);
                x23 = this.messageBoxScreen;
                x27 = &slot(typeof(UnityEngine.Object));
                goto L_20A55E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = x0;
            x22 = (this + 0x50);
            x23 = this.messageBoxScreen;
            x27 = &slot(typeof(UnityEngine.Object));
            L_20A55E4:
            t1 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t1 & 1) != 0) goto L_20A5688;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<MessageBoxScreen>));
            if (x0 == 0) goto L_20A56D0;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            MEM8(x0 + 0x10) = 1;
            if (this.ScreenNavigator == 0) {
                x0 = this.ScreenNavigator;
                goto L_20A56D0;
            }
            Pixelfactor.IP.UI.Screens.ScreenNavigator.LoadAndNavigateToScreen(this.ScreenNavigator, x0);
            t2 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            MEM64(x22) = t2;
            IL2CPP_WRITE_BARRIER(x22, t2);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x23 = MEM64(x22);
                goto L_20A5674;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x23 = MEM64(x22);
            L_20A5674:
            t3 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t3 & 1) == 0) goto L_20A56B4;
            L_20A5688:
            if (MEM64(x22) == 0) {
                x0 = MEM64(x22);
                goto L_20A56D0;
            }
            Pixelfactor.IP.UI.Screens.MessageBoxScreen.Show(MEM64(x22), x21, callback); // tail call
            return;
            L_20A56B4:
            Pixelfactor.IP.UI.UIController.LogMessageBoxScreenLoadFailure(this); // tail call
            return;
            L_20A56D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B8894 Offset: 0x20B8894
        private void Update()
        {
            if ((*(0x3B0B9EB) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20B88D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.EngineScreen));
            *(0x3B0B9EB) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20B88D4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20B88E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20B88E8:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20B8988;
            if (this.ScreenNavigator == 0) {
                x0 = this.ScreenNavigator;
                goto L_20B89CC;
            }
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_RealTimeSinceLastScreenChange(this.ScreenNavigator);
            if (t1 <= *(0x2ADDD88)) goto L_20B89B0;
            if (this.DockUIHeader == 0) {
                x0 = this.DockUIHeader;
                goto L_20B89CC;
            }
            t2 = UnityEngine.Component.get_gameObject(this.DockUIHeader);
            if (this.ScreenNavigator == 0) {
                x0 = t2;
                goto L_20B89CC;
            }
            t3 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_CurrentScreen(this.ScreenNavigator);
            if (t3 == 0) {
                x0 = t3;
                x19 = t2;
                goto L_20B8978;
            }
            if (MEM8(MEM64(t3) + 0x12C) < MEM8(typeof(Pixelfactor.IP.UI.EngineScreen) + 0x12C)) {
                x19 = t2;
                goto L_20B8974;
            }
            if (MEM64((MEM64(MEM64(t3) + 0xC8) + MEM8(typeof(Pixelfactor.IP.UI.EngineScreen) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.UI.EngineScreen)) {
                x0 = t3;
                x19 = t2;
                x8 = MEM64(t3);
                goto L_20B89BC;
            }
            x19 = t2;
            L_20B8974:
            x0 = 0;
            L_20B8978:
            if (x19 == 0) goto L_20B89CC;
            L_20B897C:
            goto L_20B89A0;
            L_20B8988:
            if (MEM64(x19 + 0x30) == 0) {
                x0 = MEM64(x19 + 0x30);
                goto L_20B89CC;
            }
            t4 = UnityEngine.Component.get_gameObject(MEM64(x19 + 0x30));
            if (t4 == 0) {
                x0 = t4;
                goto L_20B89CC;
            }
            L_20B89A0:
            UnityEngine.GameObject.SetActive(t4, 0); // tail call
            return;
            L_20B89B0:
            return;
            L_20B89BC:
            t5 = INDIRECT_CALL(MEM64(x8 + 0x298))(x0, MEM64(x8 + 0x2A0), x2, x3, x4, x5, x6, x7);
            if (x19 != 0) {
                x0 = t5;
                goto L_20B897C;
            }
            x0 = t5;
            L_20B89CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B89D0 Offset: 0x20B89D0
        public MessageBoxScreen get_MessageBoxScreen()
        {
            return this.messageBoxScreen;
        }

        // RVA: 0x20B89D8 Offset: 0x20B89D8
        public void set_MessageBoxScreen(MessageBoxScreen value)
        {
            this.messageBoxScreen = value;
            IL2CPP_WRITE_BARRIER((this + 0x50), value); // tail call
            return;
        }

        // RVA: 0x20B89E0 Offset: 0x20B89E0
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
