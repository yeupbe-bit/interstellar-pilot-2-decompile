// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.UnitComponents
// TypeDefIndex: 2134
// ============================================================================
namespace Pixelfactor.IP.Engine.UnitComponents
{
    public class CloakComponentClass : TurretClass
    {
        // ---- Fields ----
        public float CloakTime; // 0x108
        public float DecloakTime; // 0x10C
        public float DetectionMultiplier; // 0x110

        // ---- Methods ----

        // RVA: 0x212183C Offset: 0x212183C
        protected override ComponentBase createComponent(GameObject target)
        {
            if ((*(0x3B0BD81) & 1) != 0) {
                x0 = this;
                x1 = target;
                x19 = this;
                x20 = target;
                goto L_212186C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<CloakComponent>()));
            *(0x3B0BD81) = 1;
            L_212186C:
            if (target == 0) goto L_21218B8;
            t1 = UnityEngine.GameObject.AddComponent<object>(target);
            if (t1 == 0) {
                x0 = t1;
                goto L_21218B8;
            }
            MEM64(t1 + 0x80) = this;
            IL2CPP_WRITE_BARRIER((t1 + 0x80), this);
            MEM64(t1 + 0x78) = this;
            IL2CPP_WRITE_BARRIER((t1 + 0x78), this);
            return t1;
            L_21218B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21218BC Offset: 0x21218BC
        public override bool get_IsWeapon()
        {
            return 0;
        }

        // RVA: 0x21218C4 Offset: 0x21218C4
        public void .ctor()
        {
            MEM64(this + 0x8C) = ?;
            this.DetectionMultiplier = 0x3e4c;
            this.CloakTime = *(0x2B44E18);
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
