// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Components
// TypeDefIndex: 938
// ============================================================================
namespace Pixelfactor.IP.UI.Components
{
    public class CloakImageComponent : MonoBehaviour
    {
        // ---- Fields ----
        public CloakComponent TargetCloakComponent; // 0x18
        private Nullable<CloakState> previousCloakState; // 0x20
        private float currentElapsedTime; // 0x28
        public float Duration; // 0x2C
        public float FadeDuration; // 0x30
        private Color startColor; // 0x34
        public Image Image; // 0x48
        public bool DeactivateInsteadOfDisable; // 0x50

        // ---- Methods ----

        // RVA: 0x1EBE794 Offset: 0x1EBE794
        private void Awake()
        {
            if ((*(0x3B0A809) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1EBE7C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A809) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1EBE7C8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Image;
                goto L_1EBE7DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Image;
            L_1EBE7DC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1EBE824;
            if (this.Image == 0) {
                x0 = this.Image;
                goto L_1EBE830;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.Image) + 0x298))(this.Image, MEM64(MEM64(this.Image) + 0x2A0), x2, x3, x4, x5, x6, x7);
            this.startColor = f0;
            MEM64(this + 0x3C) = f1;
            MEM64(this + 0x3C) = f2;
            MEM64(this + 0x44) = f3;
            Pixelfactor.IP.UI.Components.CloakImageComponent.SetImageActive(this, 0); // tail call
            return;
            L_1EBE824:
            return;
            L_1EBE830:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBE834 Offset: 0x1EBE834
        private void SetImageActive(bool active)
        {
            if (this.Image == 0) {
                x0 = this.Image;
                x1 = active;
                goto L_1EBE87C;
            }
            if (this.DeactivateInsteadOfDisable == 0) {
                x19 = active;
                goto L_1EBE86C;
            }
            t1 = UnityEngine.Component.get_gameObject(this.Image);
            if (t1 == 0) {
                x0 = t1;
                goto L_1EBE87C;
            }
            UnityEngine.GameObject.SetActive(t1, (active & 1)); // tail call
            return;
            L_1EBE86C:
            UnityEngine.Behaviour.set_enabled(t1, (active & 1)); // tail call
            return;
            L_1EBE87C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBE880 Offset: 0x1EBE880
        public void ClearState()
        {
            Pixelfactor.IP.UI.Components.CloakImageComponent.SetImageActive(this, 0);
            this.TargetCloakComponent = 0;
            IL2CPP_WRITE_BARRIER((this + 0x18), 0);
            MEM32((this + 0x18) + 0x10) = 0;
            MEM64((this + 0x18) + 0x8) = 0;
            return;
        }

        // RVA: 0x1EBE8B0 Offset: 0x1EBE8B0
        public void Tick()
        {
            if ((*(0x3B0A80A) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1EBE90C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<CloakState>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<CloakState>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<CloakState>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A80A) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1EBE90C:
            local_8 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.TargetCloakComponent;
                goto L_1EBE924;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.TargetCloakComponent;
            L_1EBE924:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1EBE964;
            if (this.TargetCloakComponent == 0) {
                x0 = t1;
                goto L_1EBEA90;
            }
            System.Nullable<Int32Enum>.ctor((sp + 8), MEM32(this.TargetCloakComponent + 0x8C));
            x1 = 0;
            x8 = 0;
            goto L_1EBE96C;
            L_1EBE964:
            x1 = 0;
            x8 = 0;
            L_1EBE96C:
            if ((x1 >> 32) != MEM32(this + 0x24)) goto L_1EBE994;
            if (((((x1 & 0xff) == 0 ? 1 : 0) ^ ((this.previousCloakState & 0xff) != 0 ? 1 : 0)) & 1) != 0) goto L_1EBE9A0;
            L_1EBE994:
            Pixelfactor.IP.UI.Components.CloakImageComponent.OnCloakStateChange(this, x1);
            x8 = 0;
            L_1EBE9A0:
            if ((x8 & 0xff) == 0) goto L_1EBEA80;
            if (local_c == 1) goto L_1EBEA20;
            if (local_c != 3) goto L_1EBEA80;
            t2 = UnityEngine.Time.get_deltaTime();
            this.currentElapsedTime = ((this.currentElapsedTime + t2) > this.Duration ? 0 : (this.currentElapsedTime + t2));
            if (this.Image == 0) {
                x0 = this.Image;
                goto L_1EBEA90;
            }
            x0 = this.Image;
            x1 = MEM64(MEM64(this.Image) + 0x2B0);
            x9 = MEM64(MEM64(this.Image) + 0x2A8);
            goto L_1EBEA7C;
            L_1EBEA20:
            t3 = UnityEngine.Time.get_deltaTime();
            this.currentElapsedTime = ((this.currentElapsedTime + t3) > this.Duration ? 0 : (this.currentElapsedTime + t3));
            if (this.Image == 0) {
                x0 = this.Image;
                goto L_1EBEA90;
            }
            x0 = this.Image;
            x1 = MEM64(MEM64(this.Image) + 0x2B0);
            x9 = MEM64(MEM64(this.Image) + 0x2A8);
            L_1EBEA7C:
            t4 = INDIRECT_CALL(x9)(x0, x1, x2, x3, x4, x5, x6, x7);
            L_1EBEA80:
            return;
            L_1EBEA90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBEA94 Offset: 0x1EBEA94
        private void OnCloakStateChange(Nullable<CloakState> newState)
        {
            if ((*(0x3B0A80B) & 1) != 0) {
                x19 = this;
                x20 = newState;
                goto L_1EBEAD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<CloakState>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<CloakState>.get_HasValue()));
            *(0x3B0A80B) = 1;
            L_1EBEAD0:
            this.previousCloakState = newState;
            if ((newState & 0xff) == 0) goto L_1EBEB20;
            if ((newState >> 32) > 3) goto L_1EBEB14;
            goto (0x1ebeb04 + MEM8(0x2b421f0[(newState >> 32)])); // indirect jump / switch
            L_1EBEB14:
            return;
            L_1EBEB20:
            Pixelfactor.IP.UI.Components.CloakImageComponent.SetImageActive(this, 0); // tail call
            return;
        }

        // RVA: 0x1EBEB88 Offset: 0x1EBEB88
        private void AnimateTime()
        {
            t1 = UnityEngine.Time.get_deltaTime();
            this.currentElapsedTime = ((this.currentElapsedTime + t1) > this.Duration ? 0 : (this.currentElapsedTime + t1));
            return;
        }

        // RVA: 0x1EBEBC4 Offset: 0x1EBEBC4
        private void OnDisable()
        {
            this.currentElapsedTime = 0;
            return;
        }

        // RVA: 0x1EBEBCC Offset: 0x1EBEBCC
        public void .ctor()
        {
            this.DeactivateInsteadOfDisable = 1;
            this.Duration = *(0x2B41758);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
