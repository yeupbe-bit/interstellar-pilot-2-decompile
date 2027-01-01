// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1217
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class UnitFX : MonoBehaviour
    {
        // ---- Fields ----
        private ActiveUnit activeUnit; // 0x18
        private EngineASX engine; // 0x20
        private bool isActive; // 0x28

        // ---- Methods ----

        // RVA: 0x1F60F08 Offset: 0x1F60F08
        public bool get_IsActive()
        {
            return this.isActive;
        }

        // RVA: 0x1F60F10 Offset: 0x1F60F10
        public void set_IsActive(bool value)
        {
            if (this.isActive != (value & 1)) {
                x0 = this;
                x8 = (value & 1);
                goto L_1F60F2C;
            }
            return;
            L_1F60F2C:
            this.isActive = x8;
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1C8))(this, MEM64(MEM64(this) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if (this.isActive == 0) {
                x19 = this;
                x8 = MEM64(this);
                goto L_1F60F54;
            }
            goto L_1F60F58;
            L_1F60F54:
            L_1F60F58:
            goto MEM64(x8 + 0x178); // indirect jump / switch
        }

        // RVA: 0x1F60F64 Offset: 0x1F60F64
        protected virtual void OnFxInactive()
        {
            return;
        }

        // RVA: 0x1F60F68 Offset: 0x1F60F68
        public ActiveUnit get_ActiveUnit()
        {
            return this.activeUnit;
        }

        // RVA: 0x1F60F70 Offset: 0x1F60F70
        public EngineASX get_Engine()
        {
            return this.engine;
        }

        // RVA: 0x1F60F78 Offset: 0x1F60F78
        public void Awake()
        {
            if ((*(0x3B0AE57) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x21 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<ActiveUnit>()));
                goto L_1F60FC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<ActiveUnit>()));
            *(0x3B0AE57) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<ActiveUnit>()));
            L_1F60FC4:
            t1 = UnityEngine.Component.get_gameObject(this);
            t2 = Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<object>(t1);
            this.activeUnit = t2;
            IL2CPP_WRITE_BARRIER((this + 0x18), t2);
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F60FF8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F60FF8:
            if (*(0x3B067FB) != 0) goto L_1F61018;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F61018:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F6102C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F6102C:
            this.engine = MEM64(MEM64(x0 + 0xB8) + 0x10);
            IL2CPP_WRITE_BARRIER((this + 0x20), MEM64(MEM64(x0 + 0xB8) + 0x10));
            goto MEM64(MEM64(this) + 0x188); // indirect jump / switch
        }

        // RVA: 0x1F6105C Offset: 0x1F6105C
        public void Start()
        {
            return;
        }

        // RVA: 0x1F5B21C Offset: 0x1F5B21C
        protected virtual void awake()
        {
            return;
        }

        // RVA: 0x1F5B53C Offset: 0x1F5B53C
        protected virtual bool ShouldBeActive()
        {
            if ((*(0x3B0AE58) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F5B570;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE58) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F5B570:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.activeUnit;
                goto L_1F5B584;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.activeUnit;
            L_1F5B584:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F5B5BC;
            t2 = Pixelfactor.IP.Engine.UnitFX.InDrawRange(this);
            if ((t2 & 1) == 0) goto L_1F5B5BC;
            if (this.activeUnit == 0) {
                x0 = t2;
                goto L_1F5B5CC;
            }
            x0 = (MEM8(this.activeUnit + 0x28) != 0 ? 1 : 0);
            goto L_1F5B5C0;
            L_1F5B5BC:
            x0 = 0;
            L_1F5B5C0:
            return x0;
            L_1F5B5CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5B524 Offset: 0x1F5B524
        protected virtual void update()
        {
            return;
        }

        // RVA: 0x1F610F4 Offset: 0x1F610F4
        protected virtual void OnFxActive()
        {
            return;
        }

        // RVA: 0x1F5B860 Offset: 0x1F5B860
        protected virtual void RecycleObjects()
        {
            return;
        }

        // RVA: 0x1F610F8 Offset: 0x1F610F8
        private void Update()
        {
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x198))(this, MEM64(MEM64(this) + 0x1A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.Engine.UnitFX.set_IsActive(this, (t1 & 1));
            goto MEM64(MEM64(this) + 0x1A8); // indirect jump / switch
        }

        // RVA: 0x1F6112C Offset: 0x1F6112C
        protected virtual float get_DrawDistanceMultiplier()
        {
            return this;
        }

        // RVA: 0x1F61060 Offset: 0x1F61060
        private bool InDrawRange()
        {
            if (this.activeUnit == 0) {
                x0 = this;
                goto L_1F610F0;
            }
            if (MEM64(this.activeUnit + 0x30) == 0) goto L_1F610F0;
            if (this.isActive == 0) {
                f8 = MEM32(this.activeUnit + 0x64);
                x19 = this;
                x8 = MEM64(this.activeUnit + 0x30);
                goto L_1F610B0;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1D8))(this, MEM64(MEM64(this) + 0x1E0), x2, x3, x4, x5, x6, x7);
            if (MEM32(this.activeUnit + 0x64) <= (MEM32(MEM64(this.activeUnit + 0x30) + 0x38) * f0)) goto L_1F610D8;
            x0 = 0;
            goto L_1F610E4;
            L_1F610B0:
            t2 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1D8))(this, MEM64(MEM64(this) + 0x1E0), x2, x3, x4, x5, x6, x7);
            if (f8 >= 0) goto L_1F610D8;
            x0 = 1;
            goto L_1F610E4;
            L_1F610D8:
            x0 = (this.isActive != 0 ? 1 : 0);
            L_1F610E4:
            return x0;
            L_1F610F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F61134 Offset: 0x1F61134
        private void OnDestroy()
        {
            Pixelfactor.IP.Engine.UnitFX.set_IsActive(this, 0); // tail call
            return;
        }

        // RVA: 0x1F5B954 Offset: 0x1F5B954
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
