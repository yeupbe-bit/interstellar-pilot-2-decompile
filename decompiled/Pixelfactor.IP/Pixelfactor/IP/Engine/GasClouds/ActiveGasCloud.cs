// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.GasClouds
// TypeDefIndex: 1785
// ============================================================================
namespace Pixelfactor.IP.Engine.GasClouds
{
    public class ActiveGasCloud : MonoBehaviour
    {
        // ---- Fields ----
        private ActiveUnitGasCloud activeUnitGasCloud; // 0x18
        public GasCloudData GasCloudData; // 0x20
        private Nullable<float> destroyTime; // 0x28
        private List<ParticleSystem> spaceFogParticleSystems; // 0x30

        // ---- Methods ----

        // RVA: 0x207B94C Offset: 0x207B94C
        public ActiveUnitGasCloud get_ActiveUnitGasCloud()
        {
            return this.activeUnitGasCloud;
        }

        // RVA: 0x207B954 Offset: 0x207B954
        public void set_ActiveUnitGasCloud(ActiveUnitGasCloud value)
        {
            this.activeUnitGasCloud = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x207B95C Offset: 0x207B95C
        private void Awake()
        {
            if ((*(0x3B0B75E) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(System.Linq.Enumerable.ToList<ParticleSystem>()));
                x22 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<ParticleSystem>()));
                goto L_207B9A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<ParticleSystem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ParticleSystem>()));
            *(0x3B0B75E) = 1;
            x20 = &slot(methodof(System.Linq.Enumerable.ToList<ParticleSystem>()));
            x22 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<ParticleSystem>()));
            L_207B9A8:
            t1 = UnityEngine.Component.GetComponentsInChildren<object>(this);
            t2 = System.Linq.Enumerable.ToList<object>(t1);
            this.spaceFogParticleSystems = t2;
            IL2CPP_WRITE_BARRIER((this + 0x30), t2); // tail call
            return;
        }

        // RVA: 0x207B9D8 Offset: 0x207B9D8
        private void Update()
        {
            if ((*(0x3B0B75F) & 1) != 0) {
                x19 = this;
                goto L_207BA1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B75F) = 1;
            L_207BA1C:
            if (this.destroyTime == 0) goto L_207BA84;
            t1 = UnityEngine.Time.get_time();
            if (t1 <= MEM32(this + 0x2C)) goto L_207BA84;
            if ((this.destroyTime & 0xff) == 0) goto L_207BA84;
            t2 = UnityEngine.Component.get_gameObject(this);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t2;
                goto L_207BA70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t2;
            L_207BA70:
            UnityEngine.Object.Destroy(x19); // tail call
            return;
            L_207BA84:
            return;
        }

        // RVA: 0x207BA90 Offset: 0x207BA90
        public void PhaseIn()
        {
            if ((*(0x3B0B760) & 1) != 0) {
                x20 = this;
                goto L_207BAD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Color>..ctor()));
            *(0x3B0B760) = 1;
            L_207BAD0:
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_207BD90;
            }
            UnityEngine.GameObject.SetActive(t1, 1);
            Pixelfactor.IP.Engine.GasClouds.ActiveGasCloud.PlayParticleSystems(this, 0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_207BB10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_207BB10:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_207BB30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_207BB30:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_207BB44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_207BB44:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_207BD90;
            if (this.GasCloudData == 0) goto L_207BD90;
            local_18 = 0;
            local_20 = 0;
            local_28 = 0;
            System.Nullable<Color>.ctor((sp + 0x18), methodof(System.Nullable<Color>..ctor()));
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x690) == 0) goto L_207BD90;
            local_0 = 0;
            local_10 = 0;
            Pixelfactor.IP.Engine.GasClouds.GasCloudController.set_SkyOverlayColor(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x690), sp);
            if (MEM8(x22 + 0x7FB) != 0) goto L_207BBBC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_207BBBC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_207BBD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_207BBD0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_207BD90;
            if (this.GasCloudData == 0) goto L_207BD90;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x690) == 0) goto L_207BD90;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x690) + 0x80) = MEM32(this.GasCloudData + 0x48);
            if (MEM8(x22 + 0x7FB) != 0) goto L_207BC10;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x22 + 0x7FB) = 1;
            x0 = MEM64(x19);
            L_207BC10:
            if (MEM32(x0 + 0xE0) != 0) goto L_207BC20;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_207BC20:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_207BD90;
            if (this.GasCloudData == 0) goto L_207BD90;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x690) == 0) goto L_207BD90;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x690) + 0x8C) = MEM32(this.GasCloudData + 0x50);
            if (MEM8(x22 + 0x7FB) != 0) goto L_207BC60;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x22 + 0x7FB) = 1;
            x0 = MEM64(x19);
            L_207BC60:
            if (MEM32(x0 + 0xE0) != 0) goto L_207BC70;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_207BC70:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_207BD90;
            if (this.GasCloudData == 0) goto L_207BD90;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x690) == 0) goto L_207BD90;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x690) + 0x8C) = MEM32(this.GasCloudData + 0x54);
            if (MEM8(x22 + 0x7FB) != 0) goto L_207BCB0;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x22 + 0x7FB) = 1;
            x0 = MEM64(x19);
            L_207BCB0:
            if (MEM32(x0 + 0xE0) != 0) goto L_207BCC0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_207BCC0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_207BD90;
            if (this.GasCloudData == 0) goto L_207BD90;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x690) == 0) goto L_207BD90;
            MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x690) + 0x90) = MEM64(this.GasCloudData + 0x58);
            if (MEM8(x22 + 0x7FB) != 0) goto L_207BD00;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x22 + 0x7FB) = 1;
            x0 = MEM64(x19);
            L_207BD00:
            if (MEM32(x0 + 0xE0) != 0) goto L_207BD10;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_207BD10:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_207BD90;
            if (this.GasCloudData == 0) goto L_207BD90;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x690) == 0) goto L_207BD90;
            MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x690) + 0x84) = MEM8(this.GasCloudData + 0x4C);
            if (MEM8(x22 + 0x7FB) != 0) goto L_207BD50;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x22 + 0x7FB) = 1;
            x0 = MEM64(x19);
            L_207BD50:
            if (MEM32(x0 + 0xE0) != 0) goto L_207BD60;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_207BD60:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_207BD90;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x690) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x690);
                goto L_207BD90;
            }
            MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x690) + 0x48) = 0;
            Pixelfactor.IP.Engine.GasClouds.GasCloudController.ApplyBlend(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x690));
            return;
            L_207BD90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x207C0A0 Offset: 0x207C0A0
        public void PhaseInCompletely()
        {
            if ((*(0x3B0B761) & 1) != 0) {
                x20 = this;
                goto L_207C0E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Color>..ctor()));
            *(0x3B0B761) = 1;
            L_207C0E0:
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_207C3A4;
            }
            UnityEngine.GameObject.SetActive(t1, 1);
            Pixelfactor.IP.Engine.GasClouds.ActiveGasCloud.PlayParticleSystems(this, 1);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_207C120;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_207C120:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_207C140;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_207C140:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_207C154;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_207C154:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_207C3A4;
            if (this.GasCloudData == 0) goto L_207C3A4;
            local_18 = 0;
            local_20 = 0;
            local_28 = 0;
            System.Nullable<Color>.ctor((sp + 0x18), methodof(System.Nullable<Color>..ctor()));
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x690) == 0) goto L_207C3A4;
            local_0 = 0;
            local_10 = 0;
            Pixelfactor.IP.Engine.GasClouds.GasCloudController.set_SkyOverlayColor(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x690), sp);
            if (MEM8(x22 + 0x7FB) != 0) goto L_207C1CC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_207C1CC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_207C1E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_207C1E0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_207C3A4;
            if (this.GasCloudData == 0) goto L_207C3A4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x690) == 0) goto L_207C3A4;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x690) + 0x80) = MEM32(this.GasCloudData + 0x48);
            if (MEM8(x22 + 0x7FB) != 0) goto L_207C220;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x22 + 0x7FB) = 1;
            x0 = MEM64(x19);
            L_207C220:
            if (MEM32(x0 + 0xE0) != 0) goto L_207C230;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_207C230:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_207C3A4;
            if (this.GasCloudData == 0) goto L_207C3A4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x690) == 0) goto L_207C3A4;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x690) + 0x8C) = MEM32(this.GasCloudData + 0x50);
            if (MEM8(x22 + 0x7FB) != 0) goto L_207C270;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x22 + 0x7FB) = 1;
            x0 = MEM64(x19);
            L_207C270:
            if (MEM32(x0 + 0xE0) != 0) goto L_207C280;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_207C280:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_207C3A4;
            if (this.GasCloudData == 0) goto L_207C3A4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x690) == 0) goto L_207C3A4;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x690) + 0x8C) = MEM32(this.GasCloudData + 0x54);
            if (MEM8(x22 + 0x7FB) != 0) goto L_207C2C0;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x22 + 0x7FB) = 1;
            x0 = MEM64(x19);
            L_207C2C0:
            if (MEM32(x0 + 0xE0) != 0) goto L_207C2D0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_207C2D0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_207C3A4;
            if (this.GasCloudData == 0) goto L_207C3A4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x690) == 0) goto L_207C3A4;
            MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x690) + 0x90) = MEM64(this.GasCloudData + 0x58);
            if (MEM8(x22 + 0x7FB) != 0) goto L_207C310;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x22 + 0x7FB) = 1;
            x0 = MEM64(x19);
            L_207C310:
            if (MEM32(x0 + 0xE0) != 0) goto L_207C320;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_207C320:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_207C3A4;
            if (this.GasCloudData == 0) goto L_207C3A4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x690) == 0) goto L_207C3A4;
            MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x690) + 0x84) = MEM8(this.GasCloudData + 0x4C);
            if (MEM8(x22 + 0x7FB) != 0) goto L_207C360;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x22 + 0x7FB) = 1;
            x0 = MEM64(x19);
            L_207C360:
            if (MEM32(x0 + 0xE0) != 0) goto L_207C370;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_207C370:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_207C3A4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x690) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x690);
                goto L_207C3A4;
            }
            MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x690) + 0x48) = ?;
            Pixelfactor.IP.Engine.GasClouds.GasCloudController.ApplyBlend(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x690));
            return;
            L_207C3A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x207C3A8 Offset: 0x207C3A8
        public void StartPhaseOut()
        {
            if ((*(0x3B0B762) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(System.Nullable<float>..ctor()));
                goto L_207C3E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            *(0x3B0B762) = 1;
            x20 = &slot(methodof(System.Nullable<float>..ctor()));
            L_207C3E0:
            Pixelfactor.IP.Engine.GasClouds.ActiveGasCloud.StopParticleSystems(this);
            t1 = UnityEngine.Time.get_time();
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), MEM64(x20));
            this.destroyTime = 0;
            return;
        }

        // RVA: 0x207C420 Offset: 0x207C420
        public void StopParticleSystems()
        {
            if ((*(0x3B0B763) & 1) != 0) {
                x19 = this;
                goto L_207C474;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ParticleSystem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ParticleSystem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ParticleSystem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ParticleSystem>.GetEnumerator()));
            *(0x3B0B763) = 1;
            L_207C474:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.spaceFogParticleSystems == 0) {
                x0 = this.spaceFogParticleSystems;
                goto L_207C4EC;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.spaceFogParticleSystems);
            x0 = t1;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<ParticleSystem>.Dispose()));
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<ParticleSystem>.MoveNext()));
            L_207C4A8:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_207C4CC;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_207C4E8;
            }
            UnityEngine.ParticleSystem.Stop(0);
            goto L_207C4A8;
            L_207C4CC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_207C4D8:
            return;
            L_207C4E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_207C4EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_207C4F8;
            L_207C4F8:
            if (x1 != 1) {
                x19 = x0;
                goto L_207C534;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_207C4D8;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x19 = x0;
            L_207C534:
            x20 = 0;
            goto L_207C540;
            L_207C540:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_207C560;
            _Unwind_Resume(x19);
            L_207C560:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x207BD94 Offset: 0x207BD94
        public void PlayParticleSystems(bool prewarm)
        {
            if ((*(0x3B0B764) & 1) != 0) {
                x1 = prewarm;
                x19 = prewarm;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_207BE08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ParticleSystem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ParticleSystem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ParticleSystem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ParticleSystem>.GetEnumerator()));
            *(0x3B0B764) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_207BE08:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_207BE20;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_207BE20:
            if (*(0x3B07B16) != 0) goto L_207BE40;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_207BE40:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_207BE54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_207BE54:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_207BF5C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0);
                goto L_207BF5C;
            }
            t1 = UnityEngine.Component.get_transform(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0));
            if (t1 == 0) {
                x0 = t1;
                goto L_207BF5C;
            }
            UnityEngine.Transform.get_position(t1);
            Pixelfactor.IP.Engine.GasClouds.ActiveGasCloud.PositionParticleSystems(this, x1);
            if (this.spaceFogParticleSystems == 0) {
                x0 = this.spaceFogParticleSystems;
                goto L_207BF5C;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(this.spaceFogParticleSystems);
            local_20 = local_8;
            local_30 = local_18;
            f8 = ?;
            x0 = t2;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ParticleSystem>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ParticleSystem>.MoveNext()));
            L_207BEC4:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_207BF30;
            }
            if (this == 0) {
                x0 = t3;
                goto L_207BF54;
            }
            t4 = UnityEngine.Component.get_gameObject(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_207BF58;
            }
            UnityEngine.GameObject.SetActive(t4, 1);
            if ((prewarm & 1) == 0) goto L_207BF20;
            UnityEngine.ParticleSystem.Clear(this);
            UnityEngine.ParticleSystem.Simulate(this, 1, 0, 0);
            L_207BF20:
            UnityEngine.ParticleSystem.Play(this);
            goto L_207BEC4;
            L_207BF30:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_207BF3C:
            return;
            L_207BF54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_207BF58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_207BF5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_207BF78;
            L_207BF78:
            if (x1 != 1) {
                x19 = x0;
                goto L_207BFAC;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) == 0) goto L_207BF3C;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_207BFAC:
            x20 = 0;
            goto L_207BFB8;
            L_207BFB8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_207BFD0;
            _Unwind_Resume(x19);
            L_207BFD0:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x207C56C Offset: 0x207C56C
        internal void PositionParticleSystems(Vector3 position)
        {
            if ((*(0x3B0B765) & 1) != 0) {
                x1 = position;
                x19 = this;
                goto L_207C5D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ParticleSystem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ParticleSystem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ParticleSystem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ParticleSystem>.GetEnumerator()));
            *(0x3B0B765) = 1;
            L_207C5D4:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.spaceFogParticleSystems == 0) {
                x0 = this.spaceFogParticleSystems;
                goto L_207C6F8;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.spaceFogParticleSystems);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ParticleSystem>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ParticleSystem>.MoveNext()));
            x23 = 0x3b07000;
            x24 = 1;
            L_207C628:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_207C6C0;
            }
            if (local_18 == 0) {
                x0 = local_18;
                goto L_207C6E8;
            }
            t3 = UnityEngine.Component.get_transform(local_18);
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x20 = t3;
                goto L_207C65C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x20 = t3;
            L_207C65C:
            if (MEM8(x23 + 0xB16) != 0) goto L_207C670;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x23 + 0xB16) = x24;
            L_207C670:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_207C684;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_207C684:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_207C6EC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0);
                goto L_207C6F0;
            }
            t4 = UnityEngine.Component.get_transform(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0));
            if (t4 == 0) {
                x0 = t4;
                goto L_207C6F4;
            }
            t5 = UnityEngine.Transform.get_position(t4);
            if (x20 == 0) {
                x0 = t5;
                goto L_207C6E4;
            }
            UnityEngine.Transform.set_position(x20, 0);
            goto L_207C628;
            L_207C6C0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_207C6CC:
            return;
            L_207C6E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_207C6E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_207C6EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_207C6F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_207C6F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_207C6F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_207C724;
            L_207C724:
            if (x1 != 1) {
                x19 = x0;
                goto L_207C758;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) == 0) goto L_207C6CC;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x19 = x0;
            L_207C758:
            x20 = 0;
            goto L_207C764;
            L_207C764:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_207C77C;
            _Unwind_Resume(x19);
            L_207C77C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x207C788 Offset: 0x207C788
        public void .ctor()
        {
            if ((*(0x3B0B766) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<ParticleSystem>));
                goto L_207C7C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ParticleSystem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ParticleSystem>));
            *(0x3B0B766) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<ParticleSystem>));
            L_207C7C8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_207C80C;
            System.Collections.Generic.List<object>.ctor(x0);
            this.spaceFogParticleSystems = x0;
            IL2CPP_WRITE_BARRIER((this + 0x30), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_207C80C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
