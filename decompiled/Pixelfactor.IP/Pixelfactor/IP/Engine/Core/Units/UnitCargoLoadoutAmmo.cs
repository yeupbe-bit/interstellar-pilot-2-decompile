// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Core.Units
// TypeDefIndex: 2187
// ============================================================================
namespace Pixelfactor.IP.Engine.Core.Units
{
    public class UnitCargoLoadoutAmmo : MonoBehaviour
    {
        // ---- Fields ----
        public bool AutoApply; // 0x18
        private Unit unit; // 0x20
        public bool IgnoreBayCapacity; // 0x28
        public float LoadoutMultiplier; // 0x2C

        // ---- Methods ----

        // RVA: 0x2131CAC Offset: 0x2131CAC
        private void Awake()
        {
            if ((*(0x3B0BE2A) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponentInParent<Unit>()));
                goto L_2131CE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentInParent<Unit>()));
            *(0x3B0BE2A) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponentInParent<Unit>()));
            L_2131CE0:
            t1 = UnityEngine.Component.GetComponentInParent<object>(this);
            this.unit = t1;
            IL2CPP_WRITE_BARRIER((this + 0x20), t1); // tail call
            return;
        }

        // RVA: 0x2131D04 Offset: 0x2131D04
        private void Update()
        {
            if ((*(0x3B0BE2B) & 1) != 0) {
                x19 = this;
                goto L_2131D3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BE2B) = 1;
            L_2131D3C:
            if (this.AutoApply == 0) goto L_2131DA4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
                goto L_2131D60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
            L_2131D60:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2131DA4;
            Pixelfactor.IP.Engine.Core.Units.UnitCargoLoadoutAmmo.Apply(this, this.unit);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) goto L_2131D90;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            L_2131D90:
            UnityEngine.Object.Destroy(this); // tail call
            return;
            L_2131DA4:
            return;
        }

        // RVA: 0x2131DB0 Offset: 0x2131DB0
        public void Apply(Unit unit)
        {
            if ((*(0x3B0BE2C) & 1) != 0) {
                x1 = unit;
                x19 = this;
                x20 = unit;
                x27 = &slot(typeof(UnityEngine.Object));
                goto L_2131E90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ProjectileClass>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ProjectileClass>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ProjectileClass>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ProjectileClass>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: Not attached to a gameobject with a unit" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0}: Not attached to a unit with a cargo bay" /* string literal */);
            *(0x3B0BE2C) = 1;
            x27 = &slot(typeof(UnityEngine.Object));
            L_2131E90:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x27) + 0xE0) != 0) goto L_2131EB0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_2131EB0:
            t1 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t1 & 1) == 0) {
                x22 = &slot(typeof(UnityEngine.Debug));
                goto L_2132100;
            }
            if (unit == 0) {
                x0 = t1;
                goto L_213214C;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(unit);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x21 = t2;
                x22 = &slot(typeof(UnityEngine.Debug));
                goto L_2131EF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x21 = t2;
            x22 = &slot(typeof(UnityEngine.Debug));
            L_2131EF4:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_21321C0;
            if (MEM64(unit + 0x88) == 0) {
                x0 = t3;
                goto L_213214C;
            }
            if (MEM64(MEM64(unit + 0x88) + 0x178) == 0) {
                x0 = MEM64(MEM64(unit + 0x88) + 0x178);
                goto L_213214C;
            }
            t4 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(unit + 0x88) + 0x178));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t4;
            x21 = &slot(typeof(System.Math));
            x23 = 0x7f800000;
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<ProjectileClass>.MoveNext()));
            x26 = -0x80000000;
            x28 = 0x3b07000;
            L_2131F60:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_213210C;
            }
            if (local_18 == 0) {
                x0 = t5;
                goto L_2131F60;
            }
            if (MEM8(MEM64(local_18) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent) + 0x12C)) {
                x0 = t5;
                goto L_2131F60;
            }
            if (MEM64((MEM64(MEM64(local_18) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent)) {
                x0 = t5;
                goto L_2131F60;
            }
            if (MEM64(local_18 + 0x88) == 0) {
                x0 = t5;
                goto L_2132150;
            }
            if (MEM64(MEM64(local_18 + 0x88) + 0x108) == 0) {
                x0 = MEM64(MEM64(local_18 + 0x88) + 0x108);
                goto L_2132154;
            }
            t6 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(local_18 + 0x88) + 0x108));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t6;
            L_2131FE0:
            t7 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_2132094;
            }
            if (x24 == 0) {
                x0 = t7;
                goto L_21320B4;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x22 = MEM64(x24 + 0x38);
                goto L_213200C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x22 = MEM64(x24 + 0x38);
            L_213200C:
            t8 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_2131FE0;
            }
            if (MEM8(x28 + 0x29D) != 0) {
                f8 = this.LoadoutMultiplier;
                f9 = MEM32(x24 + 0x58);
                goto L_2132040;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x28 + 0x29D) = 1;
            f8 = this.LoadoutMultiplier;
            f9 = MEM32(x24 + 0x58);
            L_2132040:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2132050;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2132050:
            t9 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(unit);
            if (t9 == 0) {
                x0 = t9;
                goto L_21320BC;
            }
            t10 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.AddToCargo(t9, MEM64(x24 + 0x38), (((int)((f8 * (float)(f9)))) == x23 ? x26 : x8), 1);
            x0 = t10;
            goto L_2131FE0;
            L_2132094:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (0 == 0) {
                x24 = 0;
                goto L_2131F60;
            }
            x24 = 0;
            goto L_2132158;
            L_21320B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_213214C;
            L_21320BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_213214C;
            L_2132100:
            x8 = &slot("{0}: Not attached to a gameobject with a unit" /* string literal */);
            goto L_21321C8;
            L_213210C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            goto L_21321FC;
            L_213214C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2132150:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2132154:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2132158:
            il2cpp_helper_0xAF5570(x24);
            goto L_2132180;
            L_2132180:
            local_0 = x0;
            if (x1 != 1) goto L_2132220;
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t11) != 0) {
                x20 = MEM64(t11);
                goto L_2132228;
            }
            x22 = &slot(typeof(UnityEngine.Debug));
            L_21321C0:
            x8 = &slot("{0}: Not attached to a unit with a cargo bay" /* string literal */);
            L_21321C8:
            t13 = System.String.Format(MEM64(x8), this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = t13;
                goto L_21321F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = t13;
            L_21321F0:
            UnityEngine.Debug.LogWarning(x19);
            L_21321FC:
            return;
            L_2132220:
            x20 = 0;
            goto L_2132234;
            L_2132228:
            il2cpp_helper_0xAF5570(x20);
            local_0 = x0;
            L_2132234:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x20 != 0) goto L_2132254;
            _Unwind_Resume(x0);
            L_2132254:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2132260 Offset: 0x2132260
        public void .ctor()
        {
            this.AutoApply = 1;
            this.IgnoreBayCapacity = 1;
            this.LoadoutMultiplier = 0x3f800000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
