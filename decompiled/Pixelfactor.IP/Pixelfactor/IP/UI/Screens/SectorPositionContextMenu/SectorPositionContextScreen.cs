// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.SectorPositionContextMenu
// TypeDefIndex: 518
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.SectorPositionContextMenu
{
    public class SectorPositionContextScreen : ScreenBase
    {
        // ---- Fields ----
        public Button SetWaypointButton; // 0xA8
        public Button OrderShipMoveHereButton; // 0xB0
        public SectorTarget SectorTarget; // 0xB8
        public TextMeshProUGUI TitleLabel; // 0xC0

        // ---- Methods ----

        // RVA: 0x21BA57C Offset: 0x21BA57C
        protected override void awake()
        {
            if ((*(0x3B0C374) & 1) != 0) {
                x19 = this;
                goto L_21BA5C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.SectorPositionContextMenu.SectorPositionContextScreen.OrderShipMoveHereButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.SectorPositionContextMenu.SectorPositionContextScreen.SetWaypointButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0C374) = 1;
            L_21BA5C4:
            Pixelfactor.IP.UI.Screens.ScreenBase.awake(this);
            if (this.SetWaypointButton == 0) goto L_21BA674;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21BA674;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.SectorPositionContextMenu.SectorPositionContextScreen.SetWaypointButtonClick()));
            if (MEM64(this.SetWaypointButton + 0xF8) == 0) goto L_21BA674;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.SetWaypointButton + 0xF8), x0);
            if (this.OrderShipMoveHereButton == 0) goto L_21BA674;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21BA674;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.SectorPositionContextMenu.SectorPositionContextScreen.OrderShipMoveHereButtonClick()));
            if (MEM64(this.OrderShipMoveHereButton + 0xF8) == 0) goto L_21BA674;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.OrderShipMoveHereButton + 0xF8), x0); // tail call
            return;
            L_21BA674:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BA678 Offset: 0x21BA678
        protected override void update()
        {
            if ((*(0x3B0C375) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21BA6B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C375) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21BA6B8:
            Pixelfactor.IP.UI.Screens.ScreenBase.update(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = this.OrderShipMoveHereButton;
                goto L_21BA6D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = this.OrderShipMoveHereButton;
            L_21BA6D8:
            if (*(0x3B067FB) != 0) goto L_21BA6F8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21BA6F8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21BA70C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21BA70C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21BA768;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x20 = t1;
                goto L_21BA740;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x20 = t1;
            L_21BA740:
            t2 = Pixelfactor.IP.UI.Screens.OrdersHelper.CanPlayerOrderUnit(x20);
            if (x19 == 0) {
                x0 = t2;
                goto L_21BA768;
            }
            UnityEngine.UI.Selectable.set_interactable(x19, (t2 & 1)); // tail call
            return;
            L_21BA768:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BA76C Offset: 0x21BA76C
        protected override void refresh()
        {
            if ((*(0x3B0C376) & 1) != 0) {
                x19 = this;
                goto L_21BA7A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            *(0x3B0C376) = 1;
            L_21BA7A0:
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            if (this.SectorTarget == 0) goto L_21BA820;
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                f10 = MEM32(this.SectorTarget + 0x14);
                f8 = MEM32(this.SectorTarget + 0x18);
                f9 = MEM32(this.SectorTarget + 0x1C);
                x19 = this.TitleLabel;
                x20 = MEM64(this.SectorTarget + 0x30);
                goto L_21BA7DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            f10 = MEM32(this.SectorTarget + 0x14);
            f8 = MEM32(this.SectorTarget + 0x18);
            f9 = MEM32(this.SectorTarget + 0x1C);
            x19 = this.TitleLabel;
            x20 = MEM64(this.SectorTarget + 0x30);
            L_21BA7DC:
            t1 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatSectorAndPosition(x20, 0);
            if (x19 == 0) {
                x0 = t1;
                goto L_21BA820;
            }
            goto MEM64(MEM64(x19) + 0x558); // indirect jump / switch
            L_21BA820:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BA824 Offset: 0x21BA824
        private void OrderShipMoveHereButtonClick()
        {
            if ((*(0x3B0C377) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21BA864;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C377) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21BA864:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21BA874;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21BA874:
            if (*(0x3B067FB) != 0) goto L_21BA894;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21BA894:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21BA8A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21BA8A8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21BA90C;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x20 = t1;
                goto L_21BA8DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x20 = t1;
            L_21BA8DC:
            t2 = Pixelfactor.IP.UI.Screens.OrdersHelper.FindOrCreateNpcAndFleetAndPilotShip(x20);
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderMoveToSectorTarget(t2, this.SectorTarget, 0);
            Pixelfactor.IP.UI.Screens.ScreenBase.NavigateBack(this); // tail call
            return;
            L_21BA90C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BA910 Offset: 0x21BA910
        private void SetWaypointButtonClick()
        {
            if ((*(0x3B0C378) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21BA944;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C378) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21BA944:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21BA954;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21BA954:
            if (*(0x3B067FB) != 0) goto L_21BA974;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21BA974:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21BA988;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21BA988:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21BA9D0;
            if (this.SectorTarget == 0) goto L_21BA9D0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
                goto L_21BA9D0;
            }
            Pixelfactor.IP.Engine.GamePlayer.SetCustomWaypointToSectorPosition(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0), MEM64(this.SectorTarget + 0x30), 1, 0);
            Pixelfactor.IP.UI.Screens.ScreenBase.NavigateBack(this); // tail call
            return;
            L_21BA9D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BA9D4 Offset: 0x21BA9D4
        public void .ctor()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.ctor(this); // tail call
            return;
        }
    }
}
