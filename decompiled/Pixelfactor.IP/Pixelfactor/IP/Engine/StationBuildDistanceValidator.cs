// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1418
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class StationBuildDistanceValidator : MonoBehaviour
    {
        // ---- Methods ----

        // RVA: 0x1FE4310 Offset: 0x1FE4310
        public void Validate()
        {
            if ((*(0x3B0B356) & 1) != 0) {
                x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FE4420;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Collider>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(object[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(float));
            IL2CPP_RUNTIME_CLASS_INIT("Station {0} too close to {1}. Distance: {2}" /* string literal */);
            *(0x3B0B356) = 1;
            x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FE4420:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_1FE4440;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1FE4440:
            if (*(0x3B067FB) != 0) goto L_1FE4460;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FE4460:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_1FE4474;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_1FE4474:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FE4B2C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_1FE4B2C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x26 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x27 = &slot(typeof(UnityEngine.Object));
            x28 = &slot(methodof(UnityEngine.Component.GetComponent<Unit>()));
            L_1FE44D4:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FE4ABC;
            }
            if (local_18 == 0) {
                x0 = local_18;
                goto L_1FE4B20;
            }
            t3 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(local_18, 2);
            if (t3 == 0) {
                x0 = t3;
                goto L_1FE44D4;
            }
            t4 = System.Collections.Generic.HashSet<object>.GetEnumerator(t3);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t4;
            L_1FE4520:
            t5 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1FE491C;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) goto L_1FE4544;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_1FE4544:
            t6 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1FE4520;
            }
            if (x21 == 0) {
                x0 = t6;
                goto L_1FE4954;
            }
            if (MEM8(x21 + 0x30) == 0) {
                x0 = t6;
                goto L_1FE4520;
            }
            t7 = UnityEngine.Component.GetComponent<object>(x21);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x22 = t7;
                goto L_1FE458C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x22 = t7;
            L_1FE458C:
            t8 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_1FE4520;
            }
            if (x22 == 0) {
                x0 = t8;
                goto L_1FE4974;
            }
            t9 = UnityEngine.Collider.get_isTrigger(x22);
            if ((t9 & 1) != 0) {
                x0 = t9;
                goto L_1FE4520;
            }
            t10 = UnityEngine.Component.get_transform(x21);
            if (t10 == 0) {
                x0 = t10;
                goto L_1FE49CC;
            }
            UnityEngine.Transform.get_position(t10);
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                goto L_1FE45E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            L_1FE45E8:
            if (*(0x3B07B16) != 0) goto L_1FE4608;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            *(0x3B07B16) = 1;
            L_1FE4608:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1FE461C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1FE461C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FE49D4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FE49DC;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                f11 = MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F0);
                x0 = MEM64(x25);
                goto L_1FE4648;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            f11 = MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F0);
            x0 = MEM64(x25);
            L_1FE4648:
            if (*(0x3B07B16) != 0) {
                x22 = MEM64(MEM64(x0 + 0xB8));
                goto L_1FE4670;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            *(0x3B07B16) = 1;
            x22 = MEM64(MEM64(x0 + 0xB8));
            L_1FE4670:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1FE4684;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1FE4684:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FE49E4;
            t11 = UnityEngine.LayerMask.op_Implicit(MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2CC));
            t12 = UnityEngine.Physics.OverlapSphereNonAlloc(x22, t11, 1, 0, x4);
            if (t12 < 1) {
                x0 = t12;
                goto L_1FE4520;
            }
            x20 = 0;
            x22 = t12;
            L_1FE46D0:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_1FE46E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_1FE46E4:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_1FE4944;
            if (x20 >= MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18)) goto L_1FE493C;
            if (MEM64((MEM64(MEM64(x0 + 0xB8)) + x20) + 0x20) == 0) {
                x0 = MEM64((MEM64(MEM64(x0 + 0xB8)) + x20) + 0x20);
                goto L_1FE494C;
            }
            t13 = UnityEngine.Component.GetComponent<object>(MEM64((MEM64(MEM64(x0 + 0xB8)) + x20) + 0x20));
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x23 = t13;
                goto L_1FE4724;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x23 = t13;
            L_1FE4724:
            t14 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t14 & 1) == 0) {
                x0 = t14;
                goto L_1FE490C;
            }
            if (x23 == 0) {
                x0 = t14;
                goto L_1FE495C;
            }
            if (MEM8(x23 + 0x30) == 0) {
                x0 = t14;
                goto L_1FE490C;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) goto L_1FE4754;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_1FE4754:
            t15 = UnityEngine.Object.op_Inequality(x23, x21);
            if ((t15 & 1) == 0) {
                x0 = t15;
                goto L_1FE490C;
            }
            t16 = UnityEngine.Component.get_transform(x23);
            if (t16 == 0) {
                x0 = t16;
                goto L_1FE49A4;
            }
            UnityEngine.Transform.get_position(t16);
            t17 = UnityEngine.Component.get_transform(x21);
            if (t17 == 0) {
                x0 = t17;
                goto L_1FE497C;
            }
            UnityEngine.Transform.get_position(t17);
            if (*(0x3B06710) != 0) {
                f10 = f2;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f8 = f0;
                f9 = f1;
                goto L_1FE47D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06710) = 1;
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f8 = f0;
            f9 = f1;
            L_1FE47D4:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) goto L_1FE47EC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_1FE47EC:
            il2cpp_helper_0xB0E9F0(typeof(object[]));
            if (x0 == 0) goto L_1FE4984;
            il2cpp_helper_0xB0EA84(x21);
            if (x0 == 0) goto L_1FE49AC;
            if (MEM32(x0 + 0x18) == 0) goto L_1FE498C;
            MEM64(x0 + 0x20) = x21;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), x21);
            il2cpp_helper_0xB0EA84(x23);
            if (x0 == 0) goto L_1FE4994;
            if (MEM32(x0 + 0x18) <= 1) goto L_1FE4964;
            MEM64(x0 + 0x28) = x23;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), x23);
            local_8 = sqrt((((f10 - f13) * (f10 - f13)) + (((f8 - f11) * (f8 - f11)) + ((f9 - f12) * (f9 - f12)))));
            il2cpp_helper_0xB0EA88(typeof(float));
            if (x0 == 0) {
                x23 = x0;
                x24 = x0;
                goto L_1FE48BC;
            }
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) {
                x23 = x0;
                goto L_1FE49BC;
            }
            x23 = x0;
            x24 = x0;
            L_1FE48BC:
            if (MEM32(x24 + 0x18) <= 2) goto L_1FE496C;
            MEM64(x24 + 0x30) = x23;
            IL2CPP_WRITE_BARRIER((x24 + 0x30), x23);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) goto L_1FE48F0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            L_1FE48F0:
            UnityEngine.Debug.LogWarningFormat(x21, "Station {0} too close to {1}. Distance: {2}" /* string literal */, x24);
            L_1FE490C:
            if (x22 != (x20 + 1)) {
                x20 = (x20 + 1);
                goto L_1FE46D0;
            }
            goto L_1FE4520;
            L_1FE491C:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (0 == 0) {
                x23 = 0;
                goto L_1FE44D4;
            }
            x23 = 0;
            goto L_1FE4B24;
            L_1FE493C:
            il2cpp_helper_0xB0EBC8(x0);
            goto L_1FE4B20;
            L_1FE4944:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FE4B20;
            L_1FE494C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FE4B20;
            L_1FE4954:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FE4B20;
            L_1FE495C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FE4B20;
            L_1FE4964:
            il2cpp_helper_0xB0EBC8(x0);
            goto L_1FE4B20;
            L_1FE496C:
            il2cpp_helper_0xB0EBC8(x0);
            goto L_1FE4B20;
            L_1FE4974:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FE4B20;
            L_1FE497C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FE4B20;
            L_1FE4984:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FE4B20;
            L_1FE498C:
            il2cpp_helper_0xB0EBC8(x0);
            goto L_1FE4B20;
            L_1FE4994:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            goto L_1FE4B20;
            L_1FE49A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FE4B20;
            L_1FE49AC:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            goto L_1FE4B20;
            L_1FE49BC:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            goto L_1FE4B20;
            L_1FE49CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FE4B24;
            L_1FE49D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FE4B20;
            L_1FE49DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FE4B20;
            L_1FE49E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FE4B20;
            L_1FE4ABC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_1FE4AD0:
            return;
            L_1FE4B20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FE4B24:
            il2cpp_helper_0xAF5570(x23);
            L_1FE4B2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FE4B50;
            L_1FE4B50:
            if (x1 != 1) {
                x22 = x0;
                goto L_1FE4B90;
            }
            t18 = __cxa_begin_catch(x0);
            t19 = __cxa_end_catch(t18);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t18) == 0) goto L_1FE4AD0;
            il2cpp_helper_0xAF5570(MEM64(t18));
            x22 = x0;
            L_1FE4B90:
            x19 = 0;
            goto L_1FE4B9C;
            L_1FE4B9C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x19 != 0) goto L_1FE4BBC;
            _Unwind_Resume(x22);
            L_1FE4BBC:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FE4BC8 Offset: 0x1FE4BC8
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
