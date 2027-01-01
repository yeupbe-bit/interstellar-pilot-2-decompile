// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Hud.ShipComponents
// TypeDefIndex: 714
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Hud.ShipComponents
{
    public class ShipComponentHealthController : MonoBehaviour
    {
        // ---- Fields ----
        public ComponentBase Component; // 0x18
        public Image HealthImage; // 0x20
        private float lastHealthNormalized; // 0x28
        public float Alpha; // 0x2C

        // ---- Methods ----

        // RVA: 0x1E78870 Offset: 0x1E78870
        private void Awake()
        {
            if ((*(0x3B0A4CD) & 1) != 0) {
                x19 = this;
                goto L_1E7889C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A4CD) = 1;
            L_1E7889C:
            if (this.Alpha >= 0) goto L_1E788F4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.HealthImage;
                goto L_1E788C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.HealthImage;
            L_1E788C4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E788F4;
            if (this.HealthImage == 0) {
                x0 = this.HealthImage;
                goto L_1E78900;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.HealthImage) + 0x298))(this.HealthImage, MEM64(MEM64(this.HealthImage) + 0x2A0), x2, x3, x4, x5, x6, x7);
            this.Alpha = f3;
            L_1E788F4:
            return;
            L_1E78900:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E78904 Offset: 0x1E78904
        private void Update()
        {
            if ((*(0x3B0A4CE) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E78948;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A4CE) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E78948:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.Component;
                goto L_1E7895C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.Component;
            L_1E7895C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E78A3C;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.HealthImage;
                goto L_1E78984;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.HealthImage;
            L_1E78984:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1E78A3C;
            if (this.Component == 0) {
                x0 = this.Component;
                goto L_1E78A4C;
            }
            t3 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_HealthNormalized(this.Component);
            if (t3 == this.lastHealthNormalized) goto L_1E78A3C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f8 = t3;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E789D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f8 = t3;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E789D0:
            if (*(0x3B067FB) != 0) goto L_1E789F0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E789F0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1E78A04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1E78A04:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E78A4C;
            }
            Pixelfactor.IP.Engine.EngineASX.GetHullColor(MEM64(MEM64(x0 + 0xB8) + 0x10), 0);
            if (this.HealthImage == 0) {
                x0 = this.HealthImage;
                goto L_1E78A4C;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(this.HealthImage) + 0x2A8))(this.HealthImage, MEM64(MEM64(this.HealthImage) + 0x2B0), x2, x3, x4, x5, x6, x7);
            this.lastHealthNormalized = f8;
            L_1E78A3C:
            return;
            L_1E78A4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E78A50 Offset: 0x1E78A50
        public void SetComponent(ComponentBase component)
        {
            this.Component = component;
            IL2CPP_WRITE_BARRIER((this + 0x18), component);
            MEM32((this + 0x18) + 0x10) = -0x40800000;
            return;
        }

        // RVA: 0x1E78A74 Offset: 0x1E78A74
        public void .ctor()
        {
            this.lastHealthNormalized = ?;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
