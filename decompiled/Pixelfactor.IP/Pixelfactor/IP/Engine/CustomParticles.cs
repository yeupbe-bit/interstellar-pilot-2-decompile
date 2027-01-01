// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1310
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class CustomParticles : MonoBehaviour
    {
        // ---- Fields ----
        protected EngineASX engine; // 0x18
        public ParticleSystem ParticleSystem; // 0x20

        // ---- Methods ----

        // RVA: 0x1FA84DC Offset: 0x1FA84DC
        public void Awake()
        {
            if ((*(0x3B0B158) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1FA8510;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B158) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1FA8510:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.ParticleSystem;
                goto L_1FA8524;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.ParticleSystem;
            L_1FA8524:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FA8560;
            if (this.ParticleSystem == 0) {
                x0 = this.ParticleSystem;
                goto L_1FA856C;
            }
            t2 = UnityEngine.Component.get_gameObject(this.ParticleSystem);
            if (t2 == 0) {
                x0 = t2;
                goto L_1FA856C;
            }
            UnityEngine.GameObject.SetActive(t2, 0); // tail call
            return;
            L_1FA8560:
            return;
            L_1FA856C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA8570 Offset: 0x1FA8570
        public void Start()
        {
            if ((*(0x3B0B159) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FA85C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX.CameraMovedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.CustomParticles.engine_CameraMoved()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B159) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FA85C8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FA85D8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FA85D8:
            if (*(0x3B067FB) != 0) goto L_1FA85F8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FA85F8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FA8614;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FA8614:
            this.engine = MEM64(MEM64(x0 + 0xB8) + 0x10);
            IL2CPP_WRITE_BARRIER((this + 0x18), MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = (this + 0x18);
                x21 = MEM64((this + 0x18));
                goto L_1FA8640;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = (this + 0x18);
            x21 = MEM64((this + 0x18));
            L_1FA8640:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1FA869C;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.EngineASX.CameraMovedHandler));
            if (x0 == 0) goto L_1FA86B4;
            Pixelfactor.IP.Engine.EngineASX.CameraMovedHandler.ctor(x0, this, methodof(Pixelfactor.IP.Engine.CustomParticles.engine_CameraMoved()));
            if (MEM64(x20) == 0) goto L_1FA86B4;
            Pixelfactor.IP.Engine.EngineASX.add_CameraMoved(MEM64(x20), x0);
            L_1FA869C:
            goto MEM64(MEM64(this) + 0x188); // indirect jump / switch
            L_1FA86B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA86B8 Offset: 0x1FA86B8
        private void Update()
        {
            if ((*(0x3B0B15A) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FA86EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0B15A) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FA86EC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FA8700;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FA8700:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FA8744;
            if (this.ParticleSystem == 0) {
                x0 = this.ParticleSystem;
                goto L_1FA8750;
            }
            t1 = UnityEngine.Component.get_gameObject(this.ParticleSystem);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FA8750;
            }
            UnityEngine.GameObject.SetActive(t1, 1);
            goto MEM64(MEM64(this) + 0x178); // indirect jump / switch
            L_1FA8744:
            return;
            L_1FA8750:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA8754 Offset: 0x1FA8754
        protected virtual void update()
        {
            return;
        }

        // RVA: 0x1FA8758 Offset: 0x1FA8758
        protected virtual void start()
        {
            return;
        }

        // RVA: 0x1FA875C Offset: 0x1FA875C
        private void OnDestroy()
        {
            if ((*(0x3B0B15B) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1FA87A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX.CameraMovedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.CustomParticles.engine_CameraMoved()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B15B) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1FA87A8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.engine;
                goto L_1FA87BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.engine;
            L_1FA87BC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FA8820;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.EngineASX.CameraMovedHandler));
            if (x0 == 0) goto L_1FA882C;
            Pixelfactor.IP.Engine.EngineASX.CameraMovedHandler.ctor(x0, this, methodof(Pixelfactor.IP.Engine.CustomParticles.engine_CameraMoved()));
            if (this.engine == 0) goto L_1FA882C;
            Pixelfactor.IP.Engine.EngineASX.remove_CameraMoved(this.engine, x0); // tail call
            return;
            L_1FA8820:
            return;
            L_1FA882C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA8830 Offset: 0x1FA8830
        private void engine_CameraMoved(EngineASX sender)
        {
            if ((*(0x3B0B15C) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FA8868;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B15C) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FA8868:
            t1 = UnityEngine.Component.get_transform(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t1;
                goto L_1FA888C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t1;
            L_1FA888C:
            if (*(0x3B07B16) != 0) goto L_1FA88AC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1FA88AC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FA88C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FA88C0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FA8940;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0);
                goto L_1FA8940;
            }
            t2 = UnityEngine.Component.get_transform(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0));
            if (t2 == 0) {
                x0 = t2;
                goto L_1FA8940;
            }
            t3 = UnityEngine.Transform.get_position(t2);
            if (x20 == 0) {
                x0 = t3;
                goto L_1FA8940;
            }
            UnityEngine.Transform.set_position(x20, 0);
            if (this.ParticleSystem == 0) {
                x0 = this.ParticleSystem;
                goto L_1FA8940;
            }
            UnityEngine.ParticleSystem.Clear(this.ParticleSystem);
            if (this.ParticleSystem == 0) {
                x0 = this.ParticleSystem;
                goto L_1FA8940;
            }
            UnityEngine.ParticleSystem.Simulate(this.ParticleSystem, 1, 0, 0);
            if (this.ParticleSystem == 0) {
                x0 = this.ParticleSystem;
                goto L_1FA8940;
            }
            UnityEngine.ParticleSystem.Play(this.ParticleSystem); // tail call
            return;
            L_1FA8940:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA8944 Offset: 0x1FA8944
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
