// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.UnitComponents
// TypeDefIndex: 2140
// ============================================================================
namespace Pixelfactor.IP.Engine.UnitComponents
{
    public class HyperdriveClass : TurretClass
    {
        // ---- Fields ----
        public float ChargeTime; // 0x108

        // ---- Methods ----

        // RVA: 0x2123E2C Offset: 0x2123E2C
        protected override ComponentBase createComponent(GameObject target)
        {
            if ((*(0x3B0BDA3) & 1) != 0) {
                x0 = this;
                x1 = target;
                x19 = this;
                x20 = target;
                goto L_2123E5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<HyperdriveComponent>()));
            *(0x3B0BDA3) = 1;
            L_2123E5C:
            if (target == 0) goto L_2123EA8;
            t1 = UnityEngine.GameObject.AddComponent<object>(target);
            if (t1 == 0) {
                x0 = t1;
                goto L_2123EA8;
            }
            MEM64(t1 + 0x88) = this;
            IL2CPP_WRITE_BARRIER((t1 + 0x88), this);
            MEM64(t1 + 0x78) = this;
            IL2CPP_WRITE_BARRIER((t1 + 0x78), this);
            return t1;
            L_2123EA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2123EAC Offset: 0x2123EAC
        public void .ctor()
        {
            this.ChargeTime = 0x41000000;
            MEM64(this + 0x8C) = ?;
            MEM32(this + 0xB4) = 0x42c80000;
            MEM64(this + 0xA0) = *(0x2B44E50);
            MEM8(this + 0x9D) = 1;
            MEM32(this + 0xBC) = 0x3f800000;
            MEM64(this + 0xDC) = *(0x2B44E60);
            MEM8(this + 0xF0) = 1;
            Pixelfactor.IP.Engine.UnitComponents.ComponentClass.ctor(this); // tail call
            return;
        }
    }
}
