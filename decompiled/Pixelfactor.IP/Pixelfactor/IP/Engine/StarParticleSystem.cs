// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1315
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class StarParticleSystem : CustomParticles
    {
        // ---- Fields ----
        public bool AutoScale; // 0x28
        public Vector3 BaseOffset; // 0x2C
        public float CameraMaxParticleSpeed; // 0x38
        private float cameraSpeed; // 0x3C
        private Vector3 camVelocity; // 0x40
        public float EmitterShapeRadius; // 0x4C
        public float MaxParticleLifetime; // 0x50
        public float maxParticleSize; // 0x54
        public float MinParticleLifeTime; // 0x58
        public float MovementOffsetMultiplier; // 0x5C
        public float ParticleLifeTimeMultiplier; // 0x60
        private ParticleSystemRenderer particleSystemRenderer; // 0x68
        public float SizeLerpValue; // 0x70
        public float FadeParticlesSpeedThreshold; // 0x74
        private MaterialPropertyBlock particlesMaterialPropertyBlock; // 0x78
        public Color FadedOutColor; // 0x80
        public Color FadedInColor; // 0x90
        public float MoveTowardsCameraVelocityRate; // 0xA0

        // ---- Methods ----

        // RVA: 0x1FA8CA4 Offset: 0x1FA8CA4
        protected override void start()
        {
            if ((*(0x3B0B161) & 1) != 0) {
                x19 = this;
                goto L_1FA8CE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Renderer>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.MaterialPropertyBlock));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.ParticleSystemRenderer));
            *(0x3B0B161) = 1;
            L_1FA8CE8:
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_1FA8DCC;
            }
            t1 = UnityEngine.Component.GetComponent<object>(MEM64(this + 0x20));
            if (t1 == 0) {
                x8 = t1;
                goto L_1FA8D3C;
            }
            if (MEM64(t1) != typeof(UnityEngine.ParticleSystemRenderer)) {
                x1 = typeof(UnityEngine.ParticleSystemRenderer);
                x8 = t1;
                goto L_1FA8D34;
            }
            this.particleSystemRenderer = t1;
            if (MEM64(t1) == typeof(UnityEngine.ParticleSystemRenderer)) {
                x20 = (this + 0x68);
                x8 = t1;
                goto L_1FA8D44;
            }
            x1 = typeof(UnityEngine.ParticleSystemRenderer);
            x8 = t1;
            L_1FA8D34:
            il2cpp_helper_0xB0EE7C(x8);
            L_1FA8D3C:
            this.particleSystemRenderer = 0;
            x20 = (this + 0x68);
            L_1FA8D44:
            IL2CPP_WRITE_BARRIER(x20, x8);
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1FA8DCC;
            }
            UnityEngine.ParticleSystemRenderer.set_maxParticleSize(MEM64(x20), 0);
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.MaterialPropertyBlock));
            if (x0 == 0) goto L_1FA8DCC;
            UnityEngine.MaterialPropertyBlock.ctor(x0);
            this.particlesMaterialPropertyBlock = x0;
            IL2CPP_WRITE_BARRIER((this + 0x78), x0);
            if (MEM8((this + 0x78) - 0x50) == 0) goto L_1FA8DB0;
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1FA8DCC;
            }
            UnityEngine.ParticleSystemRenderer.set_maxParticleSize(MEM64(x20), 0);
            L_1FA8DB0:
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1FA8DCC;
            }
            UnityEngine.Renderer.set_enabled(MEM64(x20), 0); // tail call
            return;
            L_1FA8DCC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA8DD0 Offset: 0x1FA8DD0
        private float GetParticleStartLifeTime()
        {
            if (this.cameraSpeed != 0) {
                f1 = this.cameraSpeed;
                x0 = this;
                goto L_1FA8DE4;
            }
            return this;
            L_1FA8DE4:
            if (((this.EmitterShapeRadius / f1) * this.ParticleLifeTimeMultiplier) > this.MaxParticleLifetime) goto L_1FA8E10;
            if (((this.EmitterShapeRadius / f1) * this.ParticleLifeTimeMultiplier) >= 0) goto L_1FA8E10;
            L_1FA8E10:
            return this;
        }

        // RVA: 0x1FA8E14 Offset: 0x1FA8E14
        private float GetMaxParticleSize()
        {
            if (this.AutoScale == 0) {
                x19 = this;
                goto L_1FA8E38;
            }
            x0 = this;
            goto L_1FA8E98;
            L_1FA8E38:
            if (this.particleSystemRenderer == 0) {
                x0 = this.particleSystemRenderer;
                goto L_1FA8EAC;
            }
            t1 = UnityEngine.ParticleSystemRenderer.get_maxParticleSize(this.particleSystemRenderer);
            t2 = UnityEngine.Time.get_deltaTime();
            L_1FA8E98:
            return x0;
            L_1FA8EAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA8EB0 Offset: 0x1FA8EB0
        protected override void update()
        {
            if ((*(0x3B0B162) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FA8F00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B162) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FA8F00:
            local_f8 = 0;
            Pixelfactor.IP.Engine.StarParticleSystem.SetParticlesAlpha(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f10 = MEM32(this + 0x48);
                f9 = this.camVelocity;
                goto L_1FA8F24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f10 = MEM32(this + 0x48);
            f9 = this.camVelocity;
            L_1FA8F24:
            if (*(0x3B07B16) != 0) {
                x22 = 0x3b07000;
                goto L_1FA8F44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x22 = 0x3b07000;
            L_1FA8F44:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FA8F58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FA8F58:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FA9260;
            local_0 = MEM64((MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1fc));
            t1 = UnityEngine.Time.get_deltaTime();
            if (*(0x3B0AB54) != 0) {
                f11 = MEM32((MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1fc) + 0x8);
                f15 = this.MoveTowardsCameraVelocityRate;
                f8 = t1;
                goto L_1FA8FA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0AB54) = 1;
            f11 = MEM32((MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1fc) + 0x8);
            f15 = this.MoveTowardsCameraVelocityRate;
            f8 = t1;
            L_1FA8FA4:
            if ((((f11 - f10) * (f11 - f10)) + ((MEM64((MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1fc)) - f9) * (MEM64((MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1fc)) - f9))) == 0) {
                f1 = MEM64((MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1fc));
                x20 = &slot(typeof(System.Math));
                goto L_1FA9024;
            }
            if ((f8 * f15) < 0) {
                f12 = (MEM64((MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1fc)) - f9);
                f13 = (f11 - f10);
                f14 = (((f11 - f10) * (f11 - f10)) + ((MEM64((MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1fc)) - f9) * (MEM64((MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1fc)) - f9)));
                f2 = (f8 * f15);
                x20 = &slot(typeof(System.Math));
                goto L_1FA8FEC;
            }
            if ((((f11 - f10) * (f11 - f10)) + ((MEM64((MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1fc)) - f9) * (MEM64((MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1fc)) - f9))) <= ((f8 * f15) * (f8 * f15))) {
                f1 = MEM64((MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1fc));
                x20 = &slot(typeof(System.Math));
                goto L_1FA9024;
            }
            f12 = (MEM64((MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1fc)) - f9);
            f13 = (f11 - f10);
            f14 = (((f11 - f10) * (f11 - f10)) + ((MEM64((MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1fc)) - f9) * (MEM64((MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1fc)) - f9)));
            f2 = (f8 * f15);
            x20 = &slot(typeof(System.Math));
            L_1FA8FEC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FA9004;
            local_0 = f2;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FA9004:
            f1 = (f9 + ((f12 / f1) * f2));
            f11 = (f10 + (f2 * (f13 / sqrt(f14))));
            L_1FA9024:
            this.camVelocity = f1;
            MEM32(this + 0x48) = f11;
            if (*(0x3B067B8) == 0) {
                x23 = 0x3b06000;
                goto L_1FA9040;
            }
            f8 = f1;
            goto L_1FA905C;
            L_1FA9040:
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            MEM8(x23 + 0x7B8) = 1;
            f1 = this.camVelocity;
            f11 = MEM32(this + 0x48);
            f8 = MEM32(this + 0x44);
            L_1FA905C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FA9074;
            local_0 = f1;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FA9074:
            this.cameraSpeed = sqrt((((f1 * f1) + (f8 * f8)) + (f11 * f11)));
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_1FA9260;
            }
            t2 = UnityEngine.ParticleSystem.get_main(MEM64(this + 0x20));
            local_f8 = t2;
            if (this.cameraSpeed != 0) {
                f1 = this.cameraSpeed;
                goto L_1FA90B8;
            }
            goto L_1FA90E4;
            L_1FA90B8:
            if (((this.EmitterShapeRadius / f1) * this.ParticleLifeTimeMultiplier) > this.MaxParticleLifetime) goto L_1FA90E4;
            if (((this.EmitterShapeRadius / f1) * this.ParticleLifeTimeMultiplier) >= 0) goto L_1FA90E4;
            L_1FA90E4:
            t3 = UnityEngine.ParticleSystem.MinMaxCurve.op_Implicit(0);
            local_90 = local_50;
            local_98 = local_58;
            UnityEngine.ParticleSystem.MainModule.set_startLifetime((sp + 0xf8), (sp + 0x90));
            Pixelfactor.IP.Engine.StarParticleSystem.GetMaxParticleSize(this);
            if (this.particleSystemRenderer == 0) goto L_1FA9260;
            UnityEngine.ParticleSystemRenderer.set_maxParticleSize(this.particleSystemRenderer, 0);
            if (this.cameraSpeed <= 0) {
                f11 = this.cameraSpeed;
                goto L_1FA9220;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f11 = this.cameraSpeed;
                goto L_1FA9140;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f11 = this.cameraSpeed;
            L_1FA9140:
            if (MEM8(x22 + 0xB16) != 0) goto L_1FA915C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_1FA915C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FA9170;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FA9170:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FA9260;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0);
                goto L_1FA9260;
            }
            t4 = UnityEngine.Component.get_transform(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0));
            if (t4 == 0) {
                x0 = t4;
                goto L_1FA9260;
            }
            t5 = UnityEngine.Transform.get_worldToLocalMatrix(t4);
            local_20 = local_60;
            local_28 = local_68;
            local_10 = local_50;
            local_40 = local_80;
            UnityEngine.Matrix4x4.op_Multiply((sp + 0x10), 0);
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_1FA9260;
            }
            t6 = UnityEngine.Component.get_transform(MEM64(this + 0x20));
            if (t6 == 0) {
                x0 = t6;
                goto L_1FA9260;
            }
            UnityEngine.Transform.set_localPosition(t6, 0);
            Pixelfactor.IP.Engine.StarParticleSystem.SetParticlesAlpha(this);
            L_1FA9220:
            if (this.particleSystemRenderer == 0) {
                x0 = this.particleSystemRenderer;
                goto L_1FA9260;
            }
            UnityEngine.Renderer.set_enabled(this.particleSystemRenderer, (f11 > 0 ? 1 : 0));
            return;
            L_1FA9260:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA9264 Offset: 0x1FA9264
        private void SetParticlesAlpha()
        {
            if ((*(0x3B0B163) & 1) != 0) {
                x19 = this;
                goto L_1FA9290;
            }
            IL2CPP_RUNTIME_CLASS_INIT("_Color" /* string literal */);
            *(0x3B0B163) = 1;
            L_1FA9290:
            if (this.particlesMaterialPropertyBlock == 0) {
                x0 = this.particlesMaterialPropertyBlock;
                goto L_1FA931C;
            }
            UnityEngine.MaterialPropertyBlock.GetColor(this.particlesMaterialPropertyBlock, "_Color" /* string literal */);
            if (this.particlesMaterialPropertyBlock == 0) {
                x0 = this.particlesMaterialPropertyBlock;
                goto L_1FA931C;
            }
            UnityEngine.MaterialPropertyBlock.SetColor(this.particlesMaterialPropertyBlock, "_Color" /* string literal */, 0);
            if (this.particleSystemRenderer == 0) {
                x0 = this.particleSystemRenderer;
                goto L_1FA931C;
            }
            UnityEngine.Renderer.SetPropertyBlock(this.particleSystemRenderer, this.particlesMaterialPropertyBlock); // tail call
            return;
            L_1FA931C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA9320 Offset: 0x1FA9320
        public void .ctor()
        {
            this.BaseOffset = *(0x2B42DF0);
            if (*(0x3B0666F) != 0) {
                x19 = this;
                goto L_1FA9358;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_1FA9358:
            this.EmitterShapeRadius = *(0x2B42E00);
            this.MovementOffsetMultiplier = 0x3f0000003f000000;
            this.camVelocity = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            this.SizeLerpValue = *(0x2B42DB8);
            MEM32(this + 0x48) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            this.MoveTowardsCameraVelocityRate = 0x43480000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
