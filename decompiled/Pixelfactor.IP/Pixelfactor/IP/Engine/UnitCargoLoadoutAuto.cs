// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1191
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class UnitCargoLoadoutAuto : UnitCargoLoadout
    {
        // ---- Fields ----
        public bool AutoApply; // 0x2C
        private Unit unit; // 0x30

        // ---- Methods ----

        // RVA: 0x1F48A90 Offset: 0x1F48A90
        private void Awake()
        {
            if ((*(0x3B0AD50) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponentInParent<Unit>()));
                goto L_1F48AC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentInParent<Unit>()));
            *(0x3B0AD50) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponentInParent<Unit>()));
            L_1F48AC4:
            t1 = UnityEngine.Component.GetComponentInParent<object>(this);
            this.unit = t1;
            IL2CPP_WRITE_BARRIER((this + 0x30), t1); // tail call
            return;
        }

        // RVA: 0x1F48AE8 Offset: 0x1F48AE8
        private void Update()
        {
            if ((*(0x3B0AD51) & 1) != 0) {
                x19 = this;
                goto L_1F48B20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD51) = 1;
            L_1F48B20:
            if (this.AutoApply == 0) goto L_1F48B88;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
                goto L_1F48B44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
            L_1F48B44:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F48B88;
            Pixelfactor.IP.Engine.UnitCargoLoadout.Apply(this, this.unit);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) goto L_1F48B74;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            L_1F48B74:
            UnityEngine.Object.Destroy(this); // tail call
            return;
            L_1F48B88:
            return;
        }

        // RVA: 0x1F48B94 Offset: 0x1F48B94
        public void .ctor()
        {
            this.AutoApply = 1;
            Pixelfactor.IP.Engine.UnitCargoLoadout.ctor(this); // tail call
            return;
        }
    }
}
