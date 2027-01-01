// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 283
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class ToggleButton : MonoBehaviour
    {
        // ---- Fields ----
        public Color ActiveColor; // 0x18
        public Graphic ColorTarget; // 0x28
        private Color defaultColor; // 0x30
        private bool isActive; // 0x40

        // ---- Methods ----

        // RVA: 0x20B0DAC Offset: 0x20B0DAC
        public bool get_IsActive()
        {
            return this.isActive;
        }

        // RVA: 0x20B0DB4 Offset: 0x20B0DB4
        public void set_IsActive(bool value)
        {
            if (this.isActive != (value & 1)) {
                x0 = this;
                x8 = (value & 1);
                goto L_20B0DC8;
            }
            return;
            L_20B0DC8:
            this.isActive = x8;
            goto MEM64(MEM64(this) + 0x178); // indirect jump / switch
        }

        // RVA: 0x20B0DD8 Offset: 0x20B0DD8
        protected virtual void onActiveChanged()
        {
        }

        // RVA: 0x20B0EA4 Offset: 0x20B0EA4
        private void Awake()
        {
            if ((*(0x3B0B9A0) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_20B0ED8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B9A0) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_20B0ED8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.ColorTarget;
                goto L_20B0EEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.ColorTarget;
            L_20B0EEC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20B0F20;
            if (this.ColorTarget == 0) {
                x0 = this.ColorTarget;
                goto L_20B0F2C;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.ColorTarget) + 0x298))(this.ColorTarget, MEM64(MEM64(this.ColorTarget) + 0x2A0), x2, x3, x4, x5, x6, x7);
            this.defaultColor = f0;
            MEM64(this + 0x38) = f1;
            MEM64(this + 0x38) = f2;
            this.isActive = f3;
            L_20B0F20:
            return;
            L_20B0F2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B0DDC Offset: 0x20B0DDC
        private void UpdateColor()
        {
            if ((*(0x3B0B9A1) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_20B0E10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B9A1) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_20B0E10:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.ColorTarget;
                goto L_20B0E24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.ColorTarget;
            L_20B0E24:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20B0E80;
            if (this.isActive == 0) {
                x0 = this.ColorTarget;
                x8 = this.isActive;
                goto L_20B0E8C;
            }
            if (this.ColorTarget == 0) {
                x0 = this.ColorTarget;
                goto L_20B0EA0;
            }
            x0 = this.ColorTarget;
            x10 = (this + 0x20);
            x11 = (this + 0x24);
            x8 = (this + 0x18);
            x9 = (this + 0x1c);
            L_20B0E58:
            goto MEM64(MEM64(x0) + 0x2A8); // indirect jump / switch
            L_20B0E80:
            return;
            L_20B0E8C:
            if (x0 != 0) {
                x10 = (this + 0x38);
                x11 = (this + 0x3c);
                x8 = (this + 0x30);
                x9 = (this + 0x34);
                goto L_20B0E58;
            }
            L_20B0EA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B0F30 Offset: 0x20B0F30
        private void Start()
        {
            if (this.isActive == 0) goto L_20B0F44;
            goto MEM64(MEM64(this) + 0x178); // indirect jump / switch
            L_20B0F44:
            return;
        }

        // RVA: 0x20B0F48 Offset: 0x20B0F48
        public void .ctor()
        {
            this.defaultColor = ?;
            this.ActiveColor = *(0x2B421B0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
