// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Core
// TypeDefIndex: 2173
// ============================================================================
namespace Pixelfactor.IP.Engine.Core
{
    public class PlayerOptionConstants : MonoBehaviour
    {
        // ---- Fields ----
        public string UI_AutoHideShieldsKey; // 0x18
        public string UI_ScreenSpaceShieldsKey; // 0x20
        public string UI_ShowPointDefenceTurretsKey; // 0x28
        public string UI_ShowHudHeaderKey; // 0x30
        public string UI_ShowHudComponentsKey; // 0x38
        public string UI_ShowHudTargetPanelKey; // 0x40
        public string UI_ShowHudTargetsKey; // 0x48
        public string UI_ShowHudControlsKey; // 0x50
        public string UI_ShowHudDialogKey; // 0x58
        public string UI_ShowHudIndicatorsKey; // 0x60
        public string UI_ShowHudTargetIndicatorsKey; // 0x68
        public string General_AllowFireAtNeutralKey; // 0x70
        public string General_AllowFireAtAlliedKey; // 0x78
        public string General_CameraShakeOnShieldHitKey; // 0x80
        public string General_CameraShakeOnHullHitKey; // 0x88
        public bool General_DefaultCameraShakeOnHullHit; // 0x90
        public bool General_DefaultCameraShakeOnShieldHit; // 0x91
        public string General_ReceiveDistressCallsKey; // 0x98
        public bool General_DefaultReceiveDistressCalls; // 0xA0
        public string Video_LegacyFullScreenKey; // 0xA8
        public string Video_FullScreenModeKey; // 0xB0
        public string Video_RunInBackgroundKey; // 0xB8
        public string Video_TargetFrameRateKey; // 0xC0
        public string Video_WormholeAnimationEnabledKey; // 0xC8
        public int Video_DefaultTargetFrameRate; // 0xD0
        public bool Video_DefaultWormholeAnimationEnabled; // 0xD4
        public int[] Video_TargetFrameRates; // 0xD8
        public string Audio_MissileLockSoundKey; // 0xE0

        // ---- Methods ----

        // RVA: 0x21304F0 Offset: 0x21304F0
        public void .ctor()
        {
            if ((*(0x3B0BE1B) & 1) != 0) {
                x19 = this;
                x20 = &slot("ui_point_defence_turrets" /* string literal */);
                x21 = &slot("ui_hud_show_header" /* string literal */);
                x22 = &slot("ui_screen_space_shields" /* string literal */);
                x24 = &slot("ui_autohide_shields" /* string literal */);
                x25 = &slot("ui_hud_show_dialog" /* string literal */);
                x26 = &slot("ui_hud_show_controls" /* string literal */);
                x27 = &slot("ui_hud_show_targets" /* string literal */);
                x28 = &slot("ui_hud_show_target_panel" /* string literal */);
                goto L_2130688;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int[]));
            IL2CPP_RUNTIME_CLASS_INIT(metadata(Field$<PrivateImplementationDetails>.35A7B3A04D58B97225BCA224661EB0AC955FF33449364454A16F797152A2FEFE));
            IL2CPP_RUNTIME_CLASS_INIT("ui_hud_show_header" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("camera_shake_shield_hit" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("ui_hud_show_target_indicators" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("ui_hud_show_indicators" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("audio_missile_lock_sound" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("allow_fire_at_neutral" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("allow_fire_at_allied" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("ui_hud_show_controls" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("video_target_frame_rate" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("ui_hud_show_components" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("ui_hud_show_dialog" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("ui_hud_show_target_panel" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("video_run_in_background" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("video_full_screen_mode" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("video_full_screen" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("ui_hud_show_targets" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("ui_screen_space_shields" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("ui_autohide_shields" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("ui_point_defence_turrets" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("receive_distress_calls" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("video_wormhole_animation_enabled" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("camera_shake_hull_hit" /* string literal */);
            *(0x3B0BE1B) = 1;
            x20 = &slot("ui_point_defence_turrets" /* string literal */);
            x21 = &slot("ui_hud_show_header" /* string literal */);
            x22 = &slot("ui_screen_space_shields" /* string literal */);
            x24 = &slot("ui_autohide_shields" /* string literal */);
            x25 = &slot("ui_hud_show_dialog" /* string literal */);
            x26 = &slot("ui_hud_show_controls" /* string literal */);
            x27 = &slot("ui_hud_show_targets" /* string literal */);
            x28 = &slot("ui_hud_show_target_panel" /* string literal */);
            L_2130688:
            this.UI_AutoHideShieldsKey = MEM64(x24);
            IL2CPP_WRITE_BARRIER((this + 0x18), MEM64(x24));
            this.UI_ScreenSpaceShieldsKey = MEM64(x22);
            IL2CPP_WRITE_BARRIER((this + 0x20), MEM64(x22));
            this.UI_ShowPointDefenceTurretsKey = MEM64(x20);
            IL2CPP_WRITE_BARRIER((this + 0x28), MEM64(x20));
            this.UI_ShowHudHeaderKey = MEM64(x21);
            IL2CPP_WRITE_BARRIER((this + 0x30), MEM64(x21));
            this.UI_ShowHudComponentsKey = local_b0;
            IL2CPP_WRITE_BARRIER((this + 0x38), local_b0);
            this.UI_ShowHudTargetPanelKey = MEM64(x28);
            IL2CPP_WRITE_BARRIER((this + 0x40), MEM64(x28));
            this.UI_ShowHudTargetsKey = MEM64(x27);
            IL2CPP_WRITE_BARRIER((this + 0x48), MEM64(x27));
            this.UI_ShowHudControlsKey = MEM64(x26);
            IL2CPP_WRITE_BARRIER((this + 0x50), MEM64(x26));
            this.UI_ShowHudDialogKey = MEM64(x25);
            IL2CPP_WRITE_BARRIER((this + 0x58), MEM64(x25));
            this.UI_ShowHudIndicatorsKey = "ui_hud_show_indicators" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0x60), "ui_hud_show_indicators" /* string literal */);
            this.UI_ShowHudTargetIndicatorsKey = "ui_hud_show_target_indicators" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0x68), "ui_hud_show_target_indicators" /* string literal */);
            this.General_AllowFireAtNeutralKey = "allow_fire_at_neutral" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0x70), "allow_fire_at_neutral" /* string literal */);
            this.General_AllowFireAtAlliedKey = "allow_fire_at_allied" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0x78), "allow_fire_at_allied" /* string literal */);
            this.General_CameraShakeOnShieldHitKey = "camera_shake_shield_hit" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0x80), "camera_shake_shield_hit" /* string literal */);
            this.General_CameraShakeOnHullHitKey = "camera_shake_hull_hit" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0x88), "camera_shake_hull_hit" /* string literal */);
            this.General_DefaultCameraShakeOnHullHit = 1;
            this.General_ReceiveDistressCallsKey = "receive_distress_calls" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0x98), "receive_distress_calls" /* string literal */);
            this.General_DefaultReceiveDistressCalls = 1;
            this.Video_LegacyFullScreenKey = "video_full_screen" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0xA8), "video_full_screen" /* string literal */);
            this.Video_FullScreenModeKey = "video_full_screen_mode" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0xB0), "video_full_screen_mode" /* string literal */);
            this.Video_RunInBackgroundKey = "video_run_in_background" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0xB8), "video_run_in_background" /* string literal */);
            this.Video_TargetFrameRateKey = "video_target_frame_rate" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0xC0), "video_target_frame_rate" /* string literal */);
            this.Video_WormholeAnimationEnabledKey = "video_wormhole_animation_enabled" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0xC8), "video_wormhole_animation_enabled" /* string literal */);
            this.Video_DefaultTargetFrameRate = 0x3c;
            this.Video_DefaultWormholeAnimationEnabled = 1;
            il2cpp_helper_0xB0E9F0(typeof(int[]));
            System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(x0, metadata(Field$<PrivateImplementationDetails>.35A7B3A04D58B97225BCA224661EB0AC955FF33449364454A16F797152A2FEFE));
            this.Video_TargetFrameRates = x0;
            IL2CPP_WRITE_BARRIER((this + 0xD8), x0);
            this.Audio_MissileLockSoundKey = "audio_missile_lock_sound" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0xE0), "audio_missile_lock_sound" /* string literal */);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
