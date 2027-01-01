// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Hud
// TypeDefIndex: 689
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Hud
{
    public class ComponentDamageFlashController : MonoBehaviour
    {
        // ---- Fields ----
        public DamageFlashControllerBase[] DamageFlashControllers; // 0x18
        public ComponentBase Component; // 0x20
        private Nullable<float> lastTurretHealth; // 0x28

        // ---- Methods ----

        // RVA: 0x21EF918 Offset: 0x21EF918
        private void Update()
        {
            if ((*(0x3B0C5C6) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21EF97C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C5C6) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21EF97C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Component;
                goto L_21EF990;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Component;
            L_21EF990:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21EFA5C;
            if (this.Component == 0) {
                x0 = this.Component;
                goto L_21EFA74;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_HealthNormalized(this.Component);
            if (this.lastTurretHealth == 0) {
                f8 = t2;
                goto L_21EFA38;
            }
            if (t2 >= 0) {
                f8 = t2;
                goto L_21EFA38;
            }
            if ((this.lastTurretHealth & 0xff) == 0) {
                f8 = t2;
                goto L_21EFA38;
            }
            if (this.DamageFlashControllers == 0) goto L_21EFA74;
            if (MEM32(this.DamageFlashControllers + 0x18) < 1) {
                f8 = t2;
                goto L_21EFA38;
            }
            f8 = t2;
            x21 = this.DamageFlashControllers;
            x22 = 0;
            x8 = MEM32(this.DamageFlashControllers + 0x18);
            L_21EF9F0:
            if (x22 >= x8) goto L_21EFA78;
            if (MEM64((x21 + x22) + 0x20) == 0) goto L_21EFA74;
            t3 = INDIRECT_CALL(MEM64(MEM64(MEM64((x21 + x22) + 0x20)) + 0x198))(MEM64((x21 + x22) + 0x20), MEM64(MEM64(MEM64((x21 + x22) + 0x20)) + 0x1A0), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) != 0) {
                x0 = t3;
                goto L_21EFA28;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(MEM64((x21 + x22) + 0x20)) + 0x178))(MEM64((x21 + x22) + 0x20), MEM64(MEM64(MEM64((x21 + x22) + 0x20)) + 0x180), x2, x3, x4, x5, x6, x7);
            x0 = t4;
            L_21EFA28:
            if ((x22 + 1) < MEM32(x21 + 0x18)) {
                x22 = (x22 + 1);
                x8 = MEM32(x21 + 0x18);
                goto L_21EF9F0;
            }
            L_21EFA38:
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), methodof(System.Nullable<float>..ctor()));
            this.lastTurretHealth = 0;
            L_21EFA5C:
            return;
            L_21EFA74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21EFA78:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x21EFA7C Offset: 0x21EFA7C
        private void OnDisable()
        {
        }

        // RVA: 0x21EFA80 Offset: 0x21EFA80
        public void ClearState()
        {
            this.lastTurretHealth = 0;
            if (this.DamageFlashControllers == 0) {
                x0 = this;
                goto L_21EFAFC;
            }
            if (MEM32(this.DamageFlashControllers + 0x18) < 1) goto L_21EFAEC;
            x20 = this.DamageFlashControllers;
            x21 = 0;
            x8 = MEM32(this.DamageFlashControllers + 0x18);
            L_21EFAA4:
            if (x21 >= x8) goto L_21EFAF8;
            if (MEM64((x20 + x21) + 0x20) == 0) goto L_21EFAFC;
            t1 = INDIRECT_CALL(MEM64(MEM64(MEM64((x20 + x21) + 0x20)) + 0x198))(MEM64((x20 + x21) + 0x20), MEM64(MEM64(MEM64((x20 + x21) + 0x20)) + 0x1A0), x2, x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_21EFADC;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(MEM64((x20 + x21) + 0x20)) + 0x188))(MEM64((x20 + x21) + 0x20), MEM64(MEM64(MEM64((x20 + x21) + 0x20)) + 0x190), x2, x3, x4, x5, x6, x7);
            x0 = t2;
            L_21EFADC:
            if ((x21 + 1) < MEM32(x20 + 0x18)) {
                x21 = (x21 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_21EFAA4;
            }
            L_21EFAEC:
            return;
            L_21EFAF8:
            il2cpp_helper_0xB0EBC8(x0);
            L_21EFAFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21EFB00 Offset: 0x21EFB00
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
