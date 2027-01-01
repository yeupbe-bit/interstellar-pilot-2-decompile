// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Hud
// TypeDefIndex: 701
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Hud
{
    public class HudScreen : EngineScreen
    {
        // ---- Fields ----
        public TextMeshProUGUI pausedText; // 0xB8
        public GameObject TouchTargetButton; // 0xC0
        public HudComponentManager ComponentManager; // 0xC8
        public RectTransform Padder; // 0xD0
        public HudViewOptions ViewOptions; // 0xD8
        public Button TargetContextMenuButton; // 0xE0
        public MissileLockButtonsController MissileLockButtonsController; // 0xE8
        public HudShieldAndHullUI WorldSpaceConditionController; // 0xF0
        public HudShieldAndHullUI ScreenSpaceConditionController; // 0xF8
        public QuickTractorController QuickTractorController; // 0x100
        public ShipComponentsController ShipComponentsController; // 0x108
        public HudTargetController HudTargetController; // 0x110
        public HUDScannerDisplayListController HUDScannerDisplayListController; // 0x118
        public TargetInScreenSelector TargetInScreenSelector; // 0x120
        public HudAutoScanner AutoScanner; // 0x128
        public TargetInViewSelector TargetInViewSelector; // 0x130
        public HUDScannerDisplayList ScannerDisplayList; // 0x138
        private const float timeBetweenCanDockCheck = 1;
        private static HudScreen instance; // 0x0
        internal static List<HudScannerUnit> nextUnitCache; // 0x8
        public bool AllowDeselectTargetWithMouse; // 0x140
        public bool AllowPlayerSteering; // 0x141
        public bool AllowPlayerTargetting; // 0x142
        public bool AllowPlayerThrottle; // 0x143
        private bool autoTurnAngularArrived; // 0x144
        public float CheckCanDockFrequency; // 0x148
        public Button ClaimShipButton; // 0x150
        public Button CommsButton; // 0x158
        public GameObject CommsButtonRoot; // 0x160
        public float CommsMaxResponseTime; // 0x168
        public float CommsMinResponseTime; // 0x16C
        public float controlPanelButtonSize; // 0x170
        private int controlPanelButtonSpacing; // 0x174
        private Unit currentTarget; // 0x178
        private float DesiredAngleY; // 0x180
        private float desiredBearing; // 0x184
        public Button DockButton; // 0x188
        public GameObject DockButtonRoot; // 0x190
        public Button EnterShipButton; // 0x198
        public Button GameSpeedButton; // 0x1A0
        public AudioSource HostileTargetsAudioSource; // 0x1A8
        public InGameMenuControllerUI InGameMenuController; // 0x1B0
        public float InGameMenuTimeout; // 0x1B8
        private float lastDistToTarget; // 0x1BC
        private float lastPlayedHostileTargetsBeep; // 0x1C0
        private Faction lastPlayerHostileTargetsBeepOpposingFaction; // 0x1C8
        public float lastRequestDockTime; // 0x1D0
        private Unit lastRequestedDock; // 0x1D8
        private Faction lastTargettedByFaction; // 0x1E0
        private float lastTargettedByTime; // 0x1E8
        private HudCameraMode cameraMode; // 0x1EC
        public Button MatchTargetSpeedButton; // 0x1F0
        public GameObject MissileLockGameObject; // 0x1F8
        private float newDesiredTurn; // 0x200
        private float nextCanDockCheck; // 0x204
        private Unit oldPlayerUnit; // 0x208
        public GameObject PlayerCapacitorRoot; // 0x210
        public HudShieldAndHullUI PlayerConditionController; // 0x218
        private TractorTurretComponent playerTractorTurret; // 0x220
        private bool playerUnitHasChanged; // 0x228
        public Button SectorMapButton; // 0x230
        public GameObject ShipTurnSpriteL; // 0x238
        public GameObject ShipTurnSpriteR; // 0x240
        public bool ShowTargetSprites; // 0x248
        public TextMeshProUGUI SpdLabel; // 0x250
        public SpeechModel SpeechModel; // 0x258
        public UnitConditionControllerUI TargetConditionController; // 0x260
        public Button TargetInfoButton; // 0x268
        public UnitInfoUI TargetInfoUI; // 0x270
        public Button TargetMenuButton; // 0x278
        public Button TargetMissileLockButton; // 0x280
        public Button TargetOrdersButton; // 0x288
        public GameObject TargetRoot; // 0x290
        public GameObject ThrottleRoot; // 0x298
        public Slider ThrottleSlider; // 0x2A0
        public float ThrottleButtonSensitivity; // 0x2A8
        public ThrottleProgressBarUI ThrottleControllerUI; // 0x2B0
        public float TimeBetweenHostileTargettedMsg; // 0x2B8
        public float TotalTurnInput; // 0x2BC
        public GameObject TractorLootButtonRoot; // 0x2C0
        public float TurnButtonSensitivity; // 0x2C8
        public GameObject TurnButtonsFlashRoot; // 0x2D0
        public GameObject TurnButtonsRoot; // 0x2D8
        public Vector3 TurnSpritePositionOffset; // 0x2E0
        public GameObject TurnSpriteRoot; // 0x2F0
        public float TurnSpriteShieldRingMultiplier; // 0x2F8
        public float TurnSpriteThreshold; // 0x2FC
        public List<TurretGridUI> TurretGrids; // 0x300
        public UnitCompass UnitCompass; // 0x308
        public float UnitTurnRestoreSpd; // 0x310
        public Button UniverseMapButton; // 0x318
        private HudScreen.PlayerTargetChangedHandler CurrentTargetChanged; // 0x320
        private static StringBuilder spdLabelStringBuilder; // 0x10
        private float lastSpeedLabelUpdate; // 0x328

        // ---- Methods ----

        // RVA: 0x21F27B8 Offset: 0x21F27B8
        public void TryScanTarget()
        {
            if ((*(0x3B0C5E1) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21F27EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C5E1) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21F27EC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.currentTarget;
                goto L_21F2800;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.currentTarget;
            L_21F2800:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) != 0) goto L_21F28A8;
            t2 = Pixelfactor.IP.Engine.TargetScanning.TargetScanUtils.CanPlayerScan(this.currentTarget);
            if ((t2 & 1) == 0) goto L_21F28A8;
            t3 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            t4 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this);
            if (t3 == 0) {
                x0 = t4;
                goto L_21F28B4;
            }
            Pixelfactor.IP.Engine.EngineASX.OnUnitScanned(t3, this.currentTarget, t4);
            if (*(0x3B067FC) != 0) goto L_21F2878;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21F2878:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21F28B4;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowShipScanScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), this.currentTarget); // tail call
            return;
            L_21F28A8:
            return;
            L_21F28B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F2958 Offset: 0x21F2958
        public HudCameraMode get_CameraMode()
        {
            return this.cameraMode;
        }

        // RVA: 0x21F2960 Offset: 0x21F2960
        public void set_CameraMode(HudCameraMode value)
        {
            if (this.cameraMode == value) goto L_21F2970;
            this.cameraMode = value;
            L_21F2970:
            return;
        }

        // RVA: 0x21F2974 Offset: 0x21F2974
        public GameObject get_PlayerHullRoot()
        {
            if (this.PlayerConditionController == 0) {
                x0 = this;
                goto L_21F2994;
            }
            if (MEM64(this.PlayerConditionController + 0xA8) == 0) {
                x0 = MEM64(this.PlayerConditionController + 0xA8);
                goto L_21F2994;
            }
            return UnityEngine.Component.get_gameObject(MEM64(this.PlayerConditionController + 0xA8)); // tail call
            L_21F2994:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F2998 Offset: 0x21F2998
        public GameObject get_PlayerShieldsRoot()
        {
            if (this.PlayerConditionController == 0) {
                x0 = this;
                goto L_21F29B8;
            }
            if (MEM64(this.PlayerConditionController + 0xA0) == 0) {
                x0 = MEM64(this.PlayerConditionController + 0xA0);
                goto L_21F29B8;
            }
            return UnityEngine.Component.get_gameObject(MEM64(this.PlayerConditionController + 0xA0)); // tail call
            L_21F29B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F29BC Offset: 0x21F29BC
        public void add_CurrentTargetChanged(HudScreen.PlayerTargetChangedHandler value)
        {
            if ((*(0x3B0C5E2) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_21F29F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen.PlayerTargetChangedHandler));
            *(0x3B0C5E2) = 1;
            L_21F29F0:
            x20 = (this + 0x320);
            x21 = this.CurrentTargetChanged;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen.PlayerTargetChangedHandler));
            L_21F2A00:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_21F2A28;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_21F2A54;
            }
            x8 = t1;
            L_21F2A28:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_21F2A00;
            }
            return;
            L_21F2A54:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x21F2A5C Offset: 0x21F2A5C
        public void remove_CurrentTargetChanged(HudScreen.PlayerTargetChangedHandler value)
        {
            if ((*(0x3B0C5E3) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_21F2A90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen.PlayerTargetChangedHandler));
            *(0x3B0C5E3) = 1;
            L_21F2A90:
            x20 = (this + 0x320);
            x21 = this.CurrentTargetChanged;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen.PlayerTargetChangedHandler));
            L_21F2AA0:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_21F2AC8;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_21F2AF4;
            }
            x8 = t1;
            L_21F2AC8:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_21F2AA0;
            }
            return;
            L_21F2AF4:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x21F2AFC Offset: 0x21F2AFC
        public bool get_AutoTurnEnabled()
        {
            if ((*(0x3B0C5E4) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21F2B2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0C5E4) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21F2B2C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_21F2B3C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_21F2B3C:
            if (*(0x3B07B16) != 0) goto L_21F2B5C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_21F2B5C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21F2B70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21F2B70:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21F2BA0;
            if (MEM8(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x28) == 0) {
                x8 = MEM8(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x28);
                goto L_21F2B90;
            }
            t1 = Pixelfactor.IP.UI.UI.get_IsMobileDevice();
            x0 = t1;
            x8 = (t1 ^ 1);
            L_21F2B90:
            return (x8 & 1);
            L_21F2BA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F2BA4 Offset: 0x21F2BA4
        public Faction get_CurrentTargetFaction()
        {
            if ((*(0x3B0C5E5) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21F2BD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C5E5) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21F2BD8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.currentTarget;
                goto L_21F2BEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.currentTarget;
            L_21F2BEC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_21F2C14;
            }
            if (this.currentTarget == 0) {
                x0 = 0;
                goto L_21F2C20;
            }
            x0 = MEM64(this.currentTarget + 0xA8);
            L_21F2C14:
            return x0;
            L_21F2C20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F2C24 Offset: 0x21F2C24
        public Unit get_CurrentTarget()
        {
            return this.currentTarget;
        }

        // RVA: 0x21F2C2C Offset: 0x21F2C2C
        public void set_CurrentTarget(Unit value)
        {
            if ((*(0x3B0C5E6) & 1) != 0) {
                x1 = value;
                x19 = this;
                x22 = value;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_21F2C84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Hud.HudScreen.playerTarget_Killed()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Unit.KilledHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C5E6) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_21F2C84:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.currentTarget;
                goto L_21F2C98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.currentTarget;
            L_21F2C98:
            t1 = UnityEngine.Object.op_Inequality(x20, value);
            if ((t1 & 1) == 0) goto L_21F2F7C;
            t2 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t2;
                goto L_21F2CD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t2;
            L_21F2CD0:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_21F2F7C;
            MEM64((this + 0x178)) = value;
            IL2CPP_WRITE_BARRIER((this + 0x178), value);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64((this + 0x178));
                x21 = (this + 0x178);
                goto L_21F2D0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64((this + 0x178));
            x21 = (this + 0x178);
            L_21F2D0C:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x24 = &slot(methodof(Pixelfactor.IP.UI.Screens.Hud.HudScreen.playerTarget_Killed()));
                x25 = &slot(typeof(Pixelfactor.IP.Engine.Unit.KilledHandler));
                goto L_21F2D64;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Unit.KilledHandler));
            if (x0 == 0) goto L_21F2F90;
            Pixelfactor.IP.Engine.Unit.KilledHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Hud.HudScreen.playerTarget_Killed()));
            if (x20 == 0) goto L_21F2F90;
            Pixelfactor.IP.Engine.Unit.remove_Killed(x20, x0);
            x24 = &slot(methodof(Pixelfactor.IP.UI.Screens.Hud.HudScreen.playerTarget_Killed()));
            x25 = &slot(typeof(Pixelfactor.IP.Engine.Unit.KilledHandler));
            L_21F2D64:
            t5 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = t5;
                goto L_21F2D84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = t5;
            L_21F2D84:
            t6 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t6 & 1) == 0) goto L_21F2DDC;
            t7 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this);
            if (t7 == 0) {
                x0 = t7;
                goto L_21F2F90;
            }
            if (MEM64(t7 + 0x88) == 0) {
                x0 = t7;
                goto L_21F2F90;
            }
            if (MEM64(MEM64(t7 + 0x88) + 0x1A0) == 0) goto L_21F2DDC;
            t8 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this);
            if (t8 == 0) {
                x0 = t8;
                goto L_21F2F90;
            }
            if (MEM64(t8 + 0x88) == 0) {
                x0 = t8;
                goto L_21F2F90;
            }
            if (MEM64(MEM64(t8 + 0x88) + 0x1A0) == 0) {
                x0 = MEM64(MEM64(t8 + 0x88) + 0x1A0);
                goto L_21F2F90;
            }
            MEM64(MEM64(MEM64(t8 + 0x88) + 0x1A0) + 0x20) = MEM64(x21);
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(t8 + 0x88) + 0x1A0) + 0x20), MEM64(x21));
            L_21F2DDC:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = this.TargetConditionController;
                goto L_21F2DF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = this.TargetConditionController;
            L_21F2DF0:
            t9 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t9 & 1) == 0) goto L_21F2E38;
            if (this.TargetConditionController == 0) {
                x0 = this.TargetConditionController;
                goto L_21F2F90;
            }
            Pixelfactor.IP.UnitConditionControllerUI.set_LocalUnit(this.TargetConditionController, this.currentTarget);
            t10 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this);
            if (this.TargetConditionController == 0) {
                x0 = t10;
                goto L_21F2F90;
            }
            Pixelfactor.IP.UnitConditionControllerUI.set_TargetUnit(this.TargetConditionController, t10);
            L_21F2E38:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = this.PlayerConditionController;
                goto L_21F2E4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = this.PlayerConditionController;
            L_21F2E4C:
            t11 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t11 & 1) == 0) goto L_21F2E74;
            if (this.PlayerConditionController == 0) {
                x0 = this.PlayerConditionController;
                goto L_21F2F90;
            }
            Pixelfactor.IP.UnitConditionControllerUI.set_TargetUnit(this.PlayerConditionController, MEM64(x21));
            L_21F2E74:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = this.TargetInfoUI;
                goto L_21F2E88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = this.TargetInfoUI;
            L_21F2E88:
            t12 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t12 & 1) == 0) goto L_21F2ED0;
            t13 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this);
            if (this.TargetInfoUI == 0) {
                x0 = t13;
                goto L_21F2F90;
            }
            MEM64(this.TargetInfoUI + 0x70) = t13;
            IL2CPP_WRITE_BARRIER((this.TargetInfoUI + 0x70), t13);
            if (this.TargetInfoUI == 0) {
                x0 = this.TargetInfoUI;
                goto L_21F2F90;
            }
            Pixelfactor.IP.UI.UnitInfoUI.set_ForeignUnit(this.TargetInfoUI, MEM64(x21));
            L_21F2ED0:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(x21);
                goto L_21F2EE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(x21);
            L_21F2EE4:
            t14 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t14 & 1) == 0) goto L_21F2F44;
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_21F2F90;
            Pixelfactor.IP.Engine.Unit.KilledHandler.ctor(x0, this, MEM64(x24));
            if (MEM64(x21) == 0) goto L_21F2F90;
            Pixelfactor.IP.Engine.Unit.add_Killed(MEM64(x21), x0);
            t15 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this);
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.CacheDistanceToCurrentTarget(this, t15);
            L_21F2F44:
            if (this.CurrentTargetChanged == 0) goto L_21F2F64;
            t16 = INDIRECT_CALL(MEM64(this.CurrentTargetChanged + 0x18))(MEM64(this.CurrentTargetChanged + 0x40), this, x20, MEM64(this.CurrentTargetChanged + 0x28), x4, x5, x6, x7);
            L_21F2F64:
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.UpdateTargetMenuButtonEnabled(this); // tail call
            return;
            L_21F2F7C:
            return;
            L_21F2F90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F30F4 Offset: 0x21F30F4
        public Faction get_PlayerFaction()
        {
            if ((*(0x3B0C5E7) & 1) != 0) {
                x19 = this;
                goto L_21F3120;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C5E7) = 1;
            L_21F3120:
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_21F319C;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(t1 + 0x4B0);
                goto L_21F3150;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(t1 + 0x4B0);
            L_21F3150:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21F318C;
            t3 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_21F319C;
            }
            if (MEM64(t3 + 0x4B0) == 0) {
                x0 = MEM64(t3 + 0x4B0);
                goto L_21F319C;
            }
            return Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(t3 + 0x4B0)); // tail call
            L_21F318C:
            return 0;
            L_21F319C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F31A0 Offset: 0x21F31A0
        public int get_ControlPanelButtonSpacing()
        {
            return this.controlPanelButtonSpacing;
        }

        // RVA: 0x21F31A8 Offset: 0x21F31A8
        public void set_ControlPanelButtonSpacing(int value)
        {
            this.controlPanelButtonSpacing = value;
            return;
        }

        // RVA: 0x21F28B8 Offset: 0x21F28B8
        public Unit get_PlayerUnit()
        {
            if ((*(0x3B0C5E8) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21F28EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C5E8) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21F28EC:
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t1;
                goto L_21F2910;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t1;
            L_21F2910:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21F2944;
            t3 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_21F2954;
            }
            return Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(t3); // tail call
            L_21F2944:
            return 0;
            L_21F2954:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F31B0 Offset: 0x21F31B0
        public float get_LastDistToTarget()
        {
            return this;
        }

        // RVA: 0x21F31B8 Offset: 0x21F31B8
        public float get_LastTargettedByTime()
        {
            return this;
        }

        // RVA: 0x21F31C0 Offset: 0x21F31C0
        public Faction get_LastTargettedByFaction()
        {
            return this.lastTargettedByFaction;
        }

        // RVA: 0x21F31C8 Offset: 0x21F31C8
        public bool get_AutoTurnAngularArrived()
        {
            return this.autoTurnAngularArrived;
        }

        // RVA: 0x21F31D0 Offset: 0x21F31D0
        private void set_AutoTurnAngularArrived(bool value)
        {
            if (this.autoTurnAngularArrived == (value & 1)) goto L_21F31E4;
            this.autoTurnAngularArrived = (value & 1);
            L_21F31E4:
            return;
        }

        // RVA: 0x21F31E8 Offset: 0x21F31E8
        public bool get_CurrentTargetIsPlayerCustomPathTarget()
        {
            if ((*(0x3B0C5E9) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21F3228;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C5E9) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21F3228:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.currentTarget;
                goto L_21F323C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.currentTarget;
            L_21F323C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21F3280;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x19 = this.currentTarget;
                goto L_21F326C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x19 = this.currentTarget;
            L_21F326C:
            return Pixelfactor.IP.Engine.UnitExtensions.IsPlayerCustomPathTarget(x19); // tail call
            L_21F3280:
            return 0;
        }

        // RVA: 0x21F3290 Offset: 0x21F3290
        public bool get_CurrentTargetIsPlayerMissionPathTarget()
        {
            if ((*(0x3B0C5EA) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21F32D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C5EA) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21F32D0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.currentTarget;
                goto L_21F32E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.currentTarget;
            L_21F32E4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21F3328;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x19 = this.currentTarget;
                goto L_21F3314;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x19 = this.currentTarget;
            L_21F3314:
            return Pixelfactor.IP.Engine.UnitExtensions.IsPlayerMissionPathTarget(x19); // tail call
            L_21F3328:
            return 0;
        }

        // RVA: 0x21F3338 Offset: 0x21F3338
        public static bool CanShowOrdersForUnit(Unit unit)
        {
            if ((*(0x3B0C5EB) & 1) != 0) {
                x19 = unit;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21F336C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C5EB) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21F336C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_21F337C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_21F337C:
            t1 = UnityEngine.Object.op_Equality(unit, 0);
            if ((t1 & 1) != 0) goto L_21F33C8;
            if (unit == 0) {
                x0 = t1;
                goto L_21F33F0;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t2 != 1) goto L_21F33C8;
            t3 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(unit);
            if ((t3 & 1) == 0) goto L_21F33C8;
            t4 = Pixelfactor.IP.Engine.Unit.get_IsUnderConstructionOrDismantling(unit);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_21F33D8;
            }
            L_21F33C8:
            x0 = 0;
            L_21F33CC:
            return x0;
            L_21F33D8:
            if (MEM64(unit + 0xE0) == 0) goto L_21F33F0;
            x0 = (MEM32(MEM64(unit + 0xE0) + 0xA0) == 0 ? 1 : 0);
            goto L_21F33CC;
            L_21F33F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F33F4 Offset: 0x21F33F4
        public static bool IsViewportPositionInScreen(ref Vector3 screenPos)
        {
            if (MEM32(screenPos) < 0) {
                x0 = 0;
                goto L_21F3438;
            }
            if (MEM32(screenPos) >= 0) {
                x0 = 0;
                goto L_21F3438;
            }
            if (MEM32(screenPos + 0x4) < 0) {
                x0 = 0;
                goto L_21F3438;
            }
            if (MEM32(screenPos + 0x4) >= 0) {
                x0 = 0;
                goto L_21F3438;
            }
            x0 = (MEM32(screenPos + 0x8) > 0 ? 1 : 0);
            L_21F3438:
            return x0;
        }

        // RVA: 0x21F343C Offset: 0x21F343C
        public static HudScreen get_Instance()
        {
            if ((*(0x3B0C5EC) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen));
                goto L_21F346C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen));
            *(0x3B0C5EC) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen));
            L_21F346C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21F3480;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21F3480:
            return MEM64(MEM64(x0 + 0xB8));
        }

        // RVA: 0x21F3494 Offset: 0x21F3494
        public void TryDockAtTarget()
        {
            if ((*(0x3B0C5ED) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21F34C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C5ED) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21F34C8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.currentTarget;
                goto L_21F34DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.currentTarget;
            L_21F34DC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21F3560;
            t2 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t2;
                goto L_21F3510;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t2;
            L_21F3510:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_21F3560;
            t4 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this);
            t5 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.CanRequestDockAtUnit(this, t4, this.currentTarget);
            if ((t5 & 1) == 0) goto L_21F3560;
            t6 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this);
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.RequestDockAtTarget(this, t6, this.currentTarget); // tail call
            return;
            L_21F3560:
            return;
        }

        // RVA: 0x21F356C Offset: 0x21F356C
        public bool CanRequestDockAtUnit(Unit playerUnit, Unit targetUnit)
        {
            if ((*(0x3B0C5EE) & 1) != 0) {
                x1 = playerUnit;
                x19 = targetUnit;
                x2 = targetUnit;
                x20 = playerUnit;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_21F35B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C5EE) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_21F35B8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21F35D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = &slot(typeof(UnityEngine.Object));
            L_21F35D0:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetHangar(targetUnit);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = t1;
                goto L_21F35F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = t1;
            L_21F35F4:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_21F3650;
            if (playerUnit == 0) {
                x0 = t2;
                goto L_21F3664;
            }
            if (x22 == 0) {
                x0 = t2;
                goto L_21F3664;
            }
            t3 = Pixelfactor.IP.Engine.UnitHangar.CanUnitFitInHangarIgnoreOccupancy(x22, MEM64(playerUnit + 0x88));
            if ((t3 & 1) == 0) goto L_21F3650;
            t4 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.AllowDockAtTarget(t3, playerUnit, targetUnit);
            if ((t4 & 1) == 0) goto L_21F3650;
            return Pixelfactor.IP.UI.Screens.Hud.HudScreen.IsInDockableRangeOf(this, playerUnit, targetUnit); // tail call
            L_21F3650:
            return 0;
            L_21F3664:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F3C54 Offset: 0x21F3C54
        public void ActivateCommsWithTarget()
        {
            if ((*(0x3B0C5EF) & 1) != 0) {
                x19 = this;
                goto L_21F3C90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.CommsHelper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C5EF) = 1;
            L_21F3C90:
            local_8 = 0;
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.ShouldShowCommsButton(this, (sp + 8));
            if ((t1 & 1) == 0) goto L_21F3D38;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21F3CC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21F3CC0:
            if (*(0x3B067FB) != 0) goto L_21F3CE0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21F3CE0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21F3CF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21F3CF4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21F3D48;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(Pixelfactor.IP.Engine.Comms.CommsHelper) + 0xE0) != 0) {
                x20 = t2;
                goto L_21F3D28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Comms.CommsHelper));
            x20 = t2;
            L_21F3D28:
            Pixelfactor.IP.Engine.Comms.CommsHelper.OpenCommsWithHandler(this, x20);
            L_21F3D38:
            return;
            L_21F3D48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F3E18 Offset: 0x21F3E18
        public void TargetSelectRightButton()
        {
            if ((*(0x3B0C5F0) & 1) != 0) {
                x19 = this;
                goto L_21F3E44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0C5F0) = 1;
            L_21F3E44:
            if (this.AllowPlayerTargetting == 0) goto L_21F3EC8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21F3E64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21F3E64:
            if (*(0x3B07B16) != 0) goto L_21F3E84;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_21F3E84:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21F3E98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21F3E98:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_21F3ED4;
            }
            t1 = Pixelfactor.IP.Engine.GameController.get_RightClickTargetting(MEM64(MEM64(x0 + 0xB8) + 0x8));
            if ((t1 & 1) == 0) goto L_21F3EC8;
            UnityEngine.Input.get_mousePosition();
            return Pixelfactor.IP.UI.Screens.Hud.HudScreen.SetCurrentTargetToTargetAtMouse(this, x1); // tail call
            L_21F3EC8:
            return;
            L_21F3ED4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F4008 Offset: 0x21F4008
        public void TargetSelectLeftButton(Vector2 touchPosition)
        {
            if ((*(0x3B0C5F1) & 1) != 0) {
                f8 = f1;
                f9 = f0;
                x0 = this;
                x1 = touchPosition;
                x19 = this;
                goto L_21F4040;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0C5F1) = 1;
            f8 = f1;
            f9 = f0;
            L_21F4040:
            if (this.AllowPlayerTargetting == 0) goto L_21F40AC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21F4060;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21F4060:
            if (*(0x3B07B16) != 0) goto L_21F4080;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_21F4080:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21F4094;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21F4094:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_21F410C;
            }
            t1 = Pixelfactor.IP.Engine.GameController.get_RightClickTargetting(MEM64(MEM64(x0 + 0xB8) + 0x8));
            if ((t1 & 1) == 0) goto L_21F40EC;
            x0 = t1;
            L_21F40AC:
            t2 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_AutoTurnEnabled(x0);
            if ((t2 & 1) == 0) goto L_21F40DC;
            if (this.AllowPlayerSteering == 0) goto L_21F40DC;
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.SetDesiredBearingAtMouse(this, x1); // tail call
            return;
            L_21F40DC:
            return;
            L_21F40EC:
            return Pixelfactor.IP.UI.Screens.Hud.HudScreen.SetCurrentTargetToTargetAtMouse(this, x1); // tail call
            L_21F410C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F4298 Offset: 0x21F4298
        public void RefreshTurnButtonVisibility()
        {
            if ((*(0x3B0C5F2) & 1) != 0) {
                x20 = this;
                goto L_21F42D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C5F2) = 1;
            L_21F42D4:
            if (this.TurnButtonsRoot == 0) {
                x0 = this.TurnButtonsRoot;
                goto L_21F43D0;
            }
            t1 = UnityEngine.GameObject.get_gameObject(this.TurnButtonsRoot);
            t2 = Pixelfactor.IP.UI.UI.get_TouchInputEnabled();
            if ((t2 & 1) == 0) {
                x0 = t2;
                x19 = t1;
                goto L_21F43AC;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = t1;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21F430C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = t1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21F430C:
            if (*(0x3B07B16) != 0) goto L_21F432C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_21F432C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21F4340;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21F4340:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21F43D0;
            if (MEM8(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x400) != 0) goto L_21F43AC;
            t3 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_21F43D0;
            }
            t4 = Pixelfactor.IP.Engine.Unit.get_IsMobile(t3);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_21F43AC;
            }
            t5 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this);
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x20 = t5;
                goto L_21F4394;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x20 = t5;
            L_21F4394:
            t6 = Pixelfactor.IP.UI.Screens.OrdersHelper.IsPilottedByNpc(x20);
            if (x19 != 0) {
                x8 = (t6 ^ 1);
                goto L_21F43B4;
            }
            x0 = t6;
            goto L_21F43D0;
            L_21F43AC:
            if (x19 == 0) goto L_21F43D0;
            x8 = 0;
            L_21F43B4:
            UnityEngine.GameObject.SetActive(x19, (x8 & 1)); // tail call
            return;
            L_21F43D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F43D4 Offset: 0x21F43D4
        public bool CanUseThrottle()
        {
            if ((*(0x3B0C5F3) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21F4414;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C5F3) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21F4414:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21F4424;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21F4424:
            if (*(0x3B067FB) != 0) goto L_21F4444;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21F4444:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21F4458;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21F4458:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21F44C8;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_IsPlayerPilotAndHudCurrentPanel(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_21F44B4;
            }
            if (this.AllowPlayerThrottle == 0) {
                x0 = t1;
                x8 = this.AllowPlayerThrottle;
                goto L_21F44B8;
            }
            t2 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this);
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x19 = t2;
                goto L_21F44A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x19 = t2;
            L_21F44A0:
            t3 = Pixelfactor.IP.UI.Screens.OrdersHelper.IsPilottedByNpc(x19);
            x0 = t3;
            x8 = (t3 ^ 1);
            goto L_21F44B8;
            L_21F44B4:
            x8 = 0;
            L_21F44B8:
            return (x8 & 1);
            L_21F44C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F44CC Offset: 0x21F44CC
        public bool CanUseWeapons()
        {
            if ((*(0x3B0C5F4) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21F4500;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C5F4) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21F4500:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21F4510;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21F4510:
            if (*(0x3B067FB) != 0) goto L_21F4530;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21F4530:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21F4544;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21F4544:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21F457C;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_IsPlayerPilotAndHudCurrentPanel(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if ((t1 & 1) == 0) goto L_21F456C;
            x0 = (this.AllowPlayerTargetting != 0 ? 1 : 0);
            goto L_21F4570;
            L_21F456C:
            x0 = 0;
            L_21F4570:
            return x0;
            L_21F457C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F3D4C Offset: 0x21F3D4C
        public bool ShouldShowCommsButton(out ICommsHandler commsHandler)
        {
            if ((*(0x3B0C5F5) & 1) != 0) {
                x19 = commsHandler;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21F3D94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.CommsHelper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C5F5) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21F3D94:
            MEM64(commsHandler) = 0;
            IL2CPP_WRITE_BARRIER(commsHandler, 0);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.currentTarget;
                goto L_21F3DB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.currentTarget;
            L_21F3DB8:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_21F3E04;
            if (MEM32(typeof(Pixelfactor.IP.Engine.Comms.CommsHelper) + 0xE0) != 0) {
                x20 = this.currentTarget;
                goto L_21F3DE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Comms.CommsHelper));
            x20 = this.currentTarget;
            L_21F3DE8:
            return Pixelfactor.IP.Engine.Comms.CommsHelper.TryGetCommsHandlerFromUnit(x20, commsHandler); // tail call
            L_21F3E04:
            return 0;
        }

        // RVA: 0x21F4580 Offset: 0x21F4580
        public void UpdateInactive()
        {
            if ((*(0x3B0C5F6) & 1) != 0) {
                x19 = this;
                goto L_21F45AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C5F6) = 1;
            L_21F45AC:
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_21F4638;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(t1);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t2;
                goto L_21F45E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t2;
            L_21F45E4:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_21F462C;
            t4 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_21F4638;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(t4);
            if (this.AutoScanner == 0) {
                x0 = t5;
                goto L_21F4638;
            }
            Pixelfactor.IP.UI.Screens.Hud.HudAutoScanner.UpdateTargetting(this.AutoScanner, t5); // tail call
            return;
            L_21F462C:
            return;
            L_21F4638:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F463C Offset: 0x21F463C
        public void MoveDesiredTurnToZero(Unit playerUnit)
        {
            if (playerUnit == 0) {
                x0 = this;
                x1 = playerUnit;
                goto L_21F46C0;
            }
            if (MEM64(playerUnit + 0x70) == 0) goto L_21F46C0;
            if (MEM64(MEM64(playerUnit + 0x70) + 0xC8) == 0) goto L_21F46C0;
            if (MEM32(MEM64(MEM64(playerUnit + 0x70) + 0xC8) + 0x1C) == 0) goto L_21F46B4;
            t1 = UnityEngine.Time.get_deltaTime();
            if (f2 <= (this.UnitTurnRestoreSpd * t1)) {
                x19 = MEM64(MEM64(playerUnit + 0x70) + 0xC8);
                goto L_21F46A0;
            }
            x19 = MEM64(MEM64(playerUnit + 0x70) + 0xC8);
            L_21F46A0:
            Pixelfactor.IP.Engine.ActiveUnitShip.set_DesiredTurn(x19, 0); // tail call
            return;
            L_21F46B4:
            return;
            L_21F46C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F05EC Offset: 0x21F05EC
        public void ClearDesiredTurn()
        {
            if ((*(0x3B0C5F7) & 1) != 0) {
                x19 = this;
                goto L_21F0618;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C5F7) = 1;
            L_21F0618:
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_21F06D0;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(t1 + 0x70);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21F0644;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(t1 + 0x70);
            x21 = &slot(typeof(UnityEngine.Object));
            L_21F0644:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21F06C4;
            t3 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_21F06D0;
            }
            if (MEM64(t3 + 0x70) == 0) {
                x0 = t3;
                goto L_21F06D0;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(t3 + 0x70) + 0xC8);
                goto L_21F0680;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(t3 + 0x70) + 0xC8);
            L_21F0680:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_21F06C4;
            t5 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_21F06D0;
            }
            if (MEM64(t5 + 0x70) == 0) {
                x0 = t5;
                goto L_21F06D0;
            }
            if (MEM64(MEM64(t5 + 0x70) + 0xC8) == 0) {
                x0 = MEM64(MEM64(t5 + 0x70) + 0xC8);
                goto L_21F06D0;
            }
            Pixelfactor.IP.Engine.ActiveUnitShip.set_DesiredTurn(MEM64(MEM64(t5 + 0x70) + 0xC8), 0); // tail call
            return;
            L_21F06C4:
            return;
            L_21F06D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F3ED8 Offset: 0x21F3ED8
        public bool isMouseOverHUD()
        {
            return 0;
        }

        // RVA: 0x21F46C4 Offset: 0x21F46C4
        public TractorTurretComponent get_PlayerTractorTurret()
        {
            return this.playerTractorTurret;
        }

        // RVA: 0x21F46CC Offset: 0x21F46CC
        public bool get_AlwaysShowShieldAndHull()
        {
            if ((*(0x3B0C5F8) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21F46FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0C5F8) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21F46FC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_21F470C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_21F470C:
            if (*(0x3B07B16) != 0) goto L_21F472C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_21F472C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21F4740;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21F4740:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21F476C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_21F476C;
            return (MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x18) == 0 ? 1 : 0);
            L_21F476C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F4770 Offset: 0x21F4770
        public void OnPlayerUnitChanged(Unit oldUnit)
        {
            if ((*(0x3B0C5F9) & 1) != 0) {
                x1 = oldUnit;
                x19 = this;
                goto L_21F479C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C5F9) = 1;
            L_21F479C:
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this);
            t2 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_21F4840;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_HudCamera(t2);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = t3;
                goto L_21F47E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = t3;
            L_21F47E0:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_21F481C;
            t5 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_21F4840;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_HudCamera(t5);
            if (t6 == 0) {
                x0 = t6;
                goto L_21F4840;
            }
            MEM64(t6 + 0x40) = x20;
            IL2CPP_WRITE_BARRIER((t6 + 0x40), x20);
            L_21F481C:
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.TrySetCompassToUnit(this, x20);
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.UpdateConditionControllerWithCurrentUnit(this);
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.UpdateTractorTurretRef(this); // tail call
            return;
            L_21F4840:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F48DC Offset: 0x21F48DC
        public void UpdateConditionControllerWithCurrentUnit()
        {
            if ((*(0x3B0C5FA) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21F4910;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C5FA) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21F4910:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.PlayerConditionController;
                goto L_21F4924;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.PlayerConditionController;
            L_21F4924:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21F49B8;
            t2 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this);
            if (this.PlayerConditionController == 0) {
                x0 = t2;
                goto L_21F49C4;
            }
            Pixelfactor.IP.UnitConditionControllerUI.set_LocalUnit(this.PlayerConditionController, t2);
            if (this.PlayerConditionController == 0) {
                x0 = this.PlayerConditionController;
                goto L_21F49C4;
            }
            t3 = UnityEngine.Component.get_gameObject(this.PlayerConditionController);
            t4 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t4;
                x20 = t3;
                goto L_21F498C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t4;
            x20 = t3;
            L_21F498C:
            t5 = UnityEngine.Object.op_Inequality(x19, 0);
            if (x20 == 0) {
                x0 = t5;
                goto L_21F49C4;
            }
            UnityEngine.GameObject.SetActive(x20, (t5 & 1)); // tail call
            return;
            L_21F49B8:
            return;
            L_21F49C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F49C8 Offset: 0x21F49C8
        public void UpdateTractorTurretRef()
        {
            if ((*(0x3B0C5FB) & 1) != 0) {
                x19 = 0x3b0c000;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21F49FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C5FB) = 1;
            x19 = 0x3b0c000;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21F49FC:
            this.playerTractorTurret = 0;
            IL2CPP_WRITE_BARRIER((this + 0x220), 0);
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = (this + 0x220);
                x20 = t1;
                goto L_21F4A30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = (this + 0x220);
            x20 = t1;
            L_21F4A30:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21F4A90;
            if (x20 == 0) {
                x0 = t2;
                goto L_21F4A9C;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x88);
                goto L_21F4A5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(x20 + 0x88);
            L_21F4A5C:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_21F4A90;
            if (MEM64(x20 + 0x88) == 0) {
                x0 = t3;
                goto L_21F4A9C;
            }
            MEM64(x19) = MEM64(MEM64(x20 + 0x88) + 0x160);
            IL2CPP_WRITE_BARRIER(x19, MEM64(MEM64(x20 + 0x88) + 0x160)); // tail call
            return;
            L_21F4A90:
            return;
            L_21F4A9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F4AA0 Offset: 0x21F4AA0
        public void NotifyPlayerTargettedByAI(Unit sourceUnit)
        {
            if ((*(0x3B0C5FC) & 1) != 0) {
                x0 = this;
                x1 = sourceUnit;
                x19 = sourceUnit;
                x20 = this;
                goto L_21F4B24;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("Targetted by {0}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Targetted by {0} ({1})" /* string literal */);
            *(0x3B0C5FC) = 1;
            L_21F4B24:
            if (sourceUnit == 0) goto L_21F5028;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = MEM64(sourceUnit + 0x20);
                x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21F4B44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = MEM64(sourceUnit + 0x20);
            x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21F4B44:
            if (*(0x3B067FB) != 0) {
                x26 = 0x3b06000;
                goto L_21F4B64;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x26 = 0x3b06000;
            L_21F4B64:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_21F4B78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_21F4B78:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21F5028;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_21F5028;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = MEM64(t1 + 0x20);
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_21F4BB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = MEM64(t1 + 0x20);
            x23 = &slot(typeof(UnityEngine.Object));
            L_21F4BB0:
            t2 = UnityEngine.Object.op_Inequality(x21, x22);
            if ((t2 & 1) != 0) goto L_21F4EBC;
            t3 = Pixelfactor.IP.Engine.Unit.get_IsFullyCloaked(sourceUnit);
            if ((t3 & 1) == 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x24 = 0x3b07000;
                goto L_21F4C44;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x24 = 0x3b07000;
                goto L_21F4BF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x24 = 0x3b07000;
            L_21F4BF0:
            if (MEM8(x24 + 0xB16) != 0) goto L_21F4C0C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x24 + 0xB16) = 1;
            L_21F4C0C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_21F4C20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_21F4C20:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21F5028;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_21F5028;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) == 0) goto L_21F5028;
            if (MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0x49) == 0) goto L_21F4EBC;
            L_21F4C44:
            t4 = Pixelfactor.IP.Engine.Unit.get_IsDocked(sourceUnit);
            if ((t4 & 1) != 0) goto L_21F4EBC;
            t5 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_21F5028;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_IsPlayerUnitDocked(t5);
            if ((t6 & 1) != 0) goto L_21F4EBC;
            t7 = INDIRECT_CALL(MEM64(MEM64(sourceUnit) + 0x1B8))(sourceUnit, MEM64(MEM64(sourceUnit) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                goto L_21F4C9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            L_21F4C9C:
            if (MEM8(x26 + 0x7FB) != 0) goto L_21F4CB8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x26 + 0x7FB) = 1;
            L_21F4CB8:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_21F4CCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_21F4CCC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21F5028;
            }
            t8 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t8 == 0) {
                x0 = t8;
                goto L_21F5028;
            }
            t9 = INDIRECT_CALL(MEM64(MEM64(t8) + 0x1B8))(t8, MEM64(MEM64(t8) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (*(0x3B06710) != 0) {
                f11 = f0;
                f12 = f1;
                f13 = f2;
                goto L_21F4D1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06710) = 1;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            L_21F4D1C:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f11 = (f8 - f11);
                f8 = (f10 - f13);
                f9 = (f9 - f12);
                goto L_21F4D40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f11 = (f8 - f11);
            f8 = (f10 - f13);
            f9 = (f9 - f12);
            L_21F4D40:
            t10 = Pixelfactor.IP.Engine.Unit.get_NpcPilot(sourceUnit);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                f8 = ((f8 * f8) + ((f11 * f11) + (f9 * f9)));
                x21 = t10;
                goto L_21F4D78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            f8 = ((f8 * f8) + ((f11 * f11) + (f9 * f9)));
            x21 = t10;
            L_21F4D78:
            t11 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t11 & 1) == 0) {
                f8 = sqrt(f8);
                goto L_21F4DC0;
            }
            if (x21 == 0) {
                x0 = t11;
                goto L_21F5028;
            }
            if (MEM32(x21 + 0xB8) == 1) {
                f8 = sqrt(f8);
                goto L_21F4DC0;
            }
            if (sqrt(f8) > 0x44480000) goto L_21F4EBC;
            t12 = Pixelfactor.IP.Engine.Unit.get_IsFullyCloaked(sourceUnit);
            if ((t12 & 1) != 0) goto L_21F4EBC;
            f8 = sqrt(f8);
            L_21F4DC0:
            if (MEM8(sourceUnit + 0x18) == 0) goto L_21F4E48;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_21F4DD8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_21F4DD8:
            if (MEM8(x24 + 0xB16) != 0) goto L_21F4DF4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x24 + 0xB16) = 1;
            L_21F4DF4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_21F4E08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_21F4E08:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21F5028;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_21F5028;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) == 0) goto L_21F5028;
            if (f8 >= 0) goto L_21F4E48;
            t13 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t13 == 0) {
                x0 = t13;
                goto L_21F5028;
            }
            Pixelfactor.IP.Engine.EngineASX.NotifyPlayerInCombat(t13);
            L_21F4E48:
            t14 = UnityEngine.Time.get_time();
            this.lastTargettedByTime = t14;
            this.lastTargettedByFaction = MEM64(sourceUnit + 0xA8);
            IL2CPP_WRITE_BARRIER((this + 0x1e0), MEM64(sourceUnit + 0xA8));
            t15 = UnityEngine.Time.get_time();
            if ((t15 - this.lastPlayedHostileTargetsBeep) <= this.TimeBetweenHostileTargettedMsg) goto L_21F4EBC;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                f8 = (t15 - this.lastPlayedHostileTargetsBeep);
                x21 = MEM64(sourceUnit + 0xA8);
                x22 = this.lastPlayerHostileTargetsBeepOpposingFaction;
                goto L_21F4E98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            f8 = (t15 - this.lastPlayedHostileTargetsBeep);
            x21 = MEM64(sourceUnit + 0xA8);
            x22 = this.lastPlayerHostileTargetsBeepOpposingFaction;
            L_21F4E98:
            t16 = UnityEngine.Object.op_Inequality(x21, x22);
            if (f8 < 0) {
                x0 = t16;
                goto L_21F4EE0;
            }
            if ((t16 & 1) != 0) {
                x0 = t16;
                goto L_21F4EE0;
            }
            L_21F4EBC:
            return;
            L_21F4EE0:
            this.lastPlayerHostileTargetsBeepOpposingFaction = MEM64(sourceUnit + 0xA8);
            IL2CPP_WRITE_BARRIER((this + 0x1c8), MEM64(sourceUnit + 0xA8));
            if (this.HostileTargetsAudioSource == 0) {
                x0 = this.HostileTargetsAudioSource;
                goto L_21F5028;
            }
            UnityEngine.AudioSource.Play(this.HostileTargetsAudioSource);
            t17 = UnityEngine.Time.get_time();
            this.lastPlayedHostileTargetsBeep = t17;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_21F4F24;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_21F4F24:
            t18 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(sourceUnit, 0);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t18;
                x21 = MEM64(sourceUnit + 0xA8);
                goto L_21F4F50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t18;
            x21 = MEM64(sourceUnit + 0xA8);
            L_21F4F50:
            t19 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t19 & 1) == 0) goto L_21F4F98;
            if (MEM64(sourceUnit + 0xA8) == 0) {
                x0 = MEM64(sourceUnit + 0xA8);
                goto L_21F5028;
            }
            t20 = Pixelfactor.IP.Engine.Factions.Faction.GetShortNameElseLong(MEM64(sourceUnit + 0xA8));
            t21 = System.String.Format("Targetted by {0} ({1})" /* string literal */, x20, t20);
            x0 = t21;
            goto L_21F4FB0;
            L_21F4F98:
            t22 = System.String.Format("Targetted by {0}" /* string literal */, x20);
            x0 = t22;
            L_21F4FB0:
            if (*(0x3B067FC) != 0) {
                x19 = x0;
                goto L_21F4FD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x19 = x0;
            L_21F4FD4:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21F5028;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60);
                goto L_21F5028;
            }
            Pixelfactor.IP.UI.HudQuickMsg.AddMessage(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60), x19, 0, 0); // tail call
            return;
            L_21F5028:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F502C Offset: 0x21F502C
        public GameObject GetHudComponent(HudComponent componentType)
        {
            if (componentType > 13) {
                x0 = 0;
                goto L_21F50E0;
            }
            goto (0x21f505c + MEM8(0x2b455e2[componentType])); // indirect jump / switch
            L_21F50E0:
            return x0;
        }

        // RVA: 0x21F50F4 Offset: 0x21F50F4
        public void SetHudComponentVisible(HudComponent componentType, bool visible)
        {
            if ((*(0x3B0C5FD) & 1) != 0) {
                x19 = visible;
                x2 = visible;
                x20 = componentType;
                x21 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21F5134;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C5FD) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_21F5134:
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.GetHudComponent(this, componentType);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t1;
                goto L_21F5158;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t1;
            L_21F5158:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21F518C;
            if (x20 == 0) {
                x0 = t2;
                goto L_21F519C;
            }
            UnityEngine.GameObject.SetActive(x20, (visible & 1)); // tail call
            return;
            L_21F518C:
            return;
            L_21F519C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F3668 Offset: 0x21F3668
        public void RequestDockAtTarget(Unit playerUnit, Unit targetUnit)
        {
            if ((*(0x3B0C5FE) & 1) != 0) {
                x1 = playerUnit;
                x19 = targetUnit;
                x2 = targetUnit;
                x20 = playerUnit;
                x21 = this;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_21F36C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Dock Denied" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("No available bays in hangar" /* string literal */);
            *(0x3B0C5FE) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_21F36C0:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = this.lastRequestedDock;
                goto L_21F36D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = this.lastRequestedDock;
            L_21F36D4:
            t1 = UnityEngine.Object.op_Inequality(targetUnit, x22);
            if ((t1 & 1) != 0) {
                x0 = t1;
                goto L_21F3704;
            }
            t2 = UnityEngine.Time.get_time();
            if (t2 <= (this.lastRequestDockTime + ?)) goto L_21F3798;
            L_21F3704:
            this.lastRequestedDock = targetUnit;
            IL2CPP_WRITE_BARRIER((this + 0x1d8), targetUnit);
            t3 = UnityEngine.Time.get_time();
            this.lastRequestDockTime = t3;
            if (targetUnit == 0) goto L_21F385C;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(targetUnit + 0xA8);
                goto L_21F3738;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(targetUnit + 0xA8);
            L_21F3738:
            t4 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t4 & 1) != 0) {
                x0 = t4;
                goto L_21F377C;
            }
            if (MEM64(targetUnit + 0xA8) == 0) {
                x0 = MEM64(targetUnit + 0xA8);
                goto L_21F385C;
            }
            t5 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(MEM64(targetUnit + 0xA8));
            if ((t5 & 1) != 0) {
                x0 = t5;
                goto L_21F377C;
            }
            if (MEM64(targetUnit + 0xA8) == 0) {
                x0 = MEM64(targetUnit + 0xA8);
                goto L_21F385C;
            }
            t6 = Pixelfactor.IP.Engine.Factions.Faction.RequestDock(MEM64(targetUnit + 0xA8), targetUnit, playerUnit);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_21F37F4;
            }
            x0 = t6;
            L_21F377C:
            if (playerUnit == 0) goto L_21F385C;
            if (MEM64(playerUnit + 0x88) == 0) {
                x0 = MEM64(playerUnit + 0x88);
                goto L_21F385C;
            }
            t7 = Pixelfactor.IP.Engine.UnitComponentHolder.TryDockInUnit(MEM64(playerUnit + 0x88), targetUnit);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_21F37A8;
            }
            L_21F3798:
            return;
            L_21F37A8:
            if (*(0x3B067FC) != 0) goto L_21F37C8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21F37C8:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21F385C;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60);
                goto L_21F385C;
            }
            x8 = &slot("No available bays in hangar" /* string literal */);
            goto L_21F383C;
            L_21F37F4:
            if (*(0x3B067FC) != 0) goto L_21F3814;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21F3814:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21F385C;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60);
                goto L_21F385C;
            }
            x8 = &slot("Dock Denied" /* string literal */);
            L_21F383C:
            Pixelfactor.IP.UI.HudQuickMsg.AddMessage(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60), MEM64(x8), 0, 0); // tail call
            return;
            L_21F385C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F3860 Offset: 0x21F3860
        public bool AllowDockAtTarget(Unit playerUnit, Unit targetUnit)
        {
            if ((*(0x3B0C5FF) & 1) != 0) {
                x1 = playerUnit;
                x19 = targetUnit;
                x2 = targetUnit;
                x20 = playerUnit;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21F38C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C5FF) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_21F38C0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_21F38D0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_21F38D0:
            t1 = UnityEngine.Object.op_Inequality(playerUnit, 0);
            if ((t1 & 1) == 0) goto L_21F3A54;
            if (targetUnit == 0) {
                x0 = t1;
                goto L_21F3A68;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(targetUnit + 0xA8);
                goto L_21F38FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(targetUnit + 0xA8);
            L_21F38FC:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_21F3A54;
            if (MEM64(targetUnit + 0xA8) == 0) {
                x0 = MEM64(targetUnit + 0xA8);
                goto L_21F3A68;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileToOrAlwaysHostileTo(MEM64(targetUnit + 0xA8), playerUnit);
            if ((t3 & 1) != 0) goto L_21F3A54;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) goto L_21F3940;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_21F3940:
            t4 = Pixelfactor.IP.UI.Screens.OrdersHelper.IsPilottedByNpc(playerUnit);
            if ((t4 & 1) != 0) goto L_21F3A54;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21F3968;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21F3968:
            if (*(0x3B07B16) != 0) goto L_21F3988;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_21F3988:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21F399C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21F399C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21F3A68;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_21F3A68;
            if (MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x399) == 0) goto L_21F3A54;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21F39D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21F39D0:
            if (*(0x3B067FB) != 0) goto L_21F39F0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21F39F0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21F3A04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21F3A04:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21F3A68;
            if (MEM8(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2F8) == 0) goto L_21F3A54;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_21F3A28;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_21F3A28:
            t5 = UnityEngine.Object.op_Inequality(targetUnit, 0);
            if ((t5 & 1) == 0) goto L_21F3A54;
            t6 = Pixelfactor.IP.Engine.Unit.get_IsDockable(targetUnit);
            if ((t6 & 1) == 0) goto L_21F3A54;
            x0 = 1;
            goto L_21F3A58;
            L_21F3A54:
            x0 = 0;
            L_21F3A58:
            return x0;
            L_21F3A68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F3A6C Offset: 0x21F3A6C
        public bool IsInDockableRangeOf(Unit playerUnit, Unit dockUnit)
        {
            if ((*(0x3B0C600) & 1) != 0) {
                x1 = playerUnit;
                x19 = this;
                x2 = dockUnit;
                x20 = dockUnit;
                x21 = playerUnit;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21F3ABC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0C600) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21F3ABC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_21F3ACC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_21F3ACC:
            if (*(0x3B07B16) != 0) goto L_21F3AEC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_21F3AEC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_21F3B00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_21F3B00:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21F3C50;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_21F3C50;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) == 0) goto L_21F3C50;
            if (MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) + 0x21) == 0) goto L_21F3B2C;
            x0 = 1;
            goto L_21F3C30;
            L_21F3B2C:
            if (playerUnit == 0) goto L_21F3C50;
            t1 = UnityEngine.Component.get_transform(playerUnit);
            if (t1 == 0) {
                x0 = t1;
                goto L_21F3C50;
            }
            t2 = UnityEngine.Transform.get_position(t1);
            if (dockUnit == 0) {
                x0 = t2;
                goto L_21F3C50;
            }
            t3 = UnityEngine.Component.get_transform(dockUnit);
            if (t3 == 0) {
                x0 = t3;
                goto L_21F3C50;
            }
            UnityEngine.Transform.get_position(t3);
            if (*(0x3B06710) != 0) {
                f10 = f2;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f8 = f0;
                f9 = f1;
                goto L_21F3B9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06710) = 1;
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f8 = f0;
            f9 = f1;
            L_21F3B9C:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) goto L_21F3BB4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_21F3BB4:
            if (MEM64(playerUnit + 0xE0) == 0) {
                x0 = MEM64(playerUnit + 0xE0);
                goto L_21F3C50;
            }
            t4 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(playerUnit + 0xE0));
            if (MEM64(dockUnit + 0xE0) == 0) {
                x0 = MEM64(dockUnit + 0xE0);
                goto L_21F3C50;
            }
            t5 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(dockUnit + 0xE0));
            t6 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t6 == 0) {
                x0 = t6;
                goto L_21F3C50;
            }
            t7 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(t6);
            if (t7 == 0) {
                x0 = t7;
                goto L_21F3C50;
            }
            x0 = (((sqrt((((f10 - f13) * (f10 - f13)) + (((f8 - f11) * (f8 - f11)) + ((f9 - f12) * (f9 - f12))))) - t4) - t5) < 0 ? 1 : 0);
            L_21F3C30:
            return x0;
            L_21F3C50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F51A0 Offset: 0x21F51A0
        public void SetAutoTurnDesiredAngleY(Vector3 worldPosition)
        {
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_21F522C;
            }
            t2 = UnityEngine.Component.get_transform(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_21F522C;
            }
            UnityEngine.Transform.get_position(t2);
            t3 = Pixelfactor.IP.Engine.Unit.GetYBearing(0);
            this.DesiredAngleY = t3;
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.UpdateAutoTurnDesiredBearing(this);
            if (abs(this.desiredBearing) <= *(0x2ADDD84)) goto L_21F521C;
            if (this.autoTurnAngularArrived == 0) goto L_21F521C;
            this.autoTurnAngularArrived = 0;
            L_21F521C:
            return;
            L_21F522C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F5230 Offset: 0x21F5230
        public void SetAutoTurnDesiredAngleY(float angleY)
        {
            this.DesiredAngleY = f0;
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.UpdateAutoTurnDesiredBearing(this);
            if (abs(this.desiredBearing) <= *(0x2ADDD84)) goto L_21F5264;
            if (this.autoTurnAngularArrived == 0) goto L_21F5264;
            this.autoTurnAngularArrived = 0;
            L_21F5264:
            return;
        }

        // RVA: 0x21F06D4 Offset: 0x21F06D4
        public void ClearAutoTurnDesiredBearing()
        {
            if ((*(0x3B0C601) & 1) != 0) {
                x19 = this;
                goto L_21F0700;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C601) = 1;
            L_21F0700:
            if (this.autoTurnAngularArrived != 0) goto L_21F0788;
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                goto L_21F0730;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            L_21F0730:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                f0 = 0;
                goto L_21F0770;
            }
            t3 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_21F0794;
            }
            t4 = UnityEngine.Component.get_transform(t3);
            if (t4 == 0) {
                x0 = t4;
                goto L_21F0794;
            }
            UnityEngine.Transform.get_forward(t4);
            t5 = Pixelfactor.IP.Engine.Unit.GetYBearing(0);
            f0 = t5;
            L_21F0770:
            this.DesiredAngleY = f0;
            if (this.autoTurnAngularArrived == 1) goto L_21F0788;
            this.autoTurnAngularArrived = 1;
            L_21F0788:
            return;
            L_21F0794:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F52E4 Offset: 0x21F52E4
        protected override void awake()
        {
            if ((*(0x3B0C602) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen));
                goto L_21F53D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Hud.HudScreen.ActivateCommsWithTarget()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Hud.HudScreen.EnterCurrentTarget()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Hud.HudScreen.MatchTargetSpeed()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Hud.HudScreen.ShowCurrentTargetOrders()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Hud.HudScreen.ShowSectorMap()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Hud.HudScreen.ShowTargetInfo()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Hud.HudScreen.ShowUniverseMap()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Hud.HudScreen.StartClaimCurrentTarget()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Hud.HudScreen.TargetContextMenuButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Hud.HudScreen.TryDockAtTarget()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<HUDScannerItem>.Awake()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            IL2CPP_RUNTIME_CLASS_INIT("0" /* string literal */);
            *(0x3B0C602) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen));
            L_21F53D0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21F53E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21F53E4:
            MEM64(MEM64(x0 + 0xB8)) = this;
            IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), this);
            Pixelfactor.IP.UI.EngineScreen.awake(this);
            if (this.ClaimShipButton == 0) goto L_21F5860;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21F5860;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Hud.HudScreen.StartClaimCurrentTarget()));
            if (MEM64(this.ClaimShipButton + 0xF8) == 0) goto L_21F5860;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ClaimShipButton + 0xF8), x0);
            if (this.EnterShipButton == 0) goto L_21F5860;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21F5860;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Hud.HudScreen.EnterCurrentTarget()));
            if (MEM64(this.EnterShipButton + 0xF8) == 0) goto L_21F5860;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.EnterShipButton + 0xF8), x0);
            if (this.CommsButton == 0) goto L_21F5860;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21F5860;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Hud.HudScreen.ActivateCommsWithTarget()));
            if (MEM64(this.CommsButton + 0xF8) == 0) goto L_21F5860;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.CommsButton + 0xF8), x0);
            if (this.DockButton == 0) goto L_21F5860;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21F5860;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Hud.HudScreen.TryDockAtTarget()));
            if (MEM64(this.DockButton + 0xF8) == 0) goto L_21F5860;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.DockButton + 0xF8), x0);
            if (this.TargetInfoButton == 0) goto L_21F5860;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21F5860;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Hud.HudScreen.ShowTargetInfo()));
            if (MEM64(this.TargetInfoButton + 0xF8) == 0) goto L_21F5860;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.TargetInfoButton + 0xF8), x0);
            if (this.TargetContextMenuButton == 0) goto L_21F5860;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21F5860;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Hud.HudScreen.TargetContextMenuButtonClick()));
            if (MEM64(this.TargetContextMenuButton + 0xF8) == 0) goto L_21F5860;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.TargetContextMenuButton + 0xF8), x0);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.MatchTargetSpeedButton;
                x22 = &slot(typeof(UnityEngine.Events.UnityAction));
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_21F55DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.MatchTargetSpeedButton;
            x22 = &slot(typeof(UnityEngine.Events.UnityAction));
            x23 = &slot(typeof(UnityEngine.Object));
            L_21F55DC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_21F5638;
            }
            if (this.MatchTargetSpeedButton == 0) {
                x0 = t1;
                goto L_21F5860;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_21F5860;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Hud.HudScreen.MatchTargetSpeed()));
            if (MEM64(this.MatchTargetSpeedButton + 0xF8) == 0) goto L_21F5860;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.MatchTargetSpeedButton + 0xF8), x0);
            L_21F5638:
            if (this.TargetOrdersButton == 0) goto L_21F5860;
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_21F5860;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Hud.HudScreen.ShowCurrentTargetOrders()));
            if (MEM64(this.TargetOrdersButton + 0xF8) == 0) goto L_21F5860;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.TargetOrdersButton + 0xF8), x0);
            if (this.ScannerDisplayList == 0) {
                x0 = this.ScannerDisplayList;
                goto L_21F5860;
            }
            Pixelfactor.IP.UI.ScrollList<object>.Awake(this.ScannerDisplayList);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.SectorMapButton;
                goto L_21F56AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.SectorMapButton;
            L_21F56AC:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21F5708;
            if (this.SectorMapButton == 0) {
                x0 = t2;
                goto L_21F5860;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_21F5860;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Hud.HudScreen.ShowSectorMap()));
            if (MEM64(this.SectorMapButton + 0xF8) == 0) goto L_21F5860;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.SectorMapButton + 0xF8), x0);
            L_21F5708:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.UniverseMapButton;
                goto L_21F571C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.UniverseMapButton;
            L_21F571C:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_21F5778;
            if (this.UniverseMapButton == 0) {
                x0 = t3;
                goto L_21F5860;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_21F5860;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Hud.HudScreen.ShowUniverseMap()));
            if (MEM64(this.UniverseMapButton + 0xF8) == 0) goto L_21F5860;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.UniverseMapButton + 0xF8), x0);
            L_21F5778:
            if (this.CommsButton == 0) {
                x0 = this.CommsButton;
                goto L_21F5860;
            }
            t4 = UnityEngine.Component.get_gameObject(this.CommsButton);
            if (t4 == 0) {
                x0 = t4;
                goto L_21F5860;
            }
            UnityEngine.GameObject.SetActive(t4, 0);
            if (this.DockButton == 0) {
                x0 = this.DockButton;
                goto L_21F5860;
            }
            t5 = UnityEngine.Component.get_gameObject(this.DockButton);
            if (t5 == 0) {
                x0 = t5;
                goto L_21F5860;
            }
            UnityEngine.GameObject.SetActive(t5, 0);
            if (this.SpdLabel == 0) {
                x0 = this.SpdLabel;
                goto L_21F5860;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(this.SpdLabel) + 0x558))(this.SpdLabel, "0" /* string literal */, MEM64(MEM64(this.SpdLabel) + 0x560), x3, x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21F57F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21F57F4:
            if (*(0x3B07B16) != 0) goto L_21F5814;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_21F5814:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21F5828;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21F5828:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21F5860;
            if (MEM8(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x350) == 0) goto L_21F5850;
            if (this.cameraMode == 1) goto L_21F5850;
            this.cameraMode = 1;
            L_21F5850:
            return;
            L_21F5860:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F5864 Offset: 0x21F5864
        private void TargetContextMenuButtonClick()
        {
            if ((*(0x3B0C603) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21F58A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0C603) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21F58A4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.currentTarget;
                goto L_21F58B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.currentTarget;
            L_21F58B8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21F5954;
            if (this.currentTarget == 0) {
                x0 = t1;
                goto L_21F5960;
            }
            if (MEM8(this.currentTarget + 0x30) == 0) goto L_21F5954;
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
                x20 = this.currentTarget;
                goto L_21F58F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            x20 = this.currentTarget;
            L_21F58F4:
            t2 = Pixelfactor.IP.Engine.WorldHelper.CanShowUnitContext(x20);
            if ((t2 & 1) == 0) goto L_21F5954;
            if (*(0x3B067FC) != 0) {
                x0 = t2;
                goto L_21F5924;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21F5924:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21F5960;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowUnitContextMenuScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), this.currentTarget); // tail call
            return;
            L_21F5954:
            return;
            L_21F5960:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F5964 Offset: 0x21F5964
        protected override void onMadeCurrentPanel(bool navigatedForward)
        {
            if ((*(0x3B0C604) & 1) != 0) {
                x1 = navigatedForward;
                x19 = this;
                x20 = navigatedForward;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21F59E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretGridUI>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretGridUI>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretGridUI>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretGridUI>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<TurretComponent>.Refresh()));
            *(0x3B0C604) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21F59E0:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            Pixelfactor.IP.UI.Screens.ScreenBase.onMadeCurrentPanel(this, (navigatedForward & 1));
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t1;
                goto L_21F5A1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t1;
            L_21F5A1C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21F5A48;
            t3 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_21F5AD4;
            }
            Pixelfactor.IP.Engine.EngineASX.InitialiseCamerasForHud(t3);
            L_21F5A48:
            if (this.TurretGrids == 0) {
                x0 = this.TurretGrids;
                goto L_21F5AD4;
            }
            t4 = System.Collections.Generic.List<object>.GetEnumerator(this.TurretGrids);
            x0 = t4;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretGridUI>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretGridUI>.MoveNext()));
            x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<TurretComponent>.Refresh()));
            L_21F5A7C:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_21F5AA0;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_21F5AD0;
            }
            Pixelfactor.IP.UI.ScrollList<object>.Refresh(0);
            goto L_21F5A7C;
            L_21F5AA0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_21F5AAC:
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.UpdateTractorTurretRef(this);
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.RefreshHudPadder(this);
            return;
            L_21F5AD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21F5AD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21F5AE0;
            L_21F5AE0:
            if (x1 != 1) {
                x20 = x0;
                goto L_21F5B1C;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t6) == 0) goto L_21F5AAC;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x20 = x0;
            L_21F5B1C:
            x21 = 0;
            goto L_21F5B28;
            L_21F5B28:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x21 != 0) goto L_21F5B48;
            _Unwind_Resume(x20);
            L_21F5B48:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x21F5C3C Offset: 0x21F5C3C
        protected override void start()
        {
            if ((*(0x3B0C605) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_21F5CD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.DialogController.CommsStageShownHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Hud.HudScreen.DialogController_DialogShown()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Hud.HudScreen.Engine_PlayerUnitChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Hud.HudScreen.UnitSpectator_LostTarget()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.HudCamera.LostTargetHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX.PlayerUnitChangedHandler));
            IL2CPP_RUNTIME_CLASS_INIT("HUD: Start" /* string literal */);
            *(0x3B0C605) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_21F5CD4:
            Pixelfactor.IP.UI.Screens.ScreenBase.start(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21F5CF0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21F5CF0:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) goto L_21F5D28;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot("HUD: Start" /* string literal */);
                goto L_21F5D14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot("HUD: Start" /* string literal */);
            L_21F5D14:
            Pixelfactor.IP.LogWrapper.Log(MEM64(x20), this, 1);
            L_21F5D28:
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.UpdateTargetMenuButtonEnabled(this);
            t2 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_21F5EA4;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_HudCamera(t2);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.HudCamera.LostTargetHandler));
            if (x0 == 0) goto L_21F5EA4;
            Pixelfactor.IP.Engine.HudCamera.LostTargetHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Hud.HudScreen.UnitSpectator_LostTarget()));
            if (t3 == 0) goto L_21F5EA4;
            Pixelfactor.IP.Engine.HudCamera.add_LostTarget(t3, x0);
            t4 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_21F5EA4;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.DialogController.CommsStageShownHandler));
            if (x0 == 0) goto L_21F5EA4;
            Pixelfactor.IP.Engine.DialogController.CommsStageShownHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Hud.HudScreen.DialogController_DialogShown()));
            if (MEM64(t4 + 0x428) == 0) goto L_21F5EA4;
            Pixelfactor.IP.Engine.DialogController.add_CommsStageShown(MEM64(t4 + 0x428), x0);
            t5 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.EngineASX.PlayerUnitChangedHandler));
            if (x0 == 0) goto L_21F5EA4;
            Pixelfactor.IP.Engine.EngineASX.PlayerUnitChangedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Hud.HudScreen.Engine_PlayerUnitChanged()));
            if (t5 == 0) goto L_21F5EA4;
            Pixelfactor.IP.Engine.EngineASX.add_PlayerUnitChanged(t5, x0);
            t6 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t6;
                goto L_21F5E6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t6;
            L_21F5E6C:
            t7 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t7 & 1) == 0) goto L_21F5E90;
            this.playerUnitHasChanged = 1;
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.OnPlayerUnitChanged(this, x1);
            L_21F5E90:
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.ApplyShieldsDisplayType(this); // tail call
            return;
            L_21F5EA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F5FEC Offset: 0x21F5FEC
        protected override void update()
        {
            if ((*(0x3B0C606) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21F6040;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<HudTarget>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C606) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21F6040:
            local_80 = 0;
            local_60 = f0;
            local_68 = f0;
            Pixelfactor.IP.UI.Screens.ScreenBase.update(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.pausedText;
                goto L_21F606C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.pausedText;
            L_21F606C:
            if (*(0x3B067FB) != 0) goto L_21F608C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21F608C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21F60A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21F60A0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21F63F4;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_IsPaused(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x20 == 0) {
                x0 = t1;
                goto L_21F63F4;
            }
            UnityEngine.Behaviour.set_enabled(x20, (t1 & 1));
            t2 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_21F63F4;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(t2);
            if (this.playerUnitHasChanged == 0) {
                x20 = t3;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21F6100;
            }
            this.playerUnitHasChanged = 0;
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.OnPlayerUnitChanged(this, x1);
            x20 = t3;
            x22 = &slot(typeof(UnityEngine.Object));
            L_21F6100:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_21F6110;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_21F6110:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_21F63D8;
            if (x20 == 0) {
                x0 = t4;
                goto L_21F63F4;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x70);
                goto L_21F613C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(x20 + 0x70);
            L_21F613C:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) goto L_21F63D8;
            t6 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this);
            if (t6 == 0) {
                x0 = t6;
                goto L_21F63F4;
            }
            if (MEM64(t6 + 0x88) == 0) {
                x0 = t6;
                goto L_21F63F4;
            }
            if (MEM64(MEM64(t6 + 0x88) + 0x1A0) == 0) goto L_21F6194;
            t7 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this);
            if (t7 == 0) {
                x0 = t7;
                goto L_21F63F4;
            }
            if (MEM64(t7 + 0x88) == 0) {
                x0 = t7;
                goto L_21F63F4;
            }
            if (MEM64(MEM64(t7 + 0x88) + 0x1A0) == 0) {
                x0 = MEM64(MEM64(t7 + 0x88) + 0x1A0);
                goto L_21F63F4;
            }
            MEM64(MEM64(MEM64(t7 + 0x88) + 0x1A0) + 0x20) = this.currentTarget;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(t7 + 0x88) + 0x1A0) + 0x20), this.currentTarget);
            L_21F6194:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.currentTarget;
                goto L_21F61A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.currentTarget;
            L_21F61A8:
            t8 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t8 & 1) == 0) goto L_21F6238;
            t9 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t9 == 0) {
                x0 = t9;
                goto L_21F63F4;
            }
            t10 = Pixelfactor.IP.Engine.EngineASX.get_HudCamera(t9);
            if (t10 == 0) {
                x0 = t10;
                goto L_21F63F4;
            }
            t11 = Pixelfactor.IP.Engine.HudCamera.get_HasChangeTargetCooldownExpired(t10);
            if ((t11 & 1) == 0) goto L_21F6238;
            t12 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t12 == 0) {
                x0 = t12;
                goto L_21F63F4;
            }
            t13 = Pixelfactor.IP.Engine.EngineASX.get_HudCamera(t12);
            t14 = Pixelfactor.IP.UI.Engine.HudTarget.CreateFromUnit(this.currentTarget);
            local_40 = local_20;
            local_48 = local_28;
            if (t13 == 0) {
                x0 = t14;
                goto L_21F63F4;
            }
            local_0 = local_20;
            local_8 = local_28;
            Pixelfactor.IP.Engine.HudCamera.SetHudTarget(t13, sp);
            L_21F6238:
            t15 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t15 == 0) {
                x0 = t15;
                goto L_21F63F4;
            }
            t16 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnitAutoPilotEnabled(t15);
            if (this.ComponentManager == 0) {
                x0 = t16;
                goto L_21F63F4;
            }
            Pixelfactor.IP.UI.Screens.Hud.HudComponentManager.SetHudComponentInteractable(this.ComponentManager, 6, ((-t16) & 1));
            t17 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t17 == 0) {
                x0 = t17;
                goto L_21F63F4;
            }
            t18 = Pixelfactor.IP.Engine.EngineASX.get_IsPlayerPilotAndHudCurrentPanel(t17);
            if ((t18 & 1) == 0) goto L_21F6298;
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.PlayerShipControl(this, x20);
            goto L_21F62AC;
            L_21F6298:
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.ClearAutoTurnDesiredBearing(this);
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.PilotUnitWhenPossible(this, x20);
            L_21F62AC:
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.UpdateAutoTurnSprite(this);
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.RefreshDockButton(this);
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.RefreshTurnButtonVisibility(this);
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.RefreshCommsButtonVisibility(this);
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.UpdateSpeedLabelText(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.currentTarget;
                goto L_21F62E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.currentTarget;
            L_21F62E8:
            t19 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t19 & 1) == 0) goto L_21F630C;
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.CacheDistanceToCurrentTarget(this, x20);
            goto L_21F63C8;
            L_21F630C:
            t20 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t20 == 0) {
                x0 = t20;
                goto L_21F63F4;
            }
            t21 = Pixelfactor.IP.Engine.EngineASX.get_HudCamera(t20);
            if (t21 == 0) {
                x0 = t21;
                goto L_21F63F4;
            }
            t22 = Pixelfactor.IP.Engine.HudCamera.get_HasTarget(t21);
            if ((t22 & 1) == 0) goto L_21F63C8;
            t23 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t23 == 0) {
                x0 = t23;
                goto L_21F63F4;
            }
            t24 = Pixelfactor.IP.Engine.EngineASX.get_HudCamera(t23);
            if (t24 == 0) {
                x0 = t24;
                goto L_21F63F4;
            }
            local_80 = MEM64(t24 + 0x68);
            local_60 = MEM64(t24 + 0x48);
            local_68 = MEM64(t24 + 0x58);
            System.Nullable<HudTarget>.get_Value((sp + 0x60));
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_21F6390;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_21F6390:
            t25 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t25 & 1) == 0) goto L_21F63C8;
            t26 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t26 == 0) {
                x0 = t26;
                goto L_21F63F4;
            }
            t27 = Pixelfactor.IP.Engine.EngineASX.get_HudCamera(t26);
            if (t27 == 0) {
                x0 = t27;
                goto L_21F63F4;
            }
            Pixelfactor.IP.Engine.HudCamera.RemoveTargetWithcooldown(t27);
            L_21F63C8:
            if (this.HUDScannerDisplayListController == 0) {
                x0 = this.HUDScannerDisplayListController;
                goto L_21F63F4;
            }
            Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController.Tick(this.HUDScannerDisplayListController);
            L_21F63D8:
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.RefreshButtonEnabledStates(this);
            return;
            L_21F63F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F6F08 Offset: 0x21F6F08
        protected override void lateUpdate()
        {
            if (this.HudTargetController == 0) {
                x0 = this.HudTargetController;
                goto L_21F6F20;
            }
            Pixelfactor.IP.UI.HudTargetController.Tick(this.HudTargetController); // tail call
            return;
            L_21F6F20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F654C Offset: 0x21F654C
        private void PilotUnitWhenPossible(Unit playerUnit)
        {
            if ((*(0x3B0C607) & 1) != 0) {
                x0 = this;
                x1 = playerUnit;
                x19 = playerUnit;
                x20 = this;
                goto L_21F657C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C607) = 1;
            L_21F657C:
            if (playerUnit == 0) goto L_21F660C;
            t1 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(playerUnit);
            if ((t1 & 1) == 0) goto L_21F65C8;
            if (MEM64(playerUnit + 0xE0) == 0) {
                x0 = t1;
                goto L_21F660C;
            }
            if (MEM8(MEM64(playerUnit + 0xE0) + 0xA7) == 0) goto L_21F65C8;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) goto L_21F65B8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_21F65B8:
            t2 = Pixelfactor.IP.UI.Screens.OrdersHelper.IsPilottedByNpc(playerUnit);
            if ((t2 & 1) == 0) goto L_21F65D4;
            L_21F65C8:
            return;
            L_21F65D4:
            t3 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_21F660C;
            }
            if (MEM64(t3 + 0x4B0) == 0) {
                x0 = t3;
                goto L_21F660C;
            }
            if (MEM64(playerUnit + 0x88) == 0) {
                x0 = t3;
                goto L_21F660C;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.set_PilotPerson(MEM64(playerUnit + 0x88), MEM64(MEM64(t3 + 0x4B0) + 0x48)); // tail call
            return;
            L_21F660C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F2F94 Offset: 0x21F2F94
        private void CacheDistanceToCurrentTarget(Unit playerUnit)
        {
            if (playerUnit == 0) {
                x0 = this;
                x1 = playerUnit;
                goto L_21F3074;
            }
            t1 = UnityEngine.Component.get_transform(playerUnit);
            if (t1 == 0) {
                x0 = t1;
                goto L_21F3074;
            }
            UnityEngine.Transform.get_position(t1);
            if (this.currentTarget == 0) {
                x0 = this.currentTarget;
                goto L_21F3074;
            }
            t2 = UnityEngine.Component.get_transform(this.currentTarget);
            if (t2 == 0) {
                x0 = t2;
                goto L_21F3074;
            }
            UnityEngine.Transform.get_position(t2);
            if (*(0x3B06710) != 0) {
                f10 = f2;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f8 = f0;
                f9 = f1;
                x19 = this;
                goto L_21F301C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06710) = 1;
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f8 = f0;
            f9 = f1;
            L_21F301C:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f11 = (f8 - f11);
                f8 = (f10 - f13);
                f9 = (f9 - f12);
                goto L_21F3040;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f11 = (f8 - f11);
            f8 = (f10 - f13);
            f9 = (f9 - f12);
            L_21F3040:
            this.lastDistToTarget = sqrt(((f8 * f8) + ((f11 * f11) + (f9 * f9))));
            return;
            L_21F3074:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F6F24 Offset: 0x21F6F24
        protected override void onDisable()
        {
            if ((*(0x3B0C608) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21F6F8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretGridUI>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretGridUI>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretGridUI>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretGridUI>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C608) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21F6F8C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            Pixelfactor.IP.UI.Screens.ScreenBase.onDisable(this);
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t1;
                goto L_21F6FC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t1;
            L_21F6FC0:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21F7014;
            t3 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_21F7140;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(t3 + 0x70);
                goto L_21F6FF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(t3 + 0x70);
            L_21F6FF8:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_21F7014;
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.ClearDesiredTurn(this);
            L_21F7014:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.InGameMenuController;
                goto L_21F7028;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.InGameMenuController;
            L_21F7028:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_21F7050;
            if (this.InGameMenuController == 0) {
                x0 = this.InGameMenuController;
                goto L_21F7140;
            }
            Pixelfactor.IP.UI.InGameMenuControllerUI.set_CurrentGameMenu(this.InGameMenuController, 0);
            L_21F7050:
            if (this.ScannerDisplayList == 0) {
                x0 = this.ScannerDisplayList;
                goto L_21F7140;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(this.ScannerDisplayList) + 0x288))(this.ScannerDisplayList, MEM64(MEM64(this.ScannerDisplayList) + 0x290), x2, x3, x4, x5, x6, x7);
            if (this.TurretGrids == 0) {
                x0 = this.TurretGrids;
                goto L_21F7140;
            }
            t7 = System.Collections.Generic.List<object>.GetEnumerator(this.TurretGrids);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t7;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretGridUI>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretGridUI>.MoveNext()));
            L_21F70A4:
            t8 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_21F70D0;
            }
            if (local_18 == 0) {
                x0 = local_18;
                goto L_21F713C;
            }
            t9 = INDIRECT_CALL(MEM64(MEM64(local_18) + 0x288))(local_18, MEM64(MEM64(local_18) + 0x290), x2, x3, x4, x5, x6, x7);
            x0 = t9;
            goto L_21F70A4;
            L_21F70D0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_21F70DC:
            if (this.DockButton == 0) {
                x0 = this.DockButton;
                goto L_21F7140;
            }
            t10 = UnityEngine.Component.get_gameObject(this.DockButton);
            if (t10 == 0) {
                x0 = t10;
                goto L_21F7140;
            }
            UnityEngine.GameObject.SetActive(t10, 0);
            if (this.CommsButton == 0) {
                x0 = this.CommsButton;
                goto L_21F7140;
            }
            t11 = UnityEngine.Component.get_gameObject(this.CommsButton);
            if (t11 == 0) {
                x0 = t11;
                goto L_21F7140;
            }
            UnityEngine.GameObject.SetActive(t11, 0);
            if (this.QuickTractorController == 0) {
                x0 = this.QuickTractorController;
                goto L_21F7140;
            }
            Pixelfactor.IP.UI.Screens.Hud.QuickTractor.QuickTractorController.CleanupOnDisable(this.QuickTractorController);
            return;
            L_21F713C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21F7140:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21F714C;
            L_21F714C:
            if (x1 != 1) {
                x20 = x0;
                goto L_21F7188;
            }
            t12 = __cxa_begin_catch(x0);
            t13 = __cxa_end_catch(t12);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t12) == 0) goto L_21F70DC;
            il2cpp_helper_0xAF5570(MEM64(t12));
            x20 = x0;
            L_21F7188:
            x21 = 0;
            goto L_21F7194;
            L_21F7194:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_21F71B4;
            _Unwind_Resume(x20);
            L_21F71B4:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x21F71C0 Offset: 0x21F71C0
        public void RefreshTurretGrids()
        {
            if ((*(0x3B0C609) & 1) != 0) {
                x19 = this;
                goto L_21F7220;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretGridUI>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretGridUI>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretGridUI>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretGridUI>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<TurretComponent>.Refresh()));
            *(0x3B0C609) = 1;
            L_21F7220:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.TurretGrids == 0) {
                x0 = this.TurretGrids;
                goto L_21F72A0;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.TurretGrids);
            x0 = t1;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretGridUI>.Dispose()));
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretGridUI>.MoveNext()));
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<TurretComponent>.Refresh()));
            L_21F725C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21F7280;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_21F729C;
            }
            Pixelfactor.IP.UI.ScrollList<object>.Refresh(0);
            goto L_21F725C;
            L_21F7280:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_21F728C:
            return;
            L_21F729C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21F72A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21F72AC;
            L_21F72AC:
            if (x1 != 1) {
                x19 = x0;
                goto L_21F72E8;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_21F728C;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x19 = x0;
            L_21F72E8:
            x20 = 0;
            goto L_21F72F4;
            L_21F72F4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_21F7314;
            _Unwind_Resume(x19);
            L_21F7314:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x21F7320 Offset: 0x21F7320
        protected override bool onNavigatingBack()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                x19 = this;
                goto L_21F734C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21F734C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21F73A0;
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_21F73A0;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_IsPaused(t1);
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowPauseMenu(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), (t2 & 1));
            return 0;
            L_21F73A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F73A4 Offset: 0x21F73A4
        private void ShowCurrentTargetOrders()
        {
            if ((*(0x3B0C60A) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21F73E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C60A) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21F73E4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.currentTarget;
                goto L_21F73F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.currentTarget;
            L_21F73F8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21F7484;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen) + 0xE0) != 0) {
                x20 = this.currentTarget;
                goto L_21F7428;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen));
            x20 = this.currentTarget;
            L_21F7428:
            t2 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.CanShowOrdersForUnit(x20);
            if ((t2 & 1) == 0) goto L_21F7484;
            if (*(0x3B067FC) != 0) {
                x0 = t2;
                goto L_21F7454;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21F7454:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21F7490;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowOrdersScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), this.currentTarget); // tail call
            return;
            L_21F7484:
            return;
            L_21F7490:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F7494 Offset: 0x21F7494
        private void MatchTargetSpeed()
        {
            if ((*(0x3B0C60B) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21F74CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C60B) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21F74CC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.currentTarget;
                goto L_21F74E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.currentTarget;
            L_21F74E0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21F7548;
            t2 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_21F7578;
            }
            if (MEM64(t2 + 0x88) == 0) {
                x0 = MEM64(t2 + 0x88);
                goto L_21F7578;
            }
            t3 = Pixelfactor.IP.Engine.UnitComponentHolder.get_CurrentMaxSpeed(MEM64(t2 + 0x88));
            t4 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_21F7578;
            }
            if (t3 <= 0) {
                x0 = t4;
                x20 = MEM64(t4 + 0x88);
                goto L_21F7558;
            }
            if (this.currentTarget == 0) {
                x0 = this.currentTarget;
                goto L_21F7578;
            }
            t5 = Pixelfactor.IP.Engine.Unit.get_CurrentSpeed(this.currentTarget);
            if (MEM64(t4 + 0x88) == 0) goto L_21F7578;
            x20 = MEM64(t4 + 0x88);
            goto L_21F7560;
            L_21F7548:
            return;
            L_21F7558:
            if (x20 == 0) goto L_21F7578;
            L_21F7560:
            Pixelfactor.IP.Engine.UnitComponentHolder.set_EngineThrottle(x20, 0); // tail call
            return;
            L_21F7578:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F757C Offset: 0x21F757C
        private void ShowTargetInfo()
        {
            if ((*(0x3B0C60C) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21F75B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C60C) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21F75B0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.currentTarget;
                goto L_21F75C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.currentTarget;
            L_21F75C4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21F7628;
            if (*(0x3B067FC) != 0) {
                x0 = t1;
                goto L_21F75F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21F75F8:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21F7634;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowUnitInfoScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), this.currentTarget); // tail call
            return;
            L_21F7628:
            return;
            L_21F7634:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F7638 Offset: 0x21F7638
        private void ShowSectorMap()
        {
            if ((*(0x3B0C60D) & 1) != 0) {
                x19 = this;
                goto L_21F767C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Cannot show sector map. Player does not have a scene" /* string literal */);
            *(0x3B0C60D) = 1;
            L_21F767C:
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_21F773C;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = MEM64(t1 + 0x20);
                goto L_21F76A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = MEM64(t1 + 0x20);
            L_21F76A8:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_21F7708;
            if (*(0x3B067FC) != 0) {
                x0 = t2;
                goto L_21F76DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21F76DC:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21F773C;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowSectorMapScreenWhenPilotting(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58)); // tail call
            return;
            L_21F7708:
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = &slot("Cannot show sector map. Player does not have a scene" /* string literal */);
                goto L_21F7728;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = &slot("Cannot show sector map. Player does not have a scene" /* string literal */);
            L_21F7728:
            UnityEngine.Debug.LogError(MEM64(x19)); // tail call
            return;
            L_21F773C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F7740 Offset: 0x21F7740
        private void ShowUniverseMap()
        {
            if ((*(0x3B0C60E) & 1) != 0) {
                x0 = this;
                goto L_21F7784;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<UniverseMapScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Hud.HudScreen.<>c.<ShowUniverseMap>b__178_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen.<>c));
            *(0x3B0C60E) = 1;
            L_21F7784:
            if (*(0x3B067FC) != 0) goto L_21F77A4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21F77A4:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21F7864;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen.<>c);
                x19 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen.<>c));
                goto L_21F77DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen.<>c);
            x19 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen.<>c));
            L_21F77DC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_21F7844;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Action<UniverseMapScreen>));
                goto L_21F7800;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            x20 = &slot(typeof(System.Action<UniverseMapScreen>));
            L_21F7800:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_21F7864;
            System.Action<object>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Hud.HudScreen.<>c.<ShowUniverseMap>b__178_0()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x8), x0);
            x20 = x0;
            L_21F7844:
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCustomUniverseMapScreen(x19, x20, 0); // tail call
            return;
            L_21F7864:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F4110 Offset: 0x21F4110
        private void SetDesiredBearingAtMouse(Vector3 screenPosition)
        {
            if ((*(0x3B0C60F) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = screenPosition;
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21F415C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0C60F) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21F415C:
            local_48 = 0;
            local_50 = 0;
            local_38 = 0;
            local_40 = 0;
            local_30 = 0;
            local_6c = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21F417C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21F417C:
            if (*(0x3B07B16) != 0) goto L_21F419C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_21F419C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21F41B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21F41B0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21F4294;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0);
                goto L_21F4294;
            }
            t1 = UnityEngine.Camera.ScreenPointToRay(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0), 0);
            local_40 = local_18;
            local_50 = local_28;
            if (*(0x3B06671) != 0) {
                x0 = t1;
                goto L_21F420C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B06671) = 1;
            L_21F420C:
            UnityEngine.Plane.ctor((sp + 0x30), 0, x2);
            local_6c = 0;
            local_0 = local_18;
            local_10 = local_28;
            t2 = UnityEngine.Plane.Raycast((sp + 0x30), sp, (sp + 0x6c));
            if ((t2 & 1) == 0) goto L_21F427C;
            UnityEngine.Ray.GetPoint((sp + 0x40), 0);
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.SetAutoTurnDesiredAngleY(this, x1);
            L_21F427C:
            return;
            L_21F4294:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F7868 Offset: 0x21F7868
        private void Engine_PlayerUnitChanged(EngineASX sender, Unit oldUnit)
        {
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.ClearAutoTurnDesiredBearing(this);
            if (this.InGameMenuController == 0) {
                x0 = this.InGameMenuController;
                goto L_21F78EC;
            }
            Pixelfactor.IP.UI.InGameMenuControllerUI.Close(this.InGameMenuController);
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this);
            if (this.ShipComponentsController == 0) {
                x0 = t1;
                goto L_21F78EC;
            }
            MEM64(this.ShipComponentsController + 0x40) = t1;
            IL2CPP_WRITE_BARRIER((this.ShipComponentsController + 0x40), t1);
            if (this.ShipComponentsController == 0) {
                x0 = this.ShipComponentsController;
                goto L_21F78EC;
            }
            Pixelfactor.IP.UI.Screens.Hud.ShipComponents.ShipComponentsController.OnPlayerUnitChanged(this.ShipComponentsController);
            if (this.ShipComponentsController == 0) {
                x0 = this.ShipComponentsController;
                goto L_21F78EC;
            }
            Pixelfactor.IP.UI.Screens.Hud.ShipComponents.ShipComponentsController.Refresh(this.ShipComponentsController);
            this.playerUnitHasChanged = 1;
            this.oldPlayerUnit = oldUnit;
            IL2CPP_WRITE_BARRIER((this + 0x208), oldUnit); // tail call
            return;
            L_21F78EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F78F0 Offset: 0x21F78F0
        private void DialogController_DialogShown(DialogController sender, ICommsStage commsStage)
        {
            if ((*(0x3B0C610) & 1) != 0) {
                x0 = this;
                x1 = sender;
                x19 = this;
                x2 = commsStage;
                x20 = commsStage;
                goto L_21F7938;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.ICommsStage));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C610) = 1;
            L_21F7938:
            if (commsStage == 0) goto L_21F7A68;
            if (MEM16(MEM64(commsStage) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsStage);
                goto L_21F7974;
            }
            x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsStage);
            x10 = (MEM64(MEM64(commsStage) + 0xB0) + 8);
            x8 = MEM64(commsStage);
            x9 = MEM16(MEM64(commsStage) + 0x12A);
            L_21F795C:
            if (MEM64(x10 - 0x8) == x1) goto L_21F7984;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21F795C;
            }
            L_21F7974:
            il2cpp_helper_0xB00148(commsStage);
            goto L_21F7994;
            L_21F7984:
            x0 = ((x8 + (MEM32(x10) + 1)) + 0x138);
            L_21F7994:
            t1 = INDIRECT_CALL(MEM64(x0))(commsStage, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                goto L_21F7A68;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler);
                x20 = t1;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21F79E8;
            }
            x0 = t1;
            x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x20 = t1;
            x21 = &slot(typeof(UnityEngine.Object));
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_21F79D0:
            if (MEM64(x10 - 0x8) == x1) goto L_21F79F8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21F79D0;
            }
            L_21F79E8:
            il2cpp_helper_0xB00148(x20);
            goto L_21F7A08;
            L_21F79F8:
            x0 = ((x8 + (MEM32(x10) + 4)) + 0x138);
            L_21F7A08:
            t2 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t2;
                goto L_21F7A2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t2;
            L_21F7A2C:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_21F7A5C;
            if (this.SpeechModel == 0) {
                x0 = this.SpeechModel;
                goto L_21F7A68;
            }
            Pixelfactor.IP.Engine.SpeechModel.RemoveRequestsFromPilotInPast(this.SpeechModel, x20); // tail call
            return;
            L_21F7A5C:
            return;
            L_21F7A68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F7A6C Offset: 0x21F7A6C
        private void UnitSpectator_LostTarget(HudCamera sender, Unit lostTarget)
        {
            return;
        }

        // RVA: 0x21F7A70 Offset: 0x21F7A70
        public void ToggleCameraMode()
        {
            if (this.cameraMode > 2) goto L_21F7A8C;
            this.cameraMode = MEM32(0x2b4565c[this.cameraMode]);
            L_21F7A8C:
            return;
        }

        // RVA: 0x21F6894 Offset: 0x21F6894
        private void RefreshDockButton()
        {
            if ((*(0x3B0C611) & 1) != 0) {
                x19 = this;
                goto L_21F68C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C611) = 1;
            L_21F68C4:
            t1 = UnityEngine.Time.get_time();
            if (t1 <= this.nextCanDockCheck) goto L_21F699C;
            if (this.DockButton == 0) {
                x0 = this.DockButton;
                goto L_21F69AC;
            }
            t2 = UnityEngine.Component.get_gameObject(this.DockButton);
            t3 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t2;
                x21 = t3;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21F6914;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t2;
            x21 = t3;
            x22 = &slot(typeof(UnityEngine.Object));
            L_21F6914:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_21F6970;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.currentTarget;
                goto L_21F693C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.currentTarget;
            L_21F693C:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) goto L_21F6970;
            t6 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this);
            t7 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.CanRequestDockAtUnit(this, t6, this.currentTarget);
            if (x20 != 0) {
                x0 = t7;
                goto L_21F6978;
            }
            x0 = t7;
            goto L_21F69AC;
            L_21F6970:
            if (x20 == 0) {
                x0 = 0;
                goto L_21F69AC;
            }
            x0 = 0;
            L_21F6978:
            UnityEngine.GameObject.SetActive(x20, (x0 & 1));
            t8 = UnityEngine.Time.get_time();
            this.nextCanDockCheck = (t8 + ?);
            L_21F699C:
            return;
            L_21F69AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F6CDC Offset: 0x21F6CDC
        private void RefreshButtonEnabledStates()
        {
            if ((*(0x3B0C612) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper));
                goto L_21F6D2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0C612) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper));
            L_21F6D2C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.TargetInfoButton;
                x21 = this.currentTarget;
                goto L_21F6D44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.TargetInfoButton;
            x21 = this.currentTarget;
            L_21F6D44:
            t1 = Pixelfactor.IP.Engine.WorldHelper.CanShowUnitInfo(x21);
            if (x20 == 0) {
                x0 = t1;
                goto L_21F6F04;
            }
            UnityEngine.UI.Selectable.set_interactable(x20, (t1 & 1));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.MatchTargetSpeedButton;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21F6D80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.MatchTargetSpeedButton;
            x22 = &slot(typeof(UnityEngine.Object));
            L_21F6D80:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21F6DD0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.MatchTargetSpeedButton;
                x21 = this.currentTarget;
                goto L_21F6DAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.MatchTargetSpeedButton;
            x21 = this.currentTarget;
            L_21F6DAC:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if (x20 == 0) {
                x0 = t3;
                goto L_21F6F04;
            }
            UnityEngine.UI.Selectable.set_interactable(x20, (t3 & 1));
            L_21F6DD0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.EnterShipButton;
                x21 = this.currentTarget;
                goto L_21F6DE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.EnterShipButton;
            x21 = this.currentTarget;
            L_21F6DE8:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_21F6E14;
            t5 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.CanEnterUnit(this, this.currentTarget, x2);
            if (x20 != 0) {
                x0 = t5;
                goto L_21F6E1C;
            }
            x0 = t5;
            goto L_21F6F04;
            L_21F6E14:
            if (x20 == 0) {
                x0 = 0;
                goto L_21F6F04;
            }
            x0 = 0;
            L_21F6E1C:
            UnityEngine.UI.Selectable.set_interactable(x20, (x0 & 1));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.ClaimShipButton;
                x21 = this.currentTarget;
                goto L_21F6E44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.ClaimShipButton;
            x21 = this.currentTarget;
            L_21F6E44:
            t6 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t6 & 1) == 0) goto L_21F6E70;
            t7 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.CanStartClaimUnit(this, this.currentTarget, x2);
            if (x20 != 0) {
                x0 = t7;
                goto L_21F6E78;
            }
            x0 = t7;
            goto L_21F6F04;
            L_21F6E70:
            if (x20 == 0) {
                x0 = 0;
                goto L_21F6F04;
            }
            x0 = 0;
            L_21F6E78:
            UnityEngine.UI.Selectable.set_interactable(x20, (x0 & 1));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.TargetOrdersButton;
                x21 = this.currentTarget;
                goto L_21F6EA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.TargetOrdersButton;
            x21 = this.currentTarget;
            L_21F6EA0:
            t8 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t8 & 1) == 0) goto L_21F6EE0;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen) + 0xE0) != 0) {
                x19 = this.currentTarget;
                goto L_21F6ED0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen));
            x19 = this.currentTarget;
            L_21F6ED0:
            t9 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.CanShowOrdersForUnit(x19);
            if (x20 != 0) {
                x0 = t9;
                goto L_21F6EE8;
            }
            x0 = t9;
            goto L_21F6F04;
            L_21F6EE0:
            if (x20 == 0) {
                x0 = 0;
                goto L_21F6F04;
            }
            x0 = 0;
            L_21F6EE8:
            UnityEngine.UI.Selectable.set_interactable(x20, (x0 & 1)); // tail call
            return;
            L_21F6F04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F63F8 Offset: 0x21F63F8
        private void PlayerShipControl(Unit playerUnit)
        {
            if ((*(0x3B0C613) & 1) != 0) {
                x1 = playerUnit;
                x19 = playerUnit;
                x20 = this;
                goto L_21F642C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0C613) = 1;
            L_21F642C:
            t1 = Pixelfactor.IP.UI.UI.get_IsMobileDevice();
            if ((t1 & 1) == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x22 = 0x3b07000;
                goto L_21F64B0;
            }
            if (this.AllowPlayerSteering == 0) {
                x0 = t1;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x22 = 0x3b07000;
                goto L_21F64B8;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x22 = 0x3b07000;
                goto L_21F645C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x22 = 0x3b07000;
            L_21F645C:
            if (MEM8(x22 + 0xB16) != 0) goto L_21F6478;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_21F6478:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21F648C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21F648C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_21F6548;
            }
            t2 = Pixelfactor.IP.Engine.GameController.get_IsTiltControlEnabled(MEM64(MEM64(x0 + 0xB8) + 0x8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21F64B8;
            }
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.UpdateTurnFromAccelerometer(this);
            goto L_21F64B8;
            L_21F64B0:
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.UpdateAutoTurn(this);
            L_21F64B8:
            t3 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_AutoTurnEnabled(x0);
            if ((t3 & 1) == 0) goto L_21F64C8;
            if (this.autoTurnAngularArrived == 0) goto L_21F6520;
            L_21F64C8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_21F64D8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_21F64D8:
            if (MEM8(x22 + 0xB16) != 0) goto L_21F64F4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_21F64F4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21F6508;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21F6508:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_21F6548;
            }
            t4 = Pixelfactor.IP.Engine.GameController.get_IsTiltControlEnabled(MEM64(MEM64(x0 + 0xB8) + 0x8));
            if ((t4 & 1) == 0) goto L_21F6530;
            L_21F6520:
            return;
            L_21F6530:
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.MoveDesiredTurnToZero(this, playerUnit); // tail call
            return;
            L_21F6548:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F69B0 Offset: 0x21F69B0
        private void RefreshCommsButtonVisibility()
        {
            local_8 = 0;
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.ShouldShowCommsButton(this, (sp + 8));
            if (this.CommsButton == 0) {
                x0 = t1;
                goto L_21F6A20;
            }
            t2 = UnityEngine.Component.get_gameObject(this.CommsButton);
            if (t2 == 0) {
                x0 = t2;
                goto L_21F6A20;
            }
            t3 = UnityEngine.GameObject.get_activeSelf(t2);
            if (((t1 ^ t3) & 1) == 0) goto L_21F6A14;
            if (this.CommsButton == 0) {
                x0 = this.CommsButton;
                goto L_21F6A20;
            }
            t4 = UnityEngine.Component.get_gameObject(this.CommsButton);
            if (t4 == 0) {
                x0 = t4;
                goto L_21F6A20;
            }
            UnityEngine.GameObject.SetActive(t4, (t1 & 1));
            L_21F6A14:
            return;
            L_21F6A20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F6A24 Offset: 0x21F6A24
        private void UpdateSpeedLabelText()
        {
            if ((*(0x3B0C614) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21F6A70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C614) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21F6A70:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.SpdLabel;
                goto L_21F6A84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.SpdLabel;
            L_21F6A84:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21F6CC0;
            t2 = UnityEngine.Time.get_time();
            if (t2 <= (this.lastSpeedLabelUpdate + *(0x2B455F0))) goto L_21F6CC0;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen);
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen));
                goto L_21F6AD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen));
            x0 = typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen);
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen));
            L_21F6AD4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21F6CD8;
            }
            System.Text.StringBuilder.set_Length(MEM64(MEM64(x0 + 0xB8) + 0x10), 0);
            t3 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_21F6CD8;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(t3 + 0xC0);
                goto L_21F6B10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(t3 + 0xC0);
            L_21F6B10:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_21F6C0C;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_21F6B38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_21F6B38:
            if (x21 == 0) goto L_21F6CD8;
            UnityEngine.Rigidbody.get_velocity(x21);
            if (*(0x3B067B8) != 0) {
                f10 = f0;
                f8 = f1;
                f9 = f2;
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21F6B7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B067B8) = 1;
            f10 = f0;
            f8 = f1;
            f9 = f2;
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            L_21F6B7C:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x21 = &slot(typeof(System.Math));
                goto L_21F6B94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            x21 = &slot(typeof(System.Math));
            L_21F6B94:
            if (*(0x3B06C10) != 0) {
                f8 = ((f9 * f9) + ((f10 * f10) + (f8 * f8)));
                goto L_21F6BC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06C10) = 1;
            f8 = ((f9 * f9) + ((f10 * f10) + (f8 * f8)));
            L_21F6BC8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f9 = sqrt(f8);
                x0 = MEM64(x21);
                goto L_21F6BDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f9 = sqrt(f8);
            L_21F6BDC:
            t5 = modf((sp + 8));
            if (f9 >= 0) {
                f8 = ((int)(f9));
                x0 = t5;
                goto L_21F6C2C;
            }
            if (f0 != ?) {
                f1 = ?;
                f8 = ((int)(f9));
                x0 = t5;
                goto L_21F6C58;
            }
            f0 = local_8;
            f1 = ?;
            x0 = t5;
            goto L_21F6C40;
            L_21F6C0C:
            if (this.SpdLabel == 0) {
                x0 = this.SpdLabel;
                goto L_21F6CD8;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(this.SpdLabel) + 0x558))(this.SpdLabel, 0, MEM64(MEM64(this.SpdLabel) + 0x560), x3, x4, x5, x6, x7);
            goto L_21F6CB4;
            L_21F6C2C:
            if (f0 != ?) {
                f1 = ?;
                goto L_21F6C68;
            }
            f0 = local_8;
            f1 = ?;
            L_21F6C40:
            if (x20 != 0) {
                f0 = ((((int)(f0)) & 1) == 0 ? f0 : (f0 + f1));
                goto L_21F6C74;
            }
            goto L_21F6CD8;
            L_21F6C58:
            if (x20 != 0) {
                f0 = ((int)((f8 + f1)));
                goto L_21F6C74;
            }
            goto L_21F6CD8;
            L_21F6C68:
            if (x20 == 0) goto L_21F6CD8;
            f0 = ((int)((f8 + f1)));
            L_21F6C74:
            System.Text.StringBuilder.Append(x20, (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0))));
            if (this.SpdLabel == 0) {
                x0 = this.SpdLabel;
                goto L_21F6CD8;
            }
            TMPro.TMP_Text.SetText(this.SpdLabel, MEM64(MEM64(MEM64(x22) + 0xB8) + 0x10));
            L_21F6CB4:
            t7 = UnityEngine.Time.get_time();
            this.lastSpeedLabelUpdate = t7;
            L_21F6CC0:
            return;
            L_21F6CD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F6610 Offset: 0x21F6610
        private void UpdateAutoTurnSprite()
        {
            if ((*(0x3B0C615) & 1) != 0) {
                x19 = this;
                goto L_21F6654;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponent<Renderer>()));
            IL2CPP_RUNTIME_CLASS_INIT("_Cutoff" /* string literal */);
            *(0x3B0C615) = 1;
            L_21F6654:
            if (this.autoTurnAngularArrived == 0) {
                f12 = abs(this.desiredBearing);
                goto L_21F666C;
            }
            f12 = abs(this.desiredBearing);
            x20 = 0;
            goto L_21F6678;
            L_21F666C:
            x20 = (f12 > this.TurnSpriteThreshold ? 1 : 0);
            L_21F6678:
            if (this.TurnSpriteRoot == 0) {
                x0 = this.TurnSpriteRoot;
                goto L_21F6890;
            }
            t1 = UnityEngine.GameObject.get_gameObject(this.TurnSpriteRoot);
            if (t1 == 0) {
                x0 = t1;
                goto L_21F6890;
            }
            UnityEngine.GameObject.SetActive(t1, x20);
            if (x20 == 0) goto L_21F6878;
            t2 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_21F6890;
            }
            t3 = UnityEngine.Component.get_transform(t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_21F6890;
            }
            UnityEngine.Transform.get_position(t3);
            t4 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_21F6890;
            }
            t5 = UnityEngine.Component.get_transform(t4);
            if (t5 == 0) {
                x0 = t5;
                goto L_21F6890;
            }
            UnityEngine.Transform.get_rotation(t5);
            UnityEngine.Quaternion.Internal_ToEulerRad(0);
            t6 = UnityEngine.Quaternion.Internal_MakePositive(0);
            if (MEM64(this[(this.desiredBearing > 0 ? 0x240 : 0x238)]) == 0) {
                x0 = t6;
                goto L_21F6890;
            }
            t7 = UnityEngine.GameObject.GetComponent<object>(MEM64(this[(this.desiredBearing > 0 ? 0x240 : 0x238)]));
            if (t7 == 0) {
                x0 = t7;
                goto L_21F6890;
            }
            t8 = UnityEngine.Renderer.get_material(t7);
            if (t8 == 0) {
                x0 = t8;
                goto L_21F6890;
            }
            UnityEngine.Material.SetFloat(t8, "_Cutoff" /* string literal */, 0);
            t9 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this);
            if (t9 == 0) {
                x0 = t9;
                goto L_21F6890;
            }
            if (MEM64(t9 + 0xE0) == 0) {
                x0 = MEM64(t9 + 0xE0);
                goto L_21F6890;
            }
            t10 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(t9 + 0xE0));
            t11 = UnityEngine.GameObject.get_transform(MEM64(this[(this.desiredBearing > 0 ? 0x240 : 0x238)]));
            if (t11 == 0) {
                x0 = t11;
                goto L_21F6890;
            }
            UnityEngine.Transform.set_localScale(t11, 0);
            t12 = UnityEngine.GameObject.get_transform(MEM64(this[(this.desiredBearing > 0 ? 0x240 : 0x238)]));
            if (t12 == 0) {
                x0 = t12;
                goto L_21F6890;
            }
            UnityEngine.Transform.set_position(t12, 0);
            t13 = UnityEngine.GameObject.get_transform(MEM64(this[(this.desiredBearing > 0 ? 0x240 : 0x238)]));
            if (t13 == 0) {
                x0 = t13;
                goto L_21F6890;
            }
            UnityEngine.Transform.set_localEulerAngles(t13, 0);
            t14 = UnityEngine.GameObject.get_gameObject(MEM64(this[(this.desiredBearing > 0 ? 0x240 : 0x238)]));
            if (t14 == 0) {
                x0 = t14;
                goto L_21F6890;
            }
            UnityEngine.GameObject.SetActive(t14, 1);
            if (MEM64(this[(this.desiredBearing > 0 ? 0x238 : 0x240)]) == 0) goto L_21F6890;
            t15 = UnityEngine.GameObject.get_gameObject(MEM64(this[(this.desiredBearing > 0 ? 0x238 : 0x240)]));
            if (t15 == 0) {
                x0 = t15;
                goto L_21F6890;
            }
            UnityEngine.GameObject.SetActive(t15, 0); // tail call
            return;
            L_21F6878:
            return;
            L_21F6890:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F3EE0 Offset: 0x21F3EE0
        private bool SetCurrentTargetToTargetAtMouse(Vector3 touchPosition)
        {
            if ((*(0x3B0C616) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = touchPosition;
                x19 = this;
                goto L_21F3F24;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C616) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            L_21F3F24:
            if (this.TargetInScreenSelector == 0) {
                x0 = this.TargetInScreenSelector;
                goto L_21F4004;
            }
            t1 = Pixelfactor.IP.UI.Screens.Hud.Targeting.TargetInScreenSelector.GetTargetAtScreenPos(this.TargetInScreenSelector, this.currentTarget, x2);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21F3F60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_21F3F60:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21F3F80;
            t3 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.IsUnitValidAsCurrentTarget(t2, x20);
            if ((t3 & 1) == 0) goto L_21F3FE8;
            L_21F3F80:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.currentTarget;
                goto L_21F3F94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.currentTarget;
            L_21F3F94:
            t4 = UnityEngine.Object.op_Inequality(x21, x20);
            if ((t4 & 1) == 0) goto L_21F3FE8;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_21F3FB8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_21F3FB8:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) != 0) goto L_21F3FD4;
            if (this.AllowDeselectTargetWithMouse == 0) goto L_21F3FE8;
            L_21F3FD4:
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.set_CurrentTarget(this, x20);
            x0 = 1;
            goto L_21F3FEC;
            L_21F3FE8:
            x0 = 0;
            L_21F3FEC:
            return x0;
            L_21F4004:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F880C Offset: 0x21F880C
        private void playerTarget_Killed(Unit sender, DestroyedUnitArgs args)
        {
        }

        // RVA: 0x21F8810 Offset: 0x21F8810
        public void ClearTarget()
        {
            if ((*(0x3B0C617) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21F8844;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C617) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21F8844:
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t1;
                goto L_21F8868;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t1;
            L_21F8868:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21F8890;
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.set_CurrentTarget(this, 0); // tail call
            return;
            L_21F8890:
            return;
        }

        // RVA: 0x21F0D34 Offset: 0x21F0D34
        public void ClearTargetIfInvalid()
        {
            if ((*(0x3B0C618) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21F0D68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C618) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21F0D68:
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t1;
                goto L_21F0D8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t1;
            L_21F0D8C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21F0DD4;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.currentTarget;
                goto L_21F0DB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.currentTarget;
            L_21F0DB4:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_21F0DD4;
            t4 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.IsUnitValidAsCurrentTarget(t3, this.currentTarget);
            if ((t4 & 1) == 0) goto L_21F0DE0;
            L_21F0DD4:
            return;
            L_21F0DE0:
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.set_CurrentTarget(this, 0); // tail call
            return;
        }

        // RVA: 0x21F889C Offset: 0x21F889C
        public bool IsCurrentTargetValid()
        {
            return Pixelfactor.IP.UI.Screens.Hud.HudScreen.IsUnitValidAsCurrentTarget(this, this.currentTarget); // tail call
        }

        // RVA: 0x21F8214 Offset: 0x21F8214
        public bool IsUnitValidAsCurrentTarget(Unit unit)
        {
            if ((*(0x3B0C619) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21F828C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C619) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21F828C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_21F829C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_21F829C:
            t1 = UnityEngine.Object.op_Equality(unit, 0);
            if ((t1 & 1) != 0) goto L_21F8364;
            if (unit == 0) {
                x0 = t1;
                goto L_21F8808;
            }
            if (MEM8(unit + 0x30) == 0) goto L_21F8364;
            if (MEM64(unit + 0x20) == 0) {
                x0 = MEM64(unit + 0x20);
                goto L_21F8808;
            }
            t2 = Pixelfactor.IP.Engine.Sector.get_IsActive(MEM64(unit + 0x20));
            if ((t2 & 1) == 0) goto L_21F8364;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = MEM64(unit + 0x20);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21F82EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = MEM64(unit + 0x20);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21F82EC:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_21F830C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_21F830C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_21F8320;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_21F8320:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21F8808;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t3 == 0) {
                x0 = t3;
                goto L_21F8808;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(t3 + 0x20);
                goto L_21F8350;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(t3 + 0x20);
            L_21F8350:
            t4 = UnityEngine.Object.op_Inequality(x20, x21);
            if ((t4 & 1) == 0) goto L_21F8388;
            L_21F8364:
            x0 = 0;
            L_21F8368:
            return x0;
            L_21F8388:
            t5 = Pixelfactor.IP.Engine.Unit.get_IsDiscoverableType(unit);
            if ((t5 & 1) == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x24 = 0x3b07000;
                goto L_21F8498;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x24 = 0x3b07000;
                goto L_21F83B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x24 = 0x3b07000;
            L_21F83B4:
            if (MEM8(x23 + 0x7FB) != 0) goto L_21F83D0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_21F83D0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_21F83E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_21F83E4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21F8808;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t6 == 0) {
                x0 = t6;
                goto L_21F8808;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(t6 + 0xA0);
                goto L_21F8414;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(t6 + 0xA0);
            L_21F8414:
            if (MEM8(x24 + 0xB16) != 0) goto L_21F8430;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x24 + 0xB16) = 1;
            L_21F8430:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21F8444;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21F8444:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21F8808;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_21F8808;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x120) == 0) goto L_21F8808;
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), methodof(System.Nullable<float>..ctor()));
            if (x20 == 0) goto L_21F8808;
            t7 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsUnitDiscoveredOrOwned(x20, unit, 0);
            if ((t7 & 1) == 0) goto L_21F8364;
            L_21F8498:
            t8 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t8 == 8) {
                x0 = 1;
                goto L_21F8368;
            }
            if (t8 == 0x10) {
                x0 = 1;
                goto L_21F8368;
            }
            if (t8 == 0x800) {
                x0 = 1;
                goto L_21F8368;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_21F84D4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_21F84D4:
            if (MEM8(x23 + 0x7FB) != 0) goto L_21F84F0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_21F84F0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_21F8504;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_21F8504:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21F8808;
            }
            t9 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            t10 = Pixelfactor.IP.Engine.Unit.IsTargettable(unit, t9);
            if ((t10 & 1) == 0) goto L_21F8364;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_21F853C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_21F853C:
            if (MEM8(x23 + 0x7FB) != 0) goto L_21F8558;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_21F8558:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_21F856C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_21F856C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21F8808;
            }
            t11 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x20 = t11;
                goto L_21F85A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x20 = t11;
            L_21F85A0:
            t12 = Pixelfactor.IP.Engine.UnitExtensions.HasSameRootUnitAs(unit, x20);
            if ((t12 & 1) != 0) goto L_21F8364;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_21F85C4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_21F85C4:
            if (MEM8(x24 + 0xB16) != 0) goto L_21F85E0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x24 + 0xB16) = 1;
            L_21F85E0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21F85F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21F85F4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21F8808;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_21F8808;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) == 0) goto L_21F8808;
            if (MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0xD8) == 0) goto L_21F8800;
            t13 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsStaticOrTreatAsStatic(unit);
            if ((t13 & 1) != 0) goto L_21F8800;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_21F8638;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_21F8638:
            if (MEM8(x23 + 0x7FB) != 0) goto L_21F8654;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_21F8654:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_21F8668;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_21F8668:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21F8808;
            }
            t14 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t14 == 0) {
                x0 = t14;
                goto L_21F8808;
            }
            t15 = INDIRECT_CALL(MEM64(MEM64(t14) + 0x1B8))(t14, MEM64(MEM64(t14) + 0x1C0), x2, x3, x4, x5, x6, x7);
            t16 = INDIRECT_CALL(MEM64(MEM64(unit) + 0x1B8))(unit, MEM64(MEM64(unit) + 0x1C0), x2, x3, x4, x5, x6, x7);
            t17 = Pixelfactor.Maths.GetDistanceIgnoreY(0, x1);
            if (MEM8(x23 + 0x7FB) != 0) {
                f8 = t17;
                goto L_21F86E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            f8 = t17;
            L_21F86E8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_21F86FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_21F86FC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21F8808;
            }
            t18 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            t19 = Pixelfactor.IP.Engine.Factions.FactionIntelProcessor.IsTargetOutOfDetectionRange(t18, unit, 0);
            if ((t19 & 1) == 0) goto L_21F8800;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_21F8734;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_21F8734:
            if (MEM8(x23 + 0x7FB) != 0) goto L_21F8750;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_21F8750:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_21F8764;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_21F8764:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21F8808;
            }
            t20 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t20 == 0) {
                x0 = t20;
                goto L_21F8808;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(t20 + 0xA0);
                goto L_21F8794;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(t20 + 0xA0);
            L_21F8794:
            if (MEM8(x24 + 0xB16) != 0) goto L_21F87B0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x24 + 0xB16) = 1;
            L_21F87B0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21F87C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21F87C4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21F8808;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_21F8808;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x120) == 0) goto L_21F8808;
            if (x20 == 0) goto L_21F8808;
            Pixelfactor.IP.Engine.Factions.FactionIntel.ChangeTimeOfDiscovery(x20, unit, 0);
            L_21F8800:
            x0 = 1;
            goto L_21F8368;
            L_21F8808:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F3078 Offset: 0x21F3078
        private void UpdateTargetMenuButtonEnabled()
        {
            if ((*(0x3B0C61A) & 1) != 0) {
                x19 = &slot(typeof(UnityEngine.Object));
                x20 = this;
                goto L_21F30AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C61A) = 1;
            x19 = &slot(typeof(UnityEngine.Object));
            L_21F30AC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x19 = this.TargetMenuButton;
                x20 = this.currentTarget;
                goto L_21F30C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x19 = this.TargetMenuButton;
            x20 = this.currentTarget;
            L_21F30C4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if (x19 == 0) {
                x0 = t1;
                goto L_21F30F0;
            }
            UnityEngine.UI.Selectable.set_interactable(x19, (t1 & 1)); // tail call
            return;
            L_21F30F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F4844 Offset: 0x21F4844
        private void TrySetCompassToUnit(Unit unit)
        {
            if ((*(0x3B0C61B) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21F4880;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C61B) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21F4880:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.UnitCompass;
                goto L_21F4894;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.UnitCompass;
            L_21F4894:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_21F48C8;
            if (this.UnitCompass == 0) {
                x0 = this.UnitCompass;
                goto L_21F48D8;
            }
            MEM64(this.UnitCompass + 0x90) = unit;
            IL2CPP_WRITE_BARRIER((this.UnitCompass + 0x90), unit); // tail call
            return;
            L_21F48C8:
            return;
            L_21F48D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F52C8 Offset: 0x21F52C8
        private bool AutoTurnBearingAboveThreshold()
        {
            return (abs(this.desiredBearing) > *(0x2ADDD84) ? 1 : 0);
        }

        // RVA: 0x21F526C Offset: 0x21F526C
        private void UpdateAutoTurnDesiredBearing()
        {
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_21F52C4;
            }
            t2 = UnityEngine.Component.get_transform(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_21F52C4;
            }
            UnityEngine.Transform.get_localEulerAngles(t2);
            t3 = Pixelfactor.Maths.WrapValue(0, x1, x2);
            this.desiredBearing = t3;
            return;
            L_21F52C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F88A4 Offset: 0x21F88A4
        private void AutoTurnAngularArrive()
        {
            if ((*(0x3B0C61C) & 1) != 0) {
                x19 = this;
                goto L_21F88D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C61C) = 1;
            L_21F88D4:
            this.newDesiredTurn = 0;
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.ClearDesiredTurn(this);
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_21F89D4;
            }
            if (MEM64(t1 + 0x70) == 0) {
                x0 = t1;
                goto L_21F89D4;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(t1 + 0x70) + 0xC8);
                goto L_21F8910;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(t1 + 0x70) + 0xC8);
            L_21F8910:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21F8944;
            t3 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_21F89D4;
            }
            if (MEM64(t3 + 0x70) == 0) {
                x0 = t3;
                goto L_21F89D4;
            }
            if (MEM64(MEM64(t3 + 0x70) + 0xC8) == 0) {
                x0 = t3;
                goto L_21F89D4;
            }
            MEM32(MEM64(MEM64(t3 + 0x70) + 0xC8) + 0x18) = 0;
            L_21F8944:
            if (this.autoTurnAngularArrived == 1) goto L_21F8958;
            this.autoTurnAngularArrived = 1;
            L_21F8958:
            t4 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_21F89D4;
            }
            t5 = UnityEngine.Component.get_transform(t4);
            if (t5 == 0) {
                x0 = t5;
                goto L_21F89D4;
            }
            UnityEngine.Transform.get_forward(t5);
            t6 = Pixelfactor.IP.Engine.Unit.GetYBearing(0);
            t7 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this);
            if (t7 == 0) {
                x0 = t7;
                goto L_21F89D4;
            }
            t8 = UnityEngine.Component.get_transform(t7);
            t9 = UnityEngine.Quaternion.Internal_FromEulerRad(0);
            if (t8 == 0) {
                x0 = t9;
                goto L_21F89D4;
            }
            UnityEngine.Transform.set_localRotation(t8, 0); // tail call
            return;
            L_21F89D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F7E00 Offset: 0x21F7E00
        private void UpdateTurnFromAccelerometer()
        {
            if ((*(0x3B0C61D) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21F7E3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0C61D) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21F7E3C:
            UnityEngine.Input.get_acceleration();
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                f8 = f0;
                goto L_21F7E58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            f8 = f0;
            L_21F7E58:
            if (*(0x3B07B16) != 0) {
                x22 = 0x3b07000;
                goto L_21F7E78;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x22 = 0x3b07000;
            L_21F7E78:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21F7E8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21F7E8C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21F7FA4;
            if ((f8 - MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x3E8)) == 0) {
                f8 = 0;
                goto L_21F7F60;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                f9 = (f8 - MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x3E8));
                goto L_21F7EB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            f9 = (f8 - MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x3E8));
            L_21F7EB8:
            if (MEM8(x22 + 0xB16) != 0) goto L_21F7ED4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_21F7ED4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x21 = MEM64(x20);
                goto L_21F7EEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x21 = MEM64(x20);
            L_21F7EEC:
            if (MEM64(MEM64(x21 + 0xB8) + 0x8) == 0) goto L_21F7FA4;
            t1 = powf(abs(f9), MEM32(MEM64(MEM64(x21 + 0xB8) + 0x8) + 0x418));
            if (MEM8(x22 + 0xB16) != 0) {
                f8 = t1;
                f9 = (f9 >= 0 ? ? : ?);
                goto L_21F7F34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x22 + 0xB16) = 1;
            f8 = t1;
            f9 = (f9 >= 0 ? ? : ?);
            x21 = MEM64(x20);
            L_21F7F34:
            if (MEM32(x21 + 0xE0) != 0) goto L_21F7F48;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x21);
            x21 = MEM64(x20);
            L_21F7F48:
            if (MEM64(MEM64(x21 + 0xB8) + 0x8) == 0) goto L_21F7FA4;
            f8 = ((f9 * f8) * MEM32(MEM64(MEM64(x21 + 0xB8) + 0x8) + 0x41C));
            L_21F7F60:
            t2 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_21F7FA4;
            }
            if (MEM64(t2 + 0x70) == 0) {
                x0 = t2;
                goto L_21F7FA4;
            }
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.GetNewShipDesiredTurn(this, x1);
            if (MEM64(MEM64(t2 + 0x70) + 0xC8) == 0) goto L_21F7FA4;
            Pixelfactor.IP.Engine.ActiveUnitShip.set_DesiredTurn(MEM64(MEM64(t2 + 0x70) + 0xC8), 0); // tail call
            return;
            L_21F7FA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F89D8 Offset: 0x21F89D8
        private float GetNewShipDesiredTurn(float turn)
        {
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_21F8A38;
            }
            if (MEM64(t1 + 0x70) == 0) {
                x0 = t1;
                goto L_21F8A38;
            }
            if (MEM64(MEM64(t1 + 0x70) + 0xC8) == 0) {
                x0 = t1;
                goto L_21F8A38;
            }
            t2 = UnityEngine.Time.get_deltaTime();
            return x0;
            L_21F8A38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F7C64 Offset: 0x21F7C64
        private void UpdateAutoTurn()
        {
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_21F7DFC;
            }
            if (MEM8(t1 + 0xB1) == 0) goto L_21F7C90;
            if (this.autoTurnAngularArrived == 0) {
                x20 = this;
                goto L_21F7CA4;
            }
            L_21F7C90:
            return;
            L_21F7CA4:
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.UpdateAutoTurnDesiredBearing(this);
            t2 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_21F7DFC;
            }
            if (MEM64(t2 + 0x70) == 0) {
                x0 = t2;
                goto L_21F7DFC;
            }
            if (MEM64(MEM64(t2 + 0x70) + 0xC8) == 0) {
                x0 = t2;
                goto L_21F7DFC;
            }
            t3 = UnityEngine.Time.get_deltaTime();
            if (abs((this.desiredBearing + (MEM32(MEM64(MEM64(t2 + 0x70) + 0xC8) + 0x18) * t3))) >= 0) {
                x19 = MEM64(MEM64(t2 + 0x70) + 0xC8);
                goto L_21F7D04;
            }
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.AutoTurnAngularArrive(this);
            f8 = this.newDesiredTurn;
            x19 = MEM64(MEM64(t2 + 0x70) + 0xC8);
            goto L_21F7D7C;
            L_21F7D04:
            t4 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_21F7DFC;
            }
            if (MEM64(t4 + 0x88) == 0) {
                x0 = t4;
                goto L_21F7DFC;
            }
            t5 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_21F7DFC;
            }
            if (MEM64(t5 + 0x88) == 0) {
                x0 = t5;
                goto L_21F7DFC;
            }
            t6 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t6 == 0) {
                x0 = t6;
                goto L_21F7DFC;
            }
            t7 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(t6);
            if (t7 == 0) {
                x0 = t7;
                goto L_21F7DFC;
            }
            t8 = Pixelfactor.IP.Engine.NpcPilot.ApplyDesiredBearing(0, x1, x2, x3, x4);
            this.newDesiredTurn = t8;
            f8 = t8;
            L_21F7D7C:
            if (MEM32(x19 + 0x1C) == f8) goto L_21F7C90;
            t9 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t9 == 0) {
                x0 = t9;
                goto L_21F7DFC;
            }
            t10 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(t9);
            if (t10 == 0) {
                x0 = t10;
                goto L_21F7DFC;
            }
            t11 = UnityEngine.Time.get_deltaTime();
            if (f1 <= (MEM32(t10 + 0x338) * t11)) goto L_21F7DDC;
            f8 = (MEM32(x19 + 0x1C) + (((f8 - MEM32(x19 + 0x1C)) >= 0 ? ? : ?) * (MEM32(t10 + 0x338) * t11)));
            L_21F7DDC:
            Pixelfactor.IP.Engine.ActiveUnitShip.set_DesiredTurn(x19, 0); // tail call
            return;
            L_21F7DFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F8A3C Offset: 0x21F8A3C
        private void EnterCurrentTarget()
        {
            if ((*(0x3B0C61E) & 1) != 0) {
                x19 = this;
                goto L_21F8A68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C61E) = 1;
            L_21F8A68:
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.CanEnterUnit(this, this.currentTarget, x2);
            if ((t1 & 1) == 0) goto L_21F8B00;
            t2 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_21F8B0C;
            }
            Pixelfactor.IP.Engine.EngineASX.ChangePlayerUnit(t2, this.currentTarget);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21F8AB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21F8AB0:
            if (*(0x3B067FB) != 0) goto L_21F8AD0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21F8AD0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21F8AE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21F8AE4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21F8B0C;
            }
            Pixelfactor.IP.Engine.EngineASX.PlayChangeShipAudio(MEM64(MEM64(x0 + 0xB8) + 0x10)); // tail call
            return;
            L_21F8B00:
            return;
            L_21F8B0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F8B10 Offset: 0x21F8B10
        private void StartClaimCurrentTarget()
        {
            if ((*(0x3B0C61F) & 1) != 0) {
                x19 = this;
                goto L_21F8B44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C61F) = 1;
            L_21F8B44:
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.CanStartClaimUnit(this, this.currentTarget, x2);
            if ((t1 & 1) == 0) goto L_21F8C7C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21F8B70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21F8B70:
            if (*(0x3B067FB) != 0) {
                x24 = 0x3b06000;
                goto L_21F8B90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x24 = 0x3b06000;
            L_21F8B90:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21F8BA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21F8BA4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21F8C90;
            if (MEM8(x24 + 0x7FB) != 0) {
                x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x28);
                x22 = this.currentTarget;
                goto L_21F8BD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x24 + 0x7FB) = 1;
            x0 = MEM64(x20);
            x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x28);
            x22 = this.currentTarget;
            L_21F8BD4:
            if (MEM32(x0 + 0xE0) != 0) goto L_21F8BE4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_21F8BE4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21F8C90;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM8(x24 + 0x7FB) != 0) {
                x23 = t2;
                goto L_21F8C18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            x23 = t2;
            L_21F8C18:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21F8C2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21F8C2C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21F8C90;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x21 == 0) {
                x0 = t3;
                goto L_21F8C90;
            }
            Pixelfactor.IP.Engine.Claiming.ClaimController.GetOrStartClaim(x21, x22, x23, t3);
            if (this.TargetInfoUI == 0) {
                x0 = this.TargetInfoUI;
                goto L_21F8C90;
            }
            Pixelfactor.IP.UI.UnitInfoUI.Invalidate(this.TargetInfoUI); // tail call
            return;
            L_21F8C7C:
            return;
            L_21F8C90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F7A90 Offset: 0x21F7A90
        private bool CanEnterUnit(Unit unit, float distance)
        {
            if ((*(0x3B0C620) & 1) != 0) {
                f8 = f0;
                x1 = unit;
                x19 = unit;
                x2 = distance;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper));
                goto L_21F7AD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0C620) = 1;
            f8 = f0;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper));
            L_21F7AD4:
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t1;
                goto L_21F7AF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t1;
            L_21F7AF4:
            return Pixelfactor.IP.Engine.WorldHelper.CanEnterUnit(x20, unit, 0); // tail call
        }

        // RVA: 0x21F7B18 Offset: 0x21F7B18
        private bool CanStartClaimUnit(Unit unit, float distance)
        {
            if ((*(0x3B0C621) & 1) != 0) {
                f8 = f0;
                x0 = this;
                x1 = unit;
                x19 = unit;
                x2 = distance;
                x20 = this;
                goto L_21F7B54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C621) = 1;
            f8 = f0;
            L_21F7B54:
            if (unit == 0) goto L_21F7C60;
            if (MEM64(unit + 0xE0) == 0) {
                x0 = MEM64(unit + 0xE0);
                goto L_21F7C60;
            }
            t1 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(unit + 0xE0));
            t2 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_21F7C60;
            }
            t3 = Pixelfactor.IP.Engine.Unit.GetRootUnit(t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_21F7C60;
            }
            if (MEM64(t3 + 0xE0) == 0) {
                x0 = MEM64(t3 + 0xE0);
                goto L_21F7C60;
            }
            t4 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(t3 + 0xE0));
            t5 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_21F7C60;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(t5);
            if (t6 == 0) {
                x0 = t6;
                goto L_21F7C60;
            }
            if (((f8 - t1) - t4) >= 0) goto L_21F7C48;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21F7BE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21F7BE0:
            if (*(0x3B067FB) != 0) goto L_21F7C00;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21F7C00:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21F7C14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21F7C14:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21F7C60;
            }
            t7 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            return Pixelfactor.IP.Engine.Claiming.ClaimUnitHelper.CanStartNewClaim(unit, t7); // tail call
            L_21F7C48:
            return 0;
            L_21F7C60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F5EA8 Offset: 0x21F5EA8
        public void ApplyShieldsDisplayType()
        {
            if ((*(0x3B0C622) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21F5EDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0C622) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21F5EDC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21F5EEC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21F5EEC:
            if (*(0x3B07B16) != 0) goto L_21F5F0C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_21F5F0C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21F5F20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21F5F20:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21F5FE8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_21F5FE8;
            if (MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x19) == 0) goto L_21F5F88;
            this.PlayerConditionController = this.ScreenSpaceConditionController;
            IL2CPP_WRITE_BARRIER((this + 0x218), this.ScreenSpaceConditionController);
            if (this.ScreenSpaceConditionController == 0) {
                x0 = this.ScreenSpaceConditionController;
                goto L_21F5FE8;
            }
            t1 = UnityEngine.Component.get_gameObject(this.ScreenSpaceConditionController);
            if (t1 == 0) {
                x0 = t1;
                goto L_21F5FE8;
            }
            UnityEngine.GameObject.SetActive(t1, 1);
            if (this.WorldSpaceConditionController == 0) {
                x0 = this.WorldSpaceConditionController;
                goto L_21F5FE8;
            }
            t2 = UnityEngine.Component.get_gameObject(this.WorldSpaceConditionController);
            if (t2 == 0) {
                x0 = t2;
                goto L_21F5FE8;
            }
            x0 = t2;
            x1 = 0;
            goto L_21F5FD0;
            L_21F5F88:
            this.PlayerConditionController = this.WorldSpaceConditionController;
            IL2CPP_WRITE_BARRIER((this + 0x218), this.WorldSpaceConditionController);
            if (this.ScreenSpaceConditionController == 0) {
                x0 = this.ScreenSpaceConditionController;
                goto L_21F5FE8;
            }
            t3 = UnityEngine.Component.get_gameObject(this.ScreenSpaceConditionController);
            if (t3 == 0) {
                x0 = t3;
                goto L_21F5FE8;
            }
            UnityEngine.GameObject.SetActive(t3, 0);
            if (this.WorldSpaceConditionController == 0) {
                x0 = this.WorldSpaceConditionController;
                goto L_21F5FE8;
            }
            t4 = UnityEngine.Component.get_gameObject(this.WorldSpaceConditionController);
            if (t4 == 0) {
                x0 = t4;
                goto L_21F5FE8;
            }
            x0 = t4;
            x1 = 1;
            L_21F5FD0:
            UnityEngine.GameObject.SetActive(x0, x1);
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.UpdateConditionControllerWithCurrentUnit(this); // tail call
            return;
            L_21F5FE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F8C94 Offset: 0x21F8C94
        public override void OnNavigateBackFromEscapeKey()
        {
            if ((*(0x3B0C623) & 1) != 0) {
                x0 = this;
                goto L_21F8CBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C623) = 1;
            L_21F8CBC:
            if (*(0x3B067FC) != 0) goto L_21F8CDC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21F8CDC:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21F8D70;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21F8D10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21F8D10:
            if (*(0x3B067FB) != 0) goto L_21F8D30;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21F8D30:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21F8D44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21F8D44:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21F8D70;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_IsPaused(MEM64(MEM64(x0 + 0xB8) + 0x10));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowPauseMenu(x19, (t1 & 1)); // tail call
            return;
            L_21F8D70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F8D74 Offset: 0x21F8D74
        public override bool ShouldShowDockHeader()
        {
            if ((*(0x3B0C624) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21F8DB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0C624) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21F8DB4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21F8DC4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21F8DC4:
            if (*(0x3B067FB) != 0) goto L_21F8DE4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21F8DE4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21F8DF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21F8DF8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21F8EB4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_21F8EB4;
            }
            t1 = Pixelfactor.IP.Engine.WorldBase.get_Permissions(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            if (t1 == 0) {
                x0 = t1;
                goto L_21F8EB4;
            }
            if (MEM8(t1 + 0x30) == 0) goto L_21F8E9C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21F8E38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21F8E38:
            if (*(0x3B07B16) != 0) goto L_21F8E58;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_21F8E58:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21F8E6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21F8E6C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21F8EB4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_21F8EB4;
            if (MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x21) == 0) goto L_21F8EA4;
            return Pixelfactor.IP.UI.EngineScreen.ShouldShowDockHeader(this); // tail call
            L_21F8E9C:
            x0 = 1;
            goto L_21F8EA8;
            L_21F8EA4:
            x0 = 0;
            L_21F8EA8:
            return x0;
            L_21F8EB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F5B54 Offset: 0x21F5B54
        public void RefreshHudPadder()
        {
            if ((*(0x3B0C625) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21F5B8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C625) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21F5B8C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21F5BA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21F5BA0:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21F5C28;
            if (this.Padder == 0) {
                x0 = this.Padder;
                goto L_21F5C38;
            }
            UnityEngine.RectTransform.get_anchoredPosition(this.Padder);
            t1 = INDIRECT_CALL(MEM64(this.instance + 0x298))(this, MEM64(this.instance + 0x2A0), x2, x3, x4, x5, x6, x7);
            if (this.Padder == 0) {
                x0 = t1;
                goto L_21F5C38;
            }
            UnityEngine.RectTransform.set_anchoredPosition(this.Padder, 0);
            if (this.Padder == 0) {
                x0 = this.Padder;
                goto L_21F5C38;
            }
            UnityEngine.RectTransform.set_sizeDelta(this.Padder, 0); // tail call
            return;
            L_21F5C28:
            return;
            L_21F5C38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F8EB8 Offset: 0x21F8EB8
        public void .ctor()
        {
            MEM32((this + 0x141)) = 0x1010101;
            this.InGameMenuTimeout = 0x40a00000;
            this.ShowTargetSprites = 1;
            this.TimeBetweenHostileTargettedMsg = 0x41200000;
            this.TurnButtonSensitivity = 0x3f800000;
            this.CheckCanDockFrequency = 0x3e4c;
            this.CommsMaxResponseTime = *(0x2B455B0);
            this.controlPanelButtonSize = 0x42b80003;
            this.lastPlayedHostileTargetsBeep = -0x800001;
            this.ThrottleButtonSensitivity = 0x3f000000;
            MEM32(this + 0x2E8) = 0;
            this.TurnSpriteShieldRingMultiplier = 0x3f8040a0;
            this.TurnSpritePositionOffset = *(0x2B455B8);
            this.UnitTurnRestoreSpd = 0x3f000000;
            Pixelfactor.IP.UI.EngineScreen.ctor(this); // tail call
            return;
        }

        // RVA: 0x21F8F40 Offset: 0x21F8F40
        private static void .cctor()
        {
            if ((*(0x3B0C626) & 1) != 0) {
                x19 = &slot(typeof(System.Collections.Generic.List<HudScannerUnit>));
                x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen));
                goto L_21F8F9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HudScannerUnit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<HudScannerUnit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Text.StringBuilder));
            *(0x3B0C626) = 1;
            x19 = &slot(typeof(System.Collections.Generic.List<HudScannerUnit>));
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen));
            L_21F8F9C:
            MEM64(MEM64(MEM64(x20) + 0xB8)) = 0;
            IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), 0);
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_21F902C;
            System.Collections.Generic.List<HudScannerUnit>.ctor(x0);
            MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x20) + 0xB8) + 0x8), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Text.StringBuilder));
            if (x0 == 0) goto L_21F902C;
            System.Text.StringBuilder.ctor(x0, 8);
            MEM64(MEM64(MEM64(x20) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x20) + 0xB8) + 0x10), x0); // tail call
            return;
            L_21F902C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
