// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.UnitComponents
// TypeDefIndex: 2153
// ============================================================================
namespace Pixelfactor.IP.Engine.UnitComponents
{
    public class ShieldClass : ComponentClass
    {
        // ---- Fields ----
        private const float costPower = 1.8;
        private const int baseCost = 1750;
        private const float baseCharge = 25;
        public float[] Capacities; // 0x88
        public float RegenEnergyCost; // 0x90
        public float RegenRateMultiplier; // 0x94
        public float ShieldRestoreMultiplier; // 0x98
        public float TotalCapacity; // 0x9C

        // ---- Methods ----

        // RVA: 0x2126B2C Offset: 0x2126B2C
        public override string GetFriendlyName()
        {
            if ((*(0x3B0BDC7) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2126B64;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(float));
            IL2CPP_RUNTIME_CLASS_INIT("Shield {0:N0}" /* string literal */);
            *(0x3B0BDC7) = 1;
            L_2126B64:
            if (this.Capacities == 0) goto L_2126BB8;
            if (MEM32(this.Capacities + 0x18) == 0) goto L_2126BBC;
            local_c = MEM32(this.Capacities + 0x20);
            il2cpp_helper_0xB0EA88(typeof(float));
            t1 = System.String.Format("Shield {0:N0}" /* string literal */, x0);
            return t1;
            L_2126BB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2126BBC:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x2126BC0 Offset: 0x2126BC0
        public float CalculateTotalCapacity()
        {
            if (this.Capacities == 0) {
                x0 = this;
                goto L_2126C04;
            }
            f0 = 0;
            x10 = (this.Capacities + 0x20);
            x8 = 0;
            x9 = MEM32(this.Capacities + 0x18);
            L_2126BDC:
            if (x8 >= x9) goto L_2126C00;
            if ((x8 + 1) != 6) {
                f0 = (f0 + MEM32(x10[x8]));
                x8 = (x8 + 1);
                goto L_2126BDC;
            }
            return this;
            L_2126C00:
            il2cpp_helper_0xB0EBC8(this);
            L_2126C04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2126C08 Offset: 0x2126C08
        protected override ComponentBase createComponent(GameObject target)
        {
            if ((*(0x3B0BDC8) & 1) != 0) {
                x0 = this;
                x1 = target;
                x19 = this;
                x20 = target;
                goto L_2126C38;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<ShieldComponent>()));
            *(0x3B0BDC8) = 1;
            L_2126C38:
            if (target == 0) goto L_2126C74;
            t1 = UnityEngine.GameObject.AddComponent<object>(target);
            if (t1 == 0) {
                x0 = t1;
                goto L_2126C74;
            }
            MEM64(t1 + 0x60) = this;
            IL2CPP_WRITE_BARRIER((t1 + 0x60), this);
            return t1;
            L_2126C74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2126C78 Offset: 0x2126C78
        protected override int CalculateCost()
        {
            if (this.Capacities == 0) {
                x0 = this;
                goto L_2126D24;
            }
            if (MEM32(this.Capacities + 0x18) == 0) goto L_2126D28;
            t1 = powf((MEM32(this.Capacities + 0x20) + ?), *(0x2B4363C));
            if (*(0x3B0729D) != 0) {
                f8 = (t1 + *(0x2B44DF8));
                f9 = ?;
                goto L_2126CD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0729D) = 1;
            f8 = (t1 + *(0x2B44DF8));
            f9 = ?;
            L_2126CD8:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f8 = (f8 / f9);
                goto L_2126CF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f8 = (f8 / f9);
            L_2126CF4:
            return (((int)(f8)) == 0x7f800000 ? -0x80000000 : (x8 * 0x19));
            L_2126D24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2126D28:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x2126D2C Offset: 0x2126D2C
        public void .ctor()
        {
            if ((*(0x3B0BDC9) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(float[]));
                goto L_2126D60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(float[]));
            *(0x3B0BDC9) = 1;
            x21 = &slot(typeof(float[]));
            L_2126D60:
            il2cpp_helper_0xB0E9F0(MEM64(x21));
            this.Capacities = x0;
            IL2CPP_WRITE_BARRIER((this + 0x88), x0);
            this.RegenEnergyCost = *(0x2B44E80);
            Pixelfactor.IP.Engine.UnitComponents.ComponentClass.ctor(this); // tail call
            return;
        }
    }
}
