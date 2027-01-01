// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.CargoFactory
// TypeDefIndex: 2265
// ============================================================================
namespace Pixelfactor.IP.Engine.CargoFactory
{
    public static class CargoFactoryCalculator
    {
        // ---- Methods ----

        // RVA: 0x2143A18 Offset: 0x2143A18
        public static bool SetProfileItemQuantities(CargoFactoryProfileItem cargoFactoryProfileItem, EngineEconomySettings economySettings, float productionTimeMultiplier, out float productionTime)
        {
            if ((*(0x3B0BEF1) & 1) != 0) {
                f8 = f0;
                x0 = cargoFactoryProfileItem;
                x1 = economySettings;
                x19 = cargoFactoryProfileItem;
                x2 = productionTimeMultiplier;
                x20 = economySettings;
                x21 = productionTimeMultiplier;
                x3 = productionTime;
                goto L_2143AE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemInput>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemOutput>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemOutput>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemInput>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemOutput>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemInput>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoFactoryProfileItemOutput>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoFactoryProfileItemInput>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT("Cargo factory item at {0} calculated zero or negative input quantity" /* string literal */);
            *(0x3B0BEF1) = 1;
            f8 = f0;
            L_2143AE8:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (cargoFactoryProfileItem == 0) goto L_2143EA0;
            t1 = Pixelfactor.IP.Engine.CargoFactory.CargoFactoryProfileItem.CalculateMaxCostOfInputs(cargoFactoryProfileItem, economySettings);
            t2 = Pixelfactor.IP.Engine.CargoFactory.CargoFactoryProfileItem.CalculateMinOutputRevenue(cargoFactoryProfileItem, economySettings);
            if (economySettings == 0) {
                f9 = t1;
                goto L_2143EA0;
            }
            MEM32(productionTimeMultiplier) = ((MEM32(economySettings + 0xB0) * ((t1 > t2 ? t1 : t2) * ((MEM32(economySettings + 0xAC) / ((t1 > t2 ? t1 : t2) * MEM32(economySettings + 0xB0))) * MEM32(cargoFactoryProfileItem + 0x38)))) * f8);
            t3 = Pixelfactor.IP.Engine.CargoFactory.CargoFactoryProfileItem.get_IsConsumer(cargoFactoryProfileItem);
            if ((t3 & 1) == 0) {
                f9 = ((t1 > t2 ? t1 : t2) * ((MEM32(economySettings + 0xAC) / ((t1 > t2 ? t1 : t2) * MEM32(economySettings + 0xB0))) * MEM32(cargoFactoryProfileItem + 0x38)));
                goto L_2143B64;
            }
            MEM32(productionTimeMultiplier) = (MEM32(productionTimeMultiplier) * MEM32(economySettings + 0xA8));
            f9 = ((t1 > t2 ? t1 : t2) * ((MEM32(economySettings + 0xAC) / ((t1 > t2 ? t1 : t2) * MEM32(economySettings + 0xB0))) * MEM32(cargoFactoryProfileItem + 0x38)));
            L_2143B64:
            t4 = Pixelfactor.IP.Engine.CargoFactory.CargoFactoryProfileItem.get_IsConverter(cargoFactoryProfileItem);
            if ((t4 & 1) == 0) goto L_2143B78;
            f8 = MEM32(economySettings + 0x94);
            goto L_2143B7C;
            L_2143B78:
            f8 = ?;
            L_2143B7C:
            if (MEM64(cargoFactoryProfileItem + 0x18) == 0) {
                x0 = MEM64(cargoFactoryProfileItem + 0x18);
                goto L_2143EA0;
            }
            t5 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(cargoFactoryProfileItem + 0x18));
            local_40 = local_8;
            local_50 = local_18;
            f10 = 0;
            x0 = t5;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemInput>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List<CargoFactoryProfileItemInput>.GetEnumerator()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemOutput>.MoveNext()));
            x27 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemInput>.MoveNext()));
            x28 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_2143BCC:
            t6 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_2143BF0;
            }
            if (local_18 == 0) {
                x0 = t6;
                goto L_2143E84;
            }
            f10 = (f10 + MEM32(local_18 + 0x1C));
            x0 = t6;
            goto L_2143BCC;
            L_2143BF0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(cargoFactoryProfileItem + 0x18) == 0) {
                x0 = MEM64(cargoFactoryProfileItem + 0x18);
                goto L_2143EA0;
            }
            t7 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(cargoFactoryProfileItem + 0x18));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t7;
            x20 = &slot(typeof(System.Math));
            x24 = 1;
            x25 = 0x3b07000;
            x26 = 0x7f800000;
            L_2143C38:
            t8 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_2143D1C;
            }
            if (x21 == 0) {
                x0 = t8;
                goto L_2143E98;
            }
            if (MEM64(x21 + 0x10) == 0) {
                x0 = t8;
                goto L_2143E9C;
            }
            if (MEM8(x25 + 0x29D) != 0) {
                f11 = MEM32(x21 + 0x1C);
                f12 = MEM32(MEM64(x21 + 0x10) + 0x28);
                goto L_2143C74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x25 + 0x29D) = x24;
            f11 = MEM32(x21 + 0x1C);
            f12 = MEM32(MEM64(x21 + 0x10) + 0x28);
            L_2143C74:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_2143C84;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_2143C84:
            MEM32(x21 + 0x18) = (((int)((f8 * ((f9 * (f11 / f10)) / (float)(f12))))) == x26 ? x29 : x8);
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x22 = (((int)((f8 * ((f9 * (f11 / f10)) / (float)(f12))))) == x26 ? x29 : x8);
                goto L_2143CC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x22 = (((int)((f8 * ((f9 * (f11 / f10)) / (float)(f12))))) == x26 ? x29 : x8);
            L_2143CC0:
            t9 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if (x22 > 0) {
                x0 = t9;
                goto L_2143C38;
            }
            if (((t9 ^ 1) & 1) != 0) {
                x0 = t9;
                goto L_2143C38;
            }
            t10 = System.String.Format("Cargo factory item at {0} calculated zero or negative input quantity" /* string literal */, cargoFactoryProfileItem);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x21 = t10;
                goto L_2143D0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x21 = t10;
            L_2143D0C:
            UnityEngine.Debug.LogError(x21);
            goto L_2143C38;
            L_2143D1C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            x22 = &slot(methodof(System.Collections.Generic.List<CargoFactoryProfileItemOutput>.GetEnumerator()));
            x27 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemOutput>.Dispose()));
            L_2143D40:
            if (MEM64(cargoFactoryProfileItem + 0x20) == 0) {
                x0 = MEM64(cargoFactoryProfileItem + 0x20);
                goto L_2143EA0;
            }
            t11 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(cargoFactoryProfileItem + 0x20));
            local_20 = local_8;
            local_30 = local_18;
            f8 = 0;
            x0 = t11;
            L_2143D68:
            t12 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t12 & 1) == 0) {
                x0 = t12;
                goto L_2143D8C;
            }
            if (local_18 == 0) {
                x0 = t12;
                goto L_2143E8C;
            }
            f8 = (f8 + MEM32(local_18 + 0x1C));
            x0 = t12;
            goto L_2143D68;
            L_2143D8C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(cargoFactoryProfileItem + 0x20) == 0) {
                x0 = MEM64(cargoFactoryProfileItem + 0x20);
                goto L_2143EA0;
            }
            t13 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(cargoFactoryProfileItem + 0x20));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t13;
            x21 = 1;
            x22 = 0x7f800000;
            x24 = -0x80000000;
            L_2143DC8:
            t14 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t14 & 1) == 0) {
                x0 = t14;
                goto L_2143E48;
            }
            if (x26 == 0) {
                x0 = t14;
                goto L_2143E90;
            }
            if (MEM64(x26 + 0x10) == 0) {
                x0 = t14;
                goto L_2143E94;
            }
            if (MEM8(x25 + 0x29D) != 0) {
                f10 = MEM32(cargoFactoryProfileItem + 0x30);
                f11 = MEM32(x26 + 0x1C);
                f12 = MEM32(MEM64(x26 + 0x10) + 0x28);
                goto L_2143E08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x25 + 0x29D) = x21;
            f10 = MEM32(cargoFactoryProfileItem + 0x30);
            f11 = MEM32(x26 + 0x1C);
            f12 = MEM32(MEM64(x26 + 0x10) + 0x28);
            L_2143E08:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2143E18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_2143E18:
            MEM32(x26 + 0x18) = (((int)((f10 * ((f9 * (f11 / f8)) / (float)(f12))))) == x22 ? x24 : x8);
            goto L_2143DC8;
            L_2143E48:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            return 1;
            L_2143E84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2143E8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2143E90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2143E94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2143E98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2143E9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2143EA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2144000;
            L_2144000:
            if (x1 != 1) goto L_2144044;
            t15 = __cxa_begin_catch(x0);
            t16 = __cxa_end_catch(t15);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t15) == 0) {
                x22 = &slot(methodof(System.Collections.Generic.List<CargoFactoryProfileItemOutput>.GetEnumerator()));
                x27 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemOutput>.Dispose()));
                goto L_2143D40;
            }
            il2cpp_helper_0xAF5570(MEM64(t15));
            L_2144044:
            local_68 = x0;
            x21 = 0;
            goto L_2144054;
            L_2144054:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x21 != 0) goto L_2144074;
            _Unwind_Resume(x0);
            L_2144074:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }
    }
}
