// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.UnitComponents
// TypeDefIndex: 2150
// ============================================================================
namespace Pixelfactor.IP.Engine.UnitComponents
{
    public class ProjectileTurretComponent : TurretComponent
    {
        // ---- Fields ----
        private static ProjectileTurretComponent.ProjectileClassComparer sorter; // 0x0
        public static List<ProjectileClass> projectileClassTmp; // 0x8
        private static DamageType damageType; // 0x10
        private ProjectileClass curProjectileClass; // 0x80
        public ProjectileTurretClass ProjectileTurretClass; // 0x88

        // ---- Methods ----

        // RVA: 0x2124A10 Offset: 0x2124A10
        public ProjectileClass get_CurProjectileClass()
        {
            return this.curProjectileClass;
        }

        // RVA: 0x2124A18 Offset: 0x2124A18
        public void set_CurProjectileClass(ProjectileClass value)
        {
            if ((*(0x3B0BDAB) & 1) != 0) {
                x1 = value;
                x19 = value;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2124A54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BDAB) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2124A54:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0x80);
                x21 = this.curProjectileClass;
                goto L_2124A68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0x80);
            x21 = this.curProjectileClass;
            L_2124A68:
            t1 = UnityEngine.Object.op_Inequality(x21, value);
            if ((t1 & 1) == 0) goto L_2124A98;
            MEM64(x20) = value;
            IL2CPP_WRITE_BARRIER(x20, value); // tail call
            return;
            L_2124A98:
            return;
        }

        // RVA: 0x2124AA8 Offset: 0x2124AA8
        public override bool get_UsesAmmo()
        {
            if ((*(0x3B0BDAC) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2124ADC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BDAC) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2124ADC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.curProjectileClass;
                goto L_2124AF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.curProjectileClass;
            L_2124AF0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2124B38;
            if (this.curProjectileClass == 0) {
                x0 = t1;
                goto L_2124B48;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(this.curProjectileClass + 0x38);
                goto L_2124B20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(this.curProjectileClass + 0x38);
            L_2124B20:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
            L_2124B38:
            return 0;
            L_2124B48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2124B4C Offset: 0x2124B4C
        public override int get_GetAvailableAmmoCount()
        {
            if ((*(0x3B0BDAD) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2124B80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BDAD) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2124B80:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.curProjectileClass;
                goto L_2124B94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.curProjectileClass;
            L_2124B94:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2124C00;
            if (this.curProjectileClass == 0) {
                x0 = t1;
                goto L_2124C10;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.curProjectileClass + 0x38);
                goto L_2124BC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.curProjectileClass + 0x38);
            L_2124BC4:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2124C00;
            if (MEM64(this + 0x40) == 0) {
                x0 = t2;
                goto L_2124C10;
            }
            if (this.curProjectileClass == 0) {
                x0 = t2;
                goto L_2124C10;
            }
            if (MEM64(MEM64(this + 0x40) + 0xC8) == 0) {
                x0 = MEM64(MEM64(this + 0x40) + 0xC8);
                goto L_2124C10;
            }
            return Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetCountOf(MEM64(MEM64(this + 0x40) + 0xC8), MEM64(this.curProjectileClass + 0x38)); // tail call
            L_2124C00:
            return -1;
            L_2124C10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2124C14 Offset: 0x2124C14
        public override bool get_HasRequiredAmmo()
        {
            if ((*(0x3B0BDAE) & 1) != 0) {
                x19 = this;
                goto L_2124C40;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BDAE) = 1;
            L_2124C40:
            t1 = INDIRECT_CALL(MEM64(this.sorter + 0x288))(this, MEM64(this.sorter + 0x290), x2, x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) goto L_2124CB4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.curProjectileClass;
                goto L_2124C74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.curProjectileClass;
            L_2124C74:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2124CBC;
            t3 = INDIRECT_CALL(MEM64(this.sorter + 0x298))(this, MEM64(this.sorter + 0x2A0), x2, x3, x4, x5, x6, x7);
            if (this.curProjectileClass == 0) {
                x0 = t3;
                goto L_2124CCC;
            }
            x0 = (t3 >= MEM32(this.curProjectileClass + 0x40) ? 1 : 0);
            goto L_2124CC0;
            L_2124CB4:
            x0 = 1;
            goto L_2124CC0;
            L_2124CBC:
            x0 = 0;
            L_2124CC0:
            return x0;
            L_2124CCC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2124CD0 Offset: 0x2124CD0
        protected override void onAttachedToUnit(UnitComponentHolder unit)
        {
            Pixelfactor.IP.Engine.UnitComponents.TurretComponent.onAttachedToUnit(this, unit);
            Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent.LoadSingleCompatibleProjectileClass(this);
            if (this.ProjectileTurretClass == 0) goto L_2124D28;
            if (MEM32(this.ProjectileTurretClass + 0x110) != 2) goto L_2124D1C;
            if (unit == 0) goto L_2124D28;
            MEM64(unit + 0x180) = this;
            IL2CPP_WRITE_BARRIER((unit + 0x180), this); // tail call
            return;
            L_2124D1C:
            return;
            L_2124D28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2124DDC Offset: 0x2124DDC
        protected override void onDetachedFromUnit(UnitComponentHolder unit)
        {
            if ((*(0x3B0BDAF) & 1) != 0) {
                x19 = unit;
                x20 = this;
                goto L_2124E0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BDAF) = 1;
            L_2124E0C:
            Pixelfactor.IP.Engine.UnitComponents.TurretComponent.onDetachedFromUnit(this, unit);
            if (this.ProjectileTurretClass == 0) goto L_2124E84;
            if (MEM32(this.ProjectileTurretClass + 0x110) != 2) goto L_2124E78;
            if (unit == 0) goto L_2124E84;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(unit + 0x180);
                goto L_2124E4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(unit + 0x180);
            L_2124E4C:
            t1 = UnityEngine.Object.op_Equality(x21, this);
            if ((t1 & 1) == 0) goto L_2124E78;
            MEM64((unit + 0x180)) = 0;
            IL2CPP_WRITE_BARRIER((unit + 0x180), 0); // tail call
            return;
            L_2124E78:
            return;
            L_2124E84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2124D2C Offset: 0x2124D2C
        private void LoadSingleCompatibleProjectileClass()
        {
            if ((*(0x3B0BDB0) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2124D64;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ProjectileClass>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ProjectileClass>.get_Item()));
            *(0x3B0BDB0) = 1;
            L_2124D64:
            if (this.ProjectileTurretClass == 0) goto L_2124DB4;
            if (MEM64(this.ProjectileTurretClass + 0x108) == 0) {
                x0 = MEM64(this.ProjectileTurretClass + 0x108);
                goto L_2124DB4;
            }
            if (MEM32(MEM64(this.ProjectileTurretClass + 0x108) + 0x18) != 1) goto L_2124DA8;
            t1 = System.Collections.Generic.List<object>.get_Item(MEM64(this.ProjectileTurretClass + 0x108), 0);
            Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent.set_CurProjectileClass(this, t1); // tail call
            return;
            L_2124DA8:
            return;
            L_2124DB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2124E88 Offset: 0x2124E88
        public override void RemoveAmmoForFiring()
        {
            if ((*(0x3B0BDB1) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2124EBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BDB1) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2124EBC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.curProjectileClass;
                goto L_2124ED0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.curProjectileClass;
            L_2124ED0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2124F60;
            t2 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_Unit(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_2124F6C;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(t2);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t3;
                goto L_2124F10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t3;
            L_2124F10:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_2124F60;
            t5 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_Unit(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_2124F6C;
            }
            t6 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(t5);
            if (this.curProjectileClass == 0) {
                x0 = t6;
                goto L_2124F6C;
            }
            if (t6 == 0) {
                x0 = t6;
                goto L_2124F6C;
            }
            return Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.AddToCargo(t6, MEM64(this.curProjectileClass + 0x38), (-MEM32(this.curProjectileClass + 0x40)), 0); // tail call
            L_2124F60:
            return;
            L_2124F6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2124F70 Offset: 0x2124F70
        public override bool CanUseCargoClass(CargoClass c)
        {
            if ((*(0x3B0BDB2) & 1) != 0) {
                x0 = this;
                x1 = c;
                x19 = c;
                x20 = this;
                x21 = 0x3b0b000;
                goto L_2124FD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ProjectileClass>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ProjectileClass>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ProjectileClass>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ProjectileClass>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BDB2) = 1;
            x21 = 0x3b0b000;
            L_2124FD8:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.ProjectileTurretClass == 0) goto L_21250A0;
            if (MEM64(this.ProjectileTurretClass + 0x108) == 0) {
                x0 = MEM64(this.ProjectileTurretClass + 0x108);
                goto L_21250A0;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.ProjectileTurretClass + 0x108));
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ProjectileClass>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ProjectileClass>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_212501C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2125068;
            }
            if (0 == 0) {
                x0 = t2;
                goto L_212509C;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = *(0x38);
                goto L_2125048;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = *(0x38);
            L_2125048:
            t3 = UnityEngine.Object.op_Equality(x20, c);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_212501C;
            }
            x0 = t3;
            x19 = 1;
            x20 = 4;
            goto L_2125070;
            L_2125068:
            x19 = 0;
            x20 = 5;
            L_2125070:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_212507C:
            return ((x20 == 4 ? 1 : 0) & x19);
            L_212509C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21250A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21250B0;
            L_21250B0:
            if (x1 != 1) {
                x19 = x0;
                goto L_21250E4;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) != 0) {
                x20 = MEM64(t4);
                goto L_21250EC;
            }
            x19 = 0;
            x20 = MEM64(t4);
            goto L_212507C;
            L_21250E4:
            x20 = 0;
            goto L_21250F8;
            L_21250EC:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_21250F8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_2125110;
            _Unwind_Resume(x19);
            L_2125110:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x212511C Offset: 0x212511C
        public override bool IsReadyToFire(Unit target, bool ignoreFiringArc = False)
        {
            if ((*(0x3B0BDB3) & 1) != 0) {
                x1 = target;
                x19 = target;
                x2 = ignoreFiringArc;
                x20 = ignoreFiringArc;
                x21 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_212515C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BDB3) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_212515C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = this.curProjectileClass;
                goto L_2125170;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = this.curProjectileClass;
            L_2125170:
            t1 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t1 & 1) == 0) goto L_21251A0;
            return Pixelfactor.IP.Engine.UnitComponents.TurretComponent.IsReadyToFire(this, target, (ignoreFiringArc & 1)); // tail call
            L_21251A0:
            return 0;
        }

        // RVA: 0x21251B4 Offset: 0x21251B4
        public void SelectFirstProjectileClass(bool conventionalWeaponsOnly)
        {
            if ((*(0x3B0BDB4) & 1) != 0) {
                x19 = this;
                x20 = conventionalWeaponsOnly;
                goto L_21251F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ProjectileClass>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent));
            *(0x3B0BDB4) = 1;
            L_21251F0:
            t1 = Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent.PopulateProjectileClasses(this, 1, 1, (conventionalWeaponsOnly & 1), 0);
            if (t1 < 1) goto L_2125254;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent);
                goto L_212522C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent));
            x0 = typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent);
            L_212522C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_2125268;
            }
            t2 = System.Collections.Generic.List<object>.get_Item(MEM64(MEM64(x0 + 0xB8) + 0x8), 0);
            goto L_2125258;
            L_2125254:
            L_2125258:
            Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent.set_CurProjectileClass(this, 0); // tail call
            return;
            L_2125268:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2125598 Offset: 0x2125598
        public bool TrySelectRandomConventionalProjectileClass(bool ignoreAmmo, Nullable<float> mobileTargetDistance)
        {
            if ((*(0x3B0BDB5) & 1) != 0) {
                x1 = ignoreAmmo;
                x19 = this;
                x20 = mobileTargetDistance;
                x21 = ignoreAmmo;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21255D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BDB5) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_21255D8:
            t1 = Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent.GetRandomConventionalProjectileClass(this, (ignoreAmmo & 1), mobileTargetDistance);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t1;
                goto L_2125600;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t1;
            L_2125600:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2125628;
            Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent.set_CurProjectileClass(this, x20);
            x0 = 1;
            goto L_212562C;
            L_2125628:
            x0 = 0;
            L_212562C:
            return x0;
        }

        // RVA: 0x2125744 Offset: 0x2125744
        public bool TrySelectNextProjectileClass(bool ignoreAmmo, bool conventionalWeaponsOnly)
        {
            if ((*(0x3B0BDB6) & 1) != 0) {
                x1 = ignoreAmmo;
                x19 = this;
                x2 = conventionalWeaponsOnly;
                x20 = conventionalWeaponsOnly;
                x21 = ignoreAmmo;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2125784;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BDB6) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2125784:
            t1 = Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent.GetNextProjectileClass(this, (ignoreAmmo & 1), (conventionalWeaponsOnly & 1));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t1;
                goto L_21257AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t1;
            L_21257AC:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21257D4;
            Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent.set_CurProjectileClass(this, x20);
            x0 = 1;
            goto L_21257D8;
            L_21257D4:
            x0 = 0;
            L_21257D8:
            return x0;
        }

        // RVA: 0x212526C Offset: 0x212526C
        public int PopulateProjectileClasses(bool ignoreAmmo, bool sort, bool conventionalWeaponsOnly, Nullable<float> mobileTargetDistance)
        {
            if ((*(0x3B0BDB7) & 1) != 0) {
                x1 = ignoreAmmo;
                x19 = mobileTargetDistance;
                x2 = sort;
                x21 = conventionalWeaponsOnly;
                x22 = ignoreAmmo;
                x23 = this;
                x25 = sort;
                x28 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent));
                x3 = conventionalWeaponsOnly;
                x4 = mobileTargetDistance;
                goto L_2125324;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ProjectileClass>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ProjectileClass>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ProjectileClass>.Sort()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ProjectileClass>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ProjectileClass>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent));
            *(0x3B0BDB7) = 1;
            x28 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent));
            L_2125324:
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x0 = MEM64(x28);
                goto L_2125338;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x0 = MEM64(x28);
            L_2125338:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2125594;
            MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x18) = 0;
            MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1C) + 1);
            if (MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x18) < 1) {
                x2 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x18);
                goto L_2125368;
            }
            System.Array.Clear(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x10), 0, MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x18));
            L_2125368:
            if (MEM64(this + 0x40) == 0) goto L_2125594;
            if (MEM32(local_b0 + 0xE0) != 0) {
                x24 = MEM64(MEM64(this + 0x40) + 0xC8);
                goto L_212538C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x24 = MEM64(MEM64(this + 0x40) + 0xC8);
            L_212538C:
            t1 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t1 & 1) == 0) goto L_2125550;
            local_c = sort;
            if (this.ProjectileTurretClass == 0) {
                x0 = t1;
                goto L_2125594;
            }
            f8 = (mobileTargetDistance >> 32);
            x20 = &slot(methodof(System.Collections.Generic.List<ProjectileClass>.get_Item()));
            x25 = 0;
            x8 = this.ProjectileTurretClass;
            L_21253C0:
            if (MEM64(x8 + 0x108) == 0) {
                x0 = MEM64(x8 + 0x108);
                goto L_2125594;
            }
            if (x25 >= MEM32(MEM64(x8 + 0x108) + 0x18)) goto L_2125514;
            t2 = System.Collections.Generic.List<object>.get_Item(MEM64(x8 + 0x108), x25);
            if (MEM32(local_b0 + 0xE0) != 0) {
                x26 = t2;
                goto L_21253F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x26 = t2;
            L_21253F8:
            t3 = UnityEngine.Object.op_Inequality(x26, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2125504;
            }
            if ((conventionalWeaponsOnly & 1) == 0) {
                x0 = t3;
                goto L_212541C;
            }
            if (x26 == 0) {
                x0 = t3;
                goto L_2125594;
            }
            if (MEM8(x26 + 0x30) == 0) {
                x0 = t3;
                goto L_2125504;
            }
            x0 = t3;
            L_212541C:
            if ((mobileTargetDistance & 0xff) == 0) goto L_2125434;
            if (x26 == 0) goto L_2125594;
            if (MEM32(x26 + 0x1C) < 0) goto L_2125504;
            L_2125434:
            if ((ignoreAmmo & 1) != 0) goto L_2125480;
            if (x26 == 0) goto L_2125594;
            if (MEM32(local_b0 + 0xE0) != 0) {
                x27 = MEM64(x26 + 0x38);
                goto L_2125450;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x27 = MEM64(x26 + 0x38);
            L_2125450:
            t4 = UnityEngine.Object.op_Equality(x27, 0);
            if ((t4 & 1) != 0) goto L_2125480;
            if (x24 == 0) {
                x0 = t4;
                goto L_2125594;
            }
            t5 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetCountOf(x24, MEM64(x26 + 0x38));
            if (t5 < MEM32(x26 + 0x40)) {
                x0 = t5;
                goto L_2125504;
            }
            L_2125480:
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x0 = MEM64(x28);
                goto L_2125494;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x0 = MEM64(x28);
            L_2125494:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_2125594;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_2125594;
            }
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                x9 = methodof(System.Collections.Generic.List<ProjectileClass>.Add());
                goto L_21254F0;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x18) = (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x18)) + 0x20) = x26;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x18)) + 0x20), x26);
            goto L_2125504;
            L_21254F0:
            System.Collections.Generic.List<object>.AddWithResize(x0, x26);
            L_2125504:
            if (this.ProjectileTurretClass != 0) {
                x25 = (x25 + 1);
                x8 = this.ProjectileTurretClass;
                goto L_21253C0;
            }
            goto L_2125594;
            L_2125514:
            if ((sort & 1) == 0) goto L_2125550;
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x0 = MEM64(x28);
                goto L_2125530;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x0 = MEM64(x28);
            L_2125530:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_2125594;
            }
            System.Collections.Generic.List<object>.Sort(MEM64(MEM64(x0 + 0xB8) + 0x8), MEM64(MEM64(x0 + 0xB8)));
            L_2125550:
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x0 = MEM64(x28);
                goto L_2125564;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x0 = MEM64(x28);
            L_2125564:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2125594;
            return MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x18);
            L_2125594:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x212563C Offset: 0x212563C
        public ProjectileClass GetRandomConventionalProjectileClass(bool ignoreAmmo, Nullable<float> mobileTargetDistance)
        {
            if ((*(0x3B0BDB8) & 1) != 0) {
                x1 = ignoreAmmo;
                x19 = mobileTargetDistance;
                x2 = mobileTargetDistance;
                x20 = this;
                x21 = ignoreAmmo;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2125694;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<ProjectileClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent));
            *(0x3B0BDB8) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2125694:
            t1 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_Unit(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = t1;
                goto L_21256B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = t1;
            L_21256B4:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_2125730;
            t3 = Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent.PopulateProjectileClasses(this, (ignoreAmmo & 1), 0, 1, mobileTargetDistance);
            if (t3 < 1) goto L_2125730;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent);
                x19 = t3;
                x20 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<ProjectileClass>()));
                goto L_2125710;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent));
            x0 = typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent);
            x19 = t3;
            x20 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<ProjectileClass>()));
            L_2125710:
            return Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(MEM64(MEM64(x0 + 0xB8) + 0x8), x19); // tail call
            L_2125730:
            return 0;
        }

        // RVA: 0x21259AC Offset: 0x21259AC
        public bool CanSwitchConventionalProjectileClass(bool ignoreAmmo)
        {
            if ((*(0x3B0BDB9) & 1) != 0) {
                x1 = ignoreAmmo;
                x19 = this;
                x20 = ignoreAmmo;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21259E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BDB9) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21259E8:
            t1 = Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent.GetNextProjectileClass(this, (ignoreAmmo & 1), 1);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t1;
                goto L_2125A10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t1;
            L_2125A10:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2125A54;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = this.curProjectileClass;
                goto L_2125A38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = this.curProjectileClass;
            L_2125A38:
            return UnityEngine.Object.op_Inequality(x20, x19); // tail call
            L_2125A54:
            return 0;
        }

        // RVA: 0x2125A68 Offset: 0x2125A68
        public ProjectileClass GetNextConventionalProjectileClass(bool ignoreAmmo)
        {
            return Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent.GetNextProjectileClass(this, (ignoreAmmo & 1), 1); // tail call
        }

        // RVA: 0x21257E8 Offset: 0x21257E8
        public ProjectileClass GetNextProjectileClass(bool ignoreAmmo, bool conventionalWeaponsOnly)
        {
            if ((*(0x3B0BDBA) & 1) != 0) {
                x1 = ignoreAmmo;
                x19 = this;
                x2 = conventionalWeaponsOnly;
                x20 = conventionalWeaponsOnly;
                x21 = ignoreAmmo;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_2125850;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ProjectileClass>.IndexOf()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ProjectileClass>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent));
            *(0x3B0BDBA) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_2125850:
            t1 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_Unit(this);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = t1;
                goto L_2125870;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = t1;
            L_2125870:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_2125990;
            t3 = Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent.PopulateProjectileClasses(this, (ignoreAmmo & 1), 1, (conventionalWeaponsOnly & 1), 0);
            if (t3 < 1) goto L_2125990;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent);
                x20 = t3;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent));
                goto L_21258C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent));
            x0 = typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent);
            x20 = t3;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent));
            L_21258C4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_21259A8;
            }
            t4 = System.Collections.Generic.List<object>.IndexOf(MEM64(MEM64(x0 + 0xB8) + 0x8), this.curProjectileClass);
            t5 = Pixelfactor.Maths.WrapValue((t4 + 1), 0, x20);
            if (MEM64(MEM64(MEM64(x22) + 0xB8) + 0x8) == 0) {
                x0 = t5;
                goto L_21259A8;
            }
            t6 = System.Collections.Generic.List<object>.get_Item(MEM64(MEM64(MEM64(x22) + 0xB8) + 0x8), t5);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x19 = this.curProjectileClass;
                x20 = t5;
                x21 = t6;
                x24 = &slot(methodof(System.Collections.Generic.List<ProjectileClass>.get_Item()));
                goto L_2125940;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x19 = this.curProjectileClass;
            x20 = t5;
            x21 = t6;
            x24 = &slot(methodof(System.Collections.Generic.List<ProjectileClass>.get_Item()));
            L_2125940:
            t7 = UnityEngine.Object.op_Inequality(x21, x19);
            if ((t7 & 1) == 0) goto L_2125990;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2125968;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2125968:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_21259A8;
            }
            return System.Collections.Generic.List<object>.get_Item(MEM64(MEM64(x0 + 0xB8) + 0x8), x20); // tail call
            L_2125990:
            return 0;
            L_21259A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2125A74 Offset: 0x2125A74
        protected override ActiveTurret AddActiveTurretComponent(GameObject g)
        {
            if ((*(0x3B0BDBB) & 1) != 0) {
                x0 = this;
                x1 = g;
                x19 = this;
                x20 = g;
                goto L_2125AA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<ActiveProjectileTurret>()));
            *(0x3B0BDBB) = 1;
            L_2125AA4:
            if (g == 0) goto L_2125AE0;
            t1 = UnityEngine.GameObject.AddComponent<object>(g);
            if (t1 == 0) {
                x0 = t1;
                goto L_2125AE0;
            }
            MEM64(t1 + 0x98) = this;
            IL2CPP_WRITE_BARRIER((t1 + 0x98), this);
            return t1;
            L_2125AE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2125AE4 Offset: 0x2125AE4
        private bool ShouldApplyInactiveFireDamage(Unit target)
        {
            if ((*(0x3B0BDBC) & 1) != 0) {
                x1 = target;
                x19 = target;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2125B20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BDBC) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2125B20:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.curProjectileClass;
                goto L_2125B34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.curProjectileClass;
            L_2125B34:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_2125BD0;
            if (this.ProjectileTurretClass == 0) {
                x0 = t1;
                goto L_2125BE4;
            }
            if (MEM32(this.ProjectileTurretClass + 0x110) != 3) goto L_2125BD0;
            if (target == 0) {
                x0 = t1;
                goto L_2125BE4;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_NpcPilot(target);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t2;
                goto L_2125B84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t2;
            L_2125B84:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_2125BD0;
            t4 = Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent.TargetPilotEvadesMissileWithCountermeasures(t3, target, x20);
            if ((t4 & 1) != 0) goto L_2125BC8;
            if (MEM64(target + 0x88) == 0) {
                x0 = t4;
                goto L_2125BE4;
            }
            if (MEM32(MEM64(target + 0x88) + 0x40) <= 0) goto L_2125BD0;
            t5 = Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent.TargetPilotShootsDownMissileWithPointDefence(t4, target, x2);
            if ((t5 & 1) == 0) goto L_2125BD0;
            L_2125BC8:
            x0 = 0;
            goto L_2125BD4;
            L_2125BD0:
            x0 = 1;
            L_2125BD4:
            return x0;
            L_2125BE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2125FF0 Offset: 0x2125FF0
        protected override void InactiveFire(Unit target)
        {
            if ((*(0x3B0BDBD) & 1) != 0) {
                x1 = target;
                x19 = this;
                x20 = target;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2126030;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BDBD) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2126030:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2126040;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2126040:
            t1 = UnityEngine.Object.op_Inequality(target, 0);
            if ((t1 & 1) == 0) goto L_21260F4;
            t2 = Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent.ShouldApplyInactiveFireDamage(this, target);
            if ((t2 & 1) == 0) goto L_21260F4;
            t3 = UnityEngine.Component.get_transform(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_2126144;
            }
            t4 = UnityEngine.Transform.get_position(t3);
            if (this.curProjectileClass == 0) {
                x0 = t4;
                goto L_2126144;
            }
            if (MEM8(this.curProjectileClass + 0x99) == 0) {
                x0 = t4;
                x8 = this.curProjectileClass;
                goto L_21260B4;
            }
            if (MEM64(this + 0x78) == 0) {
                x0 = t4;
                goto L_2126144;
            }
            t5 = UnityEngine.Random.Range(0, x1);
            f0 = t5;
            f1 = (MEM32(MEM64(this + 0x78) + 0xB4) * MEM32(MEM64(this + 0x78) + 0xBC));
            goto L_21260C0;
            L_21260B4:
            f0 = (float)(MEM32(x8 + 0x44));
            f1 = MEM32(x8 + 0x50);
            L_21260C0:
            if (MEM64(this + 0x40) == 0) goto L_2126144;
            if (MEM64(MEM64(this + 0x40) + 0xF8) == 0) {
                x0 = MEM64(MEM64(this + 0x40) + 0xF8);
                goto L_2126144;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(this + 0x40) + 0xF8));
            if (t6 == 0) {
                x0 = t6;
                goto L_2126144;
            }
            Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent.ApplyDamageWhenInactive(this, target, x2, x3);
            L_21260F4:
            t7 = INDIRECT_CALL(MEM64(this.sorter + 0x288))(this, MEM64(this.sorter + 0x290), x2, x3, x4, x5, x6, x7);
            if ((t7 & 1) == 0) goto L_2126130;
            goto MEM64(this.sorter + 0x2D8); // indirect jump / switch
            L_2126130:
            return;
            L_2126144:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2125F04 Offset: 0x2125F04
        private bool TargetPilotShootsDownMissileWithPointDefence(Unit target, NpcPilot targetPilot)
        {
            if ((*(0x3B0BDBE) & 1) != 0) {
                x0 = this;
                x1 = target;
                x19 = target;
                x2 = targetPilot;
                goto L_2125F34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BDBE) = 1;
            L_2125F34:
            if (target == 0) goto L_2125FEC;
            if (MEM64(target + 0x88) == 0) goto L_2125FEC;
            t1 = UnityEngine.Random.get_value();
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f8 = t1;
                f9 = MEM32(MEM64(target + 0x88) + 0x40);
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2125F68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f8 = t1;
            f9 = MEM32(MEM64(target + 0x88) + 0x40);
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2125F68:
            if (*(0x3B067FB) != 0) goto L_2125F88;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2125F88:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_2125F9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_2125F9C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2125FEC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_2125FEC;
            if (f8 >= 0) {
                x8 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158);
                goto L_2125FCC;
            }
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x128) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x128) + 1);
            x0 = 1;
            goto L_2125FDC;
            L_2125FCC:
            MEM32(x8 + 0x12C) = (MEM32(x8 + 0x12C) + 1);
            x0 = 0;
            L_2125FDC:
            return x0;
            L_2125FEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2125BE8 Offset: 0x2125BE8
        private bool TargetPilotEvadesMissileWithCountermeasures(Unit target, NpcPilot targetPilot)
        {
            if ((*(0x3B0BDBF) & 1) != 0) {
                x0 = this;
                x1 = target;
                x19 = targetPilot;
                x2 = targetPilot;
                x20 = target;
                goto L_2125C38;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponent<Countermeasure>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BDBF) = 1;
            L_2125C38:
            if (target == 0) goto L_2125ECC;
            if (MEM64(target + 0x88) == 0) goto L_2125ECC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(target + 0x88) + 0x180);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2125C60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(target + 0x88) + 0x180);
            x21 = &slot(typeof(UnityEngine.Object));
            L_2125C60:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) != 0) goto L_2125CB8;
            if (x20 == 0) {
                x0 = t1;
                goto L_2125ECC;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x2E8))(x20, MEM64(MEM64(x20) + 0x2F0), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) goto L_2125CB8;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x80);
                goto L_2125CA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(x20 + 0x80);
            L_2125CA4:
            t3 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t3 & 1) == 0) goto L_2125CD0;
            L_2125CB8:
            x0 = 0;
            L_2125CBC:
            return x0;
            L_2125CD0:
            t4 = Pixelfactor.IP.Engine.UnitComponents.TurretComponent.Fire(x20, 0);
            if (x21 == 0) {
                x0 = t4;
                x20 = 0x3b06000;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2125DE8;
            }
            if (MEM64(x21 + 0x90) == 0) {
                x0 = MEM64(x21 + 0x90);
                x20 = 0x3b06000;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2125DEC;
            }
            t5 = UnityEngine.GameObject.GetComponent<object>(MEM64(x21 + 0x90));
            if (t5 == 0) {
                x0 = t5;
                x20 = 0x3b06000;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2125DF0;
            }
            if (MEM64(t5 + 0x28) == 0) {
                x0 = t5;
                x20 = 0x3b06000;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2125DF4;
            }
            t6 = UnityEngine.Random.get_value();
            if (targetPilot == 0) {
                x20 = 0x3b06000;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2125DF8;
            }
            if (MEM64(targetPilot + 0xE0) == 0) {
                x20 = 0x3b06000;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2125DFC;
            }
            if (t6 >= 0) {
                x20 = 0x3b06000;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2125E64;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = 0x3b06000;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2125D90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = 0x3b06000;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2125D90:
            if (MEM8(x20 + 0x7FB) != 0) goto L_2125DAC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x20 + 0x7FB) = 1;
            L_2125DAC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2125DC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2125DC0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2125E00;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_2125E04;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x130) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x130) + 1);
            x0 = 1;
            goto L_2125CBC;
            L_2125DE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2125DEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2125DF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2125DF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2125DF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2125DFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2125E00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2125E04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2125E2C;
            L_2125E2C:
            if (x1 != 1) {
                x19 = x0;
                goto L_2125EF8;
            }
            t7 = __cxa_begin_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(object));
            il2cpp_helper_0xB0EEE4(x0);
            if ((x0 & 1) == 0) {
                x19 = t7;
                goto L_2125ED0;
            }
            __cxa_end_catch(x0);
            x19 = t7;
            L_2125E64:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2125E74;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2125E74:
            if (MEM8(x20 + 0x7FB) != 0) goto L_2125E90;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x20 + 0x7FB) = 1;
            L_2125E90:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2125EA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2125EA4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2125ECC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_2125ECC;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x134) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x134) + 1);
            x0 = 0;
            goto L_2125CBC;
            L_2125ECC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2125ED0:
            t8 = __cxa_allocate_exception(8);
            MEM64(t8) = MEM64(x19);
            t9 = __cxa_throw(t8);
            __cxa_end_catch(t9);
            x19 = t9;
            L_2125EF8:
            t10 = _Unwind_Resume(x19);
            il2cpp_helper_0x8B290C(t10);
        }

        // RVA: 0x212617C Offset: 0x212617C
        private void ApplyDamageWhenInactive(Unit target, ref Vector3 sourePosition, float damage)
        {
            if ((*(0x3B0BDC0) & 1) != 0) {
                f8 = f0;
                x1 = target;
                x19 = this;
                x2 = sourePosition;
                x20 = target;
                x3 = damage;
                goto L_2126200;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(float));
            IL2CPP_RUNTIME_CLASS_INIT("Applying damage {0} to {1}" /* string literal */);
            *(0x3B0BDC0) = 1;
            f8 = f0;
            L_2126200:
            if (f8 <= 0) goto L_2126478;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = this.curProjectileClass;
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_2126224;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = this.curProjectileClass;
            x24 = &slot(typeof(UnityEngine.Object));
            L_2126224:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_2126478;
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_2126250;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            x22 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_2126250:
            t2 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t2 & 1) == 0) {
                x23 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent));
                goto L_21262C8;
            }
            local_8 = f8;
            il2cpp_helper_0xB0EA88(typeof(float));
            t3 = System.String.Format("Applying damage {0} to {1}" /* string literal */, x0, target);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = t3;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent));
                goto L_21262B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = t3;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent));
            L_21262B4:
            Pixelfactor.IP.LogWrapper.Log(x22, this, 3);
            L_21262C8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_21262DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_21262DC:
            if (MEM64(this + 0x40) == 0) goto L_2126498;
            if (MEM64(MEM64(this + 0x40) + 0xF8) == 0) goto L_2126498;
            t4 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(this + 0x40) + 0xF8));
            if (t4 == 0) {
                x0 = t4;
                goto L_2126498;
            }
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = t4;
                goto L_2126498;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x10) = (MEM32(t4 + 0x428) * f8);
            if (x21 == 0) {
                x0 = t4;
                goto L_2126498;
            }
            if (MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10) == 0) {
                x0 = t4;
                goto L_2126498;
            }
            MEM32(MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10) + 0x14) = MEM32(x21 + 0x84);
            MEM32(MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10) + 0x18) = MEM32(x21 + 0x9C);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2126350;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2126350:
            if (*(0x3B07B16) != 0) goto L_2126370;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_2126370:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2126384;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2126384:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2126498;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_2126498;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) == 0) goto L_2126498;
            if (MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) + 0x18) == 0) goto L_2126478;
            if (target == 0) goto L_2126498;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(target + 0x90);
                goto L_21263C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(target + 0x90);
            L_21263C0:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) goto L_2126478;
            t6 = UnityEngine.Component.get_transform(this);
            if (t6 == 0) {
                x0 = t6;
                goto L_2126498;
            }
            UnityEngine.Transform.get_position(t6);
            t7 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_Faction(this);
            t8 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_Unit(this);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x19 = t8;
                x20 = MEM64(target + 0x90);
                x21 = t7;
                x8 = MEM64(x23);
                goto L_212642C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x19 = t8;
            x20 = MEM64(target + 0x90);
            x21 = t7;
            x8 = MEM64(x23);
            L_212642C:
            t9 = UnityEngine.Random.Range(0, 6);
            if (x20 == 0) {
                x0 = t9;
                goto L_2126498;
            }
            Pixelfactor.IP.Engine.DestructableUnit.ApplyDamage(x20, x21, x19, MEM64(MEM64(x8 + 0xB8) + 0x10), 0, t9, 0);
            L_2126478:
            return;
            L_2126498:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2124DB8 Offset: 0x2124DB8
        public bool get_IsCountermeasureTurret()
        {
            if (this.ProjectileTurretClass == 0) {
                x0 = this;
                goto L_2124DD8;
            }
            return (MEM32(this.ProjectileTurretClass + 0x110) == 2 ? 1 : 0);
            L_2124DD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x212649C Offset: 0x212649C
        public void .ctor()
        {
            MEM8(this + 0x20) = 1;
            MEM32(this + 0x30) = 0x3f800000;
            MEM32(this + 0x38) = 0x3f800000;
            MEM8(this + 0x48) = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x21264BC Offset: 0x21264BC
        private static void .cctor()
        {
            if ((*(0x3B0BDC1) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent.ProjectileClassComparer));
                goto L_212651C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.DamageType));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ProjectileClass>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ProjectileClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent.ProjectileClassComparer));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent));
            *(0x3B0BDC1) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent.ProjectileClassComparer));
            L_212651C:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_21265D4;
            System.Object.ctor(x0);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent) + 0xB8), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ProjectileClass>));
            if (x0 == 0) goto L_21265D4;
            System.Collections.Generic.List<object>.ctor(x0, 0x14);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent) + 0xB8) + 0x8), x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.DamageType));
            if (x0 == 0) goto L_21265D4;
            Pixelfactor.IP.Engine.DamageType.ctor(x0);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent) + 0xB8) + 0x10), x0); // tail call
            return;
            L_21265D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
