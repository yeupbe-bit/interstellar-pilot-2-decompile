// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Testing
// TypeDefIndex: 946
// ============================================================================
namespace Pixelfactor.IP.Testing
{
    public class DamageTestHelper
    {
        // ---- Methods ----

        // RVA: 0x1EBF844 Offset: 0x1EBF844
        public static void SetRandomComponentHealth()
        {
            if ((*(0x3B0A815) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EBF874;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A815) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EBF874:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1EBF884;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1EBF884:
            if (*(0x3B067FB) != 0) goto L_1EBF8A4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EBF8A4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1EBF8B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1EBF8B8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EBF8D8;
            }
            Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            Pixelfactor.IP.Testing.DamageTestHelper.SetUnitRandomComponentHealth(x0); // tail call
            return;
            L_1EBF8D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBF8DC Offset: 0x1EBF8DC
        public static void SetUnitRandomComponentHealth(Unit unit)
        {
            if ((*(0x3B0A816) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_1EBF934;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBase>.GetEnumerator()));
            *(0x3B0A816) = 1;
            L_1EBF934:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (unit == 0) goto L_1EBF9D4;
            if (MEM64(unit + 0x88) == 0) goto L_1EBF9D4;
            if (MEM64(MEM64(unit + 0x88) + 0x190) == 0) {
                x0 = MEM64(MEM64(unit + 0x88) + 0x190);
                goto L_1EBF9D4;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(unit + 0x88) + 0x190));
            f8 = *(0x2ADDC4C);
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.MoveNext()));
            L_1EBF97C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1EBF9B0;
            }
            t3 = UnityEngine.Random.get_value();
            if (unit == 0) goto L_1EBF9D0;
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.set_HealthNormalized(unit, 0);
            goto L_1EBF97C;
            L_1EBF9B0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1EBF9BC:
            return;
            L_1EBF9D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EBF9D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1EBF9E0;
            L_1EBF9E0:
            if (x1 != 1) {
                x19 = x0;
                goto L_1EBFA1C;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_1EBF9BC;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x19 = x0;
            L_1EBFA1C:
            x20 = 0;
            goto L_1EBFA28;
            L_1EBFA28:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1EBFA48;
            _Unwind_Resume(x19);
            L_1EBFA48:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1EBFA54 Offset: 0x1EBFA54
        public static void DamagePlayerComponentsSeverely()
        {
            if ((*(0x3B0A817) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EBFA84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A817) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EBFA84:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1EBFA94;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1EBFA94:
            if (*(0x3B067FB) != 0) goto L_1EBFAB4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EBFAB4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1EBFAC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1EBFAC8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EBFAE8;
            }
            Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            Pixelfactor.IP.Testing.DamageTestHelper.DamageUnitComponentsSeverely(x0); // tail call
            return;
            L_1EBFAE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBFAEC Offset: 0x1EBFAEC
        public static void DamageUnitComponentsSeverely(Unit unit)
        {
            if ((*(0x3B0A818) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_1EBFB44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBase>.GetEnumerator()));
            *(0x3B0A818) = 1;
            L_1EBFB44:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (unit == 0) goto L_1EBFBE8;
            if (MEM64(unit + 0x88) == 0) goto L_1EBFBE8;
            if (MEM64(MEM64(unit + 0x88) + 0x190) == 0) {
                x0 = MEM64(MEM64(unit + 0x88) + 0x190);
                goto L_1EBFBE8;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(unit + 0x88) + 0x190));
            f8 = *(0x2ADDD84);
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.MoveNext()));
            L_1EBFB8C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1EBFBC4;
            }
            if (unit == 0) {
                x0 = t2;
                goto L_1EBFBE4;
            }
            t3 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_HealthNormalized(unit);
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.set_HealthNormalized(unit, 0);
            goto L_1EBFB8C;
            L_1EBFBC4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1EBFBD0:
            return;
            L_1EBFBE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EBFBE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1EBFBF4;
            L_1EBFBF4:
            if (x1 != 1) {
                x19 = x0;
                goto L_1EBFC30;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_1EBFBD0;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x19 = x0;
            L_1EBFC30:
            x20 = 0;
            goto L_1EBFC3C;
            L_1EBFC3C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1EBFC5C;
            _Unwind_Resume(x19);
            L_1EBFC5C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1EBFC68 Offset: 0x1EBFC68
        public static void RestoreComponentHealth(Unit unit)
        {
            if ((*(0x3B0A819) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_1EBFCC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBase>.GetEnumerator()));
            *(0x3B0A819) = 1;
            L_1EBFCC0:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (unit == 0) goto L_1EBFD50;
            if (MEM64(unit + 0x88) == 0) goto L_1EBFD50;
            if (MEM64(MEM64(unit + 0x88) + 0x190) == 0) {
                x0 = MEM64(MEM64(unit + 0x88) + 0x190);
                goto L_1EBFD50;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(unit + 0x88) + 0x190));
            f8 = ?;
            x0 = t1;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.Dispose()));
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.MoveNext()));
            L_1EBFD04:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1EBFD2C;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_1EBFD4C;
            }
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.set_HealthNormalized(0, 0);
            goto L_1EBFD04;
            L_1EBFD2C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1EBFD38:
            return;
            L_1EBFD4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EBFD50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1EBFD5C;
            L_1EBFD5C:
            if (x1 != 1) {
                x19 = x0;
                goto L_1EBFD98;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_1EBFD38;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x19 = x0;
            L_1EBFD98:
            x20 = 0;
            goto L_1EBFDA4;
            L_1EBFDA4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1EBFDC4;
            _Unwind_Resume(x19);
            L_1EBFDC4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1EBFDD0 Offset: 0x1EBFDD0
        public static void SetUnitRandomHullHealth(Unit unit)
        {
            if ((*(0x3B0A81A) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_1EBFE28;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBase>.GetEnumerator()));
            *(0x3B0A81A) = 1;
            L_1EBFE28:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (unit == 0) goto L_1EBFED0;
            if (MEM64(unit + 0x88) == 0) goto L_1EBFED0;
            if (MEM64(MEM64(unit + 0x88) + 0x190) == 0) {
                x0 = MEM64(MEM64(unit + 0x88) + 0x190);
                goto L_1EBFED0;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(unit + 0x88) + 0x190));
            f8 = *(0x2ADDC5C);
            f9 = ?;
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.MoveNext()));
            L_1EBFE74:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1EBFEAC;
            }
            UnityEngine.Random.Range(0, x1);
            if (unit == 0) goto L_1EBFECC;
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.set_HealthNormalized(unit, 0);
            goto L_1EBFE74;
            L_1EBFEAC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1EBFEB8:
            return;
            L_1EBFECC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EBFED0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1EBFEDC;
            L_1EBFEDC:
            if (x1 != 1) {
                x19 = x0;
                goto L_1EBFF18;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_1EBFEB8;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x19 = x0;
            L_1EBFF18:
            x20 = 0;
            goto L_1EBFF24;
            L_1EBFF24:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1EBFF44;
            _Unwind_Resume(x19);
            L_1EBFF44:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1EBFF50 Offset: 0x1EBFF50
        public static void RestorePlayerUnitHull()
        {
            if ((*(0x3B0A81B) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EBFF80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A81B) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EBFF80:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1EBFF90;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1EBFF90:
            if (*(0x3B067FB) != 0) goto L_1EBFFB0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EBFFB0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1EBFFC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1EBFFC4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EBFFE4;
            }
            Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            Pixelfactor.IP.Testing.DamageTestHelper.RestoreHull(x0); // tail call
            return;
            L_1EBFFE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EC000C Offset: 0x1EC000C
        public static void DamagePlayerUnitHullSeverely()
        {
            if ((*(0x3B0A81C) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EC003C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A81C) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EC003C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1EC004C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1EC004C:
            if (*(0x3B067FB) != 0) goto L_1EC006C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EC006C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1EC0080;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1EC0080:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EC00A0;
            }
            Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            Pixelfactor.IP.Testing.DamageTestHelper.DamageUnitHullSeverely(x0); // tail call
            return;
            L_1EC00A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EC00A4 Offset: 0x1EC00A4
        public static void DamageUnitHullSeverely(Unit unit)
        {
            if (unit == 0) {
                x0 = unit;
                goto L_1EC00DC;
            }
            if (MEM64(unit + 0x90) == 0) goto L_1EC00DC;
            t1 = Pixelfactor.IP.Engine.DestructableUnit.get_HealthNormalized(MEM64(unit + 0x90));
            Pixelfactor.IP.Engine.DestructableUnit.set_HealthNormalized(MEM64(unit + 0x90), 0); // tail call
            return;
            L_1EC00DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBFFE8 Offset: 0x1EBFFE8
        public static void RestoreHull(Unit unit)
        {
            if (unit == 0) {
                x0 = unit;
                goto L_1EC0008;
            }
            if (MEM64(unit + 0x90) == 0) {
                x0 = MEM64(unit + 0x90);
                goto L_1EC0008;
            }
            Pixelfactor.IP.Engine.DestructableUnit.set_HealthNormalized(MEM64(unit + 0x90), 0); // tail call
            return;
            L_1EC0008:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EC00E0 Offset: 0x1EC00E0
        public static void RestorePlayerUnitShieldAndHull()
        {
            if ((*(0x3B0A81D) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EC0110;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A81D) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EC0110:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1EC0120;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1EC0120:
            if (*(0x3B067FB) != 0) goto L_1EC0140;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EC0140:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1EC0154;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1EC0154:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EC0174;
            }
            Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            Pixelfactor.IP.Testing.DamageTestHelper.FullyRestoreUnitHealth(x0); // tail call
            return;
            L_1EC0174:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EC025C Offset: 0x1EC025C
        public static void RestorePlayerUnitComponentHealth()
        {
            if ((*(0x3B0A81E) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EC028C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A81E) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EC028C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1EC029C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1EC029C:
            if (*(0x3B067FB) != 0) goto L_1EC02BC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EC02BC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1EC02D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1EC02D0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EC02F0;
            }
            Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            Pixelfactor.IP.Testing.DamageTestHelper.RestoreComponentHealth(x0); // tail call
            return;
            L_1EC02F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EC0178 Offset: 0x1EC0178
        public static void FullyRestoreUnitHealth(Unit unit)
        {
            if ((*(0x3B0A81F) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_1EC01A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A81F) = 1;
            L_1EC01A4:
            if (unit == 0) goto L_1EC0258;
            if (MEM64(unit + 0x90) == 0) {
                x0 = MEM64(unit + 0x90);
                goto L_1EC0258;
            }
            Pixelfactor.IP.Engine.DestructableUnit.set_HealthNormalized(MEM64(unit + 0x90), 0);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(unit + 0x88);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1EC01D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(unit + 0x88);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1EC01D8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1EC024C;
            if (MEM64(unit + 0x88) == 0) {
                x0 = t1;
                goto L_1EC0258;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(unit + 0x88) + 0x158);
                goto L_1EC0208;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(unit + 0x88) + 0x158);
            L_1EC0208:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1EC0234;
            if (MEM64(unit + 0x88) == 0) {
                x0 = t2;
                goto L_1EC0258;
            }
            if (MEM64(MEM64(unit + 0x88) + 0x158) == 0) {
                x0 = MEM64(MEM64(unit + 0x88) + 0x158);
                goto L_1EC0258;
            }
            Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.RechargeAllFull(MEM64(MEM64(unit + 0x88) + 0x158));
            L_1EC0234:
            if (MEM64(unit + 0x88) == 0) {
                x0 = MEM64(unit + 0x88);
                goto L_1EC0258;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.RestoreComponentsHealth(MEM64(unit + 0x88)); // tail call
            return;
            L_1EC024C:
            return;
            L_1EC0258:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EC02F4 Offset: 0x1EC02F4
        public static void SetPlayerShieldRandomCharge()
        {
            if ((*(0x3B0A820) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EC0324;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A820) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EC0324:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1EC0334;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1EC0334:
            if (*(0x3B067FB) != 0) goto L_1EC0354;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EC0354:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1EC0368;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1EC0368:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EC0388;
            }
            Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            Pixelfactor.IP.Testing.DamageTestHelper.SetUnitShieldRandomCharge(x0); // tail call
            return;
            L_1EC0388:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EC03E0 Offset: 0x1EC03E0
        public static void Deplete(Unit unit)
        {
            if ((*(0x3B0A821) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_1EC040C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A821) = 1;
            L_1EC040C:
            if (unit == 0) goto L_1EC046C;
            if (MEM64(unit + 0x88) == 0) goto L_1EC046C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = MEM64(MEM64(unit + 0x88) + 0x158);
                goto L_1EC0434;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = MEM64(MEM64(unit + 0x88) + 0x158);
            L_1EC0434:
            t1 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t1 & 1) == 0) goto L_1EC0460;
            if (x19 == 0) {
                x0 = t1;
                goto L_1EC046C;
            }
            Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.DepleteAllShields(x19); // tail call
            return;
            L_1EC0460:
            return;
            L_1EC046C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EC038C Offset: 0x1EC038C
        public static void SetUnitShieldRandomCharge(Unit unit)
        {
            if (unit == 0) {
                x0 = unit;
                goto L_1EC03DC;
            }
            if (MEM64(unit + 0x88) == 0) goto L_1EC03DC;
            x19 = MEM64(MEM64(unit + 0x88) + 0x158);
            x20 = 0;
            L_1EC03A8:
            UnityEngine.Random.get_value();
            if (x19 == 0) goto L_1EC03DC;
            Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.SetNormalizedShieldPoints(x19, x20, 0);
            if ((x20 + 1) != 6) {
                x20 = (x20 + 1);
                goto L_1EC03A8;
            }
            return;
            L_1EC03DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EC0470 Offset: 0x1EC0470
        public static void DamagePlayerShieldSeverely()
        {
            if ((*(0x3B0A822) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EC04A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A822) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EC04A0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1EC04B0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1EC04B0:
            if (*(0x3B067FB) != 0) goto L_1EC04D0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EC04D0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1EC04E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1EC04E4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EC0504;
            }
            Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            Pixelfactor.IP.Testing.DamageTestHelper.DamageUnitShieldSeverely(x0); // tail call
            return;
            L_1EC0504:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EC0508 Offset: 0x1EC0508
        public static void DamageUnitShieldSeverely(Unit unit)
        {
            if (unit == 0) {
                x0 = unit;
                goto L_1EC0574;
            }
            if (MEM64(unit + 0x88) == 0) goto L_1EC0574;
            if (MEM64(MEM64(unit + 0x88) + 0x158) == 0) goto L_1EC0574;
            f8 = *(0x2ADDD84);
            x19 = MEM64(MEM64(unit + 0x88) + 0x158);
            x20 = 0;
            L_1EC0534:
            t1 = Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.GetShieldPoints(x19, x20);
            Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.SetShieldsPoints(x19, x20, 0);
            if ((x20 + 1) != 6) {
                x20 = (x20 + 1);
                goto L_1EC0534;
            }
            return;
            L_1EC0574:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EC0578 Offset: 0x1EC0578
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
