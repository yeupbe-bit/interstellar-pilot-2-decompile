// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 93
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class CloakButtonUI : MonoBehaviour
    {
        // ---- Fields ----
        private Button button; // 0x18
        public float CheckEnabledFrequency; // 0x20
        private HudScreen hud; // 0x28
        private float nextCheck; // 0x30

        // ---- Methods ----

        // RVA: 0x1E625A0 Offset: 0x1E625A0
        public void Cloak()
        {
            Pixelfactor.IP.UI.CloakButtonUI.UpdateEnabled(this);
            if (this.button == 0) goto L_1E62638;
            if (MEM8(this.button + 0xD0) == 0) {
                x19 = this;
                goto L_1E62628;
            }
            if (this.hud == 0) {
                x0 = this.hud;
                goto L_1E62638;
            }
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this.hud);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E62638;
            }
            if (MEM64(t1 + 0x88) == 0) {
                x0 = t1;
                goto L_1E62638;
            }
            if (MEM64(MEM64(t1 + 0x88) + 0xD8) == 0) {
                x0 = t1;
                goto L_1E62638;
            }
            if (this.hud == 0) {
                x0 = this.hud;
                goto L_1E62638;
            }
            t2 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this.hud);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E62638;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E62638;
            }
            if (MEM64(t3 + 0x88) == 0) {
                x0 = t3;
                goto L_1E62638;
            }
            if (MEM64(MEM64(t3 + 0x88) + 0xD8) == 0) {
                x0 = MEM64(MEM64(t3 + 0x88) + 0xD8);
                goto L_1E62638;
            }
            if (MEM32(MEM64(MEM64(t1 + 0x88) + 0xD8) + 0x8C) == 0) {
                x0 = MEM64(MEM64(t3 + 0x88) + 0xD8);
                x1 = 0;
                goto L_1E62624;
            }
            Pixelfactor.IP.Engine.UnitComponents.CloakComponent.StartDecloak(MEM64(MEM64(t3 + 0x88) + 0xD8));
            goto L_1E62628;
            L_1E62624:
            Pixelfactor.IP.Engine.UnitComponents.CloakComponent.StartCloak(x0);
            L_1E62628:
            Pixelfactor.IP.UI.CloakButtonUI.UpdateEnabled(this); // tail call
            return;
            L_1E62638:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6275C Offset: 0x1E6275C
        public bool GetShouldBeEnabled()
        {
            if ((*(0x3B0A3E3) & 1) != 0) {
                x19 = this;
                goto L_1E62788;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A3E3) = 1;
            L_1E62788:
            if (this.hud == 0) {
                x0 = this.hud;
                goto L_1E62814;
            }
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this.hud);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E62814;
            }
            if (MEM64(t1 + 0x88) == 0) {
                x0 = t1;
                goto L_1E62814;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = MEM64(MEM64(t1 + 0x88) + 0xD8);
                x20 = MEM64(t1 + 0x88);
                goto L_1E627C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = MEM64(MEM64(t1 + 0x88) + 0xD8);
            x20 = MEM64(t1 + 0x88);
            L_1E627C0:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_1E627FC;
            if (MEM64(x20 + 0xD8) == 0) {
                x0 = MEM64(x20 + 0xD8);
                goto L_1E62814;
            }
            if (MEM32(MEM64(x20 + 0xD8) + 0x8C) == 2) goto L_1E62804;
            if (MEM32(MEM64(x20 + 0xD8) + 0x8C) != 0) goto L_1E627FC;
            return Pixelfactor.IP.Engine.UnitComponents.CloakComponent.get_CanCloak(MEM64(x20 + 0xD8)); // tail call
            L_1E627FC:
            x0 = 0;
            goto L_1E62808;
            L_1E62804:
            x0 = 1;
            L_1E62808:
            return x0;
            L_1E62814:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E62818 Offset: 0x1E62818
        private void Start()
        {
            if ((*(0x3B0A3E4) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<Button>()));
                goto L_1E62874;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.CloakButtonUI.Cloak()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Button>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<HudScreen>()));
            *(0x3B0A3E4) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<Button>()));
            L_1E62874:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.button = t1;
            IL2CPP_WRITE_BARRIER((this + 0x18), t1);
            if (MEM64((this + 0x18)) == 0) goto L_1E62924;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E62924;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.CloakButtonUI.Cloak()));
            if (MEM64(MEM64((this + 0x18)) + 0xF8) == 0) goto L_1E62924;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(MEM64((this + 0x18)) + 0xF8), x0);
            t2 = UnityEngine.Component.get_gameObject(this);
            t3 = Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<object>(t2);
            this.hud = t3;
            IL2CPP_WRITE_BARRIER((this + 0x28), t3);
            Pixelfactor.IP.UI.CloakButtonUI.UpdateEnabled(this); // tail call
            return;
            L_1E62924:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E62928 Offset: 0x1E62928
        private void Update()
        {
            t1 = UnityEngine.Time.get_time();
            if (t1 <= this.nextCheck) goto L_1E62960;
            Pixelfactor.IP.UI.CloakButtonUI.UpdateEnabled(this);
            t2 = UnityEngine.Time.get_time();
            this.nextCheck = (t2 + this.CheckEnabledFrequency);
            L_1E62960:
            return;
        }

        // RVA: 0x1E6263C Offset: 0x1E6263C
        private void UpdateEnabled()
        {
            t1 = Pixelfactor.IP.UI.CloakButtonUI.GetShouldBeEnabled(this);
            if (this.button == 0) {
                x0 = t1;
                goto L_1E62680;
            }
            if (((t1 ^ (MEM8(this.button + 0xD0) != 0 ? 1 : 0)) & 1) == 0) goto L_1E62678;
            UnityEngine.UI.Selectable.set_interactable(this.button, (t1 & 1)); // tail call
            return;
            L_1E62678:
            return;
            L_1E62680:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E62968 Offset: 0x1E62968
        public void .ctor()
        {
            this.CheckEnabledFrequency = 0x3e4c;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
