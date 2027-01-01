// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.UnitComponents
// TypeDefIndex: 2151
// ============================================================================
namespace Pixelfactor.IP.Engine.UnitComponents
{
    public class PwrGeneratorClass : ComponentClass
    {
        // ---- Fields ----
        private const float costPower = 2.82;
        private const float costMinCharge = -10;
        private const int costMin = 500;
        public float PowerGenRate; // 0x88

        // ---- Methods ----

        // RVA: 0x21266B8 Offset: 0x21266B8
        public override string GetFriendlyName()
        {
            if ((*(0x3B0BDC3) & 1) != 0) {
                x19 = this;
                x20 = &slot("Generator {0:N2}" /* string literal */);
                x21 = &slot(typeof(float));
                goto L_2126704;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(float));
            IL2CPP_RUNTIME_CLASS_INIT("Generator {0:N2}" /* string literal */);
            *(0x3B0BDC3) = 1;
            x20 = &slot("Generator {0:N2}" /* string literal */);
            x21 = &slot(typeof(float));
            L_2126704:
            local_c = this.PowerGenRate;
            il2cpp_helper_0xB0EA88(MEM64(x21));
            t1 = System.String.Format(MEM64(x20), x0);
            return t1;
        }

        // RVA: 0x212673C Offset: 0x212673C
        protected override ComponentBase createComponent(GameObject target)
        {
            if ((*(0x3B0BDC4) & 1) != 0) {
                x0 = this;
                x1 = target;
                x19 = this;
                x20 = target;
                goto L_212676C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<PwrGeneratorComponent>()));
            *(0x3B0BDC4) = 1;
            L_212676C:
            if (target == 0) goto L_21267A8;
            t1 = UnityEngine.GameObject.AddComponent<object>(target);
            if (t1 == 0) {
                x0 = t1;
                goto L_21267A8;
            }
            MEM64(t1 + 0x50) = this;
            IL2CPP_WRITE_BARRIER((t1 + 0x50), this);
            return t1;
            L_21267A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21267AC Offset: 0x21267AC
        protected override int CalculateCost()
        {
            t1 = powf(((this.PowerGenRate * ?) + ?), *(0x2B44DF4));
            if (*(0x3B0729D) != 0) {
                f8 = (t1 + 0x43fa0000);
                f9 = ?;
                goto L_2126804;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0729D) = 1;
            f8 = (t1 + 0x43fa0000);
            f9 = ?;
            L_2126804:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f8 = (f8 / f9);
                goto L_2126820;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f8 = (f8 / f9);
            L_2126820:
            return ((((int)(f8)) == 0x7f800000 ? -0x80000000 : (x8 * 0x19)) < 0x5f5 ? (((int)(f8)) == 0x7f800000 ? -0x80000000 : (x8 * 0x19)) : 0x5f5);
        }

        // RVA: 0x2126860 Offset: 0x2126860
        public void .ctor()
        {
            this.PowerGenRate = 0x42c80000;
            Pixelfactor.IP.Engine.UnitComponents.ComponentClass.ctor(this); // tail call
            return;
        }
    }
}
