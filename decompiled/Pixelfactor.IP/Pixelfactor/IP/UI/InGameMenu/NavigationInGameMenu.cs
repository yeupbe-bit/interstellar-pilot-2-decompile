// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.InGameMenu
// TypeDefIndex: 886
// ============================================================================
namespace Pixelfactor.IP.UI.InGameMenu
{
    public class NavigationInGameMenu : MonoBehaviour
    {
        // ---- Fields ----
        public Button ClearWaypointButton; // 0x18
        public HudScreen Hud; // 0x20

        // ---- Methods ----

        // RVA: 0x1EB2CB8 Offset: 0x1EB2CB8
        private void Awake()
        {
            if ((*(0x3B0A778) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1EB2CF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.InGameMenu.NavigationInGameMenu.ClearWaypointButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0A778) = 1;
            L_1EB2CF0:
            if (this.ClearWaypointButton == 0) goto L_1EB2D48;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1EB2D48;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.InGameMenu.NavigationInGameMenu.ClearWaypointButtonClick()));
            if (MEM64(this.ClearWaypointButton + 0xF8) == 0) goto L_1EB2D48;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ClearWaypointButton + 0xF8), x0); // tail call
            return;
            L_1EB2D48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB2D4C Offset: 0x1EB2D4C
        private void Update()
        {
            if ((*(0x3B0A779) & 1) != 0) {
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1EB2D84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A779) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1EB2D84:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = this.ClearWaypointButton;
                x21 = this.Hud;
                goto L_1EB2D98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = this.ClearWaypointButton;
            x21 = this.Hud;
            L_1EB2D98:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1EB2E18;
            if (this.Hud == 0) {
                x0 = this.Hud;
                goto L_1EB2E3C;
            }
            t2 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this.Hud);
            if (t2 == 0) {
                x0 = t2;
                goto L_1EB2E3C;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(t2 + 0x4B0);
                goto L_1EB2DD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(t2 + 0x4B0);
            L_1EB2DD8:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_1EB2E18;
            if (this.Hud == 0) {
                x0 = this.Hud;
                goto L_1EB2E3C;
            }
            t4 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this.Hud);
            if (t4 == 0) {
                x0 = t4;
                goto L_1EB2E3C;
            }
            if (MEM64(t4 + 0x4B0) == 0) {
                x0 = MEM64(t4 + 0x4B0);
                goto L_1EB2E3C;
            }
            t5 = Pixelfactor.IP.Engine.GamePlayer.get_HasCustomWaypoint(MEM64(t4 + 0x4B0));
            if (x19 != 0) {
                x0 = t5;
                goto L_1EB2E20;
            }
            x0 = t5;
            goto L_1EB2E3C;
            L_1EB2E18:
            if (x19 == 0) {
                x0 = 0;
                goto L_1EB2E3C;
            }
            x0 = 0;
            L_1EB2E20:
            UnityEngine.UI.Selectable.set_interactable(x19, (x0 & 1)); // tail call
            return;
            L_1EB2E3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB2E40 Offset: 0x1EB2E40
        private void ClearWaypointButtonClick()
        {
            if (this.Hud == 0) {
                x0 = this.Hud;
                goto L_1EB2E6C;
            }
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this.Hud);
            if (t1 == 0) {
                x0 = t1;
                goto L_1EB2E6C;
            }
            if (MEM64(t1 + 0x4B0) == 0) {
                x0 = MEM64(t1 + 0x4B0);
                goto L_1EB2E6C;
            }
            Pixelfactor.IP.Engine.GamePlayer.ClearCustomWaypoint(MEM64(t1 + 0x4B0)); // tail call
            return;
            L_1EB2E6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB2E70 Offset: 0x1EB2E70
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
