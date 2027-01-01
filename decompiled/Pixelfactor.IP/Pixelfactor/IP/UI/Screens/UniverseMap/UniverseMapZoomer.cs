// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.UniverseMap
// TypeDefIndex: 383
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.UniverseMap
{
    public class UniverseMapZoomer : MonoBehaviour
    {
        // ---- Fields ----
        public float ButtonChangeZoomRate; // 0x18
        public RepeatableButton ZoomInButton; // 0x20
        public RepeatableButton ZoomOutButton; // 0x28
        public UniverseMapScreen UniverseMapScreen; // 0x30
        public float MouseScrollZoomRate; // 0x38

        // ---- Methods ----

        // RVA: 0x2181888 Offset: 0x2181888
        public void UpdateZoom()
        {
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapZoomer.UpdateZoomLevel(this); // tail call
            return;
        }

        // RVA: 0x2183AD4 Offset: 0x2183AD4
        private void UpdateZoomLevel()
        {
            if (this.ZoomInButton == 0) {
                x0 = this;
                goto L_2183B44;
            }
            if (MEM8(this.ZoomInButton + 0x18) == 0) {
                x19 = this;
                goto L_2183B08;
            }
            t1 = RealTime.get_deltaTime();
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapZoomer.ChangeZoom(this, x1);
            L_2183B08:
            if (this.ZoomOutButton == 0) goto L_2183B44;
            if (MEM8(this.ZoomOutButton + 0x18) == 0) goto L_2183B38;
            t2 = RealTime.get_deltaTime();
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapZoomer.ChangeZoom(this, x1); // tail call
            return;
            L_2183B38:
            return;
            L_2183B44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2183BA0 Offset: 0x2183BA0
        private void MouseScroll()
        {
            if (this.UniverseMapScreen == 0) {
                x0 = this;
                goto L_2183BE0;
            }
            UnityEngine.Input.get_mouseScrollDelta();
            if (this.UniverseMapScreen == 0) {
                x0 = this.UniverseMapScreen;
                goto L_2183BE0;
            }
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.SetScaleFactor(this.UniverseMapScreen, x1); // tail call
            return;
            L_2183BE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2183B74 Offset: 0x2183B74
        private void ZoomOut()
        {
            t1 = RealTime.get_deltaTime();
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapZoomer.ChangeZoom(this, x1); // tail call
            return;
        }

        // RVA: 0x2183B48 Offset: 0x2183B48
        private void ZoomIn()
        {
            t1 = RealTime.get_deltaTime();
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapZoomer.ChangeZoom(this, x1); // tail call
            return;
        }

        // RVA: 0x2183C04 Offset: 0x2183C04
        public void SetMinZoom()
        {
            if (this.UniverseMapScreen == 0) {
                x0 = this.UniverseMapScreen;
                goto L_2183C1C;
            }
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.SetScaleFactor(this.UniverseMapScreen, x1); // tail call
            return;
            L_2183C1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2183C54 Offset: 0x2183C54
        public void SetMaxZoom()
        {
            if (this.UniverseMapScreen == 0) {
                x0 = this.UniverseMapScreen;
                goto L_2183C6C;
            }
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.SetScaleFactor(this.UniverseMapScreen, x1); // tail call
            return;
            L_2183C6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2183BE4 Offset: 0x2183BE4
        public void ChangeZoom(float change)
        {
            if (this.UniverseMapScreen == 0) {
                x0 = this.UniverseMapScreen;
                x1 = change;
                goto L_2183C00;
            }
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.SetScaleFactor(this.UniverseMapScreen, change); // tail call
            return;
            L_2183C00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2183C20 Offset: 0x2183C20
        public float get_MinZoom()
        {
            if (this.UniverseMapScreen == 0) {
                x0 = this;
                goto L_2183C38;
            }
            return this;
            L_2183C38:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x2183C70 Offset: 0x2183C70
        public float get_MaxZoom()
        {
            if (this.UniverseMapScreen == 0) {
                x0 = this;
                goto L_2183C88;
            }
            return this;
            L_2183C88:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x21819F8 Offset: 0x21819F8
        public void ResetZoom()
        {
            if (this.UniverseMapScreen == 0) {
                x0 = this.UniverseMapScreen;
                goto L_2181A10;
            }
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.SetScaleFactor(this.UniverseMapScreen, x1); // tail call
            return;
            L_2181A10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2183C3C Offset: 0x2183C3C
        public void SetZoomLevel(float scaleFactor)
        {
            if (this.UniverseMapScreen == 0) {
                x0 = this.UniverseMapScreen;
                x1 = scaleFactor;
                goto L_2183C50;
            }
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.SetScaleFactor(this.UniverseMapScreen, scaleFactor); // tail call
            return;
            L_2183C50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2183C8C Offset: 0x2183C8C
        public void .ctor()
        {
            this.ButtonChangeZoomRate = 0x41800000;
            this.MouseScrollZoomRate = 0x3dcc;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
