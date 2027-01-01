// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1235
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class UnitThruster : MonoBehaviour
    {
        // ---- Fields ----
        public UnitThrusterClass UnitThrusterClass; // 0x18
        private ActiveUnit activeUnit; // 0x20
        private bool isActive; // 0x28
        private List<UnitThruster.ActiveUnitThruster> activeParticleSystems; // 0x30

        // ---- Methods ----

        // RVA: 0x1F65FCC Offset: 0x1F65FCC
        public bool get_IsActive()
        {
            return this.isActive;
        }

        // RVA: 0x1F65FD4 Offset: 0x1F65FD4
        public void set_IsActive(bool value)
        {
            if (this.isActive == (value & 1)) goto L_1F66008;
            this.isActive = (value & 1);
            Pixelfactor.IP.Engine.UnitThruster.RecycleParticles(this);
            if (this.isActive == 0) goto L_1F66008;
            Pixelfactor.IP.Engine.UnitThruster.CreateParticles(this); // tail call
            return;
            L_1F66008:
            return;
        }

        // RVA: 0x1F66884 Offset: 0x1F66884
        private void Awake()
        {
            if ((*(0x3B0AE89) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<ActiveUnit>()));
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F668E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<ActiveUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT("Missing ActiveUnit" /* string literal */);
            *(0x3B0AE89) = 1;
            x20 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<ActiveUnit>()));
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F668E8:
            t1 = UnityEngine.Component.get_gameObject(this);
            t2 = Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<object>(t1);
            this.activeUnit = t2;
            IL2CPP_WRITE_BARRIER((this + 0x20), t2);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64((this + 0x20));
                goto L_1F66924;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64((this + 0x20));
            L_1F66924:
            t3 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t3 & 1) == 0) goto L_1F66974;
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Missing ActiveUnit" /* string literal */);
                goto L_1F66958;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Missing ActiveUnit" /* string literal */);
            L_1F66958:
            UnityEngine.Debug.LogError(MEM64(x20), this); // tail call
            return;
            L_1F66974:
            return;
        }

        // RVA: 0x1F663A8 Offset: 0x1F663A8
        private void CreateParticles()
        {
            if ((*(0x3B0AE8A) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F66440;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitThrusterParticleSystem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitThrusterParticleSystem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitThrusterParticleSystem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitThruster.ActiveUnitThruster>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitThrusterParticleSystem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE8A) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F66440:
            local_f8 = 0;
            local_100 = 0;
            local_e8 = 0;
            local_f0 = 0;
            local_b0 = 0;
            local_b8 = 0;
            local_c0 = f0;
            local_c8 = f0;
            local_90 = f0;
            local_98 = f0;
            local_80 = f0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F6646C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F6646C:
            if (*(0x3B067FB) != 0) goto L_1F6648C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F6648C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F664A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F664A8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F664C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            L_1F664C4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F66770;
            if (this.UnitThrusterClass == 0) {
                x0 = t1;
                goto L_1F667BC;
            }
            if (MEM64(this.UnitThrusterClass + 0x18) == 0) {
                x0 = MEM64(this.UnitThrusterClass + 0x18);
                goto L_1F667BC;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.UnitThrusterClass + 0x18));
            local_f0 = local_40;
            local_100 = local_50;
            x0 = t2;
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitThrusterParticleSystem>.Dispose()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitThrusterParticleSystem>.MoveNext()));
            x26 = &slot(methodof(System.Collections.Generic.List<UnitThruster.ActiveUnitThruster>.Add()));
            x27 = 0x28;
            L_1F66528:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0xf0));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F66764;
            }
            if (x21 == 0) {
                x0 = t3;
                goto L_1F6679C;
            }
            if (MEM64(x21 + 0x18) == 0) {
                x0 = MEM64(x21 + 0x18);
                goto L_1F667A0;
            }
            t4 = UnityEngine.Component.get_gameObject(MEM64(x21 + 0x18));
            t5 = UnityEngine.Component.get_transform(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_1F667A4;
            }
            UnityEngine.Transform.get_position(t5);
            t6 = UnityEngine.Component.get_transform(this);
            if (t6 == 0) {
                x0 = t6;
                goto L_1F667A8;
            }
            t7 = UnityEngine.Transform.get_rotation(t6);
            if (x20 == 0) {
                x0 = t7;
                goto L_1F66798;
            }
            t8 = Pixelfactor.IP.Engine.EngineASX.PlayPooledParticleSystem(x20, t4, 0, x3);
            if (t8 == 0) {
                x0 = t8;
                goto L_1F667AC;
            }
            t9 = UnityEngine.Component.get_transform(t8);
            t10 = UnityEngine.Component.get_transform(this);
            if (t9 == 0) {
                x0 = t10;
                x1 = t10;
                goto L_1F667B0;
            }
            UnityEngine.Transform.SetParent(t9, t10, 1);
            t11 = UnityEngine.ParticleSystem.get_emission(t8);
            local_e8 = t11;
            t12 = UnityEngine.ParticleSystem.EmissionModule.get_rateOverTime((sp + 0xe8));
            local_c0 = local_40;
            local_c8 = local_48;
            t13 = UnityEngine.ParticleSystem.MinMaxCurve.get_constant((sp + 0xc0));
            t14 = UnityEngine.ParticleSystem.get_main(t8);
            local_b8 = t14;
            t15 = UnityEngine.ParticleSystem.MainModule.get_startColor((sp + 0xb8));
            local_80 = local_40;
            local_88 = local_48;
            local_a0 = local_60;
            local_b0 = local_70;
            t16 = UnityEngine.ParticleSystem.MinMaxGradient.get_color((sp + 0x80));
            local_30 = 0;
            local_10 = f0;
            local_18 = f0;
            Pixelfactor.IP.Engine.UnitThruster.ActiveUnitThruster.ctor((sp + 0x10), t8, x21, x3, x4);
            if (this.activeParticleSystems == 0) goto L_1F667B4;
            local_110 = f0;
            local_118 = f0;
            local_130 = 0;
            MEM32(this.activeParticleSystems + 0x1C) = (MEM32(this.activeParticleSystems + 0x1C) + 1);
            if (MEM64(this.activeParticleSystems + 0x10) == 0) goto L_1F667B8;
            if (MEM64(this.activeParticleSystems + 0x18) >= MEM32(MEM64(this.activeParticleSystems + 0x10) + 0x18)) {
                x10 = MEM64(x26);
                x22 = this.activeParticleSystems;
                goto L_1F66738;
            }
            MEM32(this.activeParticleSystems + 0x18) = (MEM64(this.activeParticleSystems + 0x18) + 1);
            MEM64((MEM64(this.activeParticleSystems + 0x10) + (MEM64(this.activeParticleSystems + 0x18) * x27)) + 0x40) = 0;
            MEM64((MEM64(this.activeParticleSystems + 0x10) + (MEM64(this.activeParticleSystems + 0x18) * x27)) + 0x20) = f0;
            MEM64((MEM64(this.activeParticleSystems + 0x10) + (MEM64(this.activeParticleSystems + 0x18) * x27)) + 0x28) = f0;
            IL2CPP_WRITE_BARRIER(((MEM64(this.activeParticleSystems + 0x10) + (MEM64(this.activeParticleSystems + 0x18) * x27)) + 0x20), 0);
            goto L_1F66528;
            L_1F66738:
            local_40 = f0;
            local_48 = f0;
            local_60 = 0;
            System.Collections.Generic.List<UnitThruster.ActiveUnitThruster>.AddWithResize(x22, (sp + 0x40));
            goto L_1F66528;
            L_1F66764:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0xf0));
            L_1F66770:
            return;
            L_1F66798:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F6679C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F667A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F667A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F667A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F667AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F667B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F667B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F667B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F667BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F6681C;
            L_1F6681C:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F66854;
            }
            t17 = __cxa_begin_catch(x0);
            t18 = __cxa_end_catch(t17);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0xf0));
            if (MEM64(t17) == 0) goto L_1F66770;
            il2cpp_helper_0xAF5570(MEM64(t17));
            x19 = x0;
            L_1F66854:
            x20 = 0;
            goto L_1F66860;
            L_1F66860:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0xf0));
            if (x20 != 0) goto L_1F66878;
            _Unwind_Resume(x19);
            L_1F66878:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F66A00 Offset: 0x1F66A00
        private void Update()
        {
            if ((*(0x3B0AE8B) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F66A78;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitThruster.ActiveUnitThruster>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitThruster.ActiveUnitThruster>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitThruster.ActiveUnitThruster>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitThruster.ActiveUnitThruster>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE8B) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F66A78:
            local_70 = 0;
            local_50 = f0;
            local_58 = f0;
            local_40 = f0;
            local_88 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F66AA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F66AA0:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F66BD4;
            if (this.activeUnit == 0) goto L_1F66BEC;
            if (MEM8(this.activeUnit + 0x28) == 0) goto L_1F66ACC;
            t1 = Pixelfactor.IP.Engine.UnitThruster.InDrawRange(this);
            x1 = (t1 & 1);
            goto L_1F66AD0;
            L_1F66ACC:
            x1 = 0;
            L_1F66AD0:
            Pixelfactor.IP.Engine.UnitThruster.set_IsActive(this, x1);
            if (this.isActive == 0) goto L_1F66BD4;
            if (this.activeUnit == 0) goto L_1F66BEC;
            if (MEM64(this.activeUnit + 0x70) == 0) goto L_1F66BEC;
            if (MEM64(MEM64(this.activeUnit + 0x70) + 0x88) == 0) goto L_1F66BEC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(this.activeUnit + 0x70) + 0x88) + 0x100);
                goto L_1F66B14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(MEM64(this.activeUnit + 0x70) + 0x88) + 0x100);
            L_1F66B14:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F66B3C;
            if (x20 == 0) {
                x0 = t2;
                goto L_1F66BEC;
            }
            x20 = (MEM8(x20 + 0x48) != 0 ? 1 : 0);
            goto L_1F66B40;
            L_1F66B3C:
            x20 = 0;
            L_1F66B40:
            if (this.activeParticleSystems == 0) {
                x0 = this.activeParticleSystems;
                goto L_1F66BEC;
            }
            t3 = System.Collections.Generic.List<UnitThruster.ActiveUnitThruster>.GetEnumerator(this.activeParticleSystems);
            local_40 = local_8;
            local_48 = local_18;
            local_60 = local_28;
            local_70 = local_38;
            x0 = t3;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitThruster.ActiveUnitThruster>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitThruster.ActiveUnitThruster>.MoveNext()));
            L_1F66B88:
            t4 = System.Collections.Generic.List.Enumerator<UnitThruster.ActiveUnitThruster>.MoveNext((sp + 0x40));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F66BC0;
            }
            if (f0 == 0) {
                x0 = f0;
                goto L_1F66BE8;
            }
            t5 = UnityEngine.ParticleSystem.get_emission(f0);
            local_88 = t5;
            UnityEngine.ParticleSystem.EmissionModule.set_enabled((sp + 0x88), x20);
            goto L_1F66B88;
            L_1F66BC0:
            System.Collections.Generic.List.Enumerator<UnitThruster.ActiveUnitThruster>.Dispose((sp + 0x40));
            L_1F66BCC:
            Pixelfactor.IP.Engine.UnitThruster.SetParticleEmissionRates(this);
            L_1F66BD4:
            return;
            L_1F66BE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F66BEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F66BFC;
            L_1F66BFC:
            if (x1 != 1) {
                x20 = x0;
                goto L_1F66C38;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<UnitThruster.ActiveUnitThruster>.Dispose((sp + 0x40));
            if (MEM64(t6) == 0) goto L_1F66BCC;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x20 = x0;
            L_1F66C38:
            x21 = 0;
            goto L_1F66C44;
            L_1F66C44:
            System.Collections.Generic.List.Enumerator<UnitThruster.ActiveUnitThruster>.Dispose((sp + 0x40));
            if (x21 != 0) goto L_1F66C64;
            _Unwind_Resume(x20);
            L_1F66C64:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F66CEC Offset: 0x1F66CEC
        private void SetParticleEmissionRates()
        {
            if ((*(0x3B0AE8C) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F66D64;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitThruster.ActiveUnitThruster>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitThruster.ActiveUnitThruster>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitThruster.ActiveUnitThruster>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitThruster.ActiveUnitThruster>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE8C) = 1;
            L_1F66D64:
            local_100 = 0;
            local_c0 = 0;
            local_c8 = 0;
            local_e0 = f0;
            local_e8 = f0;
            local_d0 = f0;
            if (this.activeUnit == 0) goto L_1F66F84;
            if (MEM64(this.activeUnit + 0x70) == 0) goto L_1F66F84;
            if (MEM64(MEM64(this.activeUnit + 0x70) + 0x88) == 0) {
                x21 = MEM64(MEM64(this.activeUnit + 0x70) + 0x88);
                goto L_1F66F84;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(this.activeUnit + 0x70) + 0x88) + 0x100);
                x21 = MEM64(MEM64(this.activeUnit + 0x70) + 0x88);
                goto L_1F66DAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(MEM64(this.activeUnit + 0x70) + 0x88) + 0x100);
            x21 = MEM64(MEM64(this.activeUnit + 0x70) + 0x88);
            L_1F66DAC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F66F3C;
            if (this.activeParticleSystems == 0) {
                x0 = this.activeParticleSystems;
                goto L_1F66F84;
            }
            t2 = System.Collections.Generic.List<UnitThruster.ActiveUnitThruster>.GetEnumerator(this.activeParticleSystems);
            local_d0 = MEM64((sp + 0x88));
            local_d8 = MEM64((sp + 0x88) + 0x8);
            local_f0 = MEM64((sp + 0x88) + 0x20);
            local_100 = local_b8;
            f12 = ?;
            x0 = t2;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitThruster.ActiveUnitThruster>.Dispose()));
            x22 = (sp + 0x88);
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitThruster.ActiveUnitThruster>.MoveNext()));
            L_1F66E0C:
            t3 = System.Collections.Generic.List.Enumerator<UnitThruster.ActiveUnitThruster>.MoveNext((sp + 0xd0));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F66F30;
            }
            if (MEM64(x21 + 0x100) == 0) {
                x0 = MEM64(x21 + 0x100);
                goto L_1F66F64;
            }
            t4 = Pixelfactor.IP.Engine.UnitComponents.UnitEngineComponent.get_EngineThrottle(MEM64(x21 + 0x100));
            if (this == 0) goto L_1F66F6C;
            t5 = UnityEngine.ParticleSystem.get_main(this);
            local_c8 = t5;
            t6 = UnityEngine.ParticleSystem.get_emission(this);
            local_c0 = t6;
            if (t4 <= 0) goto L_1F66F04;
            if (x24 == 0) {
                x0 = t6;
                goto L_1F66F74;
            }
            if (MEM64(x21 + 0x100) == 0) {
                x0 = MEM64(x21 + 0x100);
                goto L_1F66F7C;
            }
            t7 = Pixelfactor.IP.Engine.UnitComponents.UnitEngineComponent.get_EngineThrottle(MEM64(x21 + 0x100));
            t8 = UnityEngine.ParticleSystem.MinMaxCurve.op_Implicit(0);
            local_60 = MEM64(x22);
            local_68 = MEM64(x22 + 0x8);
            UnityEngine.ParticleSystem.EmissionModule.set_rateOverTime((sp + 0xc0), (sp + 0x60));
            t9 = UnityEngine.ParticleSystem.MinMaxGradient.op_Implicit(0);
            local_20 = MEM64(x22);
            local_28 = MEM64(x22 + 0x8);
            local_40 = MEM64(x22 + 0x20);
            local_50 = local_b8;
            UnityEngine.ParticleSystem.MainModule.set_startColor((sp + 0xc8), (sp + 0x20));
            goto L_1F66E0C;
            L_1F66F04:
            t10 = UnityEngine.ParticleSystem.MinMaxCurve.op_Implicit(0);
            local_0 = MEM64(x22);
            local_8 = MEM64(x22 + 0x8);
            UnityEngine.ParticleSystem.EmissionModule.set_rateOverTime((sp + 0xc0), sp);
            goto L_1F66E0C;
            L_1F66F30:
            System.Collections.Generic.List.Enumerator<UnitThruster.ActiveUnitThruster>.Dispose((sp + 0xd0));
            L_1F66F3C:
            return;
            L_1F66F64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F66F6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F66F74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F66F7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x21 = x20;
            L_1F66F84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F66FC4;
            L_1F66FC4:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F66FF8;
            }
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            System.Collections.Generic.List.Enumerator<UnitThruster.ActiveUnitThruster>.Dispose((sp + 0xd0));
            if (MEM64(t11) == 0) goto L_1F66F3C;
            il2cpp_helper_0xAF5570(MEM64(t11));
            x19 = x0;
            L_1F66FF8:
            x20 = 0;
            goto L_1F67004;
            L_1F67004:
            System.Collections.Generic.List.Enumerator<UnitThruster.ActiveUnitThruster>.Dispose((sp + 0xd0));
            if (x20 != 0) goto L_1F6701C;
            _Unwind_Resume(x19);
            L_1F6701C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F66C70 Offset: 0x1F66C70
        private bool InDrawRange()
        {
            if (this.activeUnit == 0) {
                x0 = this;
                goto L_1F66CE8;
            }
            if (MEM32(this.activeUnit + 0x64) <= 0) {
                x19 = this;
                goto L_1F66CD0;
            }
            if (MEM64(this.activeUnit + 0x30) == 0) {
                x0 = MEM64(this.activeUnit + 0x30);
                goto L_1F66CE8;
            }
            if (this.isActive == 0) {
                f8 = MEM32(this.activeUnit + 0x64);
                x0 = MEM64(this.activeUnit + 0x30);
                goto L_1F66CB8;
            }
            t1 = Pixelfactor.IP.Engine.ActiveUnitClass.get_ThrusterDrawFar(MEM64(this.activeUnit + 0x30));
            if (MEM32(this.activeUnit + 0x64) <= t1) goto L_1F66CD0;
            x0 = 0;
            goto L_1F66CDC;
            L_1F66CB8:
            t2 = Pixelfactor.IP.Engine.ActiveUnitClass.get_ThrusterDrawNear(x0);
            if (f8 >= 0) goto L_1F66CD0;
            x0 = 1;
            goto L_1F66CDC;
            L_1F66CD0:
            x0 = (this.isActive != 0 ? 1 : 0);
            L_1F66CDC:
            return x0;
            L_1F66CE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F67028 Offset: 0x1F67028
        private void OnDestroy()
        {
            Pixelfactor.IP.Engine.UnitThruster.set_IsActive(this, 0); // tail call
            return;
        }

        // RVA: 0x1F66010 Offset: 0x1F66010
        private void RecycleParticles()
        {
            if ((*(0x3B0AE8D) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F660A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitThruster.ActiveUnitThruster>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitThruster.ActiveUnitThruster>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitThruster.ActiveUnitThruster>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitThruster.ActiveUnitThruster>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitThruster.ActiveUnitThruster>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE8D) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F660A8:
            local_e0 = 0;
            local_c0 = f0;
            local_c8 = f0;
            local_b0 = f0;
            local_a0 = 0;
            local_a8 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F660CC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F660CC:
            if (*(0x3B067FB) != 0) goto L_1F660EC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F660EC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F66108;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F66108:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F66124;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            L_1F66124:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F662E0;
            if (x20 == 0) {
                x0 = t1;
                goto L_1F66310;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x570);
                goto L_1F66150;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(x20 + 0x570);
            L_1F66150:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1F662E0;
            if (this.activeParticleSystems == 0) {
                x0 = this.activeParticleSystems;
                goto L_1F66310;
            }
            t3 = System.Collections.Generic.List<UnitThruster.ActiveUnitThruster>.GetEnumerator(this.activeParticleSystems);
            local_b0 = local_68;
            local_c0 = local_78;
            local_c8 = MEM64((sp + 0x68) + 0x20);
            local_e0 = local_98;
            x0 = t3;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitThruster.ActiveUnitThruster>.Dispose()));
            x24 = (sp + 0x68);
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitThruster.ActiveUnitThruster>.MoveNext()));
            L_1F661B0:
            t4 = System.Collections.Generic.List.Enumerator<UnitThruster.ActiveUnitThruster>.MoveNext((sp + 0xb0));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F662A8;
            }
            if (x21 == 0) {
                x0 = t4;
                goto L_1F66308;
            }
            t5 = UnityEngine.ParticleSystem.get_main(x21);
            local_a8 = t5;
            t6 = UnityEngine.ParticleSystem.get_emission(x21);
            local_a0 = t6;
            t7 = UnityEngine.ParticleSystem.MinMaxCurve.op_Implicit(0);
            local_40 = local_68;
            local_48 = local_78;
            UnityEngine.ParticleSystem.EmissionModule.set_rateOverTime((sp + 0xa0), (sp + 0x40));
            t8 = UnityEngine.ParticleSystem.MinMaxGradient.op_Implicit(0);
            local_0 = local_68;
            local_10 = local_78;
            local_18 = MEM64(x24 + 0x20);
            local_30 = local_98;
            UnityEngine.ParticleSystem.MainModule.set_startColor((sp + 0xa8), sp);
            t9 = UnityEngine.Component.get_gameObject(x21);
            if (MEM64(x20 + 0x570) == 0) {
                x0 = t9;
                x1 = t9;
                goto L_1F6630C;
            }
            Pixelfactor.IP.Engine.EnginePooler.RecyclePoolObject(MEM64(x20 + 0x570), t9);
            UnityEngine.ParticleSystem.Clear(x21);
            UnityEngine.ParticleSystem.Stop(x21);
            goto L_1F661B0;
            L_1F662A8:
            System.Collections.Generic.List.Enumerator<UnitThruster.ActiveUnitThruster>.Dispose((sp + 0xb0));
            L_1F662B4:
            if (this.activeParticleSystems == 0) goto L_1F66310;
            MEM32(this.activeParticleSystems + 0x18) = 0;
            MEM32(this.activeParticleSystems + 0x1C) = (MEM32(this.activeParticleSystems + 0x1C) + 1);
            if (MEM32(this.activeParticleSystems + 0x18) < 1) goto L_1F662E0;
            System.Array.Clear(MEM64(this.activeParticleSystems + 0x10), 0, MEM32(this.activeParticleSystems + 0x18));
            L_1F662E0:
            return;
            L_1F66308:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F6630C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F66310:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F66340;
            L_1F66340:
            if (x1 != 1) {
                x20 = x0;
                goto L_1F66378;
            }
            t10 = __cxa_begin_catch(x0);
            t11 = __cxa_end_catch(t10);
            System.Collections.Generic.List.Enumerator<UnitThruster.ActiveUnitThruster>.Dispose((sp + 0xb0));
            if (MEM64(t10) == 0) goto L_1F662B4;
            il2cpp_helper_0xAF5570(MEM64(t10));
            x20 = x0;
            L_1F66378:
            x21 = 0;
            goto L_1F66384;
            L_1F66384:
            System.Collections.Generic.List.Enumerator<UnitThruster.ActiveUnitThruster>.Dispose((sp + 0xb0));
            if (x21 != 0) goto L_1F6639C;
            _Unwind_Resume(x20);
            L_1F6639C:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F67030 Offset: 0x1F67030
        public void .ctor()
        {
            if ((*(0x3B0AE8E) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<UnitThruster.ActiveUnitThruster>));
                goto L_1F67070;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitThruster.ActiveUnitThruster>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<UnitThruster.ActiveUnitThruster>));
            *(0x3B0AE8E) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<UnitThruster.ActiveUnitThruster>));
            L_1F67070:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F670B4;
            System.Collections.Generic.List<UnitThruster.ActiveUnitThruster>.ctor(x0);
            this.activeParticleSystems = x0;
            IL2CPP_WRITE_BARRIER((this + 0x30), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1F670B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
