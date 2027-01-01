// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Settings
// TypeDefIndex: 1659
// ============================================================================
namespace Pixelfactor.IP.Engine.Settings
{
    public class HudCameraSettings : MonoBehaviour
    {
        // ---- Fields ----
        public float SmoothDampTime; // 0x18
        public float CamRelativeXAngle; // 0x1C
        public float CamRotationLerpRate; // 0x20
        public bool AllowCameraThroughObjects; // 0x24
        public float DestroyedUnitTargetTimeout; // 0x28
        public bool LerpCameraToTarget; // 0x2C
        public float CooldownTime; // 0x30
        public float OrbitPanGestureMinRotationSpeed; // 0x34
        public float OrbitPanGestureMaxRotationSpeed; // 0x38
        public float OrbitPanGestureSpeedMultiplier; // 0x3C
        public float OrbitPanGestureMinElevationSpeed; // 0x40
        public float OrbitPanGestureMaxElevationSpeed; // 0x44
        public float MaxManualOrbitAngleX; // 0x48
        public float DefaultElevation; // 0x4C
        public float DefaultZoom; // 0x50
        public float MouseWheelZoomRate; // 0x54

        // ---- Methods ----

        // RVA: 0x20260EC Offset: 0x20260EC
        public void .ctor()
        {
            this.CamRotationLerpRate = 0x41100000;
            this.DestroyedUnitTargetTimeout = 0x41200000;
            this.SmoothDampTime = *(0x2B43B10);
            this.AllowCameraThroughObjects = 1;
            this.LerpCameraToTarget = 1;
            this.CooldownTime = *(0x2B43C20);
            this.OrbitPanGestureMaxRotationSpeed = *(0x2B43C30);
            this.DefaultZoom = 0x3f80;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
