// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.UnitComponents
// TypeDefIndex: 2148
// ============================================================================
namespace Pixelfactor.IP.Engine.UnitComponents
{
    public class ProjectileTurretClass : TurretClass
    {
        // ---- Fields ----
        public List<ProjectileClass> CompatibleProjectiles; // 0x108
        public TurretType ProjectileTurretType; // 0x110
        public bool UseSubTargetPositions; // 0x114

        // ---- Methods ----

        // RVA: 0x2124948 Offset: 0x2124948
        protected override ComponentBase createComponent(GameObject target)
        {
            if ((*(0x3B0BDAA) & 1) != 0) {
                x0 = this;
                x1 = target;
                x19 = this;
                x20 = target;
                goto L_2124978;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<ProjectileTurretComponent>()));
            *(0x3B0BDAA) = 1;
            L_2124978:
            if (target == 0) goto L_21249CC;
            t1 = UnityEngine.GameObject.AddComponent<object>(target);
            if (t1 == 0) {
                x0 = t1;
                goto L_21249CC;
            }
            MEM8(t1 + 0x20) = 1;
            MEM64(t1 + 0x88) = this;
            IL2CPP_WRITE_BARRIER((t1 + 0x88), this);
            MEM64(t1 + 0x78) = this;
            IL2CPP_WRITE_BARRIER((t1 + 0x78), this);
            return t1;
            L_21249CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21249D0 Offset: 0x21249D0
        public void .ctor()
        {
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
