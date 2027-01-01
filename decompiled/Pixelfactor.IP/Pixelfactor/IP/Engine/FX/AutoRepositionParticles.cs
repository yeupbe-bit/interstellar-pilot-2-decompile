// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.FX
// TypeDefIndex: 1791
// ============================================================================
namespace Pixelfactor.IP.Engine.FX
{
    public class AutoRepositionParticles : MonoBehaviour
    {
        // ---- Fields ----
        public ParticleSystem ParticleSystem; // 0x18
        private bool hasInit; // 0x20

        // ---- Methods ----

        // RVA: 0x207FBAC Offset: 0x207FBAC
        public void Init()
        {
            if ((*(0x3B0B77C) & 1) != 0) {
                x19 = this;
                goto L_207FC00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.FX.AutoRepositionParticles.engine_CameraMoved()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX.CameraMovedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B77C) = 1;
            L_207FC00:
            if (this.hasInit != 0) goto L_207FD2C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_207FC20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_207FC20:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_207FC40;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_207FC40:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_207FC5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            x20 = &slot(typeof(UnityEngine.Object));
            L_207FC5C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_207FC78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            L_207FC78:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_207FD2C;
            this.hasInit = 1;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_207FCA4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_207FCA4:
            if (MEM8(x22 + 0x7FB) != 0) goto L_207FCC0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_207FCC0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX.CameraMovedHandler));
                goto L_207FCDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX.CameraMovedHandler));
            L_207FCDC:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_207FD3C;
            Pixelfactor.IP.Engine.EngineASX.CameraMovedHandler.ctor(x0, this, methodof(Pixelfactor.IP.Engine.FX.AutoRepositionParticles.engine_CameraMoved()));
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_207FD3C;
            Pixelfactor.IP.Engine.EngineASX.add_CameraMoved(MEM64(MEM64(x0 + 0xB8) + 0x10), x0); // tail call
            return;
            L_207FD2C:
            return;
            L_207FD3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x207FD40 Offset: 0x207FD40
        private void Start()
        {
            Pixelfactor.IP.Engine.FX.AutoRepositionParticles.Init(this); // tail call
            return;
        }

        // RVA: 0x207FD44 Offset: 0x207FD44
        private void Update()
        {
            if ((*(0x3B0B77D) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_207FD84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B77D) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_207FD84:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_207FD98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_207FD98:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_207FE44;
            t1 = UnityEngine.Component.get_transform(this);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = t1;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_207FDD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = t1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_207FDD0:
            if (*(0x3B07B16) != 0) goto L_207FDF0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_207FDF0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_207FE04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_207FE04:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_207FE50;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0);
                goto L_207FE50;
            }
            t2 = UnityEngine.Component.get_transform(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0));
            if (t2 == 0) {
                x0 = t2;
                goto L_207FE50;
            }
            t3 = UnityEngine.Transform.get_position(t2);
            if (x19 == 0) {
                x0 = t3;
                goto L_207FE50;
            }
            UnityEngine.Transform.set_position(x19, 0); // tail call
            return;
            L_207FE44:
            return;
            L_207FE50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x207FE54 Offset: 0x207FE54
        private void OnDestroy()
        {
            if ((*(0x3B0B77E) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_207FEB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.FX.AutoRepositionParticles.engine_CameraMoved()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX.CameraMovedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B77E) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_207FEB0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_207FEC0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_207FEC0:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_207FEE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_207FEE0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_207FEFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            x20 = &slot(typeof(UnityEngine.Object));
            L_207FEFC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_207FF18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            L_207FF18:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_207FFC4;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_207FF3C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_207FF3C:
            if (MEM8(x22 + 0x7FB) != 0) goto L_207FF58;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_207FF58:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX.CameraMovedHandler));
                goto L_207FF74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX.CameraMovedHandler));
            L_207FF74:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_207FFD4;
            Pixelfactor.IP.Engine.EngineASX.CameraMovedHandler.ctor(x0, this, methodof(Pixelfactor.IP.Engine.FX.AutoRepositionParticles.engine_CameraMoved()));
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_207FFD4;
            Pixelfactor.IP.Engine.EngineASX.remove_CameraMoved(MEM64(MEM64(x0 + 0xB8) + 0x10), x0); // tail call
            return;
            L_207FFC4:
            return;
            L_207FFD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x207FFD8 Offset: 0x207FFD8
        private void engine_CameraMoved(EngineASX sender)
        {
            if ((*(0x3B0B77F) & 1) != 0) {
                x1 = sender;
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_208000C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B77F) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_208000C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.ParticleSystem;
                goto L_2080020;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.ParticleSystem;
            L_2080020:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2080044;
            Pixelfactor.IP.Engine.FX.AutoRepositionParticles.OnCameraMoved(this); // tail call
            return;
            L_2080044:
            return;
        }

        // RVA: 0x2080050 Offset: 0x2080050
        public void OnCameraMoved()
        {
            if ((*(0x3B0B780) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2080088;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B780) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2080088:
            t1 = UnityEngine.Component.get_transform(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t1;
                goto L_20800AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t1;
            L_20800AC:
            if (*(0x3B07B16) != 0) goto L_20800CC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20800CC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20800E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20800E0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2080160;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0);
                goto L_2080160;
            }
            t2 = UnityEngine.Component.get_transform(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0));
            if (t2 == 0) {
                x0 = t2;
                goto L_2080160;
            }
            t3 = UnityEngine.Transform.get_position(t2);
            if (x20 == 0) {
                x0 = t3;
                goto L_2080160;
            }
            UnityEngine.Transform.set_position(x20, 0);
            if (this.ParticleSystem == 0) {
                x0 = this.ParticleSystem;
                goto L_2080160;
            }
            UnityEngine.ParticleSystem.Clear(this.ParticleSystem);
            if (this.ParticleSystem == 0) {
                x0 = this.ParticleSystem;
                goto L_2080160;
            }
            UnityEngine.ParticleSystem.Simulate(this.ParticleSystem, 1, 0, 0);
            if (this.ParticleSystem == 0) {
                x0 = this.ParticleSystem;
                goto L_2080160;
            }
            UnityEngine.ParticleSystem.Play(this.ParticleSystem); // tail call
            return;
            L_2080160:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2080164 Offset: 0x2080164
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
