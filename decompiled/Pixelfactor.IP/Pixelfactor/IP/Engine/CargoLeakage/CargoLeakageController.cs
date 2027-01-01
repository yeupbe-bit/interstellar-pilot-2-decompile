// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.CargoLeakage
// TypeDefIndex: 2263
// ============================================================================
namespace Pixelfactor.IP.Engine.CargoLeakage
{
    public class CargoLeakageController : MonoBehaviour
    {
        // ---- Fields ----
        private static List<CargoClass> cargoClassCache; // 0x0

        // ---- Methods ----

        // RVA: 0x2142C9C Offset: 0x2142C9C
        public CargoLeakageSettings get_CargoLeakageSettings()
        {
            if ((*(0x3B0BEE9) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2142CCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BEE9) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2142CCC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_2142CDC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_2142CDC:
            if (*(0x3B067FB) != 0) goto L_2142CFC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2142CFC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_2142D10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_2142D10:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2142D38;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_2142D38;
            }
            return MEM64(t1 + 0x118);
            L_2142D38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2142D3C Offset: 0x2142D3C
        public List<CargoBayItem> LeakCargo(Unit damagedUnit, float damage)
        {
            if ((*(0x3B0BEEA) & 1) != 0) {
                f8 = f0;
                x19 = damagedUnit;
                x2 = damage;
                x20 = this;
                goto L_2142D74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoBayItem>.get_Count()));
            *(0x3B0BEEA) = 1;
            f8 = f0;
            L_2142D74:
            t1 = Pixelfactor.IP.Engine.CargoLeakage.CargoLeakageController.GetCargoItemsToLeak(this, damagedUnit, x2);
            if (t1 == 0) goto L_2142DA0;
            if (MEM32(t1 + 0x18) < 1) goto L_2142DA0;
            Pixelfactor.IP.Engine.CargoLeakage.CargoLeakageController.LeakCargoItems(t1, damagedUnit, t1, x3);
            L_2142DA0:
            return 0;
        }

        // RVA: 0x21433F8 Offset: 0x21433F8
        private void LeakCargoItems(Unit damagedUnit, float damage, List<CargoBayItem> itemsToLeak)
        {
            if ((*(0x3B0BEEB) & 1) != 0) {
                x0 = this;
                x1 = damagedUnit;
                x19 = damagedUnit;
                x2 = damage;
                x20 = damage;
                x21 = 0x3b0b000;
                x3 = itemsToLeak;
                goto L_2143454;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoBayItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoBayItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoBayItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoBayItem>.GetEnumerator()));
            *(0x3B0BEEB) = 1;
            x21 = 0x3b0b000;
            L_2143454:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (damage == 0) goto L_2143508;
            t1 = System.Collections.Generic.List<object>.GetEnumerator(damage);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoBayItem>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoBayItem>.MoveNext()));
            L_2143498:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21434DC;
            }
            if (damagedUnit == 0) {
                x0 = t2;
                goto L_2143500;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(damagedUnit);
            if (damage == 0) {
                x0 = t3;
                goto L_2143504;
            }
            if (t3 == 0) {
                x0 = t3;
                goto L_21434FC;
            }
            Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.EjectCargo(t3, MEM64(damage + 0x10), MEM32(damage + 0x18), 0);
            goto L_2143498;
            L_21434DC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_21434E8:
            return;
            L_21434FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2143500:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2143504:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2143508:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2143520;
            L_2143520:
            if (x1 != 1) {
                x19 = x0;
                goto L_2143554;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t4) == 0) goto L_21434E8;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x19 = x0;
            L_2143554:
            x20 = 0;
            goto L_2143560;
            L_2143560:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_2143578;
            _Unwind_Resume(x19);
            L_2143578:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2142DB4 Offset: 0x2142DB4
        public List<CargoBayItem> GetCargoItemsToLeak(Unit damagedUnit, float damage)
        {
            if ((*(0x3B0BEEC) & 1) != 0) {
                f8 = f0;
                x0 = this;
                x1 = damagedUnit;
                x19 = damagedUnit;
                x2 = damage;
                goto L_2142ED4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CargoBayItem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CargoLeakage.CargoLeakageController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderBy<KeyValuePair<CargoClass, int>, float>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<KeyValuePair<CargoClass, int>, CargoClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<KeyValuePair<CargoClass, int>, float>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<KeyValuePair<CargoClass, int>, CargoClass>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>.AddRange()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoBayItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoBayItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<CargoBayItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.CargoLeakage.CargoLeakageController.<>c.<GetCargoItemsToLeak>b__5_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.CargoLeakage.CargoLeakageController.<>c.<GetCargoItemsToLeak>b__5_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CargoLeakage.CargoLeakageController.<>c));
            *(0x3B0BEEC) = 1;
            f8 = f0;
            L_2142ED4:
            if (damagedUnit == 0) goto L_21433F4;
            t1 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(damagedUnit);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                goto L_2142F04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            L_2142F04:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x20 = 0;
                goto L_21433C0;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(damagedUnit);
            if (t3 == 0) {
                x0 = t3;
                goto L_21433F4;
            }
            if (MEM32(t3 + 0x30) <= 0) goto L_21433BC;
            t4 = Pixelfactor.IP.Engine.CargoLeakage.CargoLeakageController.CalculateCargoLeak(t3, damagedUnit, x2);
            if ((t4 & 1) == 0) goto L_21433BC;
            t5 = Pixelfactor.IP.Engine.CargoLeakage.CargoLeakageController.GetNumCargoTypesToLeak(t4, damagedUnit);
            if (t5 < 1) goto L_21433BC;
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<CargoBayItem>));
            if (x0 == 0) goto L_21433F4;
            System.Collections.Generic.List<object>.ctor(x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.CargoLeakage.CargoLeakageController) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.CargoLeakage.CargoLeakageController);
                x20 = x0;
                x21 = t5;
                x26 = &slot(typeof(Pixelfactor.IP.Engine.CargoLeakage.CargoLeakageController));
                goto L_2142FA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.CargoLeakage.CargoLeakageController));
            x0 = typeof(Pixelfactor.IP.Engine.CargoLeakage.CargoLeakageController);
            x20 = x0;
            x21 = t5;
            x26 = &slot(typeof(Pixelfactor.IP.Engine.CargoLeakage.CargoLeakageController));
            L_2142FA0:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_21433F4;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = 0;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) < 1) {
                x2 = MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18);
                x22 = MEM64(MEM64(x0 + 0xB8));
                goto L_2142FDC;
            }
            System.Array.Clear(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10), 0, MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18));
            x22 = MEM64(MEM64(MEM64(x26) + 0xB8));
            L_2142FDC:
            t6 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(damagedUnit);
            if (t6 == 0) {
                x0 = t6;
                goto L_21433F4;
            }
            t7 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_Cargos(t6);
            if (MEM32(typeof(Pixelfactor.IP.Engine.CargoLeakage.CargoLeakageController.<>c) + 0xE0) != 0) {
                x23 = t7;
                x27 = &slot(typeof(Pixelfactor.IP.Engine.CargoLeakage.CargoLeakageController.<>c));
                x8 = typeof(Pixelfactor.IP.Engine.CargoLeakage.CargoLeakageController.<>c);
                goto L_2143018;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.CargoLeakage.CargoLeakageController.<>c));
            x23 = t7;
            x27 = &slot(typeof(Pixelfactor.IP.Engine.CargoLeakage.CargoLeakageController.<>c));
            x8 = typeof(Pixelfactor.IP.Engine.CargoLeakage.CargoLeakageController.<>c);
            L_2143018:
            if (MEM64(MEM64(x8 + 0xB8) + 0x8) != 0) {
                x24 = MEM64(MEM64(x8 + 0xB8) + 0x8);
                goto L_2143084;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x24 = &slot(typeof(System.Func<KeyValuePair<CargoClass, int>, float>));
                goto L_2143040;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x24 = &slot(typeof(System.Func<KeyValuePair<CargoClass, int>, float>));
            x8 = MEM64(x27);
            L_2143040:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_21433F4;
            System.Func<KeyValuePair<object, int>, float>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.CargoLeakage.CargoLeakageController.<>c.<GetCargoItemsToLeak>b__5_0()));
            MEM64(MEM64(MEM64(x27) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x27) + 0xB8) + 0x8), x0);
            x24 = x0;
            L_2143084:
            t8 = System.Linq.Enumerable.OrderBy<KeyValuePair<object, int>, float>(x23, x24);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x23 = t8;
                x8 = MEM64(x27);
                goto L_21430B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x23 = t8;
            x8 = MEM64(x27);
            L_21430B8:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x24 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_2143124;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x24 = &slot(typeof(System.Func<KeyValuePair<CargoClass, int>, CargoClass>));
                goto L_21430E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x24 = &slot(typeof(System.Func<KeyValuePair<CargoClass, int>, CargoClass>));
            x8 = MEM64(x27);
            L_21430E0:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_21433F4;
            System.Func<KeyValuePair<object, int>, object>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.CargoLeakage.CargoLeakageController.<>c.<GetCargoItemsToLeak>b__5_1()));
            MEM64(MEM64(MEM64(x27) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x27) + 0xB8) + 0x10), x0);
            x24 = x0;
            L_2143124:
            t9 = System.Linq.Enumerable.Select<KeyValuePair<object, int>, object>(x23, x24);
            if (x22 == 0) {
                x0 = t9;
                goto L_21433F4;
            }
            System.Collections.Generic.List<object>.AddRange(x22, t9);
            f10 = ?;
            f11 = 0;
            f12 = ?;
            f13 = ?;
            f14 = ?;
            f15 = ?;
            x22 = &slot(typeof(System.Math));
            x27 = 0x7ff0000000000000;
            L_2143180:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_2143194;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_2143194:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_21433F4;
            }
            t10 = System.Collections.Generic.List<object>.get_Item(MEM64(MEM64(x0 + 0xB8)), (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) - 1));
            t11 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(damagedUnit);
            if (t11 == 0) {
                x0 = t11;
                goto L_21433F4;
            }
            t12 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetCountOf(t11, t10);
            t13 = UnityEngine.Random.get_value();
            t14 = Pixelfactor.IP.Engine.CargoLeakage.CargoLeakageController.get_CargoLeakageSettings(x0);
            if (t14 == 0) {
                x0 = t14;
                goto L_21433F4;
            }
            t15 = Pixelfactor.IP.Engine.CargoLeakage.CargoLeakageController.get_CargoLeakageSettings(t14);
            if (t15 == 0) {
                x0 = t15;
                goto L_21433F4;
            }
            t16 = powf(t13, MEM32(t14 + 0x2C));
            if (local_bc10 != 0) {
                f8 = (((float)(t12) + f12) * ((t16 * MEM32(t15 + 0x34)) >= 0 ? min((t16 * MEM32(t15 + 0x34)), f10) : f11));
                x23 = t10;
                goto L_2143244;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x22);
            local_bc10 = 1;
            f8 = (((float)(t12) + f12) * ((t16 * MEM32(t15 + 0x34)) >= 0 ? min((t16 * MEM32(t15 + 0x34)), f10) : f11));
            x23 = t10;
            L_2143244:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                f9 = (f8 + f10);
                x0 = MEM64(x22);
                goto L_2143258;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            f9 = (f8 + f10);
            L_2143258:
            modf((sp + 8));
            if (f9 >= 0) {
                f8 = ((int)(f9));
                goto L_214328C;
            }
            if (f0 != f13) {
                f8 = ((int)(f9));
                goto L_21432AC;
            }
            f0 = local_8;
            f1 = (local_8 + ?);
            x8 = ((int)(local_8));
            goto L_21432A0;
            L_214328C:
            if (f0 != f15) goto L_21432B8;
            f0 = local_8;
            f1 = (local_8 + f14);
            x8 = ((int)(local_8));
            L_21432A0:
            f0 = ((x8 & 1) == 0 ? f0 : f1);
            goto L_21432C0;
            L_21432AC:
            f0 = ((int)((f8 + f13)));
            goto L_21432C0;
            L_21432B8:
            f0 = ((int)((f8 + f15)));
            L_21432C0:
            if ((f0 == x27 ? -0x80000000 : ((int)(f0))) < 1) goto L_2143378;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.CargoBayItem));
            if (x0 == 0) goto L_21433F4;
            Pixelfactor.IP.Engine.CargoBayItem.ctor(x0);
            MEM64(x0 + 0x10) = x23;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), x23);
            MEM32((x0 + 0x10) + 0x8) = (f0 == x27 ? -0x80000000 : ((int)(f0)));
            MEM32(x20 + 0x1C) = (MEM32(x20 + 0x1C) + 1);
            if (MEM64(x20 + 0x10) == 0) goto L_21433F4;
            if (MEM64(x20 + 0x18) >= MEM32(MEM64(x20 + 0x10) + 0x18)) {
                x24 = x0;
                x9 = methodof(System.Collections.Generic.List<CargoBayItem>.Add());
                goto L_2143360;
            }
            MEM32(x20 + 0x18) = (MEM64(x20 + 0x18) + 1);
            MEM64((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x20), x0);
            goto L_2143378;
            L_2143360:
            System.Collections.Generic.List<object>.AddWithResize(x20, x24);
            L_2143378:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_214338C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_214338C:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_21433F4;
            }
            System.Collections.Generic.List<object>.RemoveAt(MEM64(MEM64(x0 + 0xB8)), (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) - 1));
            if (MEM64(x20 + 0x18) != MEM32(MEM64(x20 + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_2143180;
            }
            goto L_21433C0;
            L_21433BC:
            x20 = 0;
            L_21433C0:
            return x20;
            L_21433F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21437A0 Offset: 0x21437A0
        private static float ScoreProbabilityOfCargoLeak(CargoClass cargoClass, int quantity)
        {
            if (cargoClass == 0) {
                x0 = cargoClass;
                x1 = quantity;
                goto L_2143800;
            }
            t1 = UnityEngine.Random.get_value();
            return x0;
            L_2143800:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2143624 Offset: 0x2143624
        public int GetNumCargoTypesToLeak(Unit damagedUnit)
        {
            if (damagedUnit == 0) {
                x0 = this;
                x1 = damagedUnit;
                goto L_214379C;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(damagedUnit);
            if (t1 == 0) {
                x0 = t1;
                goto L_214379C;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_DistintCount(t1);
            t3 = Pixelfactor.IP.Engine.CargoLeakage.CargoLeakageController.get_CargoLeakageSettings(t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_214379C;
            }
            t4 = Pixelfactor.IP.Engine.CargoLeakage.CargoLeakageController.get_CargoLeakageSettings(t3);
            if (t4 == 0) {
                x0 = t4;
                goto L_214379C;
            }
            if ((t2 < MEM32(t3 + 0x28) ? t2 : MEM32(t3 + 0x28)) <= MEM32(t4 + 0x24)) {
                x19 = (t2 < MEM32(t3 + 0x28) ? t2 : MEM32(t3 + 0x28));
                goto L_2143788;
            }
            t5 = Pixelfactor.IP.Engine.CargoLeakage.CargoLeakageController.get_CargoLeakageSettings(t4);
            if (t5 == 0) {
                x0 = t5;
                goto L_214379C;
            }
            t6 = UnityEngine.Random.get_value();
            t7 = Pixelfactor.IP.Engine.CargoLeakage.CargoLeakageController.get_CargoLeakageSettings(x0);
            if (t7 == 0) {
                x0 = t7;
                goto L_214379C;
            }
            t8 = powf(t6, MEM32(t7 + 0x30));
            if (*(0x3B06C10) != 0) {
                f8 = (float)(MEM32(t5 + 0x24));
                f9 = (((float)((t2 < MEM32(t3 + 0x28) ? t2 : MEM32(t3 + 0x28))) - (float)(MEM32(t5 + 0x24))) * (t8 >= 0 ? min(t8, ?) : 0));
                goto L_21436E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06C10) = 1;
            f8 = (float)(MEM32(t5 + 0x24));
            f9 = (((float)((t2 < MEM32(t3 + 0x28) ? t2 : MEM32(t3 + 0x28))) - (float)(MEM32(t5 + 0x24))) * (t8 >= 0 ? min(t8, ?) : 0));
            L_21436E8:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f9 = (f9 + f8);
                x0 = typeof(System.Math);
                goto L_2143704;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f9 = (f9 + f8);
            L_2143704:
            modf((sp + 0x18));
            if (f9 >= 0) {
                f8 = ((int)(f9));
                goto L_2143734;
            }
            if (f0 != ?) {
                f1 = ?;
                f8 = ((int)(f9));
                goto L_214375C;
            }
            f0 = local_18;
            f1 = ?;
            goto L_2143748;
            L_2143734:
            if (f0 != ?) {
                f1 = ?;
                goto L_2143768;
            }
            f0 = local_18;
            f1 = ?;
            L_2143748:
            f0 = ((((int)(f0)) & 1) == 0 ? f0 : (f0 + f1));
            goto L_2143770;
            L_214375C:
            f0 = ((int)((f8 + f1)));
            goto L_2143770;
            L_2143768:
            f0 = ((int)((f8 + f1)));
            L_2143770:
            x19 = (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0)));
            L_2143788:
            return x19;
            L_214379C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2143584 Offset: 0x2143584
        public bool CalculateCargoLeak(Unit damagedUnit, float damage)
        {
            t1 = Pixelfactor.IP.Engine.CargoLeakage.CargoLeakageController.get_CargoLeakageSettings(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2143620;
            }
            t2 = Pixelfactor.IP.Engine.CargoLeakage.CargoLeakageController.get_CargoLeakageSettings(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_2143620;
            }
            if (damagedUnit == 0) {
                x0 = t2;
                goto L_2143620;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(damagedUnit);
            if (t3 == 0) {
                x0 = t3;
                goto L_2143620;
            }
            t4 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_UsagePercent(t3);
            t5 = Pixelfactor.IP.Engine.CargoLeakage.CargoLeakageController.get_CargoLeakageSettings(x0);
            if (t5 == 0) {
                x0 = t5;
                goto L_2143620;
            }
            t6 = UnityEngine.Random.get_value();
            return (t6 < 0 ? 1 : 0);
            L_2143620:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2143804 Offset: 0x2143804
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x214380C Offset: 0x214380C
        private static void .cctor()
        {
            if ((*(0x3B0BEED) & 1) != 0) {
                x20 = &slot(typeof(System.Collections.Generic.List<CargoClass>));
                goto L_2143854;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CargoLeakage.CargoLeakageController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<CargoClass>));
            *(0x3B0BEED) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<CargoClass>));
            L_2143854:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_21438A0;
            System.Collections.Generic.List<object>.ctor(x0);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.CargoLeakage.CargoLeakageController) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.Engine.CargoLeakage.CargoLeakageController) + 0xB8), x0); // tail call
            return;
            L_21438A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
