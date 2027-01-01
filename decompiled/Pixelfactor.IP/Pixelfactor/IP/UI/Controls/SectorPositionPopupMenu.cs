// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Controls
// TypeDefIndex: 930
// ============================================================================
namespace Pixelfactor.IP.UI.Controls
{
    public class SectorPositionPopupMenu : MonoBehaviour
    {
        // ---- Fields ----
        private PopupMenu popupMenu; // 0x18
        public Button SetWaypointButton; // 0x20
        public Button OrderShipMoveHereButton; // 0x28
        private SectorTarget <SectorTarget>k__BackingField; // 0x30

        // ---- Methods ----

        // RVA: 0x1EBC198 Offset: 0x1EBC198
        public SectorTarget get_SectorTarget()
        {
            return this.<SectorTarget>k__BackingField;
        }

        // RVA: 0x1EBC1A0 Offset: 0x1EBC1A0
        public void set_SectorTarget(SectorTarget value)
        {
            this.<SectorTarget>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x30), value); // tail call
            return;
        }

        // RVA: 0x1EBC1A8 Offset: 0x1EBC1A8
        private void Awake()
        {
            if ((*(0x3B0A7EA) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Controls.PopupMenu.PopupMenuOpeningHandler));
                x22 = &slot(methodof(UnityEngine.Component.GetComponent<PopupMenu>()));
                goto L_1EBC224;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<PopupMenu>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Controls.PopupMenu.PopupMenuOpeningHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Controls.SectorPositionPopupMenu.OrderShipMoveHereButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Controls.SectorPositionPopupMenu.PopupMenu_Opening()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Controls.SectorPositionPopupMenu.SetWaypointButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0A7EA) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Controls.PopupMenu.PopupMenuOpeningHandler));
            x22 = &slot(methodof(UnityEngine.Component.GetComponent<PopupMenu>()));
            L_1EBC224:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.popupMenu = t1;
            IL2CPP_WRITE_BARRIER((this + 0x18), t1);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1EBC320;
            Pixelfactor.IP.UI.Controls.PopupMenu.PopupMenuOpeningHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Controls.SectorPositionPopupMenu.PopupMenu_Opening()));
            if (MEM64((this + 0x18)) == 0) goto L_1EBC320;
            Pixelfactor.IP.UI.Controls.PopupMenu.add_Opening(MEM64((this + 0x18)), x0);
            if (this.SetWaypointButton == 0) goto L_1EBC320;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1EBC320;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Controls.SectorPositionPopupMenu.SetWaypointButtonClick()));
            if (MEM64(this.SetWaypointButton + 0xF8) == 0) goto L_1EBC320;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.SetWaypointButton + 0xF8), x0);
            if (this.OrderShipMoveHereButton == 0) goto L_1EBC320;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1EBC320;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Controls.SectorPositionPopupMenu.OrderShipMoveHereButtonClick()));
            if (MEM64(this.OrderShipMoveHereButton + 0xF8) == 0) goto L_1EBC320;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.OrderShipMoveHereButton + 0xF8), x0); // tail call
            return;
            L_1EBC320:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBC324 Offset: 0x1EBC324
        private bool PopupMenu_Opening(PopupMenu sender)
        {
            Pixelfactor.IP.UI.Controls.SectorPositionPopupMenu.RefreshButtons(this);
            return 1;
        }

        // RVA: 0x1EBC338 Offset: 0x1EBC338
        private void RefreshButtons()
        {
            if ((*(0x3B0A7EB) & 1) != 0) {
                x19 = this;
                goto L_1EBC370;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0A7EB) = 1;
            L_1EBC370:
            if (this.OrderShipMoveHereButton == 0) {
                x0 = this.OrderShipMoveHereButton;
                goto L_1EBC430;
            }
            t1 = UnityEngine.Component.get_gameObject(this.OrderShipMoveHereButton);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = t1;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EBC3A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = t1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EBC3A0:
            if (*(0x3B067FB) != 0) goto L_1EBC3C0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EBC3C0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EBC3D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EBC3D4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EBC430;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x20 = t2;
                goto L_1EBC408;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x20 = t2;
            L_1EBC408:
            t3 = Pixelfactor.IP.UI.Screens.OrdersHelper.CanPlayerOrderUnit(x20);
            if (x19 == 0) {
                x0 = t3;
                goto L_1EBC430;
            }
            UnityEngine.GameObject.SetActive(x19, (t3 & 1)); // tail call
            return;
            L_1EBC430:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBC434 Offset: 0x1EBC434
        private void OrderShipMoveHereButtonClick()
        {
            if ((*(0x3B0A7EC) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EBC474;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0A7EC) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EBC474:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1EBC484;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1EBC484:
            if (*(0x3B067FB) != 0) goto L_1EBC4A4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EBC4A4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EBC4B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EBC4B8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EBC510;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x20 = t1;
                goto L_1EBC4EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x20 = t1;
            L_1EBC4EC:
            Pixelfactor.IP.UI.Screens.OrdersHelper.FindOrCreateNpcAndFleetAndPilotShip(x20);
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderMoveToSectorTarget(x0, this.<SectorTarget>k__BackingField, 0); // tail call
            return;
            L_1EBC510:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBC514 Offset: 0x1EBC514
        private void SetWaypointButtonClick()
        {
            if ((*(0x3B0A7ED) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EBC548;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A7ED) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EBC548:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1EBC558;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1EBC558:
            if (*(0x3B067FB) != 0) goto L_1EBC578;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EBC578:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EBC58C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EBC58C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EBC5C8;
            if (this.<SectorTarget>k__BackingField == 0) goto L_1EBC5C8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
                goto L_1EBC5C8;
            }
            Pixelfactor.IP.Engine.GamePlayer.SetCustomWaypointToSectorPosition(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0), MEM64(this.<SectorTarget>k__BackingField + 0x30), 1, 0); // tail call
            return;
            L_1EBC5C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBC5CC Offset: 0x1EBC5CC
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
