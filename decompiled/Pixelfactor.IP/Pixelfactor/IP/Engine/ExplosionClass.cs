// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1104
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class ExplosionClass : MonoBehaviour
    {
        // ---- Fields ----
        public Light LightPrefab; // 0x18
        public GameObject AudioSourcePrefab; // 0x20
        public bool DamageEnabled; // 0x28
        private DamageType DamageType; // 0x30
        public float ExplosiveForceMultiplier; // 0x38
        public float ForceFalloutPower; // 0x3C
        public float MaxDamage; // 0x40
        public float MaxDistance; // 0x44
        public GameObject[] ParticlePrefabs; // 0x48
        public ShieldDamageType ShieldDamageType; // 0x50
        public List<ActiveEffectBase> ActiveEffects; // 0x58
        public List<ExplosionModifier> ExplosionModifiers; // 0x60

        // ---- Methods ----

        // RVA: 0x1F14C2C Offset: 0x1F14C2C
        public void CreateExplosionEffect(EngineASX engine, Vector3 position, Transform parent)
        {
            if ((*(0x3B0AB25) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = engine;
                x19 = position;
                x2 = position;
                x20 = engine;
                x21 = this;
                x25 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x3 = parent;
                goto L_1F14CB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponent<AudioSource>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<Light>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AB25) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x25 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F14CB4:
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_1F14CC4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1F14CC4:
            if (*(0x3B07B16) != 0) {
                x26 = 0x3b07000;
                goto L_1F14CE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x26 = 0x3b07000;
            L_1F14CE4:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_1F14CF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_1F14CF8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F15050;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0);
                goto L_1F15050;
            }
            t1 = UnityEngine.Component.get_transform(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0));
            if (t1 == 0) {
                x0 = t1;
                goto L_1F15050;
            }
            UnityEngine.Transform.get_position(t1);
            if (*(0x3B06710) != 0) {
                f11 = f0;
                f12 = f1;
                f13 = f2;
                goto L_1F14D4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06710) = 1;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            L_1F14D4C:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f11 = (f13 - f8);
                f12 = (f12 - f9);
                f14 = (f11 - f10);
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_1F14D78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f11 = (f13 - f8);
            f12 = (f12 - f9);
            f14 = (f11 - f10);
            x24 = &slot(typeof(UnityEngine.Object));
            L_1F14D78:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                f11 = ((f11 * f11) + ((f14 * f14) + (f12 * f12)));
                x22 = this.AudioSourcePrefab;
                goto L_1F14DA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            f11 = ((f11 * f11) + ((f14 * f14) + (f12 * f12)));
            x22 = this.AudioSourcePrefab;
            L_1F14DA0:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) {
                f12 = sqrt(f11);
                goto L_1F14E08;
            }
            if (this.AudioSourcePrefab == 0) {
                x0 = this.AudioSourcePrefab;
                goto L_1F15050;
            }
            t3 = UnityEngine.GameObject.GetComponent<object>(this.AudioSourcePrefab);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F15050;
            }
            t4 = UnityEngine.AudioSource.get_maxDistance(t3);
            if (sqrt(f11) >= 0) {
                f12 = sqrt(f11);
                goto L_1F14E08;
            }
            if (engine == 0) goto L_1F15050;
            Pixelfactor.IP.Engine.EngineASX.PlayPooledAudioSource(engine, this.AudioSourcePrefab, 0);
            f12 = sqrt(f11);
            L_1F14E08:
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_1F14E18;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1F14E18:
            if (MEM8(x26 + 0xB16) != 0) goto L_1F14E34;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x26 + 0xB16) = 1;
            L_1F14E34:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_1F14E48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_1F14E48:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F15050;
            if (MEM8(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x391) == 0) {
                x22 = &slot(typeof(UnityEngine.Quaternion));
                x27 = 0x3b06000;
                goto L_1F14F84;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = &slot(typeof(UnityEngine.Quaternion));
                x23 = this.LightPrefab;
                x27 = 0x3b06000;
                goto L_1F14E7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = &slot(typeof(UnityEngine.Quaternion));
            x23 = this.LightPrefab;
            x27 = 0x3b06000;
            L_1F14E7C:
            t5 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1F14F84;
            }
            if (this.LightPrefab == 0) {
                x0 = this.LightPrefab;
                goto L_1F15050;
            }
            t6 = UnityEngine.Light.get_range(this.LightPrefab);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                f11 = t6;
                goto L_1F14EB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            f11 = t6;
            L_1F14EB4:
            if (MEM8(x26 + 0xB16) != 0) goto L_1F14ED0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x26 + 0xB16) = 1;
            L_1F14ED0:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_1F14EE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_1F14EE4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F15050;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F15050;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x200) == 0) goto L_1F15050;
            if (f12 >= 0) goto L_1F14F84;
            if (MEM8(x27 + 0x670) != 0) {
                x23 = this.LightPrefab;
                goto L_1F14F30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Quaternion));
            MEM8(x27 + 0x670) = 1;
            x23 = this.LightPrefab;
            L_1F14F30:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                f11 = MEM32(MEM64(MEM64(x22) + 0xB8) + 0xC);
                f12 = MEM32(MEM64(MEM64(x22) + 0xB8) + 0x8);
                f13 = MEM32(MEM64(MEM64(x22) + 0xB8) + 0x4);
                f14 = MEM32(MEM64(MEM64(x22) + 0xB8));
                x25 = &slot(methodof(UnityEngine.Object.Instantiate<Light>()));
                goto L_1F14F58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            f11 = MEM32(MEM64(MEM64(x22) + 0xB8) + 0xC);
            f12 = MEM32(MEM64(MEM64(x22) + 0xB8) + 0x8);
            f13 = MEM32(MEM64(MEM64(x22) + 0xB8) + 0x4);
            f14 = MEM32(MEM64(MEM64(x22) + 0xB8));
            x25 = &slot(methodof(UnityEngine.Object.Instantiate<Light>()));
            L_1F14F58:
            t7 = UnityEngine.Object.Instantiate<object>(x23, position, MEM64(x25), x3);
            x0 = t7;
            L_1F14F84:
            if (this.ParticlePrefabs == 0) goto L_1F15054;
            x25 = 0;
            x26 = 1;
            x8 = this.ParticlePrefabs;
            L_1F14F94:
            if (x25 >= MEM32(x8 + 0x18)) goto L_1F15054;
            if (x25 >= MEM32(x8 + 0x18)) goto L_1F1507C;
            if (MEM8(x27 + 0x670) != 0) {
                x23 = MEM64((x8 + x25) + 0x20);
                goto L_1F14FC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x22);
            MEM8(x27 + 0x670) = x26;
            x23 = MEM64((x8 + x25) + 0x20);
            L_1F14FC4:
            if (engine == 0) goto L_1F15050;
            t8 = Pixelfactor.IP.Engine.EngineASX.PlayPooledParticleSystem(engine, x23, 0, x3);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x23 = t8;
                goto L_1F1500C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x23 = t8;
            L_1F1500C:
            t9 = UnityEngine.Object.op_Inequality(position, 0);
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_1F15044;
            }
            if (x23 == 0) {
                x0 = t9;
                goto L_1F15050;
            }
            t10 = UnityEngine.Component.get_transform(x23);
            if (t10 == 0) {
                x0 = t10;
                goto L_1F15050;
            }
            UnityEngine.Transform.SetParent(t10, position, 1);
            L_1F15044:
            if (this.ParticlePrefabs != 0) {
                x25 = (x25 + 1);
                x8 = this.ParticlePrefabs;
                goto L_1F14F94;
            }
            L_1F15050:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F15054:
            return;
            L_1F1507C:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1F15080 Offset: 0x1F15080
        public void ApplyToAllSectorUnits(EngineASX engine, Sector sourceSector, Vector3 worldPosition, Faction sourceFaction, Unit sourceUnit, Unit exclusionUnit, Unit targettedUnit)
        {
            local_8 = sourceFaction;
            local_10 = exclusionUnit;
            local_0 = worldPosition;
            if ((*(0x3B0AB26) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x0 = this;
                x1 = engine;
                x2 = sourceSector;
                x20 = sourceUnit;
                x23 = sourceSector;
                x24 = engine;
                x25 = this;
                x3 = worldPosition;
                x4 = sourceFaction;
                x5 = sourceUnit;
                x6 = exclusionUnit;
                x7 = targettedUnit;
                goto L_1F151A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ActiveEffectBase>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ExplosionModifier>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ActiveEffectBase>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ExplosionModifier>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ExplosionModifier>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ActiveEffectBase>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ActiveEffectBase>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ExplosionModifier>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ExplosionModifier>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ActiveEffectBase>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<LayerMask>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<LayerMask>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AB26) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            L_1F151A0:
            local_58 = 0;
            local_60 = 0;
            local_50 = 0;
            local_78 = 0;
            local_38 = 0;
            local_40 = 0;
            local_30 = 0;
            if (this.DamageEnabled != 0) {
                x8 = this.DamageEnabled;
                goto L_1F151D0;
            }
            if (this.ActiveEffects == 0) goto L_1F15530;
            if (MEM32(this.ActiveEffects + 0x18) < 1) goto L_1F15504;
            x8 = this.DamageEnabled;
            L_1F151D0:
            if (this.DamageType == 0) goto L_1F15530;
            MEM32(this.DamageType + 0x14) = 0;
            MEM32(this.DamageType + 0x18) = this.ShieldDamageType;
            if (x8 == 0) goto L_1F15254;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F151FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F151FC:
            if (*(0x3B07B16) != 0) goto L_1F1521C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F1521C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F15230;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F15230:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F15530;
            t1 = Pixelfactor.Unity.Utils.LayerMaskUtility.CombineMasks(0, MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2B8));
            x27 = t1;
            goto L_1F15258;
            L_1F15254:
            x27 = 0;
            L_1F15258:
            if (this.ActiveEffects == 0) goto L_1F15304;
            t2 = System.Collections.Generic.List<object>.GetEnumerator(this.ActiveEffects);
            local_50 = local_18;
            local_60 = local_28;
            x0 = t2;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<ActiveEffectBase>.MoveNext()));
            x21 = &slot(methodof(System.Nullable<LayerMask>.get_Value()));
            L_1F1529C:
            x26 = x27;
            L_1F152A0:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x50));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F152F4;
            }
            if (local_28 == 0) {
                x0 = local_28;
                goto L_1F15540;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(local_28) + 0x188))(local_28, MEM64(MEM64(local_28) + 0x190), x2, x3, x4, x5, x6, x7);
            local_78 = t4;
            if ((t4 & 0xff) == 0) {
                x0 = t4;
                goto L_1F152A0;
            }
            t5 = System.Nullable<LayerMask>.get_Value((sp + 0x78));
            t6 = Pixelfactor.Unity.Utils.LayerMaskUtility.CombineMasks(x26, (t5 & 0xffffffff));
            x0 = t6;
            x27 = t6;
            goto L_1F1529C;
            L_1F152F4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            goto L_1F15308;
            L_1F15304:
            x26 = x27;
            L_1F15308:
            if (this.ExplosionModifiers == 0) {
                x0 = this.ExplosionModifiers;
                goto L_1F15530;
            }
            if (MEM32(this.ExplosionModifiers + 0x18) < 1) {
                f12 = this.MaxDistance;
                goto L_1F153BC;
            }
            t7 = System.Collections.Generic.List<object>.GetEnumerator(this.ExplosionModifiers);
            local_30 = local_18;
            local_40 = local_28;
            f0 = this.MaxDistance;
            x0 = t7;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<ExplosionModifier>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ExplosionModifier>.MoveNext()));
            L_1F15358:
            t8 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t8 & 1) == 0) {
                f11 = f0;
                x0 = t8;
                goto L_1F153AC;
            }
            if (sourceSector == 0) {
                x0 = t8;
                goto L_1F15538;
            }
            t9 = Pixelfactor.IP.Engine.Sector.ToLocalPosition(sourceSector, 0);
            if (x27 == 0) {
                x0 = t9;
                goto L_1F1553C;
            }
            t10 = INDIRECT_CALL(MEM64(MEM64(x27) + 0x178))(x27, sourceSector, MEM64(MEM64(x27) + 0x180), x3, x4, x5, x6, x7);
            x0 = t10;
            goto L_1F15358;
            L_1F153AC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            goto L_1F153C0;
            L_1F153BC:
            f11 = f12;
            L_1F153C0:
            if (MEM32(local_b0 + 0xE0) != 0) {
                x0 = local_b0;
                goto L_1F153DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x0 = local_b0;
            L_1F153DC:
            t11 = UnityEngine.Physics.OverlapSphereNonAlloc(MEM64(MEM64(x0 + 0xB8)), x26, 2, 0, x4);
            if (t11 < 1) goto L_1F15504;
            x19 = 0;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<Unit>()));
            x22 = &slot(typeof(UnityEngine.Object));
            x26 = t11;
            L_1F15424:
            if (MEM32(local_b0 + 0xE0) != 0) {
                x0 = local_b0;
                goto L_1F15438;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x0 = local_b0;
            L_1F15438:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_1F15530;
            if (x19 >= MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18)) goto L_1F15534;
            if (MEM64((MEM64(MEM64(x0 + 0xB8)) + x19) + 0x20) == 0) {
                x0 = MEM64((MEM64(MEM64(x0 + 0xB8)) + x19) + 0x20);
                goto L_1F15530;
            }
            t12 = UnityEngine.Component.GetComponent<object>(MEM64((MEM64(MEM64(x0 + 0xB8)) + x19) + 0x20));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x27 = t12;
                goto L_1F1547C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x27 = t12;
            L_1F1547C:
            t13 = UnityEngine.Object.op_Inequality(x27, sourceUnit);
            if ((t13 & 1) == 0) goto L_1F154F8;
            if (x27 == 0) {
                x0 = t13;
                goto L_1F15530;
            }
            if (MEM8(x27 + 0x30) == 0) goto L_1F154F8;
            t14 = Pixelfactor.IP.Engine.Unit.get_IsDocked(x27);
            if ((t14 & 1) != 0) goto L_1F154F8;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x28 = MEM64(x27 + 0x20);
                goto L_1F154C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x28 = MEM64(x27 + 0x20);
            L_1F154C0:
            t15 = UnityEngine.Object.op_Equality(x28, sourceSector);
            if ((t15 & 1) == 0) goto L_1F154F8;
            Pixelfactor.IP.Engine.ExplosionClass.applyToUnit(this, engine, worldPosition, sourceFaction, x27, exclusionUnit, x6);
            L_1F154F8:
            if (x26 != (x19 + 1)) {
                x19 = (x19 + 1);
                goto L_1F15424;
            }
            L_1F15504:
            return;
            L_1F15530:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F15534:
            il2cpp_helper_0xB0EBC8(x0);
            L_1F15538:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F1553C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F15540:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F155C0;
            L_1F155C0:
            if (x1 != 1) {
                x27 = x0;
                goto L_1F155F4;
            }
            t16 = __cxa_begin_catch(x0);
            t17 = __cxa_end_catch(t16);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (MEM64(t16) == 0) goto L_1F15308;
            il2cpp_helper_0xAF5570(MEM64(t16));
            x27 = x0;
            L_1F155F4:
            x28 = 0;
            goto L_1F15600;
            L_1F15600:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (x28 != 0) goto L_1F15618;
            _Unwind_Resume(x27);
            L_1F15618:
            il2cpp_helper_0xAF5570(x28);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F15840 Offset: 0x1F15840
        public void ApplyToUnit(EngineASX engine, Sector sourceScene, Vector3 position, Faction sourceFaction, Unit sourceUnit, Unit targetUnit, Unit targettedUnit)
        {
            if ((*(0x3B0AB27) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x0 = this;
                x1 = engine;
                x19 = engine;
                x2 = sourceScene;
                x20 = this;
                x21 = sourceScene;
                x22 = targetUnit;
                x23 = sourceUnit;
                x24 = sourceFaction;
                x25 = position;
                x3 = position;
                x4 = sourceFaction;
                x5 = sourceUnit;
                x6 = targetUnit;
                x7 = targettedUnit;
                goto L_1F158A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AB27) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            L_1F158A4:
            if (this.DamageEnabled == 0) goto L_1F158E4;
            if (this.DamageType == 0) goto L_1F15970;
            MEM32(this.DamageType + 0x14) = 0;
            MEM32(this.DamageType + 0x18) = this.ShieldDamageType;
            Pixelfactor.IP.Engine.ExplosionClass.applyToUnit(this, engine, position, sourceFaction, sourceUnit, targetUnit, x6);
            L_1F158E4:
            if (engine == 0) goto L_1F15970;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = MEM64(engine + 0x2C8);
                goto L_1F15904;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = MEM64(engine + 0x2C8);
            L_1F15904:
            t1 = UnityEngine.Object.op_Equality(sourceScene, x22);
            if ((t1 & 1) == 0) goto L_1F15950;
            Pixelfactor.IP.Engine.ExplosionClass.CreateExplosionEffect(this, engine, 0, x3); // tail call
            return;
            L_1F15950:
            return;
            L_1F15970:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F15624 Offset: 0x1F15624
        private void applyToUnit(EngineASX engine, Vector3 explosionPosition, Faction sourceFaction, Unit sourceUnit, Unit unitToApplyTo, Unit targettedUnit)
        {
            if ((*(0x3B0AB28) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = engine;
                x19 = sourceUnit;
                x2 = explosionPosition;
                x20 = explosionPosition;
                x21 = this;
                x22 = unitToApplyTo;
                x23 = sourceFaction;
                x24 = engine;
                x25 = &slot(typeof(UnityEngine.Object));
                x3 = sourceFaction;
                x4 = sourceUnit;
                x5 = unitToApplyTo;
                x6 = targettedUnit;
                goto L_1F156C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ActiveEffectBase>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ActiveEffectBase>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ActiveEffectBase>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ActiveEffectBase>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AB28) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x25 = &slot(typeof(UnityEngine.Object));
            L_1F156C0:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_1F156D8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1F156D8:
            t1 = UnityEngine.Object.op_Inequality(sourceUnit, 0);
            if ((t1 & 1) == 0) goto L_1F157A8;
            if (this.DamageEnabled == 0) goto L_1F1571C;
            Pixelfactor.IP.Engine.ExplosionClass.ApplyConventionalDamage(this, engine, explosionPosition, sourceFaction, sourceUnit, unitToApplyTo, x6);
            L_1F1571C:
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_1F1572C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1F1572C:
            t2 = UnityEngine.Object.op_Inequality(sourceUnit, 0);
            if ((t2 & 1) == 0) goto L_1F157A8;
            if (this.ActiveEffects == 0) {
                x0 = this.ActiveEffects;
                goto L_1F157D0;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(this.ActiveEffects);
            x0 = t3;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ActiveEffectBase>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ActiveEffectBase>.MoveNext()));
            L_1F1576C:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F1579C;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_1F157CC;
            }
            t5 = INDIRECT_CALL(MEM64(*(0x0) + 0x178))(0, sourceUnit, explosionPosition, MEM64(*(0x0) + 0x180), x4, x5, x6, x7);
            x0 = t5;
            goto L_1F1576C;
            L_1F1579C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F157A8:
            return;
            L_1F157CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F157D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F157DC;
            L_1F157DC:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F15810;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t6) == 0) goto L_1F157A8;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x19 = x0;
            L_1F15810:
            x20 = 0;
            goto L_1F1581C;
            L_1F1581C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1F15834;
            _Unwind_Resume(x19);
            L_1F15834:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F15974 Offset: 0x1F15974
        private void ApplyConventionalDamage(EngineASX engine, Vector3 explosionPosition, Faction sourceFaction, Unit sourceUnit, Unit unitToDamage, Unit targettedUnit)
        {
            if ((*(0x3B0AB29) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x0 = this;
                x1 = engine;
                x2 = explosionPosition;
                x20 = sourceFaction;
                x21 = sourceUnit;
                x22 = explosionPosition;
                x23 = this;
                x24 = engine;
                x3 = sourceFaction;
                x4 = sourceUnit;
                x5 = unitToDamage;
                x6 = targettedUnit;
                goto L_1F159FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AB29) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            L_1F159FC:
            local_6c = f0;
            local_50 = f0;
            local_58 = f0;
            if (sourceUnit == 0) goto L_1F16000;
            t1 = UnityEngine.Component.get_transform(sourceUnit);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F16000;
            }
            UnityEngine.Transform.get_position(t1);
            if (*(0x3B06710) != 0) {
                f11 = f0;
                f12 = f1;
                f13 = f2;
                goto L_1F15A50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06710) = 1;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            L_1F15A50:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x27 = &slot(typeof(System.Math));
                goto L_1F15A68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            x27 = &slot(typeof(System.Math));
            L_1F15A68:
            if (MEM64(sourceUnit + 0xE0) == 0) {
                x0 = MEM64(sourceUnit + 0xE0);
                goto L_1F16000;
            }
            t2 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(sourceUnit + 0xE0));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                f11 = t2;
                f12 = sqrt((((f8 - f13) * (f8 - f13)) + (((f10 - f11) * (f10 - f11)) + ((f9 - f12) * (f9 - f12)))));
                x25 = MEM64(sourceUnit + 0x68);
                x26 = &slot(typeof(UnityEngine.Object));
                goto L_1F15ABC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            f11 = t2;
            f12 = sqrt((((f8 - f13) * (f8 - f13)) + (((f10 - f11) * (f10 - f11)) + ((f9 - f12) * (f9 - f12)))));
            x25 = MEM64(sourceUnit + 0x68);
            x26 = &slot(typeof(UnityEngine.Object));
            L_1F15ABC:
            t3 = UnityEngine.Object.op_Inequality(x25, 0);
            if ((t3 & 1) == 0) {
                f11 = (f12 - f11);
                x19 = 0x3b06000;
                x28 = &slot(typeof(UnityEngine.Vector3));
                goto L_1F15C20;
            }
            t4 = UnityEngine.Component.get_transform(sourceUnit);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F16000;
            }
            UnityEngine.Transform.get_position(t4);
            if (*(0x3B0670F) != 0) {
                f11 = (f12 - f11);
                f12 = f0;
                f13 = f1;
                f14 = f2;
                x19 = 0x3b06000;
                x28 = &slot(typeof(UnityEngine.Vector3));
                goto L_1F15B28;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0670F) = 1;
            f11 = (f12 - f11);
            f12 = f0;
            f13 = f1;
            f14 = f2;
            x19 = 0x3b06000;
            x28 = &slot(typeof(UnityEngine.Vector3));
            L_1F15B28:
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                f12 = (f14 - f8);
                f13 = (f13 - f9);
                f15 = (f12 - f10);
                x0 = MEM64(x27);
                goto L_1F15B44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            f12 = (f14 - f8);
            f13 = (f13 - f9);
            f15 = (f12 - f10);
            L_1F15B44:
            if (sqrt(((f12 * f12) + ((f15 * f15) + (f13 * f13)))) <= *(0x2ADDC54)) goto L_1F15B7C;
            goto L_1F15BA8;
            L_1F15B7C:
            if (MEM8(x19 + 0x66F) != 0) goto L_1F15B98;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            MEM8(x19 + 0x66F) = 1;
            L_1F15B98:
            L_1F15BA8:
            local_40 = 0;
            local_48 = 0;
            local_38 = 0;
            UnityEngine.Ray.ctor((sp + 0x38), 0, x2);
            if (x25 == 0) goto L_1F16000;
            local_20 = 0;
            local_30 = 0;
            t5 = UnityEngine.Collider.Raycast(x25, (sp + 0x20), (sp + 0x50), 0);
            if ((t5 & 1) == 0) goto L_1F15C20;
            t6 = UnityEngine.RaycastHit.get_point((sp + 0x50));
            t7 = UnityEngine.RaycastHit.get_distance((sp + 0x50));
            f10 = f0;
            f11 = t7;
            f8 = f2;
            f9 = f1;
            L_1F15C20:
            if (f11 >= 0) goto L_1F15FD0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f12 = this.MaxDistance;
                x19 = x28;
                x22 = sourceFaction;
                x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x27 = x19;
                x28 = x29;
                goto L_1F15C58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f12 = this.MaxDistance;
            x19 = x28;
            x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x27 = x19;
            x28 = x29;
            L_1F15C58:
            if (*(0x3B067FB) != 0) goto L_1F15C78;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F15C78:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_1F15C8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_1F15C8C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F16000;
            }
            t8 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t8 == 0) {
                x0 = t8;
                goto L_1F16000;
            }
            t9 = powf((? - (f11 / f12)), MEM32(t8 + 0x59C));
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                f12 = t9;
                f13 = ?;
                f14 = this.MaxDamage;
                x20 = sourceFaction;
                x22 = x29;
                x25 = MEM64(sourceUnit + 0x70);
                x28 = x19;
                goto L_1F15CE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            f12 = t9;
            f13 = ?;
            f14 = this.MaxDamage;
            x22 = x29;
            x25 = MEM64(sourceUnit + 0x70);
            x28 = x19;
            L_1F15CE4:
            t10 = UnityEngine.Object.op_Inequality(x25, 0);
            if ((t10 & 1) == 0) {
                f15 = (f12 * f14);
                x0 = t10;
                goto L_1F15E84;
            }
            if (MEM64(sourceUnit + 0x70) == 0) {
                x0 = t10;
                goto L_1F16000;
            }
            if (MEM32(MEM64(sourceUnit + 0x70) + 0x64) >= 0) {
                f15 = (f12 * f14);
                x0 = t10;
                goto L_1F15E84;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                f15 = (f12 * f14);
                x19 = x27;
                x25 = MEM64(sourceUnit + 0xC0);
                x27 = &slot(typeof(System.Math));
                goto L_1F15D38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            f15 = (f12 * f14);
            x19 = x27;
            x25 = MEM64(sourceUnit + 0xC0);
            x27 = &slot(typeof(System.Math));
            L_1F15D38:
            t11 = UnityEngine.Object.op_Inequality(x25, 0);
            if ((t11 & 1) == 0) {
                x0 = t11;
                goto L_1F15E84;
            }
            t12 = powf((f13 - (f11 / this.MaxDistance)), this.ForceFalloutPower);
            if (engine == 0) goto L_1F16000;
            t13 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(engine);
            if (t13 == 0) {
                x0 = t13;
                goto L_1F16000;
            }
            local_18 = MEM32(t13 + 0x418);
            local_14 = this.ExplosiveForceMultiplier;
            t14 = UnityEngine.Component.get_transform(sourceUnit);
            if (t14 == 0) {
                x0 = t14;
                goto L_1F16000;
            }
            local_1c = t12;
            UnityEngine.Transform.get_position(t14);
            if (*(0x3B0670F) != 0) {
                f12 = f0;
                f13 = f1;
                f14 = f2;
                goto L_1F15DD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0670F) = 1;
            f12 = f0;
            f13 = f1;
            f14 = f2;
            L_1F15DD0:
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                f11 = (f12 - f10);
                f12 = (f14 - f8);
                f13 = (f13 - f9);
                x0 = MEM64(x27);
                goto L_1F15DEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            f11 = (f12 - f10);
            f12 = (f14 - f8);
            f13 = (f13 - f9);
            L_1F15DEC:
            if (sqrt(((f12 * f12) + ((f11 * f11) + (f13 * f13)))) <= *(0x2ADDC54)) goto L_1F15E24;
            f0 = (f11 / sqrt(((f12 * f12) + ((f11 * f11) + (f13 * f13)))));
            f1 = (f13 / sqrt(((f12 * f12) + ((f11 * f11) + (f13 * f13)))));
            f2 = (f12 / sqrt(((f12 * f12) + ((f11 * f11) + (f13 * f13)))));
            goto L_1F15E50;
            L_1F15E24:
            if (MEM8(x19 + 0x66F) != 0) goto L_1F15E40;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            MEM8(x19 + 0x66F) = 1;
            L_1F15E40:
            f0 = MEM32(MEM64(MEM64(x28) + 0xB8));
            f1 = MEM32(MEM64(MEM64(x28) + 0xB8) + 0x4);
            f2 = MEM32(MEM64(MEM64(x28) + 0xB8) + 0x8);
            L_1F15E50:
            if (x25 == 0) goto L_1F16000;
            UnityEngine.Rigidbody.AddForce(x25, 1, 0);
            L_1F15E84:
            if (this.DamageType == 0) goto L_1F16000;
            MEM32(this.DamageType + 0x10) = f15;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = this.DamageType;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F15EA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = this.DamageType;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F15EA8:
            if (*(0x3B07B16) != 0) {
                x25 = 0x3b07000;
                goto L_1F15EC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x25 = 0x3b07000;
            L_1F15EC8:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1F15EDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1F15EDC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F16000;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F16000;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) == 0) goto L_1F16000;
            MEM32(x19 + 0x1C) = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0xDC);
            if (MEM8(x25 + 0xB16) != 0) goto L_1F15F1C;
            IL2CPP_RUNTIME_CLASS_INIT(x24);
            MEM8(x25 + 0xB16) = 1;
            x0 = MEM64(x24);
            L_1F15F1C:
            if (MEM32(x0 + 0xE0) != 0) goto L_1F15F2C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x24);
            L_1F15F2C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F16000;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F16000;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) == 0) goto L_1F16000;
            if (MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) + 0x18) == 0) goto L_1F15FD0;
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x24 = MEM64(sourceUnit + 0x90);
                goto L_1F15F64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x24 = MEM64(sourceUnit + 0x90);
            L_1F15F64:
            t15 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t15 & 1) == 0) goto L_1F15FD0;
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_1F15F88;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_1F15F88:
            t16 = UnityEngine.Object.op_Equality(sourceUnit, x29);
            if (MEM64(sourceUnit + 0x90) == 0) {
                x0 = t16;
                goto L_1F16000;
            }
            Pixelfactor.IP.Engine.DestructableUnit.ApplyDamage(MEM64(sourceUnit + 0x90), x22, sourceFaction, ((-t16) & 1), this.DamageType, 0);
            L_1F15FD0:
            return;
            L_1F16000:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F16004 Offset: 0x1F16004
        public void .ctor()
        {
            if ((*(0x3B0AB2A) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.DamageType));
                goto L_1F16038;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.DamageType));
            *(0x3B0AB2A) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.DamageType));
            L_1F16038:
            this.DamageEnabled = 1;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1F16098;
            MEM32(x0 + 0x1C) = 0x3f800000;
            System.Object.ctor(x0);
            this.DamageType = x0;
            IL2CPP_WRITE_BARRIER((this + 0x30), x0);
            this.ShieldDamageType = 3;
            this.ExplosiveForceMultiplier = *(0x2B42500);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1F16098:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
