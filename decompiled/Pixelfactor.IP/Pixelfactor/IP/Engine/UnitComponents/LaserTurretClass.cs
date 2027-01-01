// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.UnitComponents
// TypeDefIndex: 2143
// ============================================================================
namespace Pixelfactor.IP.Engine.UnitComponents
{
    public class LaserTurretClass : TurretClass
    {
        // ---- Fields ----
        private float duration; // 0x108
        private float fadeOutTime; // 0x10C
        public float FiringTimeout; // 0x110
        public ParticleSystem[] ImpactPrefabs; // 0x118
        public GameObject LaserLineRendererPrefab; // 0x120
        public Vector2 LaserMaterialScaleRate; // 0x128
        public float LaserMoveSpd; // 0x130
        public float LaserTextureRealWorldSize; // 0x134
        public float MaxRangeMaxDamageMultiplier; // 0x138
        public float MaxRangeMinDamageMultiplier; // 0x13C
        public float MiningDamageMultiplier; // 0x140

        // ---- Methods ----

        // RVA: 0x2124228 Offset: 0x2124228
        public float get_FadeOutTime()
        {
            return this;
        }

        // RVA: 0x2124230 Offset: 0x2124230
        public void set_FadeOutTime(float value)
        {
            this.fadeOutTime = f0;
            return;
        }

        // RVA: 0x2124238 Offset: 0x2124238
        public float get_Duration()
        {
            return this;
        }

        // RVA: 0x2124240 Offset: 0x2124240
        public void set_Duration(float value)
        {
            this.duration = f0;
            return;
        }

        // RVA: 0x2124248 Offset: 0x2124248
        public override float GetMinFireRequiredEnergy()
        {
            return this;
        }

        // RVA: 0x212425C Offset: 0x212425C
        protected override ComponentBase createComponent(GameObject target)
        {
            if ((*(0x3B0BDA4) & 1) != 0) {
                x0 = this;
                x1 = target;
                x19 = this;
                x20 = target;
                goto L_212428C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<LaserTurretComponent>()));
            *(0x3B0BDA4) = 1;
            L_212428C:
            if (target == 0) goto L_21242E0;
            t1 = UnityEngine.GameObject.AddComponent<object>(target);
            if (t1 == 0) {
                x0 = t1;
                goto L_21242E0;
            }
            MEM8(t1 + 0x20) = 1;
            MEM64(t1 + 0x80) = this;
            IL2CPP_WRITE_BARRIER((t1 + 0x80), this);
            MEM64(t1 + 0x78) = this;
            IL2CPP_WRITE_BARRIER((t1 + 0x78), this);
            return t1;
            L_21242E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21242E4 Offset: 0x21242E4
        public void .ctor()
        {
            MEM64(this + 0x8C) = ?;
            this.LaserMaterialScaleRate = *(0x2B44E28);
            this.FiringTimeout = 0x40a00000;
            this.MiningDamageMultiplier = 0x3dcc;
            this.LaserMoveSpd = *(0x2B44E70);
            MEM64(this + 0xA8) = 0x40a03f80;
            MEM32(this + 0xB4) = 0x42c80000;
            MEM64(this + 0xA0) = *(0x2B44E30);
            this.duration = *(0x2B44E20);
            MEM8(this + 0x9D) = 1;
            MEM32(this + 0xBC) = 0x3f800000;
            MEM64(this + 0xDC) = *(0x2B44E60);
            MEM8(this + 0xF0) = 1;
            Pixelfactor.IP.Engine.UnitComponents.ComponentClass.ctor(this); // tail call
            return;
        }
    }
}
