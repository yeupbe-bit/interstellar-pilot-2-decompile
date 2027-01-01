// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP
// TypeDefIndex: 44
// ============================================================================
namespace Pixelfactor.IP
{
    public class ShieldHitRenderer : MonoBehaviour
    {
        // ---- Fields ----
        private List<ShieldHitInfo> pooledObjects; // 0x18
        public ShieldHitInfo ShieldHitPrefab; // 0x20
        public float ShieldHitDuration; // 0x28
        public float ShieldScaleDuration; // 0x2C
        public float MaxShieldHitScale; // 0x30
        public float MinShieldHitScale; // 0x34
        public float DamageScaleMultiplier; // 0x38
        public int InitialPoolSize; // 0x3C

        // ---- Methods ----

        // RVA: 0x1D6D08C Offset: 0x1D6D08C
        private void Awake()
        {
            if ((*(0x3B09CDB) & 1) != 0) {
                x19 = this;
                goto L_1D6D0C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ShieldHitInfo>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<ShieldHitInfo>()));
            *(0x3B09CDB) = 1;
            L_1D6D0C8:
            if (this.InitialPoolSize < 1) goto L_1D6D168;
            x20 = 0;
            x21 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<ShieldHitInfo>()));
            x22 = &slot(methodof(System.Collections.Generic.List<ShieldHitInfo>.Add()));
            L_1D6D0E8:
            t1 = Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<object>(this.ShieldHitPrefab, 0);
            if (this.pooledObjects == 0) {
                x0 = t1;
                goto L_1D6D178;
            }
            MEM32(this.pooledObjects + 0x1C) = (MEM32(this.pooledObjects + 0x1C) + 1);
            if (MEM64(this.pooledObjects + 0x10) == 0) {
                x0 = t1;
                goto L_1D6D178;
            }
            if (MEM64(this.pooledObjects + 0x18) >= MEM32(MEM64(this.pooledObjects + 0x10) + 0x18)) {
                x1 = t1;
                x10 = MEM64(x22);
                x8 = this.pooledObjects;
                goto L_1D6D144;
            }
            MEM32(this.pooledObjects + 0x18) = (MEM64(this.pooledObjects + 0x18) + 1);
            MEM64((MEM64(this.pooledObjects + 0x10) + MEM64(this.pooledObjects + 0x18)) + 0x20) = t1;
            IL2CPP_WRITE_BARRIER(((MEM64(this.pooledObjects + 0x10) + MEM64(this.pooledObjects + 0x18)) + 0x20), t1);
            goto L_1D6D158;
            L_1D6D144:
            System.Collections.Generic.List<object>.AddWithResize(x8, x1);
            L_1D6D158:
            if ((x20 + 1) < this.InitialPoolSize) {
                x20 = (x20 + 1);
                goto L_1D6D0E8;
            }
            L_1D6D168:
            return;
            L_1D6D178:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D6D17C Offset: 0x1D6D17C
        public void Clear()
        {
            if ((*(0x3B09CDC) & 1) != 0) {
                x19 = this;
                goto L_1D6D1B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ShieldHitInfo>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ShieldHitInfo>.get_Item()));
            *(0x3B09CDC) = 1;
            L_1D6D1B4:
            if (this.pooledObjects == 0) {
                x0 = this.pooledObjects;
                goto L_1D6D208;
            }
            x0 = this.pooledObjects;
            x20 = 0;
            x21 = &slot(methodof(System.Collections.Generic.List<ShieldHitInfo>.get_Item()));
            L_1D6D1C8:
            if (x20 >= MEM32(x0 + 0x18)) goto L_1D6D20C;
            t1 = System.Collections.Generic.List<object>.get_Item(x0, x20);
            if (t1 == 0) {
                x0 = t1;
                goto L_1D6D208;
            }
            t2 = UnityEngine.Component.get_gameObject(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1D6D208;
            }
            UnityEngine.GameObject.SetActive(t2, 0);
            if (this.pooledObjects != 0) {
                x0 = this.pooledObjects;
                x20 = (x20 + 1);
                goto L_1D6D1C8;
            }
            x0 = this.pooledObjects;
            L_1D6D208:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D6D20C:
            return;
        }

        // RVA: 0x1D6D218 Offset: 0x1D6D218
        public ShieldHitInfo RequestShieldHit(Unit unit, Vector3 damageSourceWorldPosition, float shieldDamage)
        {
            local_48 = f1;
            local_50 = f2;
            if ((*(0x3B09CDD) & 1) != 0) {
                f10 = f0;
                f11 = f3;
                x0 = this;
                x1 = unit;
                x19 = unit;
                x2 = damageSourceWorldPosition;
                x20 = this;
                x3 = shieldDamage;
                goto L_1D6D280;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09CDD) = 1;
            f10 = f0;
            f11 = f3;
            L_1D6D280:
            if (unit == 0) goto L_1D6D4DC;
            t1 = UnityEngine.Component.get_transform(unit);
            if (t1 == 0) {
                x0 = t1;
                goto L_1D6D4DC;
            }
            UnityEngine.Transform.get_position(t1);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f12 = f0;
                f13 = f1;
                f14 = f2;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1D6D2C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f12 = f0;
            f13 = f1;
            f14 = f2;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1D6D2C0:
            if (*(0x3B07B16) != 0) goto L_1D6D2E0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1D6D2E0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1D6D2F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1D6D2F4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1D6D4DC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0);
                goto L_1D6D4DC;
            }
            t2 = UnityEngine.Component.get_transform(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0));
            if (t2 == 0) {
                x0 = t2;
                goto L_1D6D4DC;
            }
            UnityEngine.Transform.get_position(t2);
            if (*(0x3B06710) != 0) {
                f15 = f0;
                f8 = f1;
                f9 = f2;
                goto L_1D6D348;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06710) = 1;
            f15 = f0;
            f8 = f1;
            f9 = f2;
            L_1D6D348:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1D6D368;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1D6D368:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1D6D378;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1D6D378:
            if (*(0x3B067FB) != 0) goto L_1D6D398;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1D6D398:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1D6D3AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1D6D3AC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1D6D4DC;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_PerformanceSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t3 == 0) {
                x0 = t3;
                goto L_1D6D4DC;
            }
            if (sqrt((((f14 - f9) * (f14 - f9)) + (((f12 - f15) * (f12 - f15)) + ((f13 - f8) * (f13 - f8))))) >= 0) goto L_1D6D4B8;
            t4 = Pixelfactor.IP.ShieldHitRenderer.GetPooledShieldHit(this);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t4;
                goto L_1D6D41C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t4;
            L_1D6D41C:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) {
                x0 = 0;
                goto L_1D6D4BC;
            }
            if (x21 == 0) {
                x0 = 0;
                goto L_1D6D4DC;
            }
            MEM32(x21 + 0x50) = ((this.DamageScaleMultiplier * f11) >= 0 ? ((this.DamageScaleMultiplier * f11) > this.MaxShieldHitScale ? this.MaxShieldHitScale : (this.DamageScaleMultiplier * f11)) : this.MinShieldHitScale);
            t6 = UnityEngine.Component.get_gameObject(x21);
            if (t6 == 0) {
                x0 = t6;
                goto L_1D6D4DC;
            }
            UnityEngine.GameObject.SetActive(t6, 1);
            MEM64(x21 + 0x40) = unit;
            IL2CPP_WRITE_BARRIER((x21 + 0x40), unit);
            t7 = UnityEngine.Time.get_time();
            MEM32(x21 + 0x34) = t7;
            t8 = UnityEngine.Time.get_time();
            MEM32(x21 + 0x38) = t8;
            Pixelfactor.IP.ShieldHitInfo.SetShieldHitOrientation(x21, x1);
            x0 = x21;
            goto L_1D6D4BC;
            L_1D6D4B8:
            x0 = 0;
            L_1D6D4BC:
            return x0;
            L_1D6D4DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D6D5A0 Offset: 0x1D6D5A0
        private void Update()
        {
            if ((*(0x3B09CDE) & 1) != 0) {
                x19 = this;
                goto L_1D6D5F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ShieldHitInfo>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ShieldHitInfo>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09CDE) = 1;
            L_1D6D5F0:
            if (this.pooledObjects == 0) {
                x0 = this.pooledObjects;
                goto L_1D6D6C4;
            }
            x0 = this.pooledObjects;
            x20 = 0;
            x23 = &slot(methodof(System.Collections.Generic.List<ShieldHitInfo>.get_Item()));
            x24 = &slot(typeof(UnityEngine.Object));
            L_1D6D60C:
            if (x20 >= MEM32(x0 + 0x18)) goto L_1D6D6C8;
            t1 = System.Collections.Generic.List<object>.get_Item(x0, x20);
            if (t1 == 0) {
                x0 = t1;
                goto L_1D6D6C4;
            }
            t2 = UnityEngine.Component.get_gameObject(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1D6D6C4;
            }
            t3 = UnityEngine.GameObject.get_activeSelf(t2);
            if ((t3 & 1) == 0) goto L_1D6D6B8;
            t4 = UnityEngine.Time.get_time();
            if (t4 > (MEM32(t1 + 0x34) + this.ShieldHitDuration)) {
                x21 = t1;
                goto L_1D6D688;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                f8 = (MEM32(t1 + 0x34) + this.ShieldHitDuration);
                x21 = t1;
                x22 = MEM64(t1 + 0x40);
                goto L_1D6D674;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            f8 = (MEM32(t1 + 0x34) + this.ShieldHitDuration);
            x21 = t1;
            x22 = MEM64(t1 + 0x40);
            L_1D6D674:
            t5 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t5 & 1) == 0) goto L_1D6D6A8;
            L_1D6D688:
            t6 = UnityEngine.Component.get_gameObject(x21);
            if (t6 == 0) {
                x0 = t6;
                goto L_1D6D6C4;
            }
            UnityEngine.GameObject.SetActive(t6, 0);
            goto L_1D6D6B8;
            L_1D6D6A8:
            Pixelfactor.IP.ShieldHitRenderer.UpdateShieldHitMaterial(this, x21, x2);
            L_1D6D6B8:
            if (this.pooledObjects != 0) {
                x0 = this.pooledObjects;
                x20 = (x20 + 1);
                goto L_1D6D60C;
            }
            x0 = this.pooledObjects;
            L_1D6D6C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D6D6C8:
            return;
        }

        // RVA: 0x1D6D6E0 Offset: 0x1D6D6E0
        private void UpdateShieldHitMaterial(ShieldHitInfo hitInfo, float expiryTime)
        {
            t1 = UnityEngine.Time.get_time();
            if (hitInfo == 0) goto L_1D6D8A8;
            t2 = UnityEngine.Component.get_transform(hitInfo);
            if (MEM64(hitInfo + 0x40) == 0) {
                x0 = t2;
                goto L_1D6D8A8;
            }
            t3 = UnityEngine.Component.get_transform(MEM64(hitInfo + 0x40));
            if (t3 == 0) {
                x0 = t3;
                goto L_1D6D8A8;
            }
            t4 = UnityEngine.Transform.TransformPoint(t3, 0);
            if (t2 == 0) {
                x0 = t4;
                goto L_1D6D8A8;
            }
            UnityEngine.Transform.set_position(t2, 0);
            t5 = UnityEngine.Component.get_transform(hitInfo);
            if (MEM64(hitInfo + 0x40) == 0) {
                x0 = t5;
                goto L_1D6D8A8;
            }
            t6 = UnityEngine.Component.get_transform(MEM64(hitInfo + 0x40));
            if (t6 == 0) {
                x0 = t6;
                goto L_1D6D8A8;
            }
            t7 = UnityEngine.Transform.get_rotation(t6);
            if (t5 == 0) {
                x0 = t7;
                goto L_1D6D8A8;
            }
            UnityEngine.Transform.set_rotation(t5, 0);
            t8 = UnityEngine.Component.get_transform(hitInfo);
            if (t8 == 0) {
                x0 = t8;
                goto L_1D6D8A8;
            }
            UnityEngine.Transform.set_localScale(t8, 0);
            if (MEM64(hitInfo + 0x48) == 0) {
                x0 = MEM64(hitInfo + 0x48);
                goto L_1D6D8A8;
            }
            t9 = UnityEngine.Renderer.get_material(MEM64(hitInfo + 0x48));
            if (t9 == 0) {
                x0 = t9;
                goto L_1D6D8A8;
            }
            UnityEngine.Material.set_color(t9, 0); // tail call
            return;
            L_1D6D8A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D6D4E0 Offset: 0x1D6D4E0
        private ShieldHitInfo GetPooledShieldHit()
        {
            if ((*(0x3B09CDF) & 1) != 0) {
                x19 = this;
                goto L_1D6D518;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ShieldHitInfo>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ShieldHitInfo>.get_Item()));
            *(0x3B09CDF) = 1;
            L_1D6D518:
            if (this.pooledObjects == 0) {
                x0 = this.pooledObjects;
                goto L_1D6D59C;
            }
            x0 = this.pooledObjects;
            x20 = 0;
            x21 = &slot(methodof(System.Collections.Generic.List<ShieldHitInfo>.get_Item()));
            L_1D6D52C:
            if (x20 >= MEM32(x0 + 0x18)) goto L_1D6D570;
            t1 = System.Collections.Generic.List<object>.get_Item(x0, x20);
            if (t1 == 0) {
                x0 = t1;
                goto L_1D6D59C;
            }
            t2 = UnityEngine.Component.get_gameObject(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1D6D59C;
            }
            t3 = UnityEngine.GameObject.get_activeSelf(t2);
            if ((t3 & 1) == 0) goto L_1D6D580;
            if (this.pooledObjects != 0) {
                x0 = this.pooledObjects;
                x20 = (x20 + 1);
                goto L_1D6D52C;
            }
            x0 = this.pooledObjects;
            goto L_1D6D59C;
            L_1D6D570:
            return 0;
            L_1D6D580:
            if (this.pooledObjects == 0) {
                x0 = this.pooledObjects;
                goto L_1D6D59C;
            }
            return System.Collections.Generic.List<object>.get_Item(this.pooledObjects, x20); // tail call
            L_1D6D59C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D6D8AC Offset: 0x1D6D8AC
        public void .ctor()
        {
            if ((*(0x3B09CE0) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<ShieldHitInfo>));
                goto L_1D6D8EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ShieldHitInfo>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ShieldHitInfo>));
            *(0x3B09CE0) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<ShieldHitInfo>));
            L_1D6D8EC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1D6D948;
            System.Collections.Generic.List<object>.ctor(x0);
            this.pooledObjects = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            this.DamageScaleMultiplier = 0x40a00019;
            this.ShieldHitDuration = *(0x2B417C0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1D6D948:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
