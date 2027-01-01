// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.UnitComponents
// TypeDefIndex: 2127
// ============================================================================
namespace Pixelfactor.IP.Engine.UnitComponents
{
    public class CapacitorClass : ComponentClass
    {
        // ---- Fields ----
        private const float costPower = 1.32;
        private const float costMinCharge = 300;
        private const int costMin = 100;
        public float Capacity; // 0x88

        // ---- Methods ----

        // RVA: 0x211E4D4 Offset: 0x211E4D4
        public override string GetFriendlyName()
        {
            if ((*(0x3B0BD5E) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
                goto L_211E518;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT("Capacitor {0}" /* string literal */);
            *(0x3B0BD5E) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            L_211E518:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                f8 = this.Capacity;
                x19 = &slot("Capacitor {0}" /* string literal */);
                goto L_211E534;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            f8 = this.Capacity;
            x19 = &slot("Capacitor {0}" /* string literal */);
            L_211E534:
            t1 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatNumberThousands(0);
            return System.String.Format(MEM64(x19), t1); // tail call
        }

        // RVA: 0x211E560 Offset: 0x211E560
        protected override ComponentBase createComponent(GameObject target)
        {
            if ((*(0x3B0BD5F) & 1) != 0) {
                x0 = this;
                x1 = target;
                x19 = this;
                x20 = target;
                goto L_211E590;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<CapacitorComponent>()));
            *(0x3B0BD5F) = 1;
            L_211E590:
            if (target == 0) goto L_211E5CC;
            t1 = UnityEngine.GameObject.AddComponent<object>(target);
            if (t1 == 0) {
                x0 = t1;
                goto L_211E5CC;
            }
            MEM64(t1 + 0x50) = this;
            IL2CPP_WRITE_BARRIER((t1 + 0x50), this);
            return t1;
            L_211E5CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x211E5D0 Offset: 0x211E5D0
        protected override int CalculateCost()
        {
            t1 = powf((this.Capacity + -0x3c6a0000), *(0x2B44DEC));
            if (*(0x3B0729D) != 0) {
                f8 = (t1 + 0x42c80000);
                f9 = ?;
                goto L_211E624;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0729D) = 1;
            f8 = (t1 + 0x42c80000);
            f9 = ?;
            L_211E624:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f8 = (f8 / f9);
                goto L_211E640;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f8 = (f8 / f9);
            L_211E640:
            return (((int)(f8)) == 0x7f800000 ? -0x80000000 : (x8 * 0x19));
        }

        // RVA: 0x211E670 Offset: 0x211E670
        public void .ctor()
        {
            this.Capacity = 0x42c80000;
        }
    }
}
