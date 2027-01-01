// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.SectorMap
// TypeDefIndex: 535
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.SectorMap
{
    public class SectorMapZoomer : MonoBehaviour
    {
        // ---- Fields ----
        public float ChangeZoomRate; // 0x18
        public float MaxZoom; // 0x1C
        public float MinZoom; // 0x20
        public float MouseWheelZoomRate; // 0x24
        public SectorMap SectorMap; // 0x28
        public RepeatableButton ZoomInButton; // 0x30
        public RepeatableButton ZoomOutButton; // 0x38

        // ---- Methods ----

        // RVA: 0x21C3824 Offset: 0x21C3824
        public void ChangeZoom(float change)
        {
            if (this.SectorMap == 0) {
                x0 = this;
                x1 = change;
                goto L_21C3840;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapZoomer.SetZoomLevel(this, change); // tail call
            return;
            L_21C3840:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x21BF37C Offset: 0x21BF37C
        public void Tick()
        {
            if ((*(0x3B0C3D8) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21BF3B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C3D8) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21BF3B0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.SectorMap;
                goto L_21BF3C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.SectorMap;
            L_21BF3C4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21BF3E8;
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapZoomer.UpdateZoomLevel(this); // tail call
            return;
            L_21BF3E8:
            return;
        }

        // RVA: 0x21C38A4 Offset: 0x21C38A4
        private void UpdateZoomLevel()
        {
            if (this.ZoomInButton == 0) {
                x0 = this;
                goto L_21C3914;
            }
            if (MEM8(this.ZoomInButton + 0x18) == 0) {
                x19 = this;
                goto L_21C38D8;
            }
            t1 = RealTime.get_deltaTime();
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapZoomer.ChangeZoom(this, x1);
            L_21C38D8:
            if (this.ZoomOutButton == 0) goto L_21C3914;
            if (MEM8(this.ZoomOutButton + 0x18) == 0) goto L_21C3908;
            t2 = RealTime.get_deltaTime();
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapZoomer.ChangeZoom(this, x1); // tail call
            return;
            L_21C3908:
            return;
            L_21C3914:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C3970 Offset: 0x21C3970
        private void MouseScroll()
        {
            if ((*(0x3B0C3D9) & 1) != 0) {
                x19 = this;
                x21 = &slot("Mouse ScrollWheel" /* string literal */);
                goto L_21C39A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Mouse ScrollWheel" /* string literal */);
            *(0x3B0C3D9) = 1;
            x21 = &slot("Mouse ScrollWheel" /* string literal */);
            L_21C39A4:
            t1 = UnityEngine.Input.GetAxis(MEM64(x21));
            if (t1 == 0) goto L_21C39E0;
            if (this.SectorMap == 0) goto L_21C39EC;
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapZoomer.SetZoomLevel(this, x1); // tail call
            return;
            L_21C39E0:
            return;
            L_21C39EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C3944 Offset: 0x21C3944
        private void ZoomOut()
        {
            t1 = RealTime.get_deltaTime();
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapZoomer.ChangeZoom(this, x1); // tail call
            return;
        }

        // RVA: 0x21C3918 Offset: 0x21C3918
        private void ZoomIn()
        {
            t1 = RealTime.get_deltaTime();
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapZoomer.ChangeZoom(this, x1); // tail call
            return;
        }

        // RVA: 0x21C39F0 Offset: 0x21C39F0
        public void SetMinZoom()
        {
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapZoomer.SetZoomLevel(this, x1); // tail call
            return;
        }

        // RVA: 0x21C39F8 Offset: 0x21C39F8
        public void SetMaxZoom()
        {
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapZoomer.SetZoomLevel(this, x1); // tail call
            return;
        }

        // RVA: 0x21C3844 Offset: 0x21C3844
        public void SetZoomLevel(float zoom)
        {
            if (this.SectorMap == 0) {
                x0 = this.SectorMap;
                x1 = zoom;
                goto L_21C38A0;
            }
            if ((this.MinZoom <= f0 ? (this.MaxZoom < 0 ? this.MaxZoom : f0) : this.MinZoom) == MEM32(this.SectorMap + 0xA8)) goto L_21C3894;
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.GetViewWorldPosition(this.SectorMap);
            if (this.SectorMap == 0) {
                x0 = this.SectorMap;
                goto L_21C38A0;
            }
            MEM32(this.SectorMap + 0xA8) = (this.MinZoom <= f0 ? (this.MaxZoom < 0 ? this.MaxZoom : f0) : this.MinZoom);
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.SetViewWorldPosition(this.SectorMap, x1); // tail call
            return;
            L_21C3894:
            return;
            L_21C38A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C3A00 Offset: 0x21C3A00
        public void .ctor()
        {
            this.ChangeZoomRate = *(0x2B45510);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
