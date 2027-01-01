// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 117
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class DockUIHeader : MonoBehaviour
    {
        // ---- Fields ----
        private float lastTimeRefreshedTitleLabel; // 0x18
        public TextMeshProUGUI CreditsText; // 0x20
        public Image PausedActivatorImage; // 0x28
        public Button NewMessagesButton; // 0x30
        private string lastKnownShipName; // 0x38
        private string lastKnownUnitName; // 0x40
        private string lastKnownRootUnitName; // 0x48
        private Sector lastPlayerScene; // 0x50
        private Unit lastPlayerUnit; // 0x58
        private Unit lastPlayerRootUnit; // 0x60
        public TextMeshProUGUI LocationText; // 0x68
        public Button LogButton; // 0x70
        public Button MenuButton; // 0x78
        private int oldPlayerCredits; // 0x80
        public Button PauseButton; // 0x88
        public Button SectorMapButton; // 0x90
        public Button UniverseMapButton; // 0x98
        public Button PropertyButton; // 0xA0
        public Button FleetsButton; // 0xA8
        private static StringBuilder stringBuilder; // 0x0

        // ---- Methods ----

        // RVA: 0x1E6AF0C Offset: 0x1E6AF0C
        public EngineASX get_Engine()
        {
            if ((*(0x3B0A43D) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E6AF3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A43D) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E6AF3C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1E6AF4C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1E6AF4C:
            if (*(0x3B067FB) != 0) goto L_1E6AF6C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E6AF6C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1E6AF80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1E6AF80:
            return MEM64(MEM64(x0 + 0xB8) + 0x10);
        }

        // RVA: 0x1E6AF94 Offset: 0x1E6AF94
        public DockUI get_DockUI()
        {
            if ((*(0x3B0A43E) & 1) != 0) {
                x0 = this;
                x19 = &slot(typeof(UnityEngine.Object));
                goto L_1E6AFC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A43E) = 1;
            x19 = &slot(typeof(UnityEngine.Object));
            L_1E6AFC4:
            t1 = Pixelfactor.IP.UI.DockUIHeader.get_Engine(x0);
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x19 = t1;
                goto L_1E6AFE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x19 = t1;
            L_1E6AFE0:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) {
                x0 = 0;
                goto L_1E6B008;
            }
            t3 = Pixelfactor.IP.UI.DockUIHeader.get_Engine(0);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E6B014;
            }
            x0 = MEM64(t3 + 0x438);
            L_1E6B008:
            return x0;
            L_1E6B014:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6B018 Offset: 0x1E6B018
        public void StorePlayerCreditsValue()
        {
            if ((*(0x3B0A43F) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E6B04C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A43F) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E6B04C:
            t1 = Pixelfactor.IP.UI.DockUIHeader.get_Engine(x0);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t1;
                goto L_1E6B068;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t1;
            L_1E6B068:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1E6B0A4;
            t3 = Pixelfactor.IP.UI.DockUIHeader.get_Engine(t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E6B0B0;
            }
            if (MEM64(t3 + 0x3D8) == 0) {
                x0 = t3;
                goto L_1E6B0B0;
            }
            this.oldPlayerCredits = MEM32(MEM64(t3 + 0x3D8) + 0x1C);
            Pixelfactor.IP.UI.DockUIHeader.RefreshCreditsLabel(this); // tail call
            return;
            L_1E6B0A4:
            return;
            L_1E6B0B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6B0B4 Offset: 0x1E6B0B4
        public void RefreshCreditsLabel()
        {
            if ((*(0x3B0A440) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E6B0E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            *(0x3B0A440) = 1;
            L_1E6B0E0:
            t1 = Pixelfactor.IP.UI.DockUIHeader.get_Engine(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E6B144;
            }
            if (MEM64(t1 + 0x3D8) == 0) {
                x0 = t1;
                goto L_1E6B144;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x19 = this.CreditsText;
                x20 = MEM32(MEM64(t1 + 0x3D8) + 0x1C);
                goto L_1E6B110;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x19 = this.CreditsText;
            x20 = MEM32(MEM64(t1 + 0x3D8) + 0x1C);
            L_1E6B110:
            t2 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCredits(x20, 1);
            if (x19 == 0) {
                x0 = t2;
                goto L_1E6B144;
            }
            goto MEM64(MEM64(x19) + 0x558); // indirect jump / switch
            L_1E6B144:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6B148 Offset: 0x1E6B148
        public void UpdateTitleLabels()
        {
            t1 = Pixelfactor.IP.UI.DockUIHeader.GetLocationText(this);
            if (this.LocationText == 0) {
                x0 = t1;
                goto L_1E6B190;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.LocationText) + 0x558))(this.LocationText, t1, MEM64(MEM64(this.LocationText) + 0x560), x3, x4, x5, x6, x7);
            t3 = UnityEngine.Time.get_realtimeSinceStartup();
            this.lastTimeRefreshedTitleLabel = t3;
            return;
            L_1E6B190:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6B298 Offset: 0x1E6B298
        private void Awake()
        {
            if ((*(0x3B0A441) & 1) != 0) {
                x19 = this;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1E6B348;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.DockUIHeader.FleetsButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.DockUIHeader.LogButton_Activated()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.DockUIHeader.MenuButton_Activated()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.DockUIHeader.NewMessagesButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.DockUIHeader.PauseButton_Activated()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.DockUIHeader.PropertyButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.DockUIHeader.SectorMapButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.DockUIHeader.UniverseMapButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0A441) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1E6B348:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.LogButton;
                goto L_1E6B35C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.LogButton;
            L_1E6B35C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x22 = &slot(typeof(UnityEngine.Events.UnityAction));
                goto L_1E6B3C0;
            }
            if (this.LogButton == 0) {
                x0 = t1;
                goto L_1E6B62C;
            }
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E6B62C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.DockUIHeader.LogButton_Activated()));
            if (MEM64(this.LogButton + 0xF8) == 0) goto L_1E6B62C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.LogButton + 0xF8), x0);
            x22 = &slot(typeof(UnityEngine.Events.UnityAction));
            L_1E6B3C0:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.MenuButton;
                goto L_1E6B3D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.MenuButton;
            L_1E6B3D4:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1E6B430;
            }
            if (this.MenuButton == 0) {
                x0 = t2;
                goto L_1E6B62C;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E6B62C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.DockUIHeader.MenuButton_Activated()));
            if (MEM64(this.MenuButton + 0xF8) == 0) goto L_1E6B62C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.MenuButton + 0xF8), x0);
            L_1E6B430:
            if (this.PauseButton == 0) goto L_1E6B62C;
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E6B62C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.DockUIHeader.PauseButton_Activated()));
            if (MEM64(this.PauseButton + 0xF8) == 0) goto L_1E6B62C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.PauseButton + 0xF8), x0);
            if (this.NewMessagesButton == 0) goto L_1E6B62C;
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E6B62C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.DockUIHeader.NewMessagesButtonClick()));
            if (MEM64(this.NewMessagesButton + 0xF8) == 0) goto L_1E6B62C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.NewMessagesButton + 0xF8), x0);
            if (this.PropertyButton == 0) goto L_1E6B62C;
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E6B62C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.DockUIHeader.PropertyButtonClick()));
            if (MEM64(this.PropertyButton + 0xF8) == 0) goto L_1E6B62C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.PropertyButton + 0xF8), x0);
            if (this.FleetsButton == 0) goto L_1E6B62C;
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E6B62C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.DockUIHeader.FleetsButtonClick()));
            if (MEM64(this.FleetsButton + 0xF8) == 0) goto L_1E6B62C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.FleetsButton + 0xF8), x0);
            if (this.SectorMapButton == 0) goto L_1E6B62C;
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E6B62C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.DockUIHeader.SectorMapButtonClick()));
            if (MEM64(this.SectorMapButton + 0xF8) == 0) goto L_1E6B62C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.SectorMapButton + 0xF8), x0);
            if (this.UniverseMapButton == 0) goto L_1E6B62C;
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E6B62C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.DockUIHeader.UniverseMapButtonClick()));
            if (MEM64(this.UniverseMapButton + 0xF8) == 0) goto L_1E6B62C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.UniverseMapButton + 0xF8), x0);
            if (this.PausedActivatorImage == 0) {
                x0 = this.PausedActivatorImage;
                goto L_1E6B62C;
            }
            UnityEngine.Behaviour.set_enabled(this.PausedActivatorImage, 0);
            if (this.CreditsText == 0) {
                x0 = this.CreditsText;
                goto L_1E6B62C;
            }
            goto MEM64(MEM64(this.CreditsText) + 0x558); // indirect jump / switch
            L_1E6B62C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6B630 Offset: 0x1E6B630
        private void PropertyButtonClick()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                goto L_1E6B654;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E6B654:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E6B67C;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.TogglePropertyScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58)); // tail call
            return;
            L_1E6B67C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6B680 Offset: 0x1E6B680
        private void FleetsButtonClick()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                goto L_1E6B6A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E6B6A4:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E6B6CC;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ToggleFleetsScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58)); // tail call
            return;
            L_1E6B6CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6B6D0 Offset: 0x1E6B6D0
        private void SectorMapButtonClick()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                goto L_1E6B6F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E6B6F4:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E6B71C;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ToggleSectorMapScreenWhenPilotting(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58)); // tail call
            return;
            L_1E6B71C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6B720 Offset: 0x1E6B720
        private void UniverseMapButtonClick()
        {
            if ((*(0x3B0A442) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.UI.DockUIHeader));
                goto L_1E6B750;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.DockUIHeader));
            *(0x3B0A442) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.DockUIHeader));
            L_1E6B750:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1E6B760;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1E6B760:
        }

        // RVA: 0x1E6B76C Offset: 0x1E6B76C
        public static void ToggleUniverseMap()
        {
            if ((*(0x3B0A443) & 1) != 0) goto L_1E6B7B0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<UniverseMapScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.DockUIHeader.<>c.<ToggleUniverseMap>b__31_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.DockUIHeader.<>c));
            *(0x3B0A443) = 1;
            L_1E6B7B0:
            if (*(0x3B067FC) != 0) goto L_1E6B7D0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E6B7D0:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E6B890;
            if (MEM32(typeof(Pixelfactor.IP.UI.DockUIHeader.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.DockUIHeader.<>c);
                x19 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                x22 = &slot(typeof(Pixelfactor.IP.UI.DockUIHeader.<>c));
                goto L_1E6B808;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.DockUIHeader.<>c));
            x0 = typeof(Pixelfactor.IP.UI.DockUIHeader.<>c);
            x19 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
            x22 = &slot(typeof(Pixelfactor.IP.UI.DockUIHeader.<>c));
            L_1E6B808:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1E6B870;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Action<UniverseMapScreen>));
                goto L_1E6B82C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            x20 = &slot(typeof(System.Action<UniverseMapScreen>));
            L_1E6B82C:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1E6B890;
            System.Action<object>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.DockUIHeader.<>c.<ToggleUniverseMap>b__31_0()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x8), x0);
            x20 = x0;
            L_1E6B870:
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ToggleCustomUniverseMapScreen(x19, x20, 0); // tail call
            return;
            L_1E6B890:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6B894 Offset: 0x1E6B894
        private void NewMessagesButtonClick()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                goto L_1E6B8B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E6B8B8:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E6B8E0;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ToggleMessagesScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58)); // tail call
            return;
            L_1E6B8E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6B8E4 Offset: 0x1E6B8E4
        private void PauseButton_Activated()
        {
            if ((*(0x3B0A444) & 1) != 0) {
                x0 = this;
                goto L_1E6B908;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Paused" /* string literal */);
            *(0x3B0A444) = 1;
            L_1E6B908:
            t1 = Pixelfactor.IP.UI.DockUIHeader.get_Engine(x0);
            t2 = Pixelfactor.IP.UI.DockUIHeader.get_Engine(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E6B9B0;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_IsPaused(t2);
            if (t1 == 0) {
                x0 = t3;
                goto L_1E6B9B0;
            }
            Pixelfactor.IP.Engine.EngineASX.set_IsPaused(t1, ((-t3) & 1));
            t4 = Pixelfactor.IP.UI.DockUIHeader.get_Engine(x0);
            if (t4 == 0) {
                x0 = t4;
                goto L_1E6B9B0;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_IsPaused(t4);
            if ((t5 & 1) == 0) goto L_1E6B9A8;
            if (*(0x3B067FC) != 0) {
                x0 = t5;
                goto L_1E6B96C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E6B96C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E6B9B0;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60);
                goto L_1E6B9B0;
            }
            Pixelfactor.IP.UI.HudQuickMsg.AddMessage(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60), "Paused" /* string literal */, 0, x3); // tail call
            return;
            L_1E6B9A8:
            return;
            L_1E6B9B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6B9B4 Offset: 0x1E6B9B4
        private void MenuButton_Activated()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                goto L_1E6B9D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E6B9D8:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E6BA18;
            t1 = Pixelfactor.IP.UI.DockUIHeader.get_Engine(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E6BA18;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_IsPaused(t1);
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowPauseMenu(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), (t2 & 1)); // tail call
            return;
            L_1E6BA18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6BA1C Offset: 0x1E6BA1C
        private void LogButton_Activated()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                goto L_1E6BA40;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E6BA40:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E6BA68;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ToggleLogScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58)); // tail call
            return;
            L_1E6BA68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6BA6C Offset: 0x1E6BA6C
        private void Start()
        {
            Pixelfactor.IP.UI.DockUIHeader.StorePlayerCreditsValue(this); // tail call
            return;
        }

        // RVA: 0x1E6BA70 Offset: 0x1E6BA70
        private void Update()
        {
            if ((*(0x3B0A445) & 1) != 0) {
                x0 = this;
                x19 = this;
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_1E6BAAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A445) = 1;
            x25 = &slot(typeof(UnityEngine.Object));
            L_1E6BAAC:
            t1 = Pixelfactor.IP.UI.DockUIHeader.get_Engine(x0);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = t1;
                goto L_1E6BAC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = t1;
            L_1E6BAC8:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1E6BD60;
            t3 = Pixelfactor.IP.UI.DockUIHeader.get_Engine(t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E6BE64;
            }
            if (MEM64(t3 + 0x678) == 0) {
                x0 = MEM64(t3 + 0x678);
                goto L_1E6BE64;
            }
            t4 = Pixelfactor.IP.Engine.WorldBase.get_Permissions(MEM64(t3 + 0x678));
            if (t4 == 0) {
                x0 = t4;
                goto L_1E6BE64;
            }
            if (this.UniverseMapButton == 0) {
                x0 = t4;
                goto L_1E6BE64;
            }
            UnityEngine.UI.Selectable.set_interactable(this.UniverseMapButton, (MEM8(t4 + 0x1F) != 0 ? 1 : 0));
            if (this.SectorMapButton == 0) goto L_1E6BE64;
            UnityEngine.UI.Selectable.set_interactable(this.SectorMapButton, (MEM8(t4 + 0x1F) != 0 ? 1 : 0));
            t5 = Pixelfactor.IP.UI.DockUIHeader.get_Engine(x0);
            if (t5 == 0) {
                x0 = t5;
                goto L_1E6BE64;
            }
            if (MEM64(t5 + 0x678) == 0) {
                x0 = MEM64(t5 + 0x678);
                goto L_1E6BE64;
            }
            t6 = Pixelfactor.IP.Engine.WorldBase.get_Permissions(MEM64(t5 + 0x678));
            if (t6 == 0) {
                x0 = t6;
                goto L_1E6BE64;
            }
            if (this.NewMessagesButton == 0) {
                x0 = t6;
                goto L_1E6BE64;
            }
            UnityEngine.UI.Selectable.set_interactable(this.NewMessagesButton, MEM8(t6 + 0x20));
            t7 = Pixelfactor.IP.UI.DockUIHeader.get_Engine(x0);
            if (t7 == 0) {
                x0 = t7;
                goto L_1E6BE64;
            }
            if (MEM64(t7 + 0x678) == 0) {
                x0 = MEM64(t7 + 0x678);
                goto L_1E6BE64;
            }
            t8 = Pixelfactor.IP.Engine.WorldBase.get_Permissions(MEM64(t7 + 0x678));
            if (t8 == 0) {
                x0 = t8;
                goto L_1E6BE64;
            }
            if (this.PropertyButton == 0) {
                x0 = t8;
                goto L_1E6BE64;
            }
            UnityEngine.UI.Selectable.set_interactable(this.PropertyButton, MEM8(t8 + 0x29));
            t9 = Pixelfactor.IP.UI.DockUIHeader.get_Engine(x0);
            if (t9 == 0) {
                x0 = t9;
                goto L_1E6BE64;
            }
            t10 = Pixelfactor.IP.Engine.EngineASX.AllowUiMessagesNavigation(t9);
            if (this.NewMessagesButton == 0) {
                x0 = t10;
                goto L_1E6BE64;
            }
            UnityEngine.UI.Selectable.set_interactable(this.NewMessagesButton, (t10 & 1));
            t11 = Pixelfactor.IP.UI.DockUIHeader.get_Engine(x0);
            if (t11 == 0) {
                x0 = t11;
                goto L_1E6BE64;
            }
            t12 = Pixelfactor.IP.Engine.EngineASX.get_IsPaused(t11);
            if (this.PausedActivatorImage == 0) {
                x0 = t12;
                goto L_1E6BE64;
            }
            UnityEngine.Behaviour.set_enabled(this.PausedActivatorImage, (t12 & 1));
            t13 = Pixelfactor.IP.UI.DockUIHeader.get_Engine(x0);
            if (t13 == 0) {
                x0 = t13;
                goto L_1E6BE64;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = MEM64(t13 + 0x4B0);
                goto L_1E6BC08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = MEM64(t13 + 0x4B0);
            L_1E6BC08:
            t14 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t14 & 1) == 0) goto L_1E6BD60;
            t15 = Pixelfactor.IP.UI.DockUIHeader.get_Engine(t14);
            if (t15 == 0) {
                x0 = t15;
                goto L_1E6BE64;
            }
            t16 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(t15);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = t16;
                goto L_1E6BC44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = t16;
            L_1E6BC44:
            t17 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t17 & 1) == 0) goto L_1E6BD40;
            t18 = Pixelfactor.IP.UI.DockUIHeader.get_Engine(t17);
            if (t18 == 0) {
                x0 = t18;
                goto L_1E6BE64;
            }
            t19 = Pixelfactor.IP.Engine.EngineASX.get_PlayerRootUnit(t18);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t19;
                x22 = (this + 0x58);
                x23 = this.lastPlayerUnit;
                goto L_1E6BC88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t19;
            x22 = (this + 0x58);
            x23 = this.lastPlayerUnit;
            L_1E6BC88:
            t20 = UnityEngine.Object.op_Inequality(x23, x20);
            if ((t20 & 1) != 0) {
                x0 = t20;
                goto L_1E6BCC4;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x23 = this.lastPlayerRootUnit;
                goto L_1E6BCB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x23 = this.lastPlayerRootUnit;
            L_1E6BCB0:
            t21 = UnityEngine.Object.op_Inequality(x23, x21);
            if ((t21 & 1) == 0) {
                x0 = t21;
                goto L_1E6BD74;
            }
            x0 = t21;
            L_1E6BCC4:
            if (x20 == 0) goto L_1E6BE64;
            L_1E6BCC8:
            if (MEM8(x20 + 0x30) == 0) goto L_1E6BCD8;
            Pixelfactor.IP.UI.DockUIHeader.UpdateTitleLabels(this);
            L_1E6BCD8:
            this.lastKnownUnitName = MEM64(x20 + 0xE8);
            IL2CPP_WRITE_BARRIER((this + 0x40), MEM64(x20 + 0xE8));
            if (x21 == 0) goto L_1E6BE64;
            this.lastKnownRootUnitName = MEM64(x21 + 0xE8);
            IL2CPP_WRITE_BARRIER((this + 0x48), MEM64(x21 + 0xE8));
            Pixelfactor.IP.UI.DockUIHeader.CacheLastKnownShipName(this, x20);
            this.lastPlayerUnit = x20;
            IL2CPP_WRITE_BARRIER(x22, x20);
            t22 = Pixelfactor.IP.UI.DockUIHeader.get_Engine(x0);
            if (t22 == 0) {
                x0 = t22;
                goto L_1E6BE64;
            }
            this.lastPlayerScene = MEM64(t22 + 0x2C8);
            IL2CPP_WRITE_BARRIER((this + 0x50), MEM64(t22 + 0x2C8));
            this.lastPlayerRootUnit = x21;
            IL2CPP_WRITE_BARRIER((this + 0x60), x21);
            L_1E6BD40:
            Pixelfactor.IP.UI.DockUIHeader.UpdateCreditsLabel(this);
            Pixelfactor.IP.UI.DockUIHeader.UpdateLocationLabelVisibility(this); // tail call
            return;
            L_1E6BD60:
            return;
            L_1E6BD74:
            if (x20 == 0) goto L_1E6BE64;
            t23 = System.String.op_Inequality(this.lastKnownUnitName, MEM64(x20 + 0xE8));
            if ((t23 & 1) != 0) goto L_1E6BCC8;
            if (x21 == 0) {
                x0 = t23;
                goto L_1E6BE64;
            }
            t24 = System.String.op_Inequality(this.lastKnownRootUnitName, MEM64(x21 + 0xE8));
            if ((t24 & 1) != 0) goto L_1E6BCC8;
            t25 = Pixelfactor.IP.UI.DockUIHeader.get_Engine(t24);
            if (t25 == 0) {
                x0 = t25;
                goto L_1E6BE64;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x23 = this.lastPlayerScene;
                x24 = MEM64(t25 + 0x2C8);
                goto L_1E6BDC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x23 = this.lastPlayerScene;
            x24 = MEM64(t25 + 0x2C8);
            L_1E6BDC8:
            t26 = UnityEngine.Object.op_Inequality(x23, x24);
            if ((t26 & 1) != 0) goto L_1E6BCC8;
            t27 = UnityEngine.Time.get_realtimeSinceStartup();
            if (t27 > (this.lastTimeRefreshedTitleLabel + ?)) goto L_1E6BCC8;
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_1E6BE08;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1E6BE08:
            t28 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t28 & 1) == 0) goto L_1E6BD40;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x23 = MEM64(x20 + 0x88);
                goto L_1E6BE30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x23 = MEM64(x20 + 0x88);
            L_1E6BE30:
            t29 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t29 & 1) == 0) goto L_1E6BD40;
            if (MEM64(x20 + 0x88) == 0) {
                x0 = t29;
                goto L_1E6BE64;
            }
            t30 = System.String.op_Inequality(MEM64(MEM64(x20 + 0x88) + 0x168), this.lastKnownShipName);
            if ((t30 & 1) != 0) goto L_1E6BCC8;
            goto L_1E6BD40;
            L_1E6BE64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6BE68 Offset: 0x1E6BE68
        private void CacheLastKnownShipName(Unit playerUnit)
        {
            if ((*(0x3B0A446) & 1) != 0) {
                x1 = playerUnit;
                x19 = this;
                x20 = playerUnit;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E6BEA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A446) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E6BEA4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1E6BEB4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1E6BEB4:
            t1 = UnityEngine.Object.op_Inequality(playerUnit, 0);
            if ((t1 & 1) == 0) goto L_1E6BF0C;
            if (playerUnit == 0) {
                x0 = t1;
                goto L_1E6BF28;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(playerUnit + 0x88);
                goto L_1E6BEE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(playerUnit + 0x88);
            L_1E6BEE0:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1E6BF0C;
            if (MEM64(playerUnit + 0x88) == 0) {
                x0 = t2;
                goto L_1E6BF28;
            }
            this.lastKnownShipName = MEM64(MEM64(playerUnit + 0x88) + 0x168);
            goto L_1E6BF18;
            L_1E6BF0C:
            MEM64(x19 + 0x38) = 0;
            L_1E6BF18:
            IL2CPP_WRITE_BARRIER((x19 + 0x38), 0); // tail call
            return;
            L_1E6BF28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6BF90 Offset: 0x1E6BF90
        private void UpdateLocationLabelVisibility()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                x19 = this;
                x20 = 0x3b06000;
                goto L_1E6BFBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x20 = 0x3b06000;
            L_1E6BFBC:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E6C054;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60);
                goto L_1E6C054;
            }
            t1 = Pixelfactor.IP.UI.HudQuickMsg.get_ShownMessageCount(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60));
            if (t1 == 0) {
                x0 = t1;
                x21 = &slot(typeof(Pixelfactor.IP.UI.UIController));
                goto L_1E6BFEC;
            }
            x20 = 0;
            goto L_1E6C02C;
            L_1E6BFEC:
            if (MEM8(x20 + 0x7FC) != 0) goto L_1E6C008;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            MEM8(x20 + 0x7FC) = 1;
            L_1E6C008:
            if (MEM64(MEM64(MEM64(x21) + 0xB8)) == 0) goto L_1E6C054;
            if (MEM64(MEM64(MEM64(MEM64(x21) + 0xB8)) + 0x60) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(x21) + 0xB8)) + 0x60);
                goto L_1E6C054;
            }
            t2 = Pixelfactor.IP.UI.HudQuickMsg.get_QueuedMessageCount(MEM64(MEM64(MEM64(MEM64(x21) + 0xB8)) + 0x60));
            x20 = (t2 == 0 ? 1 : 0);
            L_1E6C02C:
            if (this.LocationText == 0) {
                x0 = this.LocationText;
                goto L_1E6C054;
            }
            t3 = UnityEngine.Component.get_gameObject(this.LocationText);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E6C054;
            }
            UnityEngine.GameObject.SetActive(t3, x20); // tail call
            return;
            L_1E6C054:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6C0E8 Offset: 0x1E6C0E8
        private void OnEnable()
        {
            Pixelfactor.IP.UI.DockUIHeader.StorePlayerCreditsValue(this); // tail call
            return;
        }

        // RVA: 0x1E6BF2C Offset: 0x1E6BF2C
        private void UpdateCreditsLabel()
        {
            t1 = Pixelfactor.IP.UI.DockUIHeader.get_Engine(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E6BF8C;
            }
            if (MEM64(t1 + 0x3D8) == 0) {
                x0 = t1;
                goto L_1E6BF8C;
            }
            if (this.oldPlayerCredits != MEM32(MEM64(t1 + 0x3D8) + 0x1C)) {
                x0 = t1;
                x19 = this;
                goto L_1E6BF64;
            }
            return;
            L_1E6BF64:
            t2 = Pixelfactor.IP.UI.DockUIHeader.get_Engine(x0);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E6BF8C;
            }
            if (MEM64(t2 + 0x3D8) == 0) {
                x0 = t2;
                goto L_1E6BF8C;
            }
            this.oldPlayerCredits = MEM32(MEM64(t2 + 0x3D8) + 0x1C);
            Pixelfactor.IP.UI.DockUIHeader.RefreshCreditsLabel(this); // tail call
            return;
            L_1E6BF8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6C0EC Offset: 0x1E6C0EC
        private void StopCreditsAnimation(int playerCredits)
        {
            this.oldPlayerCredits = playerCredits;
            Pixelfactor.IP.UI.DockUIHeader.RefreshCreditsLabel(this); // tail call
            return;
        }

        // RVA: 0x1E6C0F4 Offset: 0x1E6C0F4
        private static string GetUnitName(Unit unit, bool shortName = True)
        {
            if ((*(0x3B0A447) & 1) != 0) {
                x1 = shortName;
                x19 = unit;
                x20 = shortName;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_1E6C148;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(" ({0})" /* string literal */);
            *(0x3B0A447) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1E6C148:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1E6C158;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1E6C158:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(unit, (shortName & 1));
            if (unit == 0) {
                x0 = t1;
                goto L_1E6C220;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = MEM64(unit + 0xA8);
                goto L_1E6C18C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = MEM64(unit + 0xA8);
            L_1E6C18C:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1E6C20C;
            if (MEM64(unit + 0xA8) == 0) {
                x0 = MEM64(unit + 0xA8);
                goto L_1E6C220;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(MEM64(unit + 0xA8));
            if ((t3 & 1) != 0) goto L_1E6C20C;
            if (MEM64(unit + 0xA8) == 0) {
                x0 = MEM64(unit + 0xA8);
                goto L_1E6C220;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.GetShortNameElseLong(MEM64(unit + 0xA8));
            t5 = System.String.op_Inequality(t4, MEM64(unit + 0xE8));
            if ((t5 & 1) == 0) goto L_1E6C20C;
            t6 = System.String.Format(" ({0})" /* string literal */, t4);
            return System.String.Concat(x20, t6); // tail call
            L_1E6C20C:
            return x20;
            L_1E6C220:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6B194 Offset: 0x1E6B194
        private string GetLocationText()
        {
            if ((*(0x3B0A448) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.UI.DockUIHeader));
                goto L_1E6B1D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.DockUIHeader));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A448) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.DockUIHeader));
            L_1E6B1D0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1E6B1E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1E6B1E4:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_1E6B294;
            }
            System.Text.StringBuilder.set_Length(MEM64(MEM64(x0 + 0xB8)), 0);
            t1 = Pixelfactor.IP.UI.DockUIHeader.get_DockUI(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E6B294;
            }
            t2 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(t1);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t2;
                goto L_1E6B228;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t2;
            L_1E6B228:
            t3 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t3 & 1) == 0) goto L_1E6B284;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1E6B250;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1E6B250:
            Pixelfactor.IP.UI.DockUIHeader.GetLocationTextNonAlloc(x19, MEM64(MEM64(x0 + 0xB8)));
            if (MEM64(MEM64(MEM64(x20) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(MEM64(x20) + 0xB8));
                goto L_1E6B294;
            }
            goto MEM64(MEM64(MEM64(MEM64(MEM64(x20) + 0xB8))) + 0x168); // indirect jump / switch
            L_1E6B284:
            return 0;
            L_1E6B294:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6C224 Offset: 0x1E6C224
        public static void GetLocationTextNonAlloc(Unit currentUnit, StringBuilder stringBuilder)
        {
            if ((*(0x3B0A449) & 1) != 0) {
                x1 = stringBuilder;
                x19 = stringBuilder;
                x20 = currentUnit;
                x21 = &slot(typeof(Pixelfactor.IP.UI.DockUIHeader));
                goto L_1E6C284;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.DockUIHeader));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(", " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(", docked in " /* string literal */);
            *(0x3B0A449) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.DockUIHeader));
            L_1E6C284:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1E6C294;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1E6C294:
            t1 = Pixelfactor.IP.UI.DockUIHeader.GetUnitName(currentUnit, 1);
            if (stringBuilder == 0) {
                x0 = t1;
                goto L_1E6C378;
            }
            t2 = System.Text.StringBuilder.Append(stringBuilder, t1);
            if (currentUnit == 0) {
                x0 = t2;
                goto L_1E6C378;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_IsDocked(currentUnit);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1E6C33C;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_1E6C2E0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1E6C2E0:
            t4 = Pixelfactor.IP.Engine.UnitExtensions.GetDockUnit(currentUnit);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = t4;
                x22 = &slot(", docked in " /* string literal */);
                goto L_1E6C30C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = t4;
            x22 = &slot(", docked in " /* string literal */);
            L_1E6C30C:
            t5 = Pixelfactor.IP.UI.DockUIHeader.GetUnitName(x21, 1);
            t6 = System.String.Concat(MEM64(x22), t5);
            t7 = System.Text.StringBuilder.Append(stringBuilder, t6);
            x0 = t7;
            L_1E6C33C:
            if (MEM64(currentUnit + 0x20) == 0) goto L_1E6C378;
            t8 = System.String.Concat(", " /* string literal */, MEM64(MEM64(currentUnit + 0x20) + 0xB0));
            return System.Text.StringBuilder.Append(stringBuilder, t8); // tail call
            L_1E6C378:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6C37C Offset: 0x1E6C37C
        public void .ctor()
        {
            this.lastTimeRefreshedTitleLabel = -0x3d380000;
            this.oldPlayerCredits = -1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x1E6C394 Offset: 0x1E6C394
        private static void .cctor()
        {
            if ((*(0x3B0A44A) & 1) != 0) {
                x20 = &slot(typeof(System.Text.StringBuilder));
                goto L_1E6C3D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.DockUIHeader));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Text.StringBuilder));
            *(0x3B0A44A) = 1;
            x20 = &slot(typeof(System.Text.StringBuilder));
            L_1E6C3D0:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1E6C414;
            System.Text.StringBuilder.ctor(x0);
            MEM64(MEM64(typeof(Pixelfactor.IP.UI.DockUIHeader) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.UI.DockUIHeader) + 0xB8), x0); // tail call
            return;
            L_1E6C414:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
