// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 152
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class InGameMenuBase : MonoBehaviour
    {
        // ---- Fields ----
        private InGameMenuBase backMenu; // 0x18
        public InGameMenuControllerUI MenuController; // 0x20
        public bool AllowAutoClose; // 0x28

        // ---- Methods ----

        // RVA: 0x1E755DC Offset: 0x1E755DC
        public Unit get_PlayerUnit()
        {
            if (this.MenuController == 0) {
                x0 = this;
                goto L_1E755FC;
            }
            if (MEM64(this.MenuController + 0x38) == 0) {
                x0 = MEM64(this.MenuController + 0x38);
                goto L_1E755FC;
            }
            return Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(MEM64(this.MenuController + 0x38)); // tail call
            L_1E755FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E75600 Offset: 0x1E75600
        public HudScreen get_Hud()
        {
            if (this.MenuController == 0) {
                x0 = this;
                goto L_1E75618;
            }
            return MEM64(this.MenuController + 0x38);
            L_1E75618:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7561C Offset: 0x1E7561C
        public InGameMenuBase get_BackMenu()
        {
            return this.backMenu;
        }

        // RVA: 0x1E75624 Offset: 0x1E75624
        public void set_BackMenu(InGameMenuBase value)
        {
            this.backMenu = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1E7562C Offset: 0x1E7562C
        private void OnEnable()
        {
            if (this.MenuController == 0) {
                x0 = this.MenuController;
                x1 = this;
                goto L_1E75644;
            }
            Pixelfactor.IP.UI.InGameMenuControllerUI.OpenNewMenu(this.MenuController, this); // tail call
            return;
            L_1E75644:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E756E4 Offset: 0x1E756E4
        public void .ctor()
        {
            this.AllowAutoClose = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
