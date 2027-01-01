// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.GasClouds
// TypeDefIndex: 1788
// ============================================================================
namespace Pixelfactor.IP.Engine.GasClouds
{
    public class GasCloudController : MonoBehaviour
    {
        // ---- Fields ----
        public bool HasDefaultFogColor; // 0x18
        public Color DefaultFogColor; // 0x1C
        public float DefaultFogStart; // 0x2C
        public float DefaultFogEnd; // 0x30
        public bool DefaultFogOn; // 0x34
        public float TintBlendRate; // 0x38
        public float FogBlendRate; // 0x3C
        private ActiveUnitGasCloud currentActiveUnitGasCloud; // 0x40
        private float currentTintBlend; // 0x48
        private float currentFogBlend; // 0x4C
        private ActiveGasCloud activeGasCloud; // 0x50
        private Color skyPrimaryTint; // 0x58
        private float skyPrimaryExposure; // 0x68
        private Nullable<Color> skyOverlayColor; // 0x6C
        private float skySecondaryExposure; // 0x80
        private bool fogDesiredOn; // 0x84
        private float fogDesiredStart; // 0x88
        private float fogDesiredEnd; // 0x8C
        private Color fogDesiredColor; // 0x90
        public bool UseRealTime; // 0xA0

        // ---- Methods ----

        // RVA: 0x207CBC4 Offset: 0x207CBC4
        public ActiveUnitGasCloud get_CurrentGasCloud()
        {
            return this.currentActiveUnitGasCloud;
        }

        // RVA: 0x207CBCC Offset: 0x207CBCC
        public void set_CurrentGasCloud(ActiveUnitGasCloud value)
        {
            this.currentActiveUnitGasCloud = value;
            IL2CPP_WRITE_BARRIER((this + 0x40), value); // tail call
            return;
        }

        // RVA: 0x207CBD4 Offset: 0x207CBD4
        public Nullable<Color> get_SkyOverlayColor()
        {
            MEM32(x8 + 0x10) = MEM32(this + 0x7C);
            MEM64(x8) = this.skyOverlayColor;
            return this;
        }

        // RVA: 0x207BFDC Offset: 0x207BFDC
        public void set_SkyOverlayColor(Nullable<Color> value)
        {
            if ((*(0x3B0B768) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_207C018;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Color>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Color>.get_HasValue()));
            *(0x3B0B768) = 1;
            L_207C018:
            if ((((this.skyOverlayColor != 0 ? 1 : 0) ^ (MEM8(value) != 0 ? 1 : 0)) & 1) != 0) {
                x20 = (this + 0x6C);
                goto L_207C07C;
            }
            if (this.skyOverlayColor == 0) goto L_207C08C;
            if ((((MEM64((this + 0x6C) + 0xC) - MEM64(value + 0xC)) * (MEM64((this + 0x6C) + 0xC) - MEM64(value + 0xC))) + (((MEM64((this + 0x6C) + 0xC) - MEM64(value + 0xC)) * (MEM64((this + 0x6C) + 0xC) - MEM64(value + 0xC))) + ((MEM64((this + 0x6C) + 0x4) - MEM64(value + 0x4)) * (MEM64((this + 0x6C) + 0x4) - MEM64(value + 0x4))))) < 0) goto L_207C08C;
            x20 = (this + 0x6C);
            L_207C07C:
            MEM32(x20 + 0x10) = MEM32(value + 0x10);
            MEM64(x20) = MEM64(value);
            L_207C08C:
            return;
        }

        // RVA: 0x207CBE8 Offset: 0x207CBE8
        public bool get_FogDesiredOn()
        {
            return this.fogDesiredOn;
        }

        // RVA: 0x207CBF0 Offset: 0x207CBF0
        public void set_FogDesiredOn(bool value)
        {
            this.fogDesiredOn = (value & 1);
            return;
        }

        // RVA: 0x207CBFC Offset: 0x207CBFC
        public Color get_FogDesiredColor()
        {
            return this;
        }

        // RVA: 0x207CC08 Offset: 0x207CC08
        public void set_FogDesiredColor(Color value)
        {
            this.fogDesiredColor = f0;
            MEM64(this + 0x98) = f1;
            MEM64(this + 0x98) = f2;
            this.UseRealTime = f3;
            return;
        }

        // RVA: 0x207CC14 Offset: 0x207CC14
        public float get_FogDesiredStart()
        {
            return this;
        }

        // RVA: 0x207CC1C Offset: 0x207CC1C
        public void set_FogDesiredStart(float value)
        {
            this.fogDesiredEnd = f0;
            return;
        }

        // RVA: 0x207CC24 Offset: 0x207CC24
        public float get_FogDesiredEnd()
        {
            return this;
        }

        // RVA: 0x207CC2C Offset: 0x207CC2C
        public void set_FogDesiredEnd(float value)
        {
            this.fogDesiredEnd = f0;
            return;
        }

        // RVA: 0x207CC34 Offset: 0x207CC34
        public float get_SkySecondaryExposure()
        {
            return this;
        }

        // RVA: 0x207CC3C Offset: 0x207CC3C
        public void set_SkySecondaryExposure(float value)
        {
            this.skySecondaryExposure = f0;
            return;
        }

        // RVA: 0x207C098 Offset: 0x207C098
        internal void SetBlend(float blend)
        {
            this.currentTintBlend = f0;
            this.activeGasCloud = f0;
            Pixelfactor.IP.Engine.GasClouds.GasCloudController.ApplyBlend(this); // tail call
            return;
        }

        // RVA: 0x207CEEC Offset: 0x207CEEC
        public float GetDeltaTime()
        {
            if (this.UseRealTime == 0) goto L_207CEFC;
            return RealTime.get_deltaTime(); // tail call
            L_207CEFC:
            return UnityEngine.Time.get_deltaTime(); // tail call
        }

        // RVA: 0x207CF04 Offset: 0x207CF04
        public void MoveToBlend(float desired)
        {
            if (this.UseRealTime == 0) {
                f11 = this.currentTintBlend;
                f8 = f0;
                x0 = 0;
                x1 = desired;
                x19 = this;
                goto L_207CF30;
            }
            t1 = RealTime.get_deltaTime();
            f0 = t1;
            f11 = this.currentTintBlend;
            f8 = f0;
            goto L_207CF34;
            L_207CF30:
            t2 = UnityEngine.Time.get_deltaTime();
            f0 = t2;
            L_207CF34:
            if (f2 <= (f0 * this.TintBlendRate)) {
                f1 = f8;
                f10 = ?;
                f9 = ?;
                goto L_207CF68;
            }
            f1 = (f11 + (((f8 - f11) >= 0 ? ? : ?) * (f0 * this.TintBlendRate)));
            f10 = ?;
            f9 = ?;
            L_207CF68:
            this.currentTintBlend = f1;
            if (this.UseRealTime == 0) {
                f11 = this.currentFogBlend;
                x0 = 0;
                goto L_207CF84;
            }
            t3 = RealTime.get_deltaTime();
            f0 = t3;
            f11 = this.currentFogBlend;
            goto L_207CF88;
            L_207CF84:
            t4 = UnityEngine.Time.get_deltaTime();
            f0 = t4;
            L_207CF88:
            if (this.FogBlendRate <= (f0 * this.FogBlendRate)) goto L_207CFB0;
            f8 = (f11 + (((f8 - f11) >= 0 ? f10 : f9) * (f0 * this.FogBlendRate)));
            L_207CFB0:
            this.currentFogBlend = f8;
            Pixelfactor.IP.Engine.GasClouds.GasCloudController.ApplyBlend(this); // tail call
            return;
        }

        // RVA: 0x207CC44 Offset: 0x207CC44
        private void ApplyBlend()
        {
            if ((*(0x3B0B769) & 1) != 0) {
                x19 = this;
                x20 = 0x3b0b000;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_207CCA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Color>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Color>.get_Value()));
            *(0x3B0B769) = 1;
            x20 = 0x3b0b000;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_207CCA0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_207CCB0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_207CCB0:
            if (*(0x3B07B16) != 0) {
                x22 = 0x3b07000;
                goto L_207CCD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x22 = 0x3b07000;
            L_207CCD0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_207CCE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_207CCE4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_207CEE8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x208) == 0) goto L_207CEE8;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x208) + 0x20) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x208) + 0x20);
                goto L_207CEE8;
            }
            t1 = UnityEngine.Component.get_gameObject(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x208) + 0x20));
            if (t1 == 0) {
                x0 = t1;
                goto L_207CEE8;
            }
            UnityEngine.GameObject.SetActive(t1, MEM8((this + 0x6c)));
            if (MEM8((this + 0x6c)) == 0) {
                f12 = ?;
                goto L_207CDE8;
            }
            System.Nullable<Color>.get_Value((this + 0x6c));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f10 = f2;
                f11 = f3;
                f12 = ?;
                f8 = f0;
                f9 = f1;
                goto L_207CD5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f10 = f2;
            f11 = f3;
            f12 = ?;
            f8 = f0;
            f9 = f1;
            L_207CD5C:
            if (MEM8(x22 + 0xB16) != 0) goto L_207CD78;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_207CD78:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_207CD8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_207CD8C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_207CEE8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x208) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x208);
                goto L_207CEE8;
            }
            Pixelfactor.IP.Engine.SkyboxCamera.SetSkyOverlayColor(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x208), 0);
            L_207CDE8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f8 = this.skyPrimaryExposure;
                f9 = this.skySecondaryExposure;
                goto L_207CE00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f8 = this.skyPrimaryExposure;
            f9 = this.skySecondaryExposure;
            L_207CE00:
            if (MEM8(x22 + 0xB16) != 0) goto L_207CE1C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_207CE1C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_207CE30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_207CE30:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_207CEE8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x208) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x208);
                goto L_207CEE8;
            }
            Pixelfactor.IP.Engine.SkyboxCamera.SetExposure(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x208), 0);
            if (MEM8(x22 + 0xB16) != 0) goto L_207CE90;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_207CE90:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_207CEA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_207CEA4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_207CEE8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x208) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x208);
                goto L_207CEE8;
            }
            Pixelfactor.IP.Engine.SkyboxCamera.SetTint(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x208), 0);
            Pixelfactor.IP.Engine.GasClouds.GasCloudController.ApplyFogBlend(this); // tail call
            return;
            L_207CEE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x207CFC8 Offset: 0x207CFC8
        private void ApplyFogBlend()
        {
            UnityEngine.RenderSettings.set_fogStartDistance(0);
            UnityEngine.RenderSettings.set_fogEndDistance(0);
            if (this.currentFogBlend <= 0) {
                x19 = this;
                goto L_207D064;
            }
            UnityEngine.RenderSettings.set_fog(this.fogDesiredOn);
            UnityEngine.RenderSettings.set_fogColor(0); // tail call
            return;
            L_207D064:
            UnityEngine.RenderSettings.set_fog(this.DefaultFogOn); // tail call
            return;
        }

        // RVA: 0x207D078 Offset: 0x207D078
        public void Init()
        {
            if ((*(0x3B0B76A) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_207D0C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX.CameraMovedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.GasClouds.GasCloudController.engine_CameraMoved()));
            *(0x3B0B76A) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_207D0C4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_207D0D4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_207D0D4:
            if (*(0x3B067FB) != 0) goto L_207D0F4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_207D0F4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX.CameraMovedHandler));
                goto L_207D110;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX.CameraMovedHandler));
            L_207D110:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_207D168;
            Pixelfactor.IP.Engine.EngineASX.CameraMovedHandler.ctor(x0, this, methodof(Pixelfactor.IP.Engine.GasClouds.GasCloudController.engine_CameraMoved()));
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_207D168;
            Pixelfactor.IP.Engine.EngineASX.add_CameraMoved(MEM64(MEM64(x0 + 0xB8) + 0x10), x0);
            UnityEngine.RenderSettings.set_fogMode(1); // tail call
            return;
            L_207D168:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x207D16C Offset: 0x207D16C
        private void engine_CameraMoved(EngineASX sender)
        {
        }

        // RVA: 0x207D170 Offset: 0x207D170
        public void UpdateImmediate()
        {
            t1 = Pixelfactor.IP.Engine.GasClouds.GasCloudController.GetCameraGasCloud(this);
            Pixelfactor.IP.Engine.GasClouds.GasCloudController.SetNewGasCloudImmediate(this, t1);
            Pixelfactor.IP.Engine.GasClouds.GasCloudController.ApplyEnvironmentalSettingsImmediate(this); // tail call
            return;
        }

        // RVA: 0x207DBB0 Offset: 0x207DBB0
        private void ApplyEnvironmentalSettingsImmediate()
        {
            if ((*(0x3B0B76B) & 1) != 0) {
                x19 = this;
                goto L_207DC20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Color>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Color>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B76B) = 1;
            L_207DC20:
            local_40 = 0;
            local_48 = 0;
            local_50 = 0;
            local_20 = 0;
            local_28 = 0;
            local_30 = 0;
            local_18 = 0;
            t1 = Pixelfactor.IP.Engine.GasClouds.GasCloudController.GetDesiredAmbientLight(this);
            local_40 = local_0;
            local_50 = local_10;
            if (local_0 == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x23 = &slot(methodof(System.Nullable<Color>.get_Value()));
                goto L_207DC7C;
            }
            System.Nullable<Color>.get_Value((sp + 0x40));
            UnityEngine.RenderSettings.set_ambientLight(0);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x23 = &slot(methodof(System.Nullable<Color>.get_Value()));
            L_207DC7C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_207DC8C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_207DC8C:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_207DCAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_207DCAC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_207DCC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_207DCC0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_207DE28;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2D0);
                goto L_207DCE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2D0);
            L_207DCE8:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_207DE14;
            Pixelfactor.IP.Engine.GasClouds.GasCloudController.GetDesiredDirectionLightColor(this);
            local_20 = local_0;
            local_30 = local_10;
            if (local_0 == 0) goto L_207DD8C;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_207DD30;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_207DD30:
            if (MEM8(x22 + 0x7FB) != 0) goto L_207DD4C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_207DD4C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_207DD60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_207DD60:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_207DE28;
            t3 = System.Nullable<Color>.get_Value((sp + 0x20));
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x148) == 0) {
                x0 = t3;
                goto L_207DE28;
            }
            UnityEngine.Light.set_color(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x148), 0);
            L_207DD8C:
            t4 = Pixelfactor.IP.Engine.GasClouds.GasCloudController.GetDesiredDirectionLightIntensity(this);
            local_18 = t4;
            if ((t4 & 0xff) == 0) goto L_207DE14;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_207DDB0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_207DDB0:
            if (MEM8(x22 + 0x7FB) != 0) goto L_207DDCC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_207DDCC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_207DDE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_207DDE0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_207DE28;
            System.Nullable<float>.get_Value((sp + 0x18));
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x148) == 0) goto L_207DE28;
            UnityEngine.Light.set_intensity(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x148), 0);
            L_207DE14:
            return;
            L_207DE28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x207E354 Offset: 0x207E354
        public void Update()
        {
            if ((*(0x3B0B76C) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_207E3FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Color>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Color>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Color>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B76C) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_207E3FC:
            local_60 = 0;
            local_68 = 0;
            local_70 = 0;
            local_40 = 0;
            local_48 = 0;
            local_50 = 0;
            local_38 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_207E424;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_207E424:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_207EF8C;
            if (MEM32(x0 + 0xE0) != 0) goto L_207E43C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_207E43C:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_207E45C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_207E45C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_207E470;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_207E470:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_207EFB8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2D0);
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_207E498;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2D0);
            x24 = &slot(typeof(UnityEngine.Object));
            L_207E498:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_207EF8C;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_207E4BC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_207E4BC:
            if (MEM8(x23 + 0x7FB) != 0) goto L_207E4D8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_207E4D8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_207E4EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_207E4EC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_207EFB8;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                goto L_207E50C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
            L_207E50C:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) {
                x8 = MEM64(x20);
                goto L_207E5D0;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = t2;
                goto L_207E534;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_207E534:
            if (MEM8(x23 + 0x7FB) != 0) goto L_207E550;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_207E550:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x8 = MEM64(x20);
                goto L_207E568;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x8 = MEM64(x20);
            L_207E568:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) == 0) goto L_207EFB8;
            if (MEM64(MEM64(MEM64(x8 + 0xB8) + 0x10) + 0x2C8) == 0) goto L_207EFB8;
            this.skyPrimaryExposure = MEM32(MEM64(MEM64(MEM64(x8 + 0xB8) + 0x10) + 0x2C8) + 0xE0);
            if (MEM8(x23 + 0x7FB) != 0) goto L_207E5A0;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x23 + 0x7FB) = 1;
            x8 = MEM64(x20);
            L_207E5A0:
            if (MEM32(x8 + 0xE0) != 0) goto L_207E5B4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x8 = MEM64(x20);
            L_207E5B4:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) == 0) goto L_207EFB8;
            if (MEM64(MEM64(MEM64(x8 + 0xB8) + 0x10) + 0x2C8) == 0) goto L_207EFB8;
            this.skyPrimaryTint = MEM64(MEM64(MEM64(MEM64(x8 + 0xB8) + 0x10) + 0x2C8) + 0xD0);
            L_207E5D0:
            if (MEM32(x8 + 0xE0) != 0) goto L_207E5E0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            L_207E5E0:
            if (MEM8(x23 + 0x7FB) != 0) goto L_207E5FC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_207E5FC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_207E610;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_207E610:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_207EFB8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2D0) == 0) goto L_207EFB8;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2D0) + 0x30);
                goto L_207E638;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2D0) + 0x30);
            L_207E638:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) {
                x25 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x26 = 0x3b07000;
                goto L_207E73C;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x25 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x26 = 0x3b07000;
                goto L_207E668;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x25 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x26 = 0x3b07000;
            L_207E668:
            if (MEM8(x23 + 0x7FB) != 0) goto L_207E684;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_207E684:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_207E698;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_207E698:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_207EFB8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2D0) == 0) goto L_207EFB8;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2D0) + 0x30) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2D0) + 0x30);
                goto L_207EFB8;
            }
            t4 = UnityEngine.GameObject.get_transform(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2D0) + 0x30));
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t4;
                goto L_207E6D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t4;
            L_207E6D4:
            if (MEM8(x26 + 0xB16) != 0) goto L_207E6F0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x26 + 0xB16) = 1;
            L_207E6F0:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_207E704;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_207E704:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_207EFB8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0);
                goto L_207EFB8;
            }
            t5 = UnityEngine.Component.get_transform(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0));
            if (t5 == 0) {
                x0 = t5;
                goto L_207EFB8;
            }
            t6 = UnityEngine.Transform.get_position(t5);
            if (x21 == 0) {
                x0 = t6;
                goto L_207EFB8;
            }
            UnityEngine.Transform.set_position(x21, 0);
            L_207E73C:
            t7 = Pixelfactor.IP.Engine.GasClouds.GasCloudController.GetCameraGasCloud(this);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = t7;
                x22 = this.currentActiveUnitGasCloud;
                goto L_207E760;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = t7;
            x22 = this.currentActiveUnitGasCloud;
            L_207E760:
            t8 = UnityEngine.Object.op_Inequality(x21, x22);
            if ((t8 & 1) == 0) goto L_207E780;
            Pixelfactor.IP.Engine.GasClouds.GasCloudController.SetNewGasCloud(this, x21);
            L_207E780:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = this.activeGasCloud;
                goto L_207E794;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = this.activeGasCloud;
            L_207E794:
            t9 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t9 & 1) == 0) goto L_207E970;
            if (this.activeGasCloud == 0) {
                x0 = t9;
                goto L_207EFB8;
            }
            if (MEM64(this.activeGasCloud + 0x20) == 0) {
                x0 = t9;
                goto L_207EFB8;
            }
            this.skySecondaryExposure = MEM32(MEM64(this.activeGasCloud + 0x20) + 0x48);
            local_20 = 0;
            local_28 = 0;
            local_30 = 0;
            System.Nullable<Color>.ctor((sp + 0x20), methodof(System.Nullable<Color>..ctor()));
            local_0 = 0;
            local_10 = 0;
            Pixelfactor.IP.Engine.GasClouds.GasCloudController.set_SkyOverlayColor(this, sp);
            if (this.activeGasCloud == 0) goto L_207EFB8;
            if (MEM64(this.activeGasCloud + 0x20) == 0) goto L_207EFB8;
            this.fogDesiredStart = MEM64(MEM64(this.activeGasCloud + 0x20) + 0x50);
            this.fogDesiredColor = MEM64(MEM64(this.activeGasCloud + 0x20) + 0x58);
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_207E830;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_207E830:
            if (MEM8(x23 + 0x7FB) != 0) goto L_207E84C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_207E84C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_207E860;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_207E860:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_207EFB8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2D0) == 0) goto L_207EFB8;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2D0) + 0x30);
                goto L_207E888;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2D0) + 0x30);
            L_207E888:
            t10 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t10 & 1) == 0) goto L_207E8F8;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_207E8AC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_207E8AC:
            if (MEM8(x23 + 0x7FB) != 0) goto L_207E8C8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_207E8C8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_207E8DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_207E8DC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_207EFB8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2D0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2D0);
                goto L_207EFB8;
            }
            Pixelfactor.IP.Engine.ActiveSectorData.StopParticleSystems(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2D0));
            L_207E8F8:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = this.activeGasCloud;
                goto L_207E90C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = this.activeGasCloud;
            L_207E90C:
            if (MEM8(x26 + 0xB16) != 0) goto L_207E928;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x26 + 0xB16) = 1;
            L_207E928:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_207E93C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_207E93C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_207EFB8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0);
                goto L_207EFB8;
            }
            t11 = UnityEngine.Component.get_transform(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0));
            if (t11 == 0) {
                x0 = t11;
                goto L_207EFB8;
            }
            t12 = UnityEngine.Transform.get_position(t11);
            if (x21 == 0) {
                x0 = t12;
                goto L_207EFB8;
            }
            Pixelfactor.IP.Engine.GasClouds.ActiveGasCloud.PositionParticleSystems(x21, x1);
            L_207E970:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = this.currentActiveUnitGasCloud;
                goto L_207E984;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = this.currentActiveUnitGasCloud;
            L_207E984:
            t13 = UnityEngine.Object.op_Inequality(x21, 0);
            Pixelfactor.IP.Engine.GasClouds.GasCloudController.MoveToBlend(this, x1);
            Pixelfactor.IP.Engine.GasClouds.GasCloudController.GetDesiredAmbientLight(this);
            local_60 = 0;
            local_70 = 0;
            if (0 == 0) {
                x22 = &slot(methodof(System.Nullable<Color>.get_Value()));
                goto L_207EA70;
            }
            t14 = UnityEngine.RenderSettings.get_ambientLight();
            System.Nullable<Color>.get_Value((sp + 0x60));
            if (this.UseRealTime == 0) {
                f10 = f2;
                f11 = f3;
                f12 = f3;
                f13 = f2;
                f14 = f1;
                f15 = f0;
                f8 = f0;
                f9 = f1;
                x0 = 0;
                x22 = &slot(methodof(System.Nullable<Color>.get_Value()));
                goto L_207EA20;
            }
            t15 = RealTime.get_deltaTime();
            f0 = t15;
            f10 = f2;
            f11 = f3;
            f12 = f3;
            f13 = f2;
            f14 = f1;
            f15 = f0;
            f8 = f0;
            f9 = f1;
            x22 = &slot(methodof(System.Nullable<Color>.get_Value()));
            goto L_207EA24;
            L_207EA20:
            t16 = UnityEngine.Time.get_deltaTime();
            f0 = t16;
            L_207EA24:
            UnityEngine.RenderSettings.set_ambientLight(0);
            L_207EA70:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_207EA80;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_207EA80:
            if (MEM8(x23 + 0x7FB) != 0) goto L_207EA9C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_207EA9C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_207EAB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_207EAB0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_207EFB8;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x148);
                goto L_207EAD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x148);
            L_207EAD0:
            t17 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t17 & 1) == 0) goto L_207EF8C;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_207EAF4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_207EAF4:
            if (MEM8(x23 + 0x7FB) != 0) goto L_207EB10;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_207EB10:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_207EB24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_207EB24:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_207EFB8;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                goto L_207EB44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
            L_207EB44:
            t18 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t18 & 1) == 0) goto L_207EF8C;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_207EB68;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_207EB68:
            if (MEM8(x23 + 0x7FB) != 0) goto L_207EB84;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_207EB84:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_207EB98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_207EB98:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_207EFB8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8) == 0) goto L_207EFB8;
            if (MEM8(x23 + 0x7FB) != 0) {
                f11 = MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8) + 0x30);
                goto L_207EBCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x23 + 0x7FB) = 1;
            f11 = MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8) + 0x30);
            x0 = MEM64(x20);
            L_207EBCC:
            if (MEM32(x0 + 0xE0) != 0) goto L_207EBDC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_207EBDC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_207EFB8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x718) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x718);
                goto L_207EFB8;
            }
            Pixelfactor.IP.Engine.DateAndTimeUtils.get_GameWorldElapsedSeconds(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x718));
            t19 = fmod(f0, *(0x2B44170));
            if (MEM8(x23 + 0x7FB) != 0) {
                f8 = *(0x2B44170);
                f9 = t19;
                goto L_207EC28;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            f8 = *(0x2B44170);
            f9 = t19;
            L_207EC28:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_207EC3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_207EC3C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_207EFB8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x148) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x148);
                goto L_207EFB8;
            }
            t20 = UnityEngine.Component.get_transform(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x148));
            if (t20 == 0) {
                x0 = t20;
                goto L_207EFB8;
            }
            UnityEngine.Transform.get_localRotation(t20);
            UnityEngine.Quaternion.Internal_ToEulerRad(0);
            UnityEngine.Quaternion.Internal_MakePositive(0);
            if (MEM8(x23 + 0x7FB) != 0) {
                f10 = f0;
                goto L_207ECA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            f10 = f0;
            L_207ECA8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_207ECBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_207ECBC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_207EFB8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x148) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x148);
                goto L_207EFB8;
            }
            t21 = UnityEngine.Component.get_transform(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x148));
            t22 = UnityEngine.Quaternion.Internal_FromEulerRad(0);
            if (t21 == 0) {
                x0 = t22;
                goto L_207EFB8;
            }
            UnityEngine.Transform.set_localRotation(t21, 0);
            Pixelfactor.IP.Engine.GasClouds.GasCloudController.GetDesiredDirectionLightColor(this);
            local_40 = 0;
            local_50 = 0;
            if (0 == 0) goto L_207EE78;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_207ED58;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_207ED58:
            if (MEM8(x23 + 0x7FB) != 0) goto L_207ED74;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_207ED74:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_207ED88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_207ED88:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_207EFB8;
            if (MEM8(x23 + 0x7FB) != 0) {
                x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x148);
                goto L_207EDB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x23 + 0x7FB) = 1;
            x0 = MEM64(x20);
            x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x148);
            L_207EDB4:
            if (MEM32(x0 + 0xE0) != 0) goto L_207EDC4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_207EDC4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_207EFB8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x148) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x148);
                goto L_207EFB8;
            }
            t23 = UnityEngine.Light.get_color(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x148));
            System.Nullable<Color>.get_Value((sp + 0x40));
            if (this.UseRealTime == 0) {
                f10 = f2;
                f11 = f3;
                f12 = f3;
                f13 = f2;
                f14 = f1;
                f15 = f0;
                f8 = f0;
                f9 = f1;
                x0 = 0;
                goto L_207EE20;
            }
            t24 = RealTime.get_deltaTime();
            f0 = t24;
            f10 = f2;
            f11 = f3;
            f12 = f3;
            f13 = f2;
            f14 = f1;
            f15 = f0;
            f8 = f0;
            f9 = f1;
            goto L_207EE24;
            L_207EE20:
            t25 = UnityEngine.Time.get_deltaTime();
            f0 = t25;
            L_207EE24:
            if (x21 == 0) goto L_207EFB8;
            UnityEngine.Light.set_color(x21, 0);
            L_207EE78:
            t26 = Pixelfactor.IP.Engine.GasClouds.GasCloudController.GetDesiredDirectionLightIntensity(this);
            local_38 = t26;
            if ((t26 & 0xff) == 0) goto L_207EF8C;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_207EE9C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_207EE9C:
            if (MEM8(x23 + 0x7FB) != 0) goto L_207EEB8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_207EEB8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_207EECC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_207EECC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_207EFB8;
            if (MEM8(x23 + 0x7FB) != 0) {
                x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x148);
                goto L_207EEF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x23 + 0x7FB) = 1;
            x0 = MEM64(x20);
            x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x148);
            L_207EEF8:
            if (MEM32(x0 + 0xE0) != 0) goto L_207EF08;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_207EF08:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_207EFB8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x148) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x148);
                goto L_207EFB8;
            }
            t27 = UnityEngine.Light.get_intensity(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x148));
            t28 = System.Nullable<float>.get_Value((sp + 0x38));
            if (this.UseRealTime == 0) {
                f8 = t27;
                f9 = t28;
                x0 = 0;
                goto L_207EF58;
            }
            t29 = RealTime.get_deltaTime();
            if (x21 != 0) {
                f0 = t29;
                f8 = t27;
                f9 = t28;
                goto L_207EF60;
            }
            goto L_207EFB8;
            L_207EF58:
            t30 = UnityEngine.Time.get_deltaTime();
            if (x21 == 0) goto L_207EFB8;
            f0 = t30;
            L_207EF60:
            UnityEngine.Light.set_intensity(x21, 0);
            L_207EF8C:
            return;
            L_207EFB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x207DFF0 Offset: 0x207DFF0
        private Nullable<Color> GetDesiredDirectionLightColor()
        {
            if ((*(0x3B0B76D) & 1) != 0) {
                x19 = x8;
                x20 = this;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_207E048;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Color>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B76D) = 1;
            x19 = x8;
            x23 = &slot(typeof(UnityEngine.Object));
            L_207E048:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = this.activeGasCloud;
                goto L_207E05C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = this.activeGasCloud;
            L_207E05C:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) {
                x22 = &slot(methodof(System.Nullable<Color>..ctor()));
                goto L_207E094;
            }
            if (this.activeGasCloud == 0) {
                x0 = t1;
                goto L_207E1B0;
            }
            if (MEM64(this.activeGasCloud + 0x20) == 0) {
                x0 = t1;
                goto L_207E1B0;
            }
            x22 = &slot(methodof(System.Nullable<Color>..ctor()));
            goto L_207E170;
            L_207E094:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_207E0AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_207E0AC:
            if (*(0x3B067FB) != 0) {
                x24 = 0x3b06000;
                goto L_207E0CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x24 = 0x3b06000;
            L_207E0CC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_207E0E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_207E0E0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_207E1B0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                goto L_207E100;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
            L_207E100:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_207E194;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_207E124;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_207E124:
            if (MEM8(x24 + 0x7FB) != 0) goto L_207E140;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_207E140:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_207E154;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_207E154:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_207E1B0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8) == 0) goto L_207E1B0;
            L_207E170:
            MEM64(x19) = 0;
            MEM64(x19 + 0x8) = 0;
            MEM32(x19 + 0x10) = 0;
            System.Nullable<Color>.ctor(x19, MEM64(x22)); // tail call
            return x0;
            L_207E194:
            MEM64(x19) = 0;
            MEM64(x19 + 0x8) = 0;
            MEM32(x19 + 0x10) = 0;
            return x0;
            L_207E1B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x207E1B4 Offset: 0x207E1B4
        private Nullable<float> GetDesiredDirectionLightIntensity()
        {
            if ((*(0x3B0B76E) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_207E208;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B76E) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_207E208:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = this.activeGasCloud;
                goto L_207E21C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = this.activeGasCloud;
            L_207E21C:
            t1 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t1 & 1) == 0) {
                x20 = &slot(methodof(System.Nullable<float>..ctor()));
                goto L_207E248;
            }
            x0 = t1;
            x1 = methodof(System.Nullable<float>..ctor());
            goto L_207E324;
            L_207E248:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_207E260;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_207E260:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_207E280;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_207E280:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_207E294;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_207E294:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_207E350;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                goto L_207E2B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
            L_207E2B4:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_207E334;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_207E2D8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_207E2D8:
            if (MEM8(x23 + 0x7FB) != 0) goto L_207E2F4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_207E2F4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_207E308;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_207E308:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_207E350;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8) == 0) goto L_207E350;
            x1 = MEM64(x20);
            L_207E324:
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), x1);
            goto L_207E338;
            L_207E334:
            local_8 = 0;
            L_207E338:
            return 0;
            L_207E350:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x207F2B4 Offset: 0x207F2B4
        private bool GetDesiredFogOn()
        {
            if ((*(0x3B0B76F) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_207F2E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B76F) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_207F2E8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.activeGasCloud;
                goto L_207F2FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.activeGasCloud;
            L_207F2FC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_207F328;
            if (this.activeGasCloud == 0) {
                x0 = t1;
                goto L_207F33C;
            }
            if (MEM64(this.activeGasCloud + 0x20) == 0) {
                x0 = t1;
                goto L_207F33C;
            }
            x8 = (MEM64(this.activeGasCloud + 0x20) + 0x4c);
            goto L_207F32C;
            L_207F328:
            x8 = (this + 0x34);
            L_207F32C:
            return MEM8(x8);
            L_207F33C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x207F340 Offset: 0x207F340
        private float GetDesiredFogStart()
        {
            if ((*(0x3B0B770) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_207F374;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B770) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_207F374:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.activeGasCloud;
                goto L_207F388;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.activeGasCloud;
            L_207F388:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_207F3B4;
            }
            if (this.activeGasCloud == 0) {
                x0 = t1;
                goto L_207F3C8;
            }
            if (MEM64(this.activeGasCloud + 0x20) == 0) {
                x0 = t1;
                goto L_207F3C8;
            }
            x0 = t1;
            x8 = (MEM64(this.activeGasCloud + 0x20) + 0x50);
            goto L_207F3B8;
            L_207F3B4:
            x8 = (this + 0x2c);
            L_207F3B8:
            return x0;
            L_207F3C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x207F3CC Offset: 0x207F3CC
        private float GetDesiredFogEnd()
        {
            if ((*(0x3B0B771) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_207F400;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B771) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_207F400:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.activeGasCloud;
                goto L_207F414;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.activeGasCloud;
            L_207F414:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_207F440;
            }
            if (this.activeGasCloud == 0) {
                x0 = t1;
                goto L_207F454;
            }
            if (MEM64(this.activeGasCloud + 0x20) == 0) {
                x0 = t1;
                goto L_207F454;
            }
            x0 = t1;
            x8 = (MEM64(this.activeGasCloud + 0x20) + 0x54);
            goto L_207F444;
            L_207F440:
            x8 = (this + 0x30);
            L_207F444:
            return x0;
            L_207F454:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x207F458 Offset: 0x207F458
        private Nullable<Color> GetDesiredFogColor()
        {
            if ((*(0x3B0B772) & 1) != 0) {
                x19 = x8;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_207F4A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Color>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B772) = 1;
            x19 = x8;
            x21 = &slot(typeof(UnityEngine.Object));
            L_207F4A0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.activeGasCloud;
                goto L_207F4B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.activeGasCloud;
            L_207F4B4:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                x22 = &slot(methodof(System.Nullable<Color>..ctor()));
                goto L_207F4EC;
            }
            if (this.activeGasCloud == 0) {
                x0 = t1;
                goto L_207F534;
            }
            if (MEM64(this.activeGasCloud + 0x20) == 0) {
                x0 = t1;
                goto L_207F534;
            }
            x22 = &slot(methodof(System.Nullable<Color>..ctor()));
            goto L_207F4FC;
            L_207F4EC:
            if (this.HasDefaultFogColor == 0) goto L_207F51C;
            L_207F4FC:
            MEM64(x19) = 0;
            MEM64(x19 + 0x8) = 0;
            MEM32(x19 + 0x10) = 0;
            System.Nullable<Color>.ctor(x19, MEM64(x22)); // tail call
            return x0;
            L_207F51C:
            MEM64(x19) = 0;
            MEM64(x19 + 0x8) = 0;
            MEM32(x19 + 0x10) = 0;
            return x0;
            L_207F534:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x207DE2C Offset: 0x207DE2C
        private Nullable<Color> GetDesiredAmbientLight()
        {
            if ((*(0x3B0B773) & 1) != 0) {
                x19 = x8;
                x20 = this;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_207DE84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Color>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B773) = 1;
            x19 = x8;
            x23 = &slot(typeof(UnityEngine.Object));
            L_207DE84:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = this.activeGasCloud;
                goto L_207DE98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = this.activeGasCloud;
            L_207DE98:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) {
                x22 = &slot(methodof(System.Nullable<Color>..ctor()));
                goto L_207DED0;
            }
            if (this.activeGasCloud == 0) {
                x0 = t1;
                goto L_207DFEC;
            }
            if (MEM64(this.activeGasCloud + 0x20) == 0) {
                x0 = t1;
                goto L_207DFEC;
            }
            x22 = &slot(methodof(System.Nullable<Color>..ctor()));
            goto L_207DFAC;
            L_207DED0:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_207DEE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_207DEE8:
            if (*(0x3B067FB) != 0) {
                x24 = 0x3b06000;
                goto L_207DF08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x24 = 0x3b06000;
            L_207DF08:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_207DF1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_207DF1C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_207DFEC;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                goto L_207DF3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
            L_207DF3C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_207DFD0;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_207DF60;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_207DF60:
            if (MEM8(x24 + 0x7FB) != 0) goto L_207DF7C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_207DF7C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_207DF90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_207DF90:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_207DFEC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8) == 0) goto L_207DFEC;
            L_207DFAC:
            MEM64(x19) = 0;
            MEM64(x19 + 0x8) = 0;
            MEM32(x19 + 0x10) = 0;
            System.Nullable<Color>.ctor(x19, MEM64(x22)); // tail call
            return x0;
            L_207DFD0:
            MEM64(x19) = 0;
            MEM64(x19 + 0x8) = 0;
            MEM32(x19 + 0x10) = 0;
            return x0;
            L_207DFEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x207D6F8 Offset: 0x207D6F8
        private void SetNewGasCloudImmediate(ActiveUnitGasCloud newGasCloud)
        {
            if ((*(0x3B0B774) & 1) != 0) {
                x1 = newGasCloud;
                x19 = this;
                x23 = newGasCloud;
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_207D750;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<ActiveGasCloud>()));
            *(0x3B0B774) = 1;
            x24 = &slot(typeof(UnityEngine.Object));
            L_207D750:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = (this + 0x50);
                x21 = this.activeGasCloud;
                goto L_207D768;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = (this + 0x50);
            x21 = this.activeGasCloud;
            L_207D768:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) {
                x22 = 0;
                goto L_207D78C;
            }
            if (MEM64(x20) == 0) {
                x0 = t1;
                goto L_207DBAC;
            }
            x22 = MEM64(MEM64(x20) + 0x20);
            L_207D78C:
            this.currentActiveUnitGasCloud = newGasCloud;
            IL2CPP_WRITE_BARRIER((this + 0x40), newGasCloud);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = (this + 0x40);
                x23 = MEM64((this + 0x40));
                goto L_207D7B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = (this + 0x40);
            x23 = MEM64((this + 0x40));
            L_207D7B4:
            t2 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t2 & 1) == 0) {
                x23 = 0;
                goto L_207D7E0;
            }
            if (MEM64(x21) == 0) {
                x0 = t2;
                goto L_207DBAC;
            }
            if (MEM64(MEM64(x21) + 0x18) == 0) {
                x0 = t2;
                goto L_207DBAC;
            }
            x23 = MEM64(MEM64(MEM64(x21) + 0x18) + 0x20);
            L_207D7E0:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_207D7F0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_207D7F0:
            t3 = UnityEngine.Object.op_Inequality(x22, x23);
            if ((t3 & 1) == 0) {
                x23 = 0x3b06000;
                x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_207D9BC;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = MEM64(x20);
                x23 = 0x3b06000;
                x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_207D824;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = MEM64(x20);
            x23 = 0x3b06000;
            x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_207D824:
            t4 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t4 & 1) == 0) goto L_207D87C;
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_207DBAC;
            }
            t5 = UnityEngine.Component.get_gameObject(MEM64(x20));
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = t5;
                goto L_207D860;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = t5;
            L_207D860:
            UnityEngine.Object.Destroy(x22);
            MEM64(x20) = 0;
            IL2CPP_WRITE_BARRIER(x20, 0);
            L_207D87C:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = MEM64(x21);
                goto L_207D890;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = MEM64(x21);
            L_207D890:
            t6 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t6 & 1) == 0) goto L_207D9BC;
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_207D8B4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_207D8B4:
            if (MEM8(x23 + 0x7FB) != 0) goto L_207D8D0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_207D8D0:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_207D8E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_207D8E4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_207DBAC;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2D0);
                goto L_207D904;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2D0);
            L_207D904:
            t7 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t7 & 1) == 0) goto L_207D974;
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_207D928;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_207D928:
            if (MEM8(x23 + 0x7FB) != 0) goto L_207D944;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_207D944:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_207D958;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_207D958:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_207DBAC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2D0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2D0);
                goto L_207DBAC;
            }
            Pixelfactor.IP.Engine.ActiveSectorData.ClearParticleSystems(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2D0));
            L_207D974:
            if (MEM64(x21) == 0) {
                x0 = MEM64(x21);
                goto L_207DBAC;
            }
            t8 = UnityEngine.Component.get_gameObject(MEM64(x21));
            if (t8 == 0) {
                x0 = t8;
                goto L_207DBAC;
            }
            t9 = UnityEngine.GameObject.get_transform(t8);
            t10 = Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<object>(MEM64(MEM64(x21) + 0x18), t9);
            MEM64(x20) = t10;
            IL2CPP_WRITE_BARRIER(x20, t10);
            L_207D9BC:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(x20);
                goto L_207D9D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(x20);
            L_207D9D0:
            t11 = UnityEngine.Object.op_Inequality(x21, 0);
            this.currentTintBlend = ((t11 & 1) != 0 ? ? : 0);
            this.activeGasCloud = ((t11 & 1) != 0 ? ? : 0);
            Pixelfactor.IP.Engine.GasClouds.GasCloudController.ApplyBlend(this);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x19 = this.activeGasCloud;
                goto L_207DA10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x19 = this.activeGasCloud;
            L_207DA10:
            t12 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t12 & 1) == 0) goto L_207DA40;
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_207DBAC;
            }
            Pixelfactor.IP.Engine.GasClouds.ActiveGasCloud.PhaseInCompletely(MEM64(x20)); // tail call
            return;
            L_207DA40:
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_207DA50;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_207DA50:
            if (MEM8(x23 + 0x7FB) != 0) goto L_207DA6C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_207DA6C:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_207DA80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_207DA80:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_207DBAC;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x19 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                goto L_207DAA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x19 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
            L_207DAA0:
            t13 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t13 & 1) == 0) goto L_207DB98;
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_207DAC4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_207DAC4:
            if (MEM8(x23 + 0x7FB) != 0) goto L_207DAE0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_207DAE0:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_207DAF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_207DAF4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_207DBAC;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x19 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2D0);
                goto L_207DB14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x19 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2D0);
            L_207DB14:
            t14 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t14 & 1) == 0) goto L_207DB98;
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_207DB38;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_207DB38:
            if (MEM8(x23 + 0x7FB) != 0) goto L_207DB54;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_207DB54:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_207DB68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_207DB68:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_207DBAC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2D0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2D0);
                goto L_207DBAC;
            }
            Pixelfactor.IP.Engine.ActiveSectorData.PlayParticleSystems(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2D0), 1); // tail call
            return;
            L_207DB98:
            return;
            L_207DBAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x207EFBC Offset: 0x207EFBC
        private void SetNewGasCloud(ActiveUnitGasCloud newGasCloud)
        {
            if ((*(0x3B0B775) & 1) != 0) {
                x1 = newGasCloud;
                x20 = this;
                x22 = newGasCloud;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_207F014;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<ActiveGasCloud>()));
            *(0x3B0B775) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_207F014:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x19 = (this + 0x50);
                x21 = this.activeGasCloud;
                goto L_207F02C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x19 = (this + 0x50);
            x21 = this.activeGasCloud;
            L_207F02C:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) {
                x21 = 0;
                goto L_207F050;
            }
            if (MEM64(x19) == 0) {
                x0 = t1;
                goto L_207F2B0;
            }
            x21 = MEM64(MEM64(x19) + 0x20);
            L_207F050:
            this.currentActiveUnitGasCloud = newGasCloud;
            IL2CPP_WRITE_BARRIER((this + 0x40), newGasCloud);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = (this + 0x40);
                x22 = MEM64((this + 0x40));
                goto L_207F074;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = (this + 0x40);
            x22 = MEM64((this + 0x40));
            L_207F074:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) {
                x22 = 0;
                goto L_207F0A0;
            }
            if (MEM64(x20) == 0) {
                x0 = t2;
                goto L_207F2B0;
            }
            if (MEM64(MEM64(x20) + 0x18) == 0) {
                x0 = t2;
                goto L_207F2B0;
            }
            x22 = MEM64(MEM64(MEM64(x20) + 0x18) + 0x20);
            L_207F0A0:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_207F0B0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_207F0B0:
            t3 = UnityEngine.Object.op_Inequality(x21, x22);
            if ((t3 & 1) == 0) goto L_207F278;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x19);
                goto L_207F0D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x19);
            L_207F0D8:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_207F108;
            if (MEM64(x19) == 0) {
                x0 = MEM64(x19);
                goto L_207F2B0;
            }
            Pixelfactor.IP.Engine.GasClouds.ActiveGasCloud.StartPhaseOut(MEM64(x19));
            MEM64(x19) = 0;
            IL2CPP_WRITE_BARRIER(x19, 0);
            L_207F108:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x20);
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_207F124;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x20);
            x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_207F124:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = t5;
                goto L_207F14C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = t5;
            L_207F14C:
            if (*(0x3B067FB) != 0) {
                x25 = 0x3b06000;
                goto L_207F16C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x25 = 0x3b06000;
            L_207F16C:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_207F180;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_207F180:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_207F2B0;
            if ((x21 & 1) == 0) {
                x22 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2D0);
                goto L_207F28C;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2D0);
                goto L_207F1A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2D0);
            L_207F1A4:
            t6 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t6 & 1) == 0) goto L_207F214;
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_207F1C8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_207F1C8:
            if (MEM8(x25 + 0x7FB) != 0) goto L_207F1E4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_207F1E4:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_207F1F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_207F1F8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_207F2B0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2D0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2D0);
                goto L_207F2B0;
            }
            Pixelfactor.IP.Engine.ActiveSectorData.StopParticleSystems(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2D0));
            L_207F214:
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_207F2B0;
            }
            t7 = UnityEngine.Component.get_gameObject(MEM64(x20));
            if (t7 == 0) {
                x0 = t7;
                goto L_207F2B0;
            }
            t8 = UnityEngine.GameObject.get_transform(t7);
            t9 = Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<object>(MEM64(MEM64(x20) + 0x18), t8);
            MEM64(x19) = t9;
            IL2CPP_WRITE_BARRIER(x19, t9);
            if (MEM64(x19) == 0) {
                x0 = MEM64(x19);
                goto L_207F2B0;
            }
            Pixelfactor.IP.Engine.GasClouds.ActiveGasCloud.PhaseIn(MEM64(x19)); // tail call
            return;
            L_207F278:
            return;
            L_207F28C:
            if (x22 == 0) goto L_207F2B0;
            Pixelfactor.IP.Engine.ActiveSectorData.PlayParticleSystems(x22, 0); // tail call
            return;
            L_207F2B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x207F538 Offset: 0x207F538
        public void ClearGasCloud()
        {
            if ((*(0x3B0B776) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_207F570;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B776) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_207F570:
            this.currentActiveUnitGasCloud = 0;
            IL2CPP_WRITE_BARRIER((this + 0x40), 0);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64((this + 0x40) + 0x10);
                goto L_207F598;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64((this + 0x40) + 0x10);
            L_207F598:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_207F5E0;
            if (this.activeGasCloud == 0) {
                x0 = this.activeGasCloud;
                goto L_207F614;
            }
            t2 = UnityEngine.Component.get_gameObject(this.activeGasCloud);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t2;
                goto L_207F5D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t2;
            L_207F5D4:
            UnityEngine.Object.Destroy(x20);
            L_207F5E0:
            Pixelfactor.IP.Engine.GasClouds.GasCloudController.ApplyBlend(this);
            this.skySecondaryExposure = this.skyPrimaryExposure;
            local_8 = 0;
            local_10 = 0;
            local_18 = 0;
            Pixelfactor.IP.Engine.GasClouds.GasCloudController.set_SkyOverlayColor(this, (sp + 8));
            return;
            L_207F614:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x207F618 Offset: 0x207F618
        private void ClearSecondaryEnvironmentParameters()
        {
            this.skySecondaryExposure = this.skyPrimaryExposure;
            local_8 = 0;
            local_10 = 0;
            local_18 = 0;
            Pixelfactor.IP.Engine.GasClouds.GasCloudController.set_SkyOverlayColor(this, (sp + 8));
            return;
        }

        // RVA: 0x207D194 Offset: 0x207D194
        private ActiveUnitGasCloud GetCameraGasCloud()
        {
            if ((*(0x3B0B777) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_207D258;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<ActiveUnitGasCloud>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Expecting gas cloud to have an active unit" /* string literal */);
            *(0x3B0B777) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_207D258:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_207D270;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_207D270:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_207D290;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_207D290:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_207D2A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_207D2A4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_207D66C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_207D2CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
            x23 = &slot(typeof(UnityEngine.Object));
            L_207D2CC:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_207D634;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_207D2F8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_207D2F8:
            if (MEM8(x22 + 0x7FB) != 0) goto L_207D314;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_207D314:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_207D328;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_207D328:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_207D66C;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2D0);
                goto L_207D348;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2D0);
            L_207D348:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = 0;
                goto L_207D634;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_207D37C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_207D37C:
            if (*(0x3B07B16) != 0) goto L_207D39C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_207D39C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_207D3B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_207D3B0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_207D66C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0);
                goto L_207D66C;
            }
            t3 = UnityEngine.Component.get_transform(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0));
            if (t3 == 0) {
                x0 = t3;
                goto L_207D66C;
            }
            UnityEngine.Transform.get_position(t3);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x20 = this.currentActiveUnitGasCloud;
                goto L_207D3F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x20 = this.currentActiveUnitGasCloud;
            L_207D3F8:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                x20 = 0;
                goto L_207D41C;
            }
            if (this.currentActiveUnitGasCloud == 0) {
                x0 = t4;
                goto L_207D66C;
            }
            x0 = t4;
            x20 = MEM64(this.currentActiveUnitGasCloud + 0x28);
            L_207D41C:
            if (x21 == 0) goto L_207D66C;
            t5 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(x21, 0x400);
            if (t5 == 0) {
                x0 = t5;
                goto L_207D634;
            }
            t6 = System.Collections.Generic.HashSet<object>.GetEnumerator(t5);
            local_20 = local_8;
            local_30 = local_18;
            f14 = 0;
            x0 = t6;
            x19 = 0;
            x21 = &slot(typeof(System.Math));
            x24 = 0x3b06000;
            x25 = 1;
            x26 = &slot(typeof(UnityEngine.Debug));
            x27 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x28 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            L_207D48C:
            t7 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_207D588;
            }
            if (0x3b07000 == 0) {
                x0 = t7;
                goto L_207D664;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                f11 = *(0x3B07060);
                x22 = 0x3b07000;
                goto L_207D4B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            f11 = *(0x3B07060);
            x22 = 0x3b07000;
            L_207D4B8:
            t8 = UnityEngine.Object.op_Equality(x22, x20);
            t9 = UnityEngine.Component.get_transform(x22);
            if (t9 == 0) {
                x0 = t9;
                goto L_207D668;
            }
            UnityEngine.Transform.get_position(t9);
            if (MEM8(x24 + 0x710) != 0) {
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f15 = ((t8 & 1) != 0 ? (f11 + x29) : f11);
                goto L_207D510;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x24 + 0x710) = x25;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f15 = ((t8 & 1) != 0 ? (f11 + x29) : f11);
            L_207D510:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_207D520;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_207D520:
            if (sqrt((((f13 - f10) * (f13 - f10)) + (((f11 - f8) * (f11 - f8)) + ((f12 - f9) * (f12 - f9))))) >= 0) goto L_207D48C;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                f11 = sqrt((((f13 - f10) * (f13 - f10)) + (((f11 - f8) * (f11 - f8)) + ((f12 - f9) * (f12 - f9)))));
                goto L_207D55C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            f11 = sqrt((((f13 - f10) * (f13 - f10)) + (((f11 - f8) * (f11 - f8)) + ((f12 - f9) * (f12 - f9)))));
            L_207D55C:
            t10 = UnityEngine.Object.op_Equality(x19, 0);
            f14 = ((((f11 < 0 ? 1 : 0) | t10) & 1) != 0 ? f11 : f14);
            x0 = t10;
            x19 = ((((f11 < 0 ? 1 : 0) | t10) & 1) != 0 ? x22 : x19);
            goto L_207D48C;
            L_207D588:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            L_207D594:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_207D5A4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_207D5A4:
            t11 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t11 & 1) == 0) {
                x0 = 0;
                goto L_207D634;
            }
            if (x19 == 0) {
                x0 = 0;
                goto L_207D66C;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(x19 + 0x70);
                goto L_207D5D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(x19 + 0x70);
            L_207D5D8:
            t12 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t12 & 1) == 0) goto L_207D61C;
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_207D5FC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_207D5FC:
            UnityEngine.Debug.LogError("Expecting gas cloud to have an active unit" /* string literal */, x19);
            x0 = 0;
            goto L_207D634;
            L_207D61C:
            if (MEM64(x19 + 0x70) == 0) {
                x0 = MEM64(x19 + 0x70);
                goto L_207D66C;
            }
            t13 = UnityEngine.Component.GetComponent<object>(MEM64(x19 + 0x70));
            x0 = t13;
            L_207D634:
            return x0;
            L_207D664:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_207D668:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_207D66C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_207D694;
            L_207D694:
            if (x1 != 1) {
                x20 = x0;
                goto L_207D6C8;
            }
            t14 = __cxa_begin_catch(x0);
            t15 = __cxa_end_catch(t14);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t14) == 0) goto L_207D594;
            il2cpp_helper_0xAF5570(MEM64(t14));
            x20 = x0;
            L_207D6C8:
            x21 = 0;
            goto L_207D6D4;
            L_207D6D4:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_207D6EC;
            _Unwind_Resume(x20);
            L_207D6EC:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x207F644 Offset: 0x207F644
        public void .ctor()
        {
            this.DefaultFogColor = ?;
            this.DefaultFogStart = 0x447a457a;
            this.TintBlendRate = ?;
            this.skyPrimaryTint = ?;
            this.skyPrimaryExposure = 0x3f800000;
            this.skySecondaryExposure = 0x3f800000;
            this.UseRealTime = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
