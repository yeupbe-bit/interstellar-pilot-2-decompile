// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1159
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class Asteroid : MonoBehaviour
    {
        // ---- Fields ----
        public int RemainingYield; // 0x18
        public AsteroidClass AsteroidClass; // 0x20
        private Unit unit; // 0x28

        // ---- Methods ----

        // RVA: 0x1F352F0 Offset: 0x1F352F0
        public Unit get_Unit()
        {
            return this.unit;
        }

        // RVA: 0x1F352F8 Offset: 0x1F352F8
        public bool RegisterDamage(float damage)
        {
            if ((*(0x3B0AC86) & 1) != 0) {
                f8 = f0;
                x1 = damage;
                x19 = this;
                goto L_1F3533C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0AC86) = 1;
            f8 = f0;
            L_1F3533C:
            if (f8 <= 0) goto L_1F3549C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F3535C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F3535C:
            if (*(0x3B07B16) != 0) goto L_1F3537C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F3537C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F35390;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F35390:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F354BC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F354BC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f8 = ((f8 / MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x244)) >= 0 ? min((f8 / MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x244)), ?) : 0);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F353D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f8 = ((f8 / MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x244)) >= 0 ? min((f8 / MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x244)), ?) : 0);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F353D8:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_1F353F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_1F353F8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F3540C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F3540C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F354BC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x440) == 0) goto L_1F354BC;
            if (MEM8(x21 + 0x7FB) != 0) {
                f9 = MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x440) + 0x34);
                goto L_1F35440;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x21 + 0x7FB) = 1;
            f9 = MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x440) + 0x34);
            x0 = MEM64(x20);
            L_1F35440:
            if (MEM32(x0 + 0xE0) != 0) goto L_1F35450;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_1F35450:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F354BC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x440) == 0) goto L_1F354BC;
            UnityEngine.Random.get_value();
            if (this.AsteroidClass == 0) goto L_1F354BC;
            t1 = powf(f0, (f9 + (max(f8, 0) * (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x440) + 0x38) - f9))));
            if (t1 < 0) goto L_1F354A4;
            L_1F3549C:
            x0 = 0;
            goto L_1F354A8;
            L_1F354A4:
            x0 = 1;
            L_1F354A8:
            return x0;
            L_1F354BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F354C0 Offset: 0x1F354C0
        internal int EstimateYieldValue()
        {
            if ((*(0x3B0AC87) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = 0x3b0a000;
                goto L_1F35528;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<AsteroidYieldItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<AsteroidYieldItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<AsteroidYieldItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AsteroidYieldItem>.GetEnumerator()));
            *(0x3B0AC87) = 1;
            x20 = 0x3b0a000;
            L_1F35528:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.AsteroidClass == 0) goto L_1F356B0;
            if (MEM64(this.AsteroidClass + 0x48) == 0) {
                x0 = MEM64(this.AsteroidClass + 0x48);
                goto L_1F356B0;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.AsteroidClass + 0x48));
            local_20 = local_8;
            local_30 = local_18;
            f8 = 0;
            x0 = t1;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<AsteroidYieldItem>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<AsteroidYieldItem>.MoveNext()));
            x24 = &slot(methodof(System.Collections.Generic.List<AsteroidYieldItem>.GetEnumerator()));
            L_1F35578:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F3559C;
            }
            if (local_18 == 0) {
                x0 = t2;
                goto L_1F356A4;
            }
            f8 = (f8 + MEM32(local_18 + 0x18));
            x0 = t2;
            goto L_1F35578;
            L_1F3559C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F355A8:
            if (this.AsteroidClass == 0) goto L_1F356B0;
            if (MEM64(this.AsteroidClass + 0x48) == 0) {
                x0 = MEM64(this.AsteroidClass + 0x48);
                goto L_1F356B0;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.AsteroidClass + 0x48));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t3;
            x20 = 0;
            x21 = &slot(typeof(System.Math));
            x24 = 0x3b07000;
            x25 = 1;
            x26 = 0x7f800000;
            x27 = -0x80000000;
            L_1F355F0:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F35670;
            }
            if (local_18 == 0) {
                x0 = t4;
                goto L_1F356A8;
            }
            if (MEM64(local_18 + 0x10) == 0) {
                x0 = t4;
                goto L_1F356AC;
            }
            if (MEM8(x24 + 0x29D) != 0) {
                f10 = MEM32(MEM64(local_18 + 0x10) + 0x28);
                f11 = this.RemainingYield;
                f9 = MEM32(local_18 + 0x18);
                goto L_1F35630;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x24 + 0x29D) = x25;
            f10 = MEM32(MEM64(local_18 + 0x10) + 0x28);
            f11 = this.RemainingYield;
            f9 = MEM32(local_18 + 0x18);
            L_1F35630:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F35640;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F35640:
            x20 = ((((int)((((f9 / f8) * (float)(f10)) * (float)(f11)))) == x26 ? x27 : x8) + x20);
            goto L_1F355F0;
            L_1F35670:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F3567C:
            return x20;
            L_1F356A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F356A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F356AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F356B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F356C4;
            L_1F356C4:
            if (x1 != 1) {
                x21 = x0;
                goto L_1F356F8;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) == 0) goto L_1F3567C;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x21 = x0;
            L_1F356F8:
            x19 = 0;
            goto L_1F35704;
            L_1F35704:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x19 == 0) goto L_1F3576C;
            il2cpp_helper_0xAF5570(x19);
            if (x1 != 1) {
                x21 = x0;
                goto L_1F35750;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t7) == 0) {
                x20 = MEM64(t7);
                goto L_1F355A8;
            }
            il2cpp_helper_0xAF5570(MEM64(t7));
            x21 = x0;
            L_1F35750:
            x20 = 0;
            goto L_1F3575C;
            L_1F3575C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1F35774;
            L_1F3576C:
            _Unwind_Resume(x21);
            L_1F35774:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F35780 Offset: 0x1F35780
        public void RegisterDamageWithYield(float damage, ref Vector3 absolutePointOfImpact, Unit damageSource)
        {
            if ((*(0x3B0AC88) & 1) != 0) {
                f8 = f0;
                x1 = damage;
                x19 = this;
                x2 = absolutePointOfImpact;
                x20 = absolutePointOfImpact;
                x21 = damage;
                x3 = damageSource;
                goto L_1F357C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>..ctor()));
            *(0x3B0AC88) = 1;
            f8 = f0;
            L_1F357C8:
            t1 = Pixelfactor.IP.Engine.Asteroid.RegisterDamage(this, x1);
            if ((t1 & 1) == 0) goto L_1F35850;
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F3586C;
            }
            t2 = UnityEngine.Component.get_transform(this.unit);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F3586C;
            }
            UnityEngine.Transform.get_position(t2);
            local_0 = 0;
            local_8 = 0;
            System.Nullable<Vector3>.ctor(sp, methodof(System.Nullable<Vector3>..ctor()));
            t3 = Pixelfactor.IP.Engine.Asteroid.YieldCargo(this, 0, 0, absolutePointOfImpact, 1, 1, 1);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F3586C;
            }
            Pixelfactor.IP.Engine.Asteroid.DecreaseYieldAndDestroyIfDepleted(this, MEM32(t3 + 0x38));
            L_1F35850:
            return;
            L_1F3586C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F35F4C Offset: 0x1F35F4C
        public void DecreaseYieldAndDestroyIfDepleted(int quantityMined)
        {
            if ((*(0x3B0AC89) & 1) != 0) {
                x0 = this;
                x1 = quantityMined;
                x19 = this;
                x20 = quantityMined;
                goto L_1F35F7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0AC89) = 1;
            L_1F35F7C:
            this.RemainingYield = (this.RemainingYield - quantityMined);
            if ((this.RemainingYield - quantityMined) > 0) goto L_1F3601C;
            if (this.unit == 0) goto L_1F36028;
            if (MEM64(this.unit + 0x90) == 0) {
                x0 = MEM64(this.unit + 0x90);
                goto L_1F36028;
            }
            Pixelfactor.IP.Engine.DestructableUnit.KillUnitAndChildren(MEM64(this.unit + 0x90), 0, 0, 0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F35FC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F35FC8:
            if (*(0x3B067FB) != 0) goto L_1F35FE8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F35FE8:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F35FFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F35FFC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F36028;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_1F36028;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0xB8) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0xB8) + 1);
            L_1F3601C:
            return;
            L_1F36028:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F360F4 Offset: 0x1F360F4
        public CargoClass GetRandomCargoYieldType()
        {
            if ((*(0x3B0AC8A) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F3612C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandomWeighted<AsteroidYieldItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AsteroidYieldItem>.get_Count()));
            *(0x3B0AC8A) = 1;
            L_1F3612C:
            if (this.AsteroidClass == 0) goto L_1F36178;
            if (MEM64(this.AsteroidClass + 0x48) == 0) {
                x0 = MEM64(this.AsteroidClass + 0x48);
                goto L_1F36178;
            }
            if (MEM32(MEM64(this.AsteroidClass + 0x48) + 0x18) < 1) goto L_1F36168;
            t1 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandomWeighted<object>(MEM64(this.AsteroidClass + 0x48), -1);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F36178;
            }
            x0 = MEM64(t1 + 0x10);
            goto L_1F3616C;
            L_1F36168:
            x0 = 0;
            L_1F3616C:
            return x0;
            L_1F36178:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3617C Offset: 0x1F3617C
        public int GetRandomYieldQuantity()
        {
            if ((*(0x3B0AC8B) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F361AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0AC8B) = 1;
            L_1F361AC:
            if (this.AsteroidClass == 0) goto L_1F3629C;
            t1 = UnityEngine.Random.Range(MEM32(this.AsteroidClass + 0x30), (MEM32(this.AsteroidClass + 0x2C) + 1));
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = t1;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F361E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = t1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F361E4:
            if (*(0x3B067FB) != 0) goto L_1F36204;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F36204:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F36218;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F36218:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F3629C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x440) == 0) goto L_1F3629C;
            if (*(0x3B0729D) != 0) {
                f8 = MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x440) + 0x74);
                f9 = (float)(x19);
                goto L_1F36254;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0729D) = 1;
            f8 = MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x440) + 0x74);
            f9 = (float)(x19);
            L_1F36254:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f8 = (f8 * f9);
                goto L_1F36270;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f8 = (f8 * f9);
            L_1F36270:
            return (((int)(f8)) == 0x7f800000 ? -0x80000000 : x9);
            L_1F3629C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F362A0 Offset: 0x1F362A0
        public void Init(Unit unit)
        {
            this.unit = unit;
            IL2CPP_WRITE_BARRIER((this + 0x28), unit);
            if (((MEM32((this + 0x28) - 0x10) >> 31) & 1) == 0) goto L_1F362DC;
            if (this.AsteroidClass == 0) goto L_1F362E8;
            t1 = UnityEngine.Random.Range(MEM32(this.AsteroidClass + 0x34), MEM32(this.AsteroidClass + 0x38));
            this.RemainingYield = t1;
            L_1F362DC:
            return;
            L_1F362E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F35870 Offset: 0x1F35870
        public Cargo YieldCargo(Nullable<Vector3> relativePointOfImpact, Unit damageSource, bool applyForces, bool applyEffects, bool setExpiryTime, float spawnForceMultiplier = 1)
        {
            local_10 = relativePointOfImpact;
            local_18 = damageSource;
            if ((*(0x3B0AC8C) & 1) != 0) {
                f8 = f0;
                x0 = this;
                x1 = relativePointOfImpact;
                x19 = this;
                x2 = damageSource;
                x20 = applyForces;
                x21 = setExpiryTime;
                x22 = relativePointOfImpact;
                x24 = applyEffects;
                x25 = spawnForceMultiplier;
                x3 = applyForces;
                x4 = applyEffects;
                x5 = setExpiryTime;
                x6 = spawnForceMultiplier;
                goto L_1F35968;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<Transform>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Transform>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<Cargo>()));
            IL2CPP_RUNTIME_CLASS_INIT("Cannot yield cargo of type: {0} because it has not set a NonContainer prefab" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Cannot yield asteroid cargo because no sector" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Cannot yield cargo as unable to find random yield type" /* string literal */);
            *(0x3B0AC8C) = 1;
            f8 = f0;
            L_1F35968:
            local_8 = 0;
            local_0 = 0;
            if (this.unit == 0) goto L_1F35F48;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x23 = MEM64(this.unit + 0x20);
                x27 = &slot(typeof(UnityEngine.Object));
                goto L_1F35994;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x23 = MEM64(this.unit + 0x20);
            x27 = &slot(typeof(UnityEngine.Object));
            L_1F35994:
            t1 = UnityEngine.Object.op_Equality(x23, 0);
            if ((t1 & 1) == 0) {
                x28 = &slot(typeof(UnityEngine.Debug));
                goto L_1F359D0;
            }
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Cannot yield asteroid cargo because no sector" /* string literal */);
                goto L_1F359C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Cannot yield asteroid cargo because no sector" /* string literal */);
            L_1F359C8:
            x0 = MEM64(x20);
            goto L_1F35AE0;
            L_1F359D0:
            t2 = Pixelfactor.IP.Engine.Asteroid.GetRandomCargoYieldType(this);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x26 = t2;
                goto L_1F359F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x26 = t2;
            L_1F359F0:
            t3 = UnityEngine.Object.op_Inequality(x26, 0);
            if ((t3 & 1) == 0) goto L_1F35AA0;
            if (x26 == 0) {
                x0 = t3;
                goto L_1F35F48;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x23 = MEM64(x26 + 0x50);
                goto L_1F35A1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x23 = MEM64(x26 + 0x50);
            L_1F35A1C:
            t4 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t4 & 1) == 0) goto L_1F35AAC;
            if ((relativePointOfImpact & 0xff) != 0) {
                x0 = t4;
                goto L_1F35B64;
            }
            if (this.AsteroidClass == 0) {
                x0 = t4;
                goto L_1F35F48;
            }
            if (MEM64(this.AsteroidClass + 0x18) == 0) goto L_1F35B20;
            if (MEM32(MEM64(this.AsteroidClass + 0x18) + 0x18) < 1) goto L_1F35B20;
            t5 = UnityEngine.Component.get_transform(this);
            if (this.AsteroidClass == 0) {
                x0 = t5;
                goto L_1F35F48;
            }
            t6 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(MEM64(this.AsteroidClass + 0x18));
            if (t6 == 0) {
                x0 = t6;
                goto L_1F35F48;
            }
            t7 = UnityEngine.Transform.get_position(t6);
            if (t5 == 0) {
                x0 = t7;
                goto L_1F35F48;
            }
            t8 = UnityEngine.Transform.InverseTransformPoint(t5, 0);
            x0 = t8;
            goto L_1F35B50;
            L_1F35AA0:
            x8 = &slot("Cannot yield cargo as unable to find random yield type" /* string literal */);
            goto L_1F35AB4;
            L_1F35AAC:
            x8 = &slot("Cannot yield cargo of type: {0} because it has not set a NonContainer prefab" /* string literal */);
            L_1F35AB4:
            t9 = System.String.Format(MEM64(x8), x26);
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x20 = t9;
                goto L_1F35ADC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x20 = t9;
            L_1F35ADC:
            x0 = x20;
            L_1F35AE0:
            UnityEngine.Debug.LogWarning(x0, this);
            x22 = 0;
            L_1F35AF0:
            return x22;
            L_1F35B20:
            t10 = Pixelfactor.IP.Geometry.RandomXZUnitVector();
            if (this.unit == 0) {
                x0 = t10;
                goto L_1F35F48;
            }
            if (MEM64(this.unit + 0xE0) == 0) {
                x0 = t10;
                goto L_1F35F48;
            }
            if (MEM64(MEM64(this.unit + 0xE0) + 0x40) == 0) {
                x0 = t10;
                goto L_1F35F48;
            }
            x0 = t10;
            L_1F35B50:
            System.Nullable<Vector3>.ctor((sp + 0x10), methodof(System.Nullable<Vector3>..ctor()));
            L_1F35B64:
            if (this.unit == 0) goto L_1F35F48;
            if (MEM64(this.unit + 0x20) == 0) {
                x0 = MEM64(this.unit + 0x20);
                goto L_1F35F48;
            }
            t11 = UnityEngine.Component.get_transform(MEM64(this.unit + 0x20));
            t12 = Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<object>(x23, t11);
            if (t12 == 0) {
                x0 = t12;
                goto L_1F35F48;
            }
            t13 = UnityEngine.Component.GetComponent<object>(t12);
            if (t13 == 0) {
                x0 = t13;
                goto L_1F35F48;
            }
            Pixelfactor.IP.Engine.Unit.Init(t13, 0);
            MEM64(t12 + 0x18) = x26;
            IL2CPP_WRITE_BARRIER((t12 + 0x18), x26);
            MEM8(t12 + 0x28) = (spawnForceMultiplier & 1);
            Pixelfactor.IP.Engine.Cargo.SetSpawnTime(t12);
            Pixelfactor.IP.Engine.Cargo.SetHealthBasedOnVolume(t12);
            if (this.unit == 0) goto L_1F35F48;
            Pixelfactor.IP.Engine.SectorObject.SetSector(t13, MEM64(this.unit + 0x20), 0);
            if (MEM8(t13 + 0x18) == 0) {
                x22 = t12;
                x23 = t13;
                x25 = &slot(methodof(System.Nullable<Vector3>.get_Value()));
                goto L_1F35CB4;
            }
            if ((applyEffects & 1) == 0) {
                x22 = t12;
                x23 = t13;
                x25 = &slot(methodof(System.Nullable<Vector3>.get_Value()));
                goto L_1F35CB4;
            }
            t14 = UnityEngine.Component.get_transform(t13);
            t15 = UnityEngine.Component.get_transform(this);
            if (t15 == 0) {
                x0 = t15;
                goto L_1F35F48;
            }
            t16 = UnityEngine.Transform.get_localPosition(t15);
            t17 = System.Nullable<Vector3>.get_Value((sp + 0x10));
            if (t14 == 0) {
                x0 = t17;
                goto L_1F35F48;
            }
            UnityEngine.Transform.set_localPosition(t14, 0);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x22 = t12;
                x23 = t13;
                x24 = MEM64(t13 + 0xC0);
                x25 = &slot(methodof(System.Nullable<Vector3>.get_Value()));
                goto L_1F35C84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x22 = t12;
            x23 = t13;
            x24 = MEM64(t13 + 0xC0);
            x25 = &slot(methodof(System.Nullable<Vector3>.get_Value()));
            L_1F35C84:
            t18 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t18 & 1) == 0) {
                x0 = t18;
                goto L_1F35E6C;
            }
            t19 = System.Nullable<Vector3>.get_Value((sp + 0x10));
            Pixelfactor.IP.Engine.Asteroid.ApplyCargoForces(t19, x24, x2, x3);
            goto L_1F35E6C;
            L_1F35CB4:
            System.Nullable<Vector3>.get_Value((sp + 0x10));
            if (*(0x3B0670F) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                goto L_1F35CEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0670F) = 1;
            f10 = f2;
            f8 = f0;
            f9 = f1;
            L_1F35CEC:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) goto L_1F35D04;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_1F35D04:
            if (sqrt(((f10 * f10) + ((f8 * f8) + (f9 * f9)))) <= *(0x2ADDC54)) {
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F35D44;
            }
            f0 = (f8 / sqrt(((f10 * f10) + ((f8 * f8) + (f9 * f9)))));
            f1 = (f9 / sqrt(((f10 * f10) + ((f8 * f8) + (f9 * f9)))));
            f2 = (f10 / sqrt(((f10 * f10) + ((f8 * f8) + (f9 * f9)))));
            x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            goto L_1F35D7C;
            L_1F35D44:
            if (*(0x3B0666F) != 0) goto L_1F35D64;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_1F35D64:
            f0 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            f1 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x4);
            f2 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            L_1F35D7C:
            local_0 = f0;
            local_8 = f1;
            local_8 = f2;
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1F35D94;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1F35D94:
            if (*(0x3B067FB) != 0) goto L_1F35DB4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F35DB4:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1F35DC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1F35DC8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F35F48;
            }
            t20 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t20 == 0) {
                x0 = t20;
                goto L_1F35F48;
            }
            Pixelfactor.IP.Geometry.RotateVectorRandomlyY(sp, 0, x2);
            t21 = UnityEngine.Component.get_transform(x23);
            t22 = UnityEngine.Component.get_transform(this);
            if (t22 == 0) {
                x0 = t22;
                goto L_1F35F48;
            }
            UnityEngine.Transform.get_localPosition(t22);
            t23 = UnityEngine.Random.Range(0, x1);
            if (t21 == 0) goto L_1F35F48;
            UnityEngine.Transform.set_localPosition(t21, 0);
            L_1F35E6C:
            if (MEM8(x23 + 0x18) == 0) goto L_1F35F04;
            if ((setExpiryTime & 1) == 0) goto L_1F35F04;
            if (this.unit == 0) goto L_1F35F48;
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x21 = MEM64(this.unit + 0x70);
                goto L_1F35E94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x21 = MEM64(this.unit + 0x70);
            L_1F35E94:
            t24 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t24 & 1) == 0) goto L_1F35F04;
            if (this.unit == 0) {
                x0 = t24;
                goto L_1F35F48;
            }
            if (MEM64(this.unit + 0x70) == 0) {
                x0 = t24;
                goto L_1F35F48;
            }
            if (MEM8(MEM64(this.unit + 0x70) + 0x61) == 0) goto L_1F35F04;
            t25 = UnityEngine.Component.get_transform(this);
            if (t25 == 0) {
                x0 = t25;
                goto L_1F35F48;
            }
            t26 = UnityEngine.Transform.get_position(t25);
            System.Nullable<Vector3>.get_Value((sp + 0x10));
            Pixelfactor.IP.Engine.Asteroid.CreateYieldExplosion(this, x1);
            L_1F35F04:
            if (MEM32(MEM64(x27) + 0xE0) != 0) goto L_1F35F14;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_1F35F14:
            t27 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t27 & 1) == 0) goto L_1F35F38;
            if (x20 == 0) {
                x0 = t27;
                goto L_1F35F48;
            }
            Pixelfactor.IP.Engine.Unit.set_Faction(x23, MEM64(x20 + 0xA8));
            L_1F35F38:
            t28 = Pixelfactor.IP.Engine.Asteroid.GetRandomYieldQuantity(this);
            MEM32(x22 + 0x38) = t28;
            goto L_1F35AF0;
            L_1F35F48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F369C8 Offset: 0x1F369C8
        private void CreateYieldExplosion(Vector3 absolutePointOfImpact)
        {
            if ((*(0x3B0AC8D) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x0 = this;
                x1 = absolutePointOfImpact;
                x19 = this;
                goto L_1F36A08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0AC8D) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            L_1F36A08:
            if (this.AsteroidClass == 0) goto L_1F36A98;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = MEM64(this.AsteroidClass + 0x40);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F36A2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = MEM64(this.AsteroidClass + 0x40);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F36A2C:
            if (*(0x3B067FB) != 0) goto L_1F36A4C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F36A4C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F36A60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F36A60:
            if (x19 == 0) goto L_1F36A98;
            Pixelfactor.IP.Engine.ExplosionClass.CreateExplosionEffect(x19, MEM64(MEM64(x0 + 0xB8) + 0x10), 0, 0); // tail call
            return;
            L_1F36A98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3671C Offset: 0x1F3671C
        private void ApplyCargoForces(Vector3 relativePointOfImpact, Rigidbody rb, float spawnForceMultiplier = 1)
        {
            if ((*(0x3B0AC8E) & 1) != 0) {
                f10 = f1;
                f11 = f0;
                f8 = f3;
                f9 = f2;
                x1 = relativePointOfImpact;
                x19 = relativePointOfImpact;
                x2 = rb;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x3 = spawnForceMultiplier;
                goto L_1F36778;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0AC8E) = 1;
            f10 = f1;
            f11 = f0;
            f8 = f3;
            f9 = f2;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F36778:
            local_8 = 0;
            local_0 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F36790;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F36790:
            if (*(0x3B07B16) != 0) goto L_1F367B0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F367B0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F367C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F367C4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F369C4;
            local_5c = f8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F369C4;
            t1 = UnityEngine.Random.Range(0, x1);
            UnityEngine.Random.get_rotationUniform();
            if (*(0x3B0666E) != 0) {
                f10 = f9;
                f11 = f10;
                f12 = t1;
                f13 = f0;
                f14 = f1;
                f15 = f2;
                f8 = f11;
                f9 = f3;
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268);
                goto L_1F36834;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666E) = 1;
            f10 = f9;
            f11 = f10;
            f12 = t1;
            f13 = f0;
            f14 = f1;
            f15 = f2;
            f8 = f11;
            f9 = f3;
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268);
            L_1F36834:
            UnityEngine.Quaternion.op_Multiply(0, x1);
            t2 = UnityEngine.Random.get_value();
            if (relativePointOfImpact == 0) goto L_1F369C4;
            UnityEngine.Rigidbody.set_angularVelocity(relativePointOfImpact, 0);
            if (*(0x3B0670F) != 0) {
                x21 = &slot(typeof(UnityEngine.Vector3));
                goto L_1F368C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0670F) = 1;
            x21 = &slot(typeof(UnityEngine.Vector3));
            L_1F368C0:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f9 = f2;
                goto L_1F368DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f9 = f2;
            L_1F368DC:
            if (sqrt(((f10 * f10) + ((f8 * f8) + (f11 * f11)))) <= *(0x2ADDC54)) goto L_1F36914;
            f0 = (f11 / sqrt(((f10 * f10) + ((f8 * f8) + (f11 * f11)))));
            f1 = (f8 / sqrt(((f10 * f10) + ((f8 * f8) + (f11 * f11)))));
            f2 = (f10 / sqrt(((f10 * f10) + ((f8 * f8) + (f11 * f11)))));
            goto L_1F36944;
            L_1F36914:
            if (*(0x3B0666F) != 0) goto L_1F36934;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_1F36934:
            f0 = MEM32(MEM64(MEM64(x21) + 0xB8) + 0x4);
            f1 = MEM32(MEM64(MEM64(x21) + 0xB8));
            f2 = MEM32(MEM64(MEM64(x21) + 0xB8) + 0x8);
            L_1F36944:
            local_0 = f1;
            local_8 = f0;
            local_8 = f2;
            Pixelfactor.IP.Geometry.RotateVectorRandomlyY(sp, 0, x2);
            t3 = UnityEngine.Random.Range(0, x1);
            UnityEngine.Rigidbody.AddForce(relativePointOfImpact, 0, 0);
            return;
            L_1F369C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F36D18 Offset: 0x1F36D18
        public string GetFriendlyName()
        {
            if ((*(0x3B0AC8F) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F36D44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(" " /* string literal */);
            *(0x3B0AC8F) = 1;
            L_1F36D44:
            if (this.unit == 0) goto L_1F36D84;
            if (MEM64(this.unit + 0x108) != 0) {
                x19 = this.unit;
                x20 = MEM64(this.unit + 0x28);
                x21 = &slot(" " /* string literal */);
                goto L_1F36D68;
            }
            Pixelfactor.IP.Engine.Unit.UpdateDesignation(this.unit);
            x19 = this.unit;
            x20 = MEM64(this.unit + 0x28);
            x21 = &slot(" " /* string literal */);
            L_1F36D68:
            return System.String.Concat(x20, MEM64(x21), MEM64(x19 + 0x110)); // tail call
            L_1F36D84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F36DAC Offset: 0x1F36DAC
        public void .ctor()
        {
            this.RemainingYield = -1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
