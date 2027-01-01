// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Hud
// TypeDefIndex: 695
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Hud
{
    public class HudComponentManager : MonoBehaviour
    {
        // ---- Fields ----
        public CanvasGroup CurrentSpeedCanvasGroup; // 0x18
        public CanvasGroup CommsCanvasGroup; // 0x20
        public CanvasGroup CompassCanvasGroup; // 0x28
        public CanvasGroup CapacitorCanvasGroup; // 0x30
        public CanvasGroup ComponentsCanvasGroup; // 0x38
        public CanvasGroup TargetPanelCanvasGroup; // 0x40
        public CanvasGroup ThrottleCanvasGroup; // 0x48
        public CanvasGroup DockOptionsCanvasGroup; // 0x50
        public CanvasGroup TractorOptionsCanvasGroup; // 0x58
        public CanvasGroup TurnOptionsCanvasGroup; // 0x60
        public CanvasGroup TargetsCanvasGroup; // 0x68
        public CanvasGroup DialogCanvasGroup; // 0x70
        public CanvasGroup MissileLocksCanvasGroup; // 0x78
        public CanvasGroup WorldSpaceShieldsCanvasGroup; // 0x80
        public CanvasGroup WorldSpaceHullCanvasGroup; // 0x88
        public CanvasGroup ScreenSpaceShieldsCanvasGroup; // 0x90
        public CanvasGroup ScreenSpaceHullCanvasGroup; // 0x98
        public CanvasGroup AutoPilotCanvasGroup; // 0xA0
        public CanvasGroup CameraControlsCanvasGroup; // 0xA8

        // ---- Methods ----

        // RVA: 0x21F1FBC Offset: 0x21F1FBC
        public CanvasGroup GetHudComponent(HudComponent componentType)
        {
            if ((*(0x3B0C5D9) & 1) != 0) {
                x1 = componentType;
                x19 = this;
                x20 = componentType;
                goto L_21F2020;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Hud.HudComponent));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT("The HudComponent of type {0} is not known" /* string literal */);
            *(0x3B0C5D9) = 1;
            L_21F2020:
            if (componentType > 0x11) goto L_21F2178;
            goto (0x21f2050 + MEM8(0x2b455d0[componentType])); // indirect jump / switch
            L_21F2178:
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) goto L_21F2190;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            L_21F2190:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_21F223C;
            }
            local_c = x20;
            il2cpp_helper_0xB0EA88(typeof(Pixelfactor.IP.UI.Screens.Hud.HudComponent));
            t2 = System.String.Format("The HudComponent of type {0} is not known" /* string literal */, x0);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = t2;
                goto L_21F21F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = t2;
            L_21F21F8:
            UnityEngine.Debug.LogWarning(x20, this);
            x0 = 0;
            goto L_21F223C;
            L_21F223C:
            return x0;
        }

        // RVA: 0x21F2250 Offset: 0x21F2250
        public void SetHudComponentVisible(HudComponent componentType, bool visible)
        {
            if ((*(0x3B0C5DA) & 1) != 0) {
                x19 = visible;
                x2 = visible;
                x20 = componentType;
                x21 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21F2290;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C5DA) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_21F2290:
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudComponentManager.GetHudComponent(this, componentType);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t1;
                goto L_21F22B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t1;
            L_21F22B4:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21F22E8;
            if (x20 == 0) {
                x0 = t2;
                goto L_21F22F8;
            }
            UnityEngine.Behaviour.set_enabled(x20, (visible & 1)); // tail call
            return;
            L_21F22E8:
            return;
            L_21F22F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F22FC Offset: 0x21F22FC
        public bool GetHudComponentActive(HudComponent componentType)
        {
            if ((*(0x3B0C5DB) & 1) != 0) {
                x19 = componentType;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21F2338;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C5DB) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21F2338:
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudComponentManager.GetHudComponent(this, componentType);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t1;
                goto L_21F235C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t1;
            L_21F235C:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_21F2398;
            if (x19 == 0) {
                x0 = t2;
                goto L_21F23AC;
            }
            t3 = UnityEngine.Component.get_gameObject(x19);
            if (t3 == 0) {
                x0 = t3;
                goto L_21F23AC;
            }
            return UnityEngine.GameObject.get_activeInHierarchy(t3); // tail call
            L_21F2398:
            return 0;
            L_21F23AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F23B0 Offset: 0x21F23B0
        public void SetHudComponentActive(HudComponent componentType, bool active)
        {
            if ((*(0x3B0C5DC) & 1) != 0) {
                x19 = active;
                x2 = active;
                x20 = componentType;
                x21 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21F23F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C5DC) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_21F23F0:
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudComponentManager.GetHudComponent(this, componentType);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t1;
                goto L_21F2414;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t1;
            L_21F2414:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21F2454;
            if (x20 == 0) {
                x0 = t2;
                goto L_21F2464;
            }
            t3 = UnityEngine.Component.get_gameObject(x20);
            if (t3 == 0) {
                x0 = t3;
                goto L_21F2464;
            }
            UnityEngine.GameObject.SetActive(t3, (active & 1)); // tail call
            return;
            L_21F2454:
            return;
            L_21F2464:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F2468 Offset: 0x21F2468
        public void SetHudComponentInteractable(HudComponent componentType, bool interactable)
        {
            if ((*(0x3B0C5DD) & 1) != 0) {
                x19 = interactable;
                x2 = interactable;
                x20 = componentType;
                x21 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21F24A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C5DD) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_21F24A8:
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudComponentManager.GetHudComponent(this, componentType);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t1;
                goto L_21F24CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t1;
            L_21F24CC:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21F2500;
            if (x20 == 0) {
                x0 = t2;
                goto L_21F2510;
            }
            UnityEngine.CanvasGroup.set_interactable(x20, (interactable & 1)); // tail call
            return;
            L_21F2500:
            return;
            L_21F2510:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F2514 Offset: 0x21F2514
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
