// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1392
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class CargoTraderPriceValidator
    {
        // ---- Methods ----

        // RVA: 0x1FDAF6C Offset: 0x1FDAF6C
        public void Validate(CargoTrader unitTrader)
        {
            if ((*(0x3B0B309) & 1) != 0) {
                x1 = unitTrader;
                x19 = unitTrader;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FDB020;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(object[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(float));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: buying cargo {1} at greater price {2} than asking {3}. Will result in infinite money exploit" /* string literal */);
            *(0x3B0B309) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FDB020:
            local_38 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FDB038;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FDB038:
            if (*(0x3B067FB) != 0) goto L_1FDB058;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FDB058:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FDB06C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FDB06C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FDB30C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x360) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x360);
                goto L_1FDB30C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x360));
            local_30 = local_10;
            local_40 = local_20;
            x0 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.MoveNext()));
            x25 = &slot(typeof(object[]));
            x26 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x27 = &slot(typeof(float));
            x28 = &slot("{0}: buying cargo {1} at greater price {2} than asking {3}. Will result in infinite money exploit" /* string literal */);
            L_1FDB0DC:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FDB290;
            }
            local_28 = 0;
            t3 = Pixelfactor.IP.Engine.CargoTraderPriceValidator.IsBuyPriceHigherThanSellPrice(t2, unitTrader, 0x3b06000, (sp + 0x2c), (sp + 0x28));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FDB0DC;
            }
            il2cpp_helper_0xB0E9F0(MEM64(x25));
            if (unitTrader == 0) goto L_1FDB2C0;
            if (MEM64(unitTrader + 0x20) == 0) goto L_1FDB2C4;
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x20 = x0;
                x21 = 0x3b06000;
                x22 = MEM64(MEM64(unitTrader + 0x20) + 0x188);
                goto L_1FDB13C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x20 = x0;
            x21 = 0x3b06000;
            x22 = MEM64(MEM64(unitTrader + 0x20) + 0x188);
            L_1FDB13C:
            t4 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(x22, 0);
            if (x20 == 0) {
                x0 = t4;
                goto L_1FDB2C8;
            }
            if (t4 == 0) {
                x0 = t4;
                x22 = t4;
                goto L_1FDB16C;
            }
            il2cpp_helper_0xB0EA84(t4);
            if (x0 == 0) goto L_1FDB300;
            x22 = t4;
            L_1FDB16C:
            if (MEM32(x20 + 0x18) == 0) goto L_1FDB2CC;
            MEM64(x20 + 0x20) = x22;
            IL2CPP_WRITE_BARRIER((x20 + 0x20), x22);
            if (x21 == 0) goto L_1FDB2D0;
            if (MEM64(x21 + 0x30) == 0) {
                x21 = MEM64(x21 + 0x30);
                goto L_1FDB1A4;
            }
            il2cpp_helper_0xB0EA84(MEM64(x21 + 0x30));
            if (x0 == 0) goto L_1FDB2DC;
            x21 = MEM64(x21 + 0x30);
            L_1FDB1A4:
            if (MEM32(x20 + 0x18) <= 1) goto L_1FDB2D8;
            MEM64(x20 + 0x28) = x21;
            IL2CPP_WRITE_BARRIER((x20 + 0x28), x21);
            local_10 = local_2c;
            il2cpp_helper_0xB0EA88(MEM64(x27));
            if (x0 == 0) {
                x21 = x0;
                goto L_1FDB1F0;
            }
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) goto L_1FDB2F4;
            x21 = x0;
            L_1FDB1F0:
            if (MEM32(x20 + 0x18) <= 2) goto L_1FDB2BC;
            MEM64(x20 + 0x30) = x21;
            IL2CPP_WRITE_BARRIER((x20 + 0x30), x21);
            local_c = 0;
            il2cpp_helper_0xB0EA88(MEM64(x27));
            if (x0 == 0) {
                x21 = x0;
                goto L_1FDB23C;
            }
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) goto L_1FDB2E8;
            x21 = x0;
            L_1FDB23C:
            if (MEM32(x20 + 0x18) <= 3) goto L_1FDB2D4;
            MEM64(x20 + 0x38) = x21;
            IL2CPP_WRITE_BARRIER((x20 + 0x38), x21);
            t5 = System.String.Format(MEM64(x28), x20);
            if (MEM32(local_b0 + 0xE0) != 0) {
                x20 = t5;
                goto L_1FDB27C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x20 = t5;
            L_1FDB27C:
            UnityEngine.Debug.LogError(x20, unitTrader);
            goto L_1FDB0DC;
            L_1FDB290:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            L_1FDB29C:
            return;
            L_1FDB2BC:
            il2cpp_helper_0xB0EBC8(x0);
            L_1FDB2C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FDB2C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FDB2C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FDB2CC:
            il2cpp_helper_0xB0EBC8(x0);
            L_1FDB2D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FDB2D4:
            il2cpp_helper_0xB0EBC8(x0);
            L_1FDB2D8:
            il2cpp_helper_0xB0EBC8(x0);
            L_1FDB2DC:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            L_1FDB2E8:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            L_1FDB2F4:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            L_1FDB300:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            L_1FDB30C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FDB350;
            L_1FDB350:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FDB388;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (MEM64(t6) == 0) goto L_1FDB29C;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x19 = x0;
            L_1FDB388:
            x20 = 0;
            goto L_1FDB394;
            L_1FDB394:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (x20 != 0) goto L_1FDB3AC;
            _Unwind_Resume(x19);
            L_1FDB3AC:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FDB3B8 Offset: 0x1FDB3B8
        private bool IsBuyPriceHigherThanSellPrice(CargoTrader unitTrader, CargoClass cargoClass, out float buyPrice, out float sellPrice)
        {
            MEM32(buyPrice) = 0;
            MEM32(sellPrice) = 0;
            if (unitTrader == 0) {
                x0 = this;
                x1 = unitTrader;
                x2 = cargoClass;
                x3 = buyPrice;
                x4 = sellPrice;
                goto L_1FDB44C;
            }
            t1 = Pixelfactor.IP.Engine.CargoTrader.GetPriceMultiplier(unitTrader, cargoClass, 0, 1, 1, buyPrice);
            if ((t1 & 1) == 0) goto L_1FDB438;
            t2 = Pixelfactor.IP.Engine.CargoTrader.GetPriceMultiplier(unitTrader, cargoClass, 0, -1, 1, sellPrice);
            if ((t2 & 1) == 0) goto L_1FDB438;
            if (MEM32(buyPrice) <= MEM32(sellPrice)) goto L_1FDB438;
            x0 = 1;
            goto L_1FDB43C;
            L_1FDB438:
            x0 = 0;
            L_1FDB43C:
            return x0;
            L_1FDB44C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FDB450 Offset: 0x1FDB450
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
