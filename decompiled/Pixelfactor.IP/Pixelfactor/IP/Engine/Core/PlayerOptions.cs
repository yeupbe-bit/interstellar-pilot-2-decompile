// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Core
// TypeDefIndex: 2174
// ============================================================================
namespace Pixelfactor.IP.Engine.Core
{
    public class PlayerOptions : MonoBehaviour
    {
        // ---- Fields ----
        public bool UI_AutoHideShields; // 0x18
        public bool UI_ScreenSpaceShields; // 0x19
        public bool UI_ShowPointDefenceTurrets; // 0x1A
        public bool General_AllowFireAtNeutral; // 0x1B
        public bool General_AllowFireAtAllied; // 0x1C
        public bool Video_WormholeAnimationEnabled; // 0x1D
        public bool General_CameraShakeOnShieldHit; // 0x1E
        public bool General_CameraShakeOnHullHit; // 0x1F
        public bool General_ReceiveDistressCalls; // 0x20
        public bool UI_ShowHudHeader; // 0x21
        public bool UI_ShowHudComponents; // 0x22
        public bool UI_ShowHudTargetPanel; // 0x23
        public bool UI_ShowHudControls; // 0x24
        public bool UI_ShowHudIndicators; // 0x25
        public bool UI_ShowHudRadar; // 0x26
        public bool UI_ShowHudTargets; // 0x27
        public bool UI_ShowHudMenu; // 0x28
        public bool UI_ShowHudDialog; // 0x29
        public bool UI_ShowHudTargetIndicators; // 0x2A
        public bool Audio_MissileLockSound; // 0x2B
        public float MinHudCameraRotationRate; // 0x2C
        public float MaxHudCameraRotationRate; // 0x30
        public float HudCameraRotationRate; // 0x34

        // ---- Methods ----

        // RVA: 0x21308C8 Offset: 0x21308C8
        public float GetHudCameraRotationRotate()
        {
            return this;
        }

        // RVA: 0x21308F4 Offset: 0x21308F4
        public void .ctor()
        {
            this.UI_AutoHideShields = 1;
            this.General_AllowFireAtNeutral = 1;
            this.Video_WormholeAnimationEnabled = 1;
            this.General_CameraShakeOnHullHit = 0x101010101010101;
            this.UI_ShowHudControls = 0x101010101010101;
            this.MinHudCameraRotationRate = *(0x2B45048);
            this.HudCameraRotationRate = 0x3f000000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
