// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 114
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class DockFacilitiesUI : MonoBehaviour
    {
        // ---- Fields ----
        public Button HypersleepButton; // 0x18
        public Button BuildButton; // 0x20
        public UnitContextButton UnitContextButton; // 0x28
        public Button CinematicButton; // 0x30
        public Button RenameStationButton; // 0x38
        public Button ScratchcardButton; // 0x40
        public Button StationInfoButton; // 0x48
        public MissionOptionsController MissionOptionsController; // 0x50
        public Button CompleteMissionButton; // 0x58
        public Button BountyButton; // 0x60
        public Button BuySectorIntelButton; // 0x68
        public Button BuyShipButton; // 0x70
        public Button CargoPricesButton; // 0x78
        public DockingBayButtonController DockedShipsButtonController; // 0x80
        public Button JobBoardButton; // 0x88
        public Text MissionSpecsLabel; // 0x90
        public Button RequestTaxiButton; // 0x98
        private float lastTimeRefreshed; // 0xA0
        public RectTransform ButtonsLayoutRect; // 0xA8

        // ---- Methods ----

        // RVA: 0x1E68AC4 Offset: 0x1E68AC4
        private void Awake()
        {
            if ((*(0x3B0A41B) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E68B90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.DockFacilitiesUI.BountyButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.DockFacilitiesUI.BuildButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.DockFacilitiesUI.BuySectorIntelButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.DockFacilitiesUI.BuyShipButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.DockFacilitiesUI.CargoPricesButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.DockFacilitiesUI.CinematicButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.DockFacilitiesUI.CompleteMissionButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.DockFacilitiesUI.HypersleepButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.DockFacilitiesUI.JobBoardButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.DockFacilitiesUI.RenameStationButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.DockFacilitiesUI.RequestTaxiButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.DockFacilitiesUI.ScratchcardButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.DockFacilitiesUI.StationInfoButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0A41B) = 1;
            L_1E68B90:
            if (this.CargoPricesButton == 0) goto L_1E68F4C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E68F4C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.DockFacilitiesUI.CargoPricesButtonClick()));
            if (MEM64(this.CargoPricesButton + 0xF8) == 0) goto L_1E68F4C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.CargoPricesButton + 0xF8), x0);
            if (this.BuyShipButton == 0) goto L_1E68F4C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E68F4C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.DockFacilitiesUI.BuyShipButtonClick()));
            if (MEM64(this.BuyShipButton + 0xF8) == 0) goto L_1E68F4C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.BuyShipButton + 0xF8), x0);
            if (this.JobBoardButton == 0) goto L_1E68F4C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E68F4C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.DockFacilitiesUI.JobBoardButtonClick()));
            if (MEM64(this.JobBoardButton + 0xF8) == 0) goto L_1E68F4C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.JobBoardButton + 0xF8), x0);
            if (this.RequestTaxiButton == 0) goto L_1E68F4C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E68F4C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.DockFacilitiesUI.RequestTaxiButtonClick()));
            if (MEM64(this.RequestTaxiButton + 0xF8) == 0) goto L_1E68F4C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.RequestTaxiButton + 0xF8), x0);
            if (this.BuySectorIntelButton == 0) goto L_1E68F4C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E68F4C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.DockFacilitiesUI.BuySectorIntelButtonClick()));
            if (MEM64(this.BuySectorIntelButton + 0xF8) == 0) goto L_1E68F4C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.BuySectorIntelButton + 0xF8), x0);
            if (this.BountyButton == 0) goto L_1E68F4C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E68F4C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.DockFacilitiesUI.BountyButtonClick()));
            if (MEM64(this.BountyButton + 0xF8) == 0) goto L_1E68F4C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.BountyButton + 0xF8), x0);
            if (this.CompleteMissionButton == 0) goto L_1E68F4C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E68F4C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.DockFacilitiesUI.CompleteMissionButtonClick()));
            if (MEM64(this.CompleteMissionButton + 0xF8) == 0) goto L_1E68F4C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.CompleteMissionButton + 0xF8), x0);
            if (this.StationInfoButton == 0) goto L_1E68F4C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E68F4C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.DockFacilitiesUI.StationInfoButtonClick()));
            if (MEM64(this.StationInfoButton + 0xF8) == 0) goto L_1E68F4C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.StationInfoButton + 0xF8), x0);
            if (this.ScratchcardButton == 0) goto L_1E68F4C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E68F4C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.DockFacilitiesUI.ScratchcardButtonClick()));
            if (MEM64(this.ScratchcardButton + 0xF8) == 0) goto L_1E68F4C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ScratchcardButton + 0xF8), x0);
            if (this.RenameStationButton == 0) goto L_1E68F4C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E68F4C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.DockFacilitiesUI.RenameStationButtonClick()));
            if (MEM64(this.RenameStationButton + 0xF8) == 0) goto L_1E68F4C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.RenameStationButton + 0xF8), x0);
            if (this.CinematicButton == 0) goto L_1E68F4C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E68F4C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.DockFacilitiesUI.CinematicButtonClick()));
            if (MEM64(this.CinematicButton + 0xF8) == 0) goto L_1E68F4C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.CinematicButton + 0xF8), x0);
            if (this.BuildButton == 0) goto L_1E68F4C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E68F4C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.DockFacilitiesUI.BuildButtonClick()));
            if (MEM64(this.BuildButton + 0xF8) == 0) goto L_1E68F4C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.BuildButton + 0xF8), x0);
            if (this.HypersleepButton == 0) goto L_1E68F4C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E68F4C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.DockFacilitiesUI.HypersleepButtonClick()));
            if (MEM64(this.HypersleepButton + 0xF8) == 0) goto L_1E68F4C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.HypersleepButton + 0xF8), x0); // tail call
            return;
            L_1E68F4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E68F50 Offset: 0x1E68F50
        private void HypersleepButtonClick()
        {
            Pixelfactor.IP.Engine.Hypersleep.HypersleepHelper.TryEnterHypersleep(); // tail call
            return;
        }

        // RVA: 0x1E68F58 Offset: 0x1E68F58
        private void BuildButtonClick()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                goto L_1E68F7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E68F7C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E68FA4;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowBuildModeScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58)); // tail call
            return;
            L_1E68FA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E68FA8 Offset: 0x1E68FA8
        private void CompleteMissionButtonClick()
        {
            t1 = Pixelfactor.IP.UI.DockFacilitiesUI.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E68FD4;
            }
            if (MEM64(t1 + 0x4B0) == 0) {
                x0 = t1;
                goto L_1E68FD4;
            }
            if (MEM64(MEM64(t1 + 0x4B0) + 0x20) == 0) {
                x0 = MEM64(MEM64(t1 + 0x4B0) + 0x20);
                goto L_1E68FD4;
            }
            goto MEM64(MEM64(MEM64(MEM64(t1 + 0x4B0) + 0x20)) + 0x1F8); // indirect jump / switch
            L_1E68FD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E69060 Offset: 0x1E69060
        private void StationInfoButtonClick()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                goto L_1E69084;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E69084:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E690C8;
            t1 = Pixelfactor.IP.UI.DockFacilitiesUI.get_Eng(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E690C8;
            }
            if (MEM64(t1 + 0x438) == 0) {
                x0 = MEM64(t1 + 0x438);
                goto L_1E690C8;
            }
            t2 = Pixelfactor.IP.UI.DockUI.get_PlayerDockUnit(MEM64(t1 + 0x438));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowUnitInfoScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), t2); // tail call
            return;
            L_1E690C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E690E8 Offset: 0x1E690E8
        private void RenameStationButtonClick()
        {
            if ((*(0x3B0A41C) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E69124;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.DockFacilitiesUI.RenameStationConfirmed()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler));
            *(0x3B0A41C) = 1;
            L_1E69124:
            if (*(0x3B067FC) != 0) goto L_1E69144;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E69144:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E691CC;
            t1 = Pixelfactor.IP.UI.DockFacilitiesUI.get_Eng(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E691CC;
            }
            if (MEM64(t1 + 0x438) == 0) {
                x0 = MEM64(t1 + 0x438);
                goto L_1E691CC;
            }
            t2 = Pixelfactor.IP.UI.DockUI.get_PlayerDockUnit(MEM64(t1 + 0x438));
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler));
            if (x0 == 0) goto L_1E691CC;
            Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.DockFacilitiesUI.RenameStationConfirmed()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowRenameUnitScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), t2, x0); // tail call
            return;
            L_1E691CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E691D0 Offset: 0x1E691D0
        private void CinematicButtonClick()
        {
            if ((*(0x3B0A41D) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E6920C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A41D) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E6920C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1E6921C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1E6921C:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_1E6923C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_1E6923C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1E69250;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1E69250:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E69364;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                goto L_1E69284;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            L_1E69284:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_1E69358;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1E692A8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1E692A8:
            if (MEM8(x21 + 0x7FB) != 0) goto L_1E692C4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_1E692C4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1E692D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1E692D8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E69364;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t3 == 0) {
                x0 = t3;
                goto L_1E69364;
            }
            if (MEM8(t3 + 0x30) == 0) goto L_1E69358;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1E69308;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1E69308:
            if (MEM8(x21 + 0x7FB) != 0) goto L_1E69324;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_1E69324:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1E69338;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1E69338:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E69364;
            }
            Pixelfactor.IP.Engine.EngineASX.StartCustomCinematic(MEM64(MEM64(x0 + 0xB8) + 0x10), 1); // tail call
            return;
            L_1E69358:
            return;
            L_1E69364:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E69368 Offset: 0x1E69368
        private void RenameStationConfirmed(RenameUnitScreen sender, bool rename, string name)
        {
            if ((rename & 1) == 0) goto L_1E6939C;
            t1 = Pixelfactor.IP.UI.DockFacilitiesUI.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E693A4;
            }
            if (MEM64(t1 + 0x438) == 0) {
                x0 = MEM64(t1 + 0x438);
                goto L_1E693A4;
            }
            t2 = Pixelfactor.IP.UI.DockUI.get_PlayerDockUnit(MEM64(t1 + 0x438));
            if (t2 == 0) {
                x0 = t2;
                goto L_1E693A4;
            }
            MEM64(t2 + 0xE8) = name;
            IL2CPP_WRITE_BARRIER((t2 + 0xE8), name); // tail call
            return;
            L_1E6939C:
            return;
            L_1E693A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E693A8 Offset: 0x1E693A8
        private void ScratchcardButtonClick()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                goto L_1E693CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E693CC:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E6940C;
            t1 = Pixelfactor.IP.UI.DockFacilitiesUI.get_Eng(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E6940C;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(t1);
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowScratchcardScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), t2); // tail call
            return;
            L_1E6940C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E69410 Offset: 0x1E69410
        private void BountyButtonClick()
        {
            if ((*(0x3B0A41E) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E6944C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A41E) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E6944C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1E6945C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1E6945C:
            if (*(0x3B067FB) != 0) goto L_1E6947C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E6947C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E69498;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E69498:
            t1 = Pixelfactor.IP.Engine.EngineExtensions.GetNearestBountyBoardToPlayer(MEM64(MEM64(x0 + 0xB8) + 0x10), 4);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t1;
                goto L_1E694C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t1;
            L_1E694C4:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_1E69528;
            if (*(0x3B067FC) != 0) {
                x0 = t2;
                goto L_1E694F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E694F8:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E69534;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowBountyScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), x19); // tail call
            return;
            L_1E69528:
            return;
            L_1E69534:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E69538 Offset: 0x1E69538
        private void BuyShipButtonClick()
        {
            if ((*(0x3B0A41F) & 1) != 0) {
                x0 = this;
                goto L_1E6955C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A41F) = 1;
            L_1E6955C:
            t1 = Pixelfactor.IP.UI.DockFacilitiesUI.get_Eng(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E69620;
            }
            if (MEM64(t1 + 0x438) == 0) {
                x0 = MEM64(t1 + 0x438);
                goto L_1E69620;
            }
            t2 = Pixelfactor.IP.UI.DockUI.get_PlayerDockUnit(MEM64(t1 + 0x438));
            if (t2 == 0) {
                x0 = t2;
                goto L_1E69620;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_ShipTrader(t2);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t3;
                goto L_1E6959C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t3;
            L_1E6959C:
            t4 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t4 & 1) == 0) goto L_1E69618;
            if (*(0x3B067FC) != 0) {
                x0 = t4;
                goto L_1E695D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E695D0:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E69620;
            t5 = Pixelfactor.IP.UI.DockFacilitiesUI.get_Eng(x0);
            if (t5 == 0) {
                x0 = t5;
                goto L_1E69620;
            }
            if (MEM64(t5 + 0x438) == 0) {
                x0 = MEM64(t5 + 0x438);
                goto L_1E69620;
            }
            t6 = Pixelfactor.IP.UI.DockUI.get_PlayerDockUnit(MEM64(t5 + 0x438));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowShipTradeScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), t6, 0); // tail call
            return;
            L_1E69618:
            return;
            L_1E69620:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E69624 Offset: 0x1E69624
        private void JobBoardButtonClick()
        {
            if ((*(0x3B0A420) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E6966C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<MissionSpec>()));
            IL2CPP_RUNTIME_CLASS_INIT("There are no jobs available at this time." /* string literal */);
            *(0x3B0A420) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E6966C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1E6967C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1E6967C:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_1E6969C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_1E6969C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1E696B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1E696B0:
            t1 = Pixelfactor.IP.UI.DockFacilitiesUI.get_Eng(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E6980C;
            }
            if (MEM64(t1 + 0x438) == 0) {
                x0 = MEM64(t1 + 0x438);
                goto L_1E6980C;
            }
            t2 = Pixelfactor.IP.UI.DockUI.get_PlayerDockUnit(MEM64(t1 + 0x438));
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = t2;
                goto L_1E6980C;
            }
            Pixelfactor.IP.Engine.EngineASX.DestroyInvalidJobsAtUnit(MEM64(MEM64(x0 + 0xB8) + 0x10), t2);
            if (MEM8(x21 + 0x7FB) != 0) goto L_1E696FC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_1E696FC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1E69710;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1E69710:
            t3 = Pixelfactor.IP.UI.DockFacilitiesUI.get_Eng(x0);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E6980C;
            }
            if (MEM64(t3 + 0x438) == 0) {
                x0 = MEM64(t3 + 0x438);
                goto L_1E6980C;
            }
            t4 = Pixelfactor.IP.UI.DockUI.get_PlayerDockUnit(MEM64(t3 + 0x438));
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = t4;
                goto L_1E6980C;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.GetJobsAtUnit(MEM64(MEM64(x0 + 0xB8) + 0x10), t4);
            if (t5 == 0) goto L_1E697A4;
            t6 = System.Linq.Enumerable.Any<object>(t5);
            if ((t6 & 1) == 0) goto L_1E697A4;
            if (*(0x3B067FC) != 0) {
                x0 = t6;
                goto L_1E69778;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E69778:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E6980C;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowJobBoardScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58)); // tail call
            return;
            L_1E697A4:
            if (*(0x3B067FC) != 0) goto L_1E697C4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E697C4:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_1E6980C;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), "There are no jobs available at this time." /* string literal */, 1, 0, 5, 0, 0x202); // tail call
            return;
            L_1E6980C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E69810 Offset: 0x1E69810
        private void BuySectorIntelButtonClick()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                goto L_1E69838;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E69838:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E69890;
            t1 = Pixelfactor.IP.UI.DockFacilitiesUI.get_Eng(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E69890;
            }
            if (MEM64(t1 + 0x438) == 0) {
                x0 = MEM64(t1 + 0x438);
                goto L_1E69890;
            }
            t2 = Pixelfactor.IP.UI.DockUI.get_PlayerDockUnit(MEM64(t1 + 0x438));
            t3 = Pixelfactor.IP.UI.DockFacilitiesUI.get_Eng(t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E69890;
            }
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowBuySectorIntelScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), t2, MEM64(t3 + 0x4B0)); // tail call
            return;
            L_1E69890:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E69894 Offset: 0x1E69894
        private void RequestTaxiButtonClick()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                goto L_1E698B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E698B8:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E698E0;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowRequestTaxiScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58)); // tail call
            return;
            L_1E698E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E698E4 Offset: 0x1E698E4
        private void Update()
        {
            if ((*(0x3B0A421) & 1) != 0) {
                x0 = this;
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E6991C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A421) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E6991C:
            local_c = 0;
            t1 = Pixelfactor.IP.UI.DockFacilitiesUI.get_Eng(x0);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t1;
                goto L_1E6993C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t1;
            L_1E6993C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1E69AA4;
            t3 = Pixelfactor.IP.UI.DockFacilitiesUI.get_Eng(t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E69AB4;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(t3 + 0x4B0);
                goto L_1E69970;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(t3 + 0x4B0);
            L_1E69970:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1E69AA4;
            t5 = Pixelfactor.IP.UI.DockFacilitiesUI.get_Eng(t4);
            if (t5 == 0) {
                x0 = t5;
                goto L_1E69AB4;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(t5);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t6;
                goto L_1E699AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t6;
            L_1E699AC:
            t7 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t7 & 1) == 0) goto L_1E69AA4;
            t8 = Pixelfactor.IP.UI.DockFacilitiesUI.get_Eng(t7);
            if (t8 == 0) {
                x0 = t8;
                goto L_1E69AB4;
            }
            if (MEM64(t8 + 0x438) == 0) {
                x0 = MEM64(t8 + 0x438);
                goto L_1E69AB4;
            }
            t9 = Pixelfactor.IP.UI.DockUI.get_PlayerRootUnit(MEM64(t8 + 0x438));
            if (t9 == 0) {
                x0 = t9;
                goto L_1E69AB4;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(t9 + 0x20);
                goto L_1E699F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(t9 + 0x20);
            L_1E699F0:
            t10 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t10 & 1) == 0) goto L_1E69AA4;
            Pixelfactor.IP.UI.DockFacilitiesUI.RefreshVolatileButtonsVisible(this, (sp + 12));
            if (0 == 0) goto L_1E69A20;
            Pixelfactor.IP.UI.DockFacilitiesUI.RebuildLayout(this);
            L_1E69A20:
            t11 = Pixelfactor.IP.UI.DockFacilitiesUI.get_Eng(x0);
            if (t11 == 0) {
                x0 = t11;
                goto L_1E69AB4;
            }
            if (MEM64(t11 + 0x438) == 0) {
                x0 = MEM64(t11 + 0x438);
                goto L_1E69AB4;
            }
            t12 = Pixelfactor.IP.UI.DockUI.get_PlayerDockUnit(MEM64(t11 + 0x438));
            if (this.DockedShipsButtonController == 0) {
                x0 = t12;
                goto L_1E69AB4;
            }
            MEM64(this.DockedShipsButtonController + 0x28) = t12;
            IL2CPP_WRITE_BARRIER((this.DockedShipsButtonController + 0x28), t12);
            t13 = Pixelfactor.IP.UI.DockFacilitiesUI.get_Eng(x0);
            if (t13 == 0) {
                x0 = t13;
                goto L_1E69AB4;
            }
            if (MEM64(t13 + 0x4B0) == 0) {
                x0 = t13;
                goto L_1E69AB4;
            }
            if (this.MissionOptionsController == 0) {
                x0 = t13;
                goto L_1E69AB4;
            }
            Pixelfactor.IP.UI.Screens.ActiveMission.MissionOptionsController.set_Mission(this.MissionOptionsController, MEM64(MEM64(t13 + 0x4B0) + 0x20));
            t14 = UnityEngine.Time.get_time();
            if (t14 <= (this.lastTimeRefreshed + ?)) goto L_1E69AA4;
            Pixelfactor.IP.UI.DockFacilitiesUI.Refresh(this);
            t15 = UnityEngine.Time.get_time();
            this.lastTimeRefreshed = t15;
            L_1E69AA4:
            return;
            L_1E69AB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E69C68 Offset: 0x1E69C68
        private bool ShouldShowRenameStationButton()
        {
            if ((*(0x3B0A422) & 1) != 0) {
                x0 = this;
                goto L_1E69C8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A422) = 1;
            L_1E69C8C:
            t1 = Pixelfactor.IP.UI.DockFacilitiesUI.get_Eng(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E69D24;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_PlayerRootUnit(t1);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t2;
                goto L_1E69CBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t2;
            L_1E69CBC:
            t3 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t3 & 1) == 0) goto L_1E69D18;
            t4 = Pixelfactor.IP.UI.DockFacilitiesUI.get_Eng(t3);
            if (t4 == 0) {
                x0 = t4;
                goto L_1E69D24;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_PlayerRootUnit(t4);
            if (t5 == 0) {
                x0 = t5;
                goto L_1E69D24;
            }
            t6 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(t5);
            if ((t6 & 1) == 0) goto L_1E69D18;
            t7 = Pixelfactor.IP.UI.DockFacilitiesUI.get_Eng(t6);
            if (t7 == 0) {
                x0 = t7;
                goto L_1E69D24;
            }
            t8 = Pixelfactor.IP.Engine.EngineASX.get_PlayerRootUnit(t7);
            if (t8 == 0) {
                x0 = t8;
                goto L_1E69D24;
            }
            t9 = Pixelfactor.IP.Engine.Unit.get_UnitType(t8);
            x0 = (t9 == 2 ? 1 : 0);
            goto L_1E69D1C;
            L_1E69D18:
            x0 = 0;
            L_1E69D1C:
            return x0;
            L_1E69D24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E69D28 Offset: 0x1E69D28
        public static bool ShouldShowMissionSpecsButton()
        {
            if ((*(0x3B0A423) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E69D64;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A423) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E69D64:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1E69D74;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1E69D74:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_1E69D94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_1E69D94:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1E69DA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1E69DA8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1E69EA4;
            if (MEM8(x21 + 0x7FB) != 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_1E69DD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x21 + 0x7FB) = 1;
            x0 = MEM64(x19);
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
            L_1E69DD4:
            if (MEM32(x0 + 0xE0) != 0) goto L_1E69DE4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_1E69DE4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E69EA4;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_1E69EA4;
            }
            t2 = Pixelfactor.IP.Engine.Unit.GetRootUnit(t1);
            if (x20 == 0) {
                x0 = t2;
                goto L_1E69EA4;
            }
            t3 = Pixelfactor.IP.Engine.WorldBase.get_Permissions(x20);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E69EA4;
            }
            if (MEM8(t3 + 0x1A) == 0) goto L_1E69E7C;
            if (t2 == 0) {
                x0 = t3;
                goto L_1E69EA4;
            }
            t4 = Pixelfactor.IP.Engine.Unit.get_UnitType(t2);
            if (t4 != 2) goto L_1E69E7C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t2;
                x20 = MEM64(t2 + 0xA8);
                goto L_1E69E58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t2;
            x20 = MEM64(t2 + 0xA8);
            L_1E69E58:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_1E69E7C;
            t6 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(x19);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1E69E8C;
            }
            L_1E69E7C:
            x0 = 0;
            L_1E69E80:
            return x0;
            L_1E69E8C:
            if (MEM64(x19 + 0xA8) == 0) goto L_1E69EA4;
            x0 = (MEM8(MEM64(x19 + 0xA8) + 0x1F0) != 0 ? 1 : 0);
            goto L_1E69E80;
            L_1E69EA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E69EA8 Offset: 0x1E69EA8
        private bool ShouldShowCompleteMissionButton()
        {
            if ((*(0x3B0A424) & 1) != 0) {
                x0 = this;
                goto L_1E69ED0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A424) = 1;
            L_1E69ED0:
            t1 = Pixelfactor.IP.UI.DockFacilitiesUI.get_Eng(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E69F7C;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = MEM64(t1 + 0x4B0);
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E69EF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = MEM64(t1 + 0x4B0);
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E69EF8:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_1E69F6C;
            if (x19 == 0) {
                x0 = t2;
                goto L_1E69F7C;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(x19 + 0x20);
                goto L_1E69F24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(x19 + 0x20);
            L_1E69F24:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1E69F6C;
            if (MEM64(x19 + 0x20) == 0) {
                x0 = MEM64(x19 + 0x20);
                goto L_1E69F7C;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(MEM64(x19 + 0x20)) + 0x1A8))(MEM64(x19 + 0x20), MEM64(MEM64(MEM64(x19 + 0x20)) + 0x1B0), x2, x3, x4, x5, x6, x7);
            if ((t4 & 1) == 0) goto L_1E69F6C;
            if (MEM64(x19 + 0x20) == 0) {
                x0 = MEM64(x19 + 0x20);
                goto L_1E69F7C;
            }
            goto MEM64(MEM64(MEM64(x19 + 0x20)) + 0x1E8); // indirect jump / switch
            L_1E69F6C:
            return 0;
            L_1E69F7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E69F80 Offset: 0x1E69F80
        public bool ShouldShowBuyShipButton()
        {
            t1 = Pixelfactor.IP.UI.DockFacilitiesUI.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E69FA0;
            }
            if (MEM64(t1 + 0x438) == 0) {
                x0 = MEM64(t1 + 0x438);
                goto L_1E69FA0;
            }
            Pixelfactor.IP.UI.DockUI.get_PlayerDockUnit(MEM64(t1 + 0x438));
            return Pixelfactor.IP.UI.DockFacilitiesUI.ShouldShowBuyShipButton(x0); // tail call
            L_1E69FA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E69FA4 Offset: 0x1E69FA4
        public static bool ShouldShowBuyShipButton(Unit dockUnit)
        {
            if ((*(0x3B0A425) & 1) != 0) {
                x0 = dockUnit;
                x19 = dockUnit;
                goto L_1E69FE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitShipTraderItem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A425) = 1;
            L_1E69FE8:
            if (dockUnit == 0) goto L_1E6A0D4;
            t1 = Pixelfactor.IP.Engine.Unit.get_ShipTrader(dockUnit);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = t1;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E6A018;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = t1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E6A018:
            if (*(0x3B067FB) != 0) goto L_1E6A038;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E6A038:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1E6A04C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1E6A04C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1E6A0D4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_1E6A0D4;
            }
            t2 = Pixelfactor.IP.Engine.WorldBase.get_Permissions(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            if (t2 == 0) {
                x0 = t2;
                goto L_1E6A0D4;
            }
            if (MEM8(t2 + 0x24) == 0) goto L_1E6A0C4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) goto L_1E6A08C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            L_1E6A08C:
            t3 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t3 & 1) == 0) goto L_1E6A0C4;
            if (x19 == 0) {
                x0 = t3;
                goto L_1E6A0D4;
            }
            t4 = Pixelfactor.IP.Engine.UnitShipTrader.GetShipItems(x19);
            if (t4 == 0) {
                x0 = t4;
                goto L_1E6A0D4;
            }
            x0 = (MEM32(t4 + 0x18) > 0 ? 1 : 0);
            goto L_1E6A0C8;
            L_1E6A0C4:
            x0 = 0;
            L_1E6A0C8:
            return x0;
            L_1E6A0D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6A0D8 Offset: 0x1E6A0D8
        public bool ShouldShowBountyButton()
        {
            if ((*(0x3B0A426) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E6A114;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A426) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E6A114:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1E6A124;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1E6A124:
            if (*(0x3B067FB) != 0) goto L_1E6A144;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E6A144:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E6A160;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E6A160:
            t1 = Pixelfactor.IP.Engine.EngineExtensions.GetNearestBountyBoardToPlayer(MEM64(MEM64(x0 + 0xB8) + 0x10), 4);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t1;
                goto L_1E6A18C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t1;
            L_1E6A18C:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
        }

        // RVA: 0x1E6A1A4 Offset: 0x1E6A1A4
        public bool ShouldShowBuySectorIntelButton()
        {
            return 0;
        }

        // RVA: 0x1E6A1AC Offset: 0x1E6A1AC
        public bool ShouldShowScratchcardButton()
        {
            if ((*(0x3B0A427) & 1) != 0) {
                x0 = this;
                goto L_1E6A1DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<ScratchcardSeller>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A427) = 1;
            L_1E6A1DC:
            t1 = Pixelfactor.IP.UI.DockFacilitiesUI.get_Eng(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E6A240;
            }
            if (MEM64(t1 + 0x438) == 0) {
                x0 = MEM64(t1 + 0x438);
                goto L_1E6A240;
            }
            t2 = Pixelfactor.IP.UI.DockUI.get_PlayerDockUnit(MEM64(t1 + 0x438));
            if (t2 == 0) {
                x0 = t2;
                goto L_1E6A240;
            }
            if (MEM64(t2 + 0xE0) == 0) {
                x0 = MEM64(t2 + 0xE0);
                goto L_1E6A240;
            }
            t3 = UnityEngine.Component.GetComponent<object>(MEM64(t2 + 0xE0));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t3;
                goto L_1E6A22C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t3;
            L_1E6A22C:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
            L_1E6A240:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6A244 Offset: 0x1E6A244
        public bool ShouldShowTaxiButton()
        {
            if ((*(0x3B0A428) & 1) != 0) {
                x0 = this;
                goto L_1E6A268;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A428) = 1;
            L_1E6A268:
            t1 = Pixelfactor.IP.UI.DockFacilitiesUI.get_Eng(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E6A2D8;
            }
            if (MEM64(t1 + 0x438) == 0) {
                x0 = MEM64(t1 + 0x438);
                goto L_1E6A2D8;
            }
            t2 = Pixelfactor.IP.UI.DockUI.get_PlayerDockUnit(MEM64(t1 + 0x438));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t2;
                goto L_1E6A29C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t2;
            L_1E6A29C:
            t3 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t3 & 1) == 0) goto L_1E6A2CC;
            if (x19 == 0) {
                x0 = t3;
                goto L_1E6A2D8;
            }
            t4 = Pixelfactor.IP.Engine.Unit.get_UnitType(x19);
            x0 = (t4 == 2 ? 1 : 0);
            goto L_1E6A2D0;
            L_1E6A2CC:
            x0 = 0;
            L_1E6A2D0:
            return x0;
            L_1E6A2D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6A2DC Offset: 0x1E6A2DC
        public bool ShouldShowBuildButton()
        {
            t1 = Pixelfactor.IP.UI.DockFacilitiesUI.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E6A304;
            }
            if (MEM64(t1 + 0x438) == 0) {
                x0 = MEM64(t1 + 0x438);
                goto L_1E6A304;
            }
            t2 = Pixelfactor.IP.UI.DockUI.get_PlayerDockUnit(MEM64(t1 + 0x438));
            if (t2 == 0) {
                x0 = t2;
                goto L_1E6A304;
            }
            return Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(t2); // tail call
            L_1E6A304:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E69BF4 Offset: 0x1E69BF4
        public void Refresh()
        {
            Pixelfactor.IP.UI.DockFacilitiesUI.RefreshButtons(this);
            t1 = Pixelfactor.IP.UI.DockFacilitiesUI.ShouldShowBountyButton(x0);
            if (this.BountyButton == 0) {
                x0 = t1;
                goto L_1E69C64;
            }
            UnityEngine.UI.Selectable.set_interactable(this.BountyButton, (t1 & 1));
            t2 = Pixelfactor.IP.UI.DockFacilitiesUI.get_Eng(x0);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E69C64;
            }
            if (MEM64(t2 + 0x438) == 0) {
                x0 = MEM64(t2 + 0x438);
                goto L_1E69C64;
            }
            t3 = Pixelfactor.IP.UI.DockUI.get_PlayerDockUnit(MEM64(t2 + 0x438));
            if (this.UnitContextButton == 0) {
                x0 = t3;
                goto L_1E69C64;
            }
            Pixelfactor.IP.UI.UnitContextButton.SetUnit(this.UnitContextButton, t3);
            Pixelfactor.IP.UI.DockFacilitiesUI.RefreshJobBoardLabel(this);
            Pixelfactor.IP.UI.DockFacilitiesUI.RebuildLayout(this); // tail call
            return;
            L_1E69C64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E69B98 Offset: 0x1E69B98
        private void RebuildLayout()
        {
            if ((*(0x3B0A429) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.UI.LayoutRebuilder));
                goto L_1E69BCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.UI.LayoutRebuilder));
            *(0x3B0A429) = 1;
            x20 = &slot(typeof(UnityEngine.UI.LayoutRebuilder));
            L_1E69BCC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = this.ButtonsLayoutRect;
                goto L_1E69BE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = this.ButtonsLayoutRect;
            L_1E69BE0:
            UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(x19); // tail call
            return;
        }

        // RVA: 0x1E6A5CC Offset: 0x1E6A5CC
        private void CargoPricesButtonClick()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                goto L_1E6A5F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E6A5F0:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E6A61C;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCargoPricesScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), 0); // tail call
            return;
            L_1E6A61C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6A308 Offset: 0x1E6A308
        private void RefreshButtons()
        {
            local_c = 0;
            if (this.JobBoardButton == 0) {
                x0 = this.JobBoardButton;
                goto L_1E6A48C;
            }
            t1 = UnityEngine.Component.get_gameObject(this.JobBoardButton);
            t2 = Pixelfactor.IP.UI.DockFacilitiesUI.ShouldShowMissionSpecsButton();
            if (t1 == 0) {
                x0 = t2;
                goto L_1E6A48C;
            }
            UnityEngine.GameObject.SetActive(t1, (t2 & 1));
            if (this.BuyShipButton == 0) {
                x0 = this.BuyShipButton;
                goto L_1E6A48C;
            }
            t3 = UnityEngine.Component.get_gameObject(this.BuyShipButton);
            t4 = Pixelfactor.IP.UI.DockFacilitiesUI.ShouldShowBuyShipButton(t3);
            if (t3 == 0) {
                x0 = t4;
                goto L_1E6A48C;
            }
            UnityEngine.GameObject.SetActive(t3, (t4 & 1));
            if (this.RequestTaxiButton == 0) {
                x0 = this.RequestTaxiButton;
                goto L_1E6A48C;
            }
            t5 = UnityEngine.Component.get_gameObject(this.RequestTaxiButton);
            t6 = Pixelfactor.IP.UI.DockFacilitiesUI.ShouldShowTaxiButton(t5);
            if (t5 == 0) {
                x0 = t6;
                goto L_1E6A48C;
            }
            UnityEngine.GameObject.SetActive(t5, (t6 & 1));
            if (this.CargoPricesButton == 0) {
                x0 = this.CargoPricesButton;
                goto L_1E6A48C;
            }
            t7 = UnityEngine.Component.get_gameObject(this.CargoPricesButton);
            t8 = Pixelfactor.IP.UI.DockFacilitiesUI.get_Eng(t7);
            if (t8 == 0) {
                x0 = t8;
                goto L_1E6A48C;
            }
            if (MEM64(t8 + 0x678) == 0) {
                x0 = MEM64(t8 + 0x678);
                goto L_1E6A48C;
            }
            t9 = Pixelfactor.IP.Engine.WorldBase.get_Permissions(MEM64(t8 + 0x678));
            if (t9 == 0) {
                x0 = t9;
                goto L_1E6A48C;
            }
            if (t7 == 0) {
                x0 = t9;
                goto L_1E6A48C;
            }
            UnityEngine.GameObject.SetActive(t7, MEM8(t9 + 0x18));
            if (this.ScratchcardButton == 0) {
                x0 = this.ScratchcardButton;
                goto L_1E6A48C;
            }
            t10 = UnityEngine.Component.get_gameObject(this.ScratchcardButton);
            t11 = Pixelfactor.IP.UI.DockFacilitiesUI.ShouldShowScratchcardButton(t10);
            if (t10 == 0) {
                x0 = t11;
                goto L_1E6A48C;
            }
            UnityEngine.GameObject.SetActive(t10, (t11 & 1));
            Pixelfactor.IP.UI.DockFacilitiesUI.RefreshVolatileButtonsVisible(this, (sp + 12));
            if (this.BuildButton == 0) {
                x0 = this.BuildButton;
                goto L_1E6A48C;
            }
            t12 = UnityEngine.Component.get_gameObject(this.BuildButton);
            t13 = Pixelfactor.IP.UI.DockFacilitiesUI.ShouldShowBuildButton(t12);
            if (t12 == 0) {
                x0 = t13;
                goto L_1E6A48C;
            }
            UnityEngine.GameObject.SetActive(t12, (t13 & 1));
            t14 = Pixelfactor.IP.Engine.Hypersleep.HypersleepHelper.ShouldShowHypersleepOption();
            if (this.HypersleepButton == 0) {
                x0 = t14;
                goto L_1E6A48C;
            }
            t15 = UnityEngine.Component.get_gameObject(this.HypersleepButton);
            if (t15 == 0) {
                x0 = t15;
                goto L_1E6A48C;
            }
            UnityEngine.GameObject.SetActive(t15, (t14 & 1));
            Pixelfactor.IP.UI.DockFacilitiesUI.RefreshVolatileButtonsVisible(this, (sp + 12));
            return;
            L_1E6A48C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E69AD4 Offset: 0x1E69AD4
        private void RefreshVolatileButtonsVisible(out bool buttonsChanged)
        {
            MEM8(buttonsChanged) = 0;
            if (this.BuySectorIntelButton == 0) {
                x0 = this.BuySectorIntelButton;
                x1 = buttonsChanged;
                goto L_1E69B94;
            }
            t1 = UnityEngine.Component.get_gameObject(this.BuySectorIntelButton);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E69B94;
            }
            t2 = UnityEngine.GameObject.get_activeSelf(t1);
            if ((t2 & 1) == 0) {
                x0 = t2;
                x19 = buttonsChanged;
                x20 = this;
                goto L_1E69B30;
            }
            if (this.BuySectorIntelButton == 0) {
                x0 = this.BuySectorIntelButton;
                goto L_1E69B94;
            }
            t3 = UnityEngine.Component.get_gameObject(this.BuySectorIntelButton);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E69B94;
            }
            UnityEngine.GameObject.SetActive(t3, 0);
            MEM8(buttonsChanged) = 1;
            L_1E69B30:
            t4 = Pixelfactor.IP.UI.DockFacilitiesUI.ShouldShowCompleteMissionButton(x0);
            if (this.CompleteMissionButton == 0) {
                x0 = t4;
                goto L_1E69B94;
            }
            t5 = UnityEngine.Component.get_gameObject(this.CompleteMissionButton);
            if (t5 == 0) {
                x0 = t5;
                goto L_1E69B94;
            }
            t6 = UnityEngine.GameObject.get_activeSelf(t5);
            if (((t4 ^ t6) & 1) == 0) goto L_1E69B88;
            if (this.CompleteMissionButton == 0) {
                x0 = this.CompleteMissionButton;
                goto L_1E69B94;
            }
            t7 = UnityEngine.Component.get_gameObject(this.CompleteMissionButton);
            if (t7 == 0) {
                x0 = t7;
                goto L_1E69B94;
            }
            UnityEngine.GameObject.SetActive(t7, (t4 & 1));
            MEM8(buttonsChanged) = 1;
            L_1E69B88:
            return;
            L_1E69B94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6A490 Offset: 0x1E6A490
        private void RefreshJobBoardLabel()
        {
            if ((*(0x3B0A42A) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E6A4EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Job Board ({0})" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Job Board" /* string literal */);
            *(0x3B0A42A) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E6A4EC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.MissionSpecsLabel;
                goto L_1E6A500;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.MissionSpecsLabel;
            L_1E6A500:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E6A5B8;
            t2 = Pixelfactor.IP.UI.DockFacilitiesUI.get_Eng(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E6A5C8;
            }
            if (MEM64(t2 + 0x438) == 0) {
                x0 = MEM64(t2 + 0x438);
                goto L_1E6A5C8;
            }
            t3 = Pixelfactor.IP.UI.DockUI.get_PlayerDockUnit(MEM64(t2 + 0x438));
            t4 = Pixelfactor.IP.UI.DockFacilitiesUI.GetMissionSpecCount(t3, t3);
            if (t4 == 0) {
                x0 = t4;
                x20 = t4;
                x21 = this.MissionSpecsLabel;
                goto L_1E6A580;
            }
            local_c = t4;
            il2cpp_helper_0xB0EA88(typeof(int));
            t5 = System.String.Format("Job Board ({0})" /* string literal */, x0);
            if (this.MissionSpecsLabel == 0) {
                x0 = t5;
                goto L_1E6A5C8;
            }
            x1 = t5;
            x20 = t4;
            x21 = this.MissionSpecsLabel;
            x8 = MEM64(this.MissionSpecsLabel);
            goto L_1E6A594;
            L_1E6A580:
            if (x21 == 0) goto L_1E6A5C8;
            x1 = "Job Board" /* string literal */;
            x8 = MEM64(x21);
            L_1E6A594:
            t6 = INDIRECT_CALL(MEM64(x8 + 0x5E8))(x21, x1, MEM64(x8 + 0x5F0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.SelectableExtensions.SetTextColorFromActiveState(this.MissionSpecsLabel, (x20 > 0 ? 1 : 0));
            L_1E6A5B8:
            return;
            L_1E6A5C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6A620 Offset: 0x1E6A620
        private int GetMissionSpecCount(Unit unit)
        {
            if ((*(0x3B0A42B) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E6A660;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<MissionSpec>.get_Count()));
            *(0x3B0A42B) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E6A660:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1E6A670;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1E6A670:
            if (*(0x3B067FB) != 0) goto L_1E6A690;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E6A690:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1E6A6A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1E6A6A4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E6A6D0;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.GetJobsAtUnit(MEM64(MEM64(x0 + 0xB8) + 0x10), unit);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E6A6C4;
            }
            x0 = MEM32(t1 + 0x18);
            L_1E6A6C4:
            return x0;
            L_1E6A6D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6A6D4 Offset: 0x1E6A6D4
        private UnitHangar FindHangar()
        {
            if ((*(0x3B0A42C) & 1) != 0) {
                x0 = this;
                goto L_1E6A704;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0A42C) = 1;
            L_1E6A704:
            t1 = Pixelfactor.IP.UI.DockFacilitiesUI.get_Eng(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E6A7E4;
            }
            if (MEM64(t1 + 0x438) == 0) goto L_1E6A7D8;
            t2 = Pixelfactor.IP.UI.DockFacilitiesUI.get_Eng(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E6A7E4;
            }
            if (MEM64(t2 + 0x438) == 0) {
                x0 = MEM64(t2 + 0x438);
                goto L_1E6A7E4;
            }
            t3 = Pixelfactor.IP.UI.DockUI.get_PlayerDockUnit(MEM64(t2 + 0x438));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t3;
                goto L_1E6A748;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t3;
            L_1E6A748:
            t4 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t4 & 1) == 0) {
                x0 = 0;
                goto L_1E6A7DC;
            }
            t5 = Pixelfactor.IP.UI.DockFacilitiesUI.get_Eng(0);
            if (t5 == 0) {
                x0 = t5;
                goto L_1E6A7E4;
            }
            if (MEM64(t5 + 0x438) == 0) {
                x0 = MEM64(t5 + 0x438);
                goto L_1E6A7E4;
            }
            t6 = Pixelfactor.IP.UI.DockUI.get_PlayerDockUnit(MEM64(t5 + 0x438));
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x19 = t6;
                goto L_1E6A798;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x19 = t6;
            L_1E6A798:
            t7 = Pixelfactor.IP.Engine.UnitExtensions.HasHangar(x19);
            if ((t7 & 1) == 0) {
                x0 = 0;
                goto L_1E6A7DC;
            }
            t8 = Pixelfactor.IP.UI.DockFacilitiesUI.get_Eng(0);
            if (t8 == 0) {
                x0 = t8;
                goto L_1E6A7E4;
            }
            if (MEM64(t8 + 0x438) == 0) {
                x0 = MEM64(t8 + 0x438);
                goto L_1E6A7E4;
            }
            t9 = Pixelfactor.IP.UI.DockUI.get_PlayerDockUnit(MEM64(t8 + 0x438));
            if (t9 == 0) {
                x0 = t9;
                goto L_1E6A7E4;
            }
            if (MEM64(t9 + 0x88) == 0) {
                x0 = t9;
                goto L_1E6A7E4;
            }
            x0 = MEM64(MEM64(t9 + 0x88) + 0x110);
            goto L_1E6A7DC;
            L_1E6A7D8:
            x0 = 0;
            L_1E6A7DC:
            return x0;
            L_1E6A7E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E68FD8 Offset: 0x1E68FD8
        public EngineASX get_Eng()
        {
            if ((*(0x3B0A42D) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E69008;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A42D) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E69008:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1E69018;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1E69018:
            if (*(0x3B067FB) != 0) goto L_1E69038;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E69038:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1E6904C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1E6904C:
            return MEM64(MEM64(x0 + 0xB8) + 0x10);
        }

        // RVA: 0x1E690CC Offset: 0x1E690CC
        public DockUI get_DockUI()
        {
            t1 = Pixelfactor.IP.UI.DockFacilitiesUI.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E690E4;
            }
            return MEM64(t1 + 0x438);
            L_1E690E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6A7E8 Offset: 0x1E6A7E8
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
