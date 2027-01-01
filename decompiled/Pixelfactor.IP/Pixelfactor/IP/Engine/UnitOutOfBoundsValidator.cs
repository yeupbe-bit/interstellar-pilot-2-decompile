// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1225
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public static class UnitOutOfBoundsValidator
    {
        // ---- Methods ----

        // RVA: 0x1F6345C Offset: 0x1F6345C
        public static void ValidateAll()
        {
            Pixelfactor.IP.Engine.UnitOutOfBoundsValidator.ValidateFleets();
            Pixelfactor.IP.Engine.UnitOutOfBoundsValidator.ValidateUnits();
            Pixelfactor.IP.Engine.UnitOutOfBoundsValidator.ValidateWormholeTargets(); // tail call
            return;
        }

        // RVA: 0x1F638C4 Offset: 0x1F638C4
        private static void ValidateWormholeTargets()
        {
            if ((*(0x3B0AE75) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F6398C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            IL2CPP_RUNTIME_CLASS_INIT("Wormhole {0} has target sector position out of bounds: {1}" /* string literal */);
            *(0x3B0AE75) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F6398C:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1F639AC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1F639AC:
            if (*(0x3B067FB) != 0) goto L_1F639CC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F639CC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F639E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F639E0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F63C08;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_1F63C08;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            x24 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            x25 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x26 = &slot(typeof(UnityEngine.Vector3));
            x27 = &slot("Wormhole {0} has target sector position out of bounds: {1}" /* string literal */);
            x28 = &slot(typeof(UnityEngine.Debug));
            L_1F63A58:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F63BA4;
            }
            if (local_18 == 0) {
                x0 = local_18;
                goto L_1F63BFC;
            }
            t3 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(local_18, 8);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F63A58;
            }
            t4 = System.Collections.Generic.HashSet<object>.GetEnumerator(t3);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t4;
            L_1F63A9C:
            t5 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1F63B2C;
            }
            if (x19 == 0) {
                x0 = t5;
                goto L_1F63B44;
            }
            if (MEM64(x19 + 0xB8) == 0) {
                x0 = MEM64(x19 + 0xB8);
                goto L_1F63B4C;
            }
            t6 = Pixelfactor.IP.Engine.Wormhole.GetTargetSectorPosition(MEM64(x19 + 0xB8));
            t7 = Pixelfactor.IP.Engine.UnitOutOfBoundsValidator.IsLocalPositionWithinBounds(t6);
            if ((t7 & 1) != 0) {
                x0 = t7;
                goto L_1F63A9C;
            }
            if (MEM64(x19 + 0xB8) == 0) {
                x0 = MEM64(x19 + 0xB8);
                goto L_1F63B54;
            }
            Pixelfactor.IP.Engine.Wormhole.GetTargetSectorPosition(MEM64(x19 + 0xB8));
            local_8 = f0;
            local_10 = f1;
            local_10 = f2;
            il2cpp_helper_0xB0EA88(MEM64(x26));
            t8 = System.String.Format(MEM64(x27), x19, x0);
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x20 = t8;
                goto L_1F63B18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x20 = t8;
            L_1F63B18:
            UnityEngine.Debug.LogWarning(x20, x19);
            goto L_1F63A9C;
            L_1F63B2C:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (0 == 0) {
                x19 = 0;
                goto L_1F63A58;
            }
            x19 = 0;
            goto L_1F63C00;
            L_1F63B44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F63BFC;
            L_1F63B4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F63BFC;
            L_1F63B54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F63BFC;
            L_1F63BA4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_1F63BB0:
            return;
            L_1F63BFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F63C00:
            il2cpp_helper_0xAF5570(x19);
            L_1F63C08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F63C2C;
            L_1F63C2C:
            if (x1 != 1) goto L_1F63C58;
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t9) == 0) goto L_1F63BB0;
            il2cpp_helper_0xAF5570(MEM64(t9));
            L_1F63C58:
            local_68 = x0;
            x19 = 0;
            goto L_1F63C68;
            L_1F63C68:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x19 != 0) goto L_1F63C80;
            _Unwind_Resume(x0);
            L_1F63C80:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F63D74 Offset: 0x1F63D74
        public static void ValidateUnit(Unit unit, float maxDistance)
        {
            if ((*(0x3B0AE76) & 1) != 0) {
                f8 = f0;
                x1 = maxDistance;
                x19 = unit;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F63DDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            IL2CPP_RUNTIME_CLASS_INIT("Unit {0} is docked but local position is very high: Local position: {1}" /* string literal */);
            *(0x3B0AE76) = 1;
            f8 = f0;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F63DDC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F63DEC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F63DEC:
            t1 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t1 & 1) == 0) goto L_1F63E20;
            if (unit == 0) {
                x0 = t1;
                goto L_1F63FAC;
            }
            if (MEM8(unit + 0x30) == 0) goto L_1F63E20;
            t2 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t2 != 0x100) goto L_1F63E38;
            L_1F63E20:
            return;
            L_1F63E38:
            t3 = Pixelfactor.IP.Engine.Unit.get_IsDocked(unit);
            t4 = UnityEngine.Component.get_transform(unit);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F63FAC;
            }
            UnityEngine.Transform.get_localPosition(t4);
            if ((t3 & 1) == 0) {
                f10 = f2;
                f11 = f0;
                f9 = f1;
                goto L_1F63F40;
            }
            if (*(0x3B067B8) != 0) {
                f10 = f2;
                f11 = f0;
                f9 = f1;
                goto L_1F63E90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B067B8) = 1;
            f10 = f2;
            f11 = f0;
            f9 = f1;
            L_1F63E90:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) goto L_1F63EA8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_1F63EA8:
            if (sqrt(((f10 * f10) + ((f11 * f11) + (f9 * f9)))) <= 0x447a0000) goto L_1F63E20;
            local_0 = f11;
            local_8 = f9;
            local_8 = f10;
            il2cpp_helper_0xB0EA88(typeof(UnityEngine.Vector3));
            t5 = System.String.Format("Unit {0} is docked but local position is very high: Local position: {1}" /* string literal */, unit, x0);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = t5;
                goto L_1F63F2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = t5;
            L_1F63F2C:
            UnityEngine.Debug.LogWarning(x20, unit);
            goto L_1F63E20;
            L_1F63F40:
            t6 = Pixelfactor.IP.Engine.UnitOutOfBoundsValidator.UnitRequiresYPositionCheck(unit);
            if (abs(f9) <= *(0x2ADDD84)) goto L_1F63F60;
            if ((t6 & 1) != 0) goto L_1F63F84;
            L_1F63F60:
            if (f10 > f8) goto L_1F63F84;
            if (f10 < 0) goto L_1F63F84;
            if (f11 > f8) goto L_1F63F84;
            if (f11 >= 0) goto L_1F63E20;
            L_1F63F84:
            Pixelfactor.IP.Engine.UnitOutOfBoundsValidator.OutputUnitOutOfBoundsError(unit, x1); // tail call
            return;
            L_1F63FAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F63FB0 Offset: 0x1F63FB0
        public static bool UnitRequiresYPositionCheck(Unit unit)
        {
            if (unit == 0) {
                x0 = unit;
                goto L_1F63FF4;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t1 > 8) {
                x0 = t1;
                goto L_1F63FE4;
            }
            if (((1 << t1) & 0x106) == 0) {
                x0 = t1;
                goto L_1F63FE4;
            }
            x0 = 1;
            goto L_1F63FEC;
            L_1F63FE4:
            x0 = (x0 == 0x10 ? 1 : 0);
            L_1F63FEC:
            return x0;
            L_1F63FF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6375C Offset: 0x1F6375C
        public static void ValidateUnits()
        {
            if ((*(0x3B0AE77) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitOutOfBoundsValidator.<>c__DisplayClass4_0));
                goto L_1F637B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.UnitOutOfBoundsValidator.<>c__DisplayClass4_0.<ValidateUnits>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitOutOfBoundsValidator.<>c__DisplayClass4_0));
            *(0x3B0AE77) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitOutOfBoundsValidator.<>c__DisplayClass4_0));
            L_1F637B0:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1F638C0;
            Pixelfactor.IP.Engine.UnitOutOfBoundsValidator.<>c__DisplayClass4_0.ctor(x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = x0;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F637E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = x0;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F637E0:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_1F63800;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_1F63800:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F63814;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F63814:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F638C0;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_1F638C0;
            }
            if (MEM64(t1 + 0x1E8) == 0) {
                x0 = t1;
                goto L_1F638C0;
            }
            MEM32(x19 + 0x10) = MEM32(MEM64(t1 + 0x1E8) + 0x20);
            if (MEM8(x21 + 0x7FB) != 0) goto L_1F63858;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_1F63858:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x21 = &slot(typeof(System.Action<Unit>));
                goto L_1F63874;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x21 = &slot(typeof(System.Action<Unit>));
            L_1F63874:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F638C0;
            System.Action<object>.ctor(x0, x19, methodof(Pixelfactor.IP.Engine.UnitOutOfBoundsValidator.<>c__DisplayClass4_0.<ValidateUnits>b__0()));
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F638C0;
            Pixelfactor.IP.Engine.EngineASX.EnumerateUnits(MEM64(MEM64(x0 + 0xB8) + 0x10), x0); // tail call
            return;
            L_1F638C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F64138 Offset: 0x1F64138
        public static float get_DefaultMaxBound()
        {
            if ((*(0x3B0AE78) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F64168;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0AE78) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F64168:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1F64178;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1F64178:
            if (*(0x3B067FB) != 0) goto L_1F64198;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F64198:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F641AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F641AC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F641DC;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_1F641DC;
            }
            if (MEM64(t1 + 0x1E8) == 0) {
                x0 = t1;
                goto L_1F641DC;
            }
            return t1;
            L_1F641DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F63470 Offset: 0x1F63470
        public static void ValidateFleets()
        {
            if ((*(0x3B0AE79) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F6350C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            *(0x3B0AE79) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F6350C:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1F6352C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1F6352C:
            if (*(0x3B067FB) != 0) {
                x20 = 0x3b06000;
                goto L_1F6354C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x20 = 0x3b06000;
            L_1F6354C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F63560;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F63560:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F636D8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458);
                goto L_1F636D8;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x23 = &slot(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            L_1F635C0:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F63678;
            }
            if (local_18 == 0) {
                x0 = t2;
                goto L_1F636C8;
            }
            if (MEM64(local_18 + 0x1A8) == 0) {
                x0 = MEM64(local_18 + 0x1A8);
                goto L_1F636CC;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(local_18 + 0x1A8));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t3;
            L_1F635FC:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F63634;
            }
            if (x19 == 0) {
                x0 = t4;
                goto L_1F6364C;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(x19) + 0x1C8))(x19, MEM64(MEM64(x19) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1F635FC;
            }
            Pixelfactor.IP.Engine.UnitOutOfBoundsValidator.ValidateFleet(x19);
            goto L_1F635FC;
            L_1F63634:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (0 == 0) {
                x19 = 0;
                goto L_1F635C0;
            }
            x19 = 0;
            goto L_1F636D0;
            L_1F6364C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F636C8;
            L_1F63678:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_1F63684:
            return;
            L_1F636C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F636CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F636D0:
            il2cpp_helper_0xAF5570(x19);
            L_1F636D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F636FC;
            L_1F636FC:
            if (x1 != 1) goto L_1F63728;
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t6) == 0) goto L_1F63684;
            il2cpp_helper_0xAF5570(MEM64(t6));
            L_1F63728:
            local_68 = x0;
            x19 = 0;
            goto L_1F63738;
            L_1F63738:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x19 != 0) goto L_1F63750;
            _Unwind_Resume(x0);
            L_1F63750:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F641E0 Offset: 0x1F641E0
        public static void ValidateFleet(Fleet fleet)
        {
            if ((*(0x3B0AE7A) & 1) != 0) {
                x19 = fleet;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F64218;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0AE7A) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F64218:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F64228;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F64228:
            if (*(0x3B067FB) != 0) goto L_1F64248;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F64248:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F6425C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F6425C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F642E4;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_1F642E4;
            }
            if (MEM64(t1 + 0x1E8) == 0) {
                x0 = t1;
                goto L_1F642E4;
            }
            if (fleet == 0) {
                x0 = t1;
                goto L_1F642E4;
            }
            t2 = UnityEngine.Component.get_transform(fleet);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F642E4;
            }
            UnityEngine.Transform.get_localPosition(t2);
            if (f2 > MEM32(MEM64(t1 + 0x1E8) + 0x20)) goto L_1F642D0;
            if (f2 < 0) goto L_1F642D0;
            if (f0 > MEM32(MEM64(t1 + 0x1E8) + 0x20)) goto L_1F642D0;
            if (f0 < 0) goto L_1F642D0;
            return;
            L_1F642D0:
            Pixelfactor.IP.Engine.UnitOutOfBoundsValidator.OutputFleetOutOfBoundsError(fleet, x1); // tail call
            return;
            L_1F642E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F642E8 Offset: 0x1F642E8
        public static void OutputFleetOutOfBoundsError(Fleet fleet, Vector3 localPosition)
        {
            if ((*(0x3B0AE7B) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x0 = fleet;
                x1 = localPosition;
                x19 = fleet;
                goto L_1F64348;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            IL2CPP_RUNTIME_CLASS_INIT("Fleet \"{0}\" out of sector {1} bounds. LocalPos: {2}" /* string literal */);
            *(0x3B0AE7B) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            L_1F64348:
            if (fleet == 0) goto L_1F643DC;
            local_0 = f10;
            local_8 = f9;
            local_8 = f8;
            il2cpp_helper_0xB0EA88(typeof(UnityEngine.Vector3));
            t1 = System.String.Format("Fleet \"{0}\" out of sector {1} bounds. LocalPos: {2}" /* string literal */, fleet, MEM64(fleet + 0x20), x0);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = t1;
                goto L_1F643B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = t1;
            L_1F643B0:
            UnityEngine.Debug.LogError(x20, fleet);
            return;
            L_1F643DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F64040 Offset: 0x1F64040
        public static void OutputUnitOutOfBoundsError(Unit unit, Vector3 localPosition)
        {
            if ((*(0x3B0AE7C) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x0 = unit;
                x1 = localPosition;
                x19 = unit;
                goto L_1F640A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            IL2CPP_RUNTIME_CLASS_INIT("Unit \"{0}\" out of sector {1} bounds. LocalPos: {2}" /* string literal */);
            *(0x3B0AE7C) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            L_1F640A0:
            if (unit == 0) goto L_1F64134;
            local_0 = f10;
            local_8 = f9;
            local_8 = f8;
            il2cpp_helper_0xB0EA88(typeof(UnityEngine.Vector3));
            t1 = System.String.Format("Unit \"{0}\" out of sector {1} bounds. LocalPos: {2}" /* string literal */, unit, MEM64(unit + 0x20), x0);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = t1;
                goto L_1F64108;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = t1;
            L_1F64108:
            UnityEngine.Debug.LogError(x20, unit);
            return;
            L_1F64134:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F63FF8 Offset: 0x1F63FF8
        public static bool IsLocalPositionWithinBounds(float maxDistance, Vector3 localPosition, bool checkYComponent = False)
        {
            if ((maxDistance & 1) == 0) goto L_1F64010;
            if (abs(f2) > *(0x2ADDD84)) goto L_1F64038;
            L_1F64010:
            if (f3 < 0) goto L_1F64038;
            if (f1 > f0) goto L_1F64038;
            if (f1 < 0) goto L_1F64038;
            return (f3 <= f0 ? 1 : 0);
            L_1F64038:
            return 0;
        }

        // RVA: 0x1F63C8C Offset: 0x1F63C8C
        public static bool IsLocalPositionWithinBounds(Vector3 localPosition)
        {
            if ((*(0x3B0AE7D) & 1) != 0) {
                f8 = f2;
                f9 = f0;
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F63CC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0AE7D) = 1;
            f8 = f2;
            f9 = f0;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F63CC8:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1F63CD8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1F63CD8:
            if (*(0x3B067FB) != 0) goto L_1F63CF8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F63CF8:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F63D0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F63D0C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F63D70;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_1F63D70;
            }
            if (MEM64(t1 + 0x1E8) == 0) {
                x0 = t1;
                goto L_1F63D70;
            }
            return ((f8 <= MEM32(MEM64(t1 + 0x1E8) + 0x20) ? 1 : 0) & ((f8 >= 0 ? 1 : 0) & ((f9 <= MEM32(MEM64(t1 + 0x1E8) + 0x20) ? 1 : 0) & (f9 >= 0 ? 1 : 0))));
            L_1F63D70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F643E0 Offset: 0x1F643E0
        public static bool IsLocalPositionWithinLowerBounds(Vector3 localPosition)
        {
            if ((*(0x3B0AE7E) & 1) != 0) {
                f8 = f2;
                f9 = f0;
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F6441C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0AE7E) = 1;
            f8 = f2;
            f9 = f0;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F6441C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1F6442C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1F6442C:
            if (*(0x3B067FB) != 0) goto L_1F6444C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F6444C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F64460;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F64460:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F644C4;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_1F644C4;
            }
            if (MEM64(t1 + 0x1E8) == 0) {
                x0 = t1;
                goto L_1F644C4;
            }
            return ((f8 <= MEM32(MEM64(t1 + 0x1E8) + 0x1C) ? 1 : 0) & ((f8 >= 0 ? 1 : 0) & ((f9 <= MEM32(MEM64(t1 + 0x1E8) + 0x1C) ? 1 : 0) & (f9 >= 0 ? 1 : 0))));
            L_1F644C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            Pixelfactor.IP.Engine.UnitOutOfBoundsValidator.<>c__DisplayClass4_0.ctor(x0); // tail call
            return x0;
        }
    }
}
