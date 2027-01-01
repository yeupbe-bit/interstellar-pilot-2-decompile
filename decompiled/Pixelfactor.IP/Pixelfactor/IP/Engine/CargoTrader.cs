// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1389
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class CargoTrader : MonoBehaviour
    {
        // ---- Fields ----
        private bool hasInit; // 0x18
        private UnitComponentHolder unitComponents; // 0x20
        public CargoTraderPriceSetter PriceSetter; // 0x28
        private bool hasCachedCargoTypes; // 0x30
        private HashSet<int> cachedSoldCargoTypes; // 0x38
        private HashSet<int> cachedBoughtCargoTypes; // 0x40
        private HashSet<int> cachedSoldTradableCargoTypes; // 0x48
        private HashSet<int> cachedBoughtTradableCargoTypes; // 0x50
        private Dictionary<int, CargoTraderStockLevels> cachedStockLevels; // 0x58

        // ---- Methods ----

        // RVA: 0x1FD8C00 Offset: 0x1FD8C00
        public void Init()
        {
            if ((*(0x3B0B2F5) & 1) != 0) {
                x19 = this;
                goto L_1FD8C60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<UnitCargoFactory>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<UnitComponentHolder>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoTrader>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B2F5) = 1;
            L_1FD8C60:
            if (this.hasInit == 0) goto L_1FD8C78;
            return;
            L_1FD8C78:
            this.hasInit = 1;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FD8C98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FD8C98:
            if (*(0x3B067FB) != 0) goto L_1FD8CB8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FD8CB8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FD8CCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FD8CCC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FD8E14;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x608) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x608);
                goto L_1FD8E14;
            }
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x608) + 0x1C) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x608) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x608) + 0x10) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x608);
                goto L_1FD8E14;
            }
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x608) + 0x18) >= MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x608) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x608);
                x20 = &slot(methodof(UnityEngine.Component.GetComponent<UnitComponentHolder>()));
                x22 = &slot(typeof(UnityEngine.Object));
                x9 = methodof(System.Collections.Generic.List<CargoTrader>.Add());
                goto L_1FD8D40;
            }
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x608) + 0x18) = (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x608) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x608) + 0x10) + MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x608) + 0x18)) + 0x20) = this;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x608) + 0x10) + MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x608) + 0x18)) + 0x20), this);
            x20 = &slot(methodof(UnityEngine.Component.GetComponent<UnitComponentHolder>()));
            x22 = &slot(typeof(UnityEngine.Object));
            goto L_1FD8D54;
            L_1FD8D40:
            System.Collections.Generic.List<object>.AddWithResize(x0, this);
            L_1FD8D54:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.unitComponents = t1;
            IL2CPP_WRITE_BARRIER((this + 0x20), t1);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0x20);
                x21 = MEM64((this + 0x20));
                goto L_1FD8D88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0x20);
            x21 = MEM64((this + 0x20));
            L_1FD8D88:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1FD8DF0;
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1FD8E14;
            }
            t3 = UnityEngine.Component.GetComponent<object>(MEM64(x20));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t3;
                goto L_1FD8DCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t3;
            L_1FD8DCC:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1FD8DF0;
            if (x20 == 0) {
                x0 = t4;
                goto L_1FD8E14;
            }
            Pixelfactor.IP.Engine.CargoFactory.UnitCargoFactory.Init(x20);
            L_1FD8DF0:
            t5 = Pixelfactor.IP.Engine.CargoTrader.CreatePreferredStockLevels(this);
            this.cachedStockLevels = t5;
            IL2CPP_WRITE_BARRIER((this + 0x58), t5); // tail call
            return;
            L_1FD8E14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD90AC Offset: 0x1FD90AC
        public UnitComponentHolder get_UnitComponents()
        {
            return this.unitComponents;
        }

        // RVA: 0x1FD90B4 Offset: 0x1FD90B4
        public Unit get_Unit()
        {
            if (this.unitComponents == 0) {
                x0 = this;
                goto L_1FD90CC;
            }
            return MEM64(this.unitComponents + 0x188);
            L_1FD90CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD90D0 Offset: 0x1FD90D0
        public static CargoTraderStockLevels CreateStockLevels(int maxQuantity, EngineEconomySettings ec, bool bought, bool sold)
        {
            if (ec == 0) {
                x0 = maxQuantity;
                x1 = ec;
                x2 = bought;
                x3 = sold;
                goto L_1FD9388;
            }
            if (*(0x3B06C10) != 0) {
                f8 = MEM32(ec + 0x88);
                f9 = (float)(maxQuantity);
                x19 = x8;
                x20 = maxQuantity;
                x21 = sold;
                x22 = bought;
                x23 = ec;
                x24 = 0x3b06000;
                goto L_1FD9138;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06C10) = 1;
            f8 = MEM32(ec + 0x88);
            f9 = (float)(maxQuantity);
            x19 = x8;
            x24 = 0x3b06000;
            L_1FD9138:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f10 = (f8 * f9);
                x0 = typeof(System.Math);
                x25 = &slot(typeof(System.Math));
                goto L_1FD9154;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f10 = (f8 * f9);
            x25 = &slot(typeof(System.Math));
            L_1FD9154:
            modf((sp + 8));
            if (f10 >= 0) {
                f10 = ?;
                f11 = ?;
                f12 = ?;
                f13 = ?;
                f8 = ((int)(f10));
                goto L_1FD9194;
            }
            if (f0 != ?) {
                f10 = ?;
                f11 = ?;
                f12 = ?;
                f13 = ?;
                f8 = ((int)(f10));
                goto L_1FD91B4;
            }
            f0 = local_8;
            f1 = (local_8 + ?);
            f10 = ?;
            f11 = ?;
            f12 = ?;
            f13 = ?;
            x8 = ((int)(local_8));
            goto L_1FD91A8;
            L_1FD9194:
            if (f0 != f11) goto L_1FD91C0;
            f0 = local_8;
            f1 = (local_8 + f10);
            x8 = ((int)(local_8));
            L_1FD91A8:
            f0 = ((x8 & 1) == 0 ? f0 : f1);
            goto L_1FD91C8;
            L_1FD91B4:
            f0 = ((int)((f8 + f13)));
            goto L_1FD91C8;
            L_1FD91C0:
            f0 = ((int)((f8 + f11)));
            L_1FD91C8:
            if (MEM8(x24 + 0xC10) != 0) {
                f8 = MEM32(ec + 0x8C);
                x26 = (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0)));
                goto L_1FD9200;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            MEM8(x24 + 0xC10) = 1;
            f8 = MEM32(ec + 0x8C);
            x26 = (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0)));
            L_1FD9200:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                f14 = (f8 * f9);
                x0 = MEM64(x25);
                goto L_1FD9214;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            f14 = (f8 * f9);
            L_1FD9214:
            modf((sp + 8));
            if (f14 >= 0) {
                f8 = ((int)(f14));
                goto L_1FD9244;
            }
            if (f0 != f13) {
                f8 = ((int)(f14));
                goto L_1FD9264;
            }
            f0 = local_8;
            f1 = (local_8 + f12);
            x8 = ((int)(local_8));
            goto L_1FD9258;
            L_1FD9244:
            if (f0 != f11) goto L_1FD9270;
            f0 = local_8;
            f1 = (local_8 + f10);
            x8 = ((int)(local_8));
            L_1FD9258:
            f0 = ((x8 & 1) == 0 ? f0 : f1);
            goto L_1FD9278;
            L_1FD9264:
            f0 = ((int)((f8 + f13)));
            goto L_1FD9278;
            L_1FD9270:
            f0 = ((int)((f8 + f11)));
            L_1FD9278:
            if (MEM8(x24 + 0xC10) != 0) {
                f8 = MEM32(ec + 0x90);
                x23 = (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0)));
                goto L_1FD92B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            MEM8(x24 + 0xC10) = 1;
            f8 = MEM32(ec + 0x90);
            x23 = (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0)));
            L_1FD92B0:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                f9 = (f8 * f9);
                x0 = MEM64(x25);
                x21 = (sold & 1);
                x22 = (bought & 1);
                goto L_1FD92CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            f9 = (f8 * f9);
            x21 = (sold & 1);
            x22 = (bought & 1);
            L_1FD92CC:
            t1 = modf((sp + 8));
            if (f9 >= 0) {
                f8 = ((int)(f9));
                x0 = t1;
                goto L_1FD92FC;
            }
            if (f0 != f13) {
                f8 = ((int)(f9));
                x0 = t1;
                goto L_1FD931C;
            }
            f0 = local_8;
            f1 = (local_8 + f12);
            x0 = t1;
            x8 = ((int)(local_8));
            goto L_1FD9310;
            L_1FD92FC:
            if (f0 != f11) goto L_1FD9328;
            f0 = local_8;
            f1 = (local_8 + f10);
            x8 = ((int)(local_8));
            L_1FD9310:
            f0 = ((x8 & 1) == 0 ? f0 : f1);
            goto L_1FD9330;
            L_1FD931C:
            f0 = ((int)((f8 + f13)));
            goto L_1FD9330;
            L_1FD9328:
            f0 = ((int)((f8 + f11)));
            L_1FD9330:
            MEM32(x19 + 0x8) = x26;
            MEM32(x19 + 0xC) = maxQuantity;
            MEM8(x19 + 0x10) = x22;
            MEM8(x19 + 0x11) = x21;
            MEM32(x19) = x23;
            MEM32(x19 + 0x4) = (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0)));
            MEM16(x19 + 0x12) = 0;
            return x0;
            L_1FD9388:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD938C Offset: 0x1FD938C
        public Dictionary<int, CargoTraderStockLevels> GetStockLevels()
        {
            return this.cachedStockLevels;
        }

        // RVA: 0x1FD8E18 Offset: 0x1FD8E18
        private Dictionary<int, CargoTraderStockLevels> CreatePreferredStockLevels()
        {
            if ((*(0x3B0B2F6) & 1) != 0) {
                x19 = &slot(typeof(System.Collections.Generic.Dictionary<int, CargoTraderStockLevels>));
                x20 = this;
                goto L_1FD8EC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, CargoTraderStockLevels>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, CargoTraderStockLevels>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, CargoTraderStockLevels>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<CargoTraderStockLevels>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<CargoTraderStockLevels>.get_Value()));
            *(0x3B0B2F6) = 1;
            x19 = &slot(typeof(System.Collections.Generic.Dictionary<int, CargoTraderStockLevels>));
            L_1FD8EC4:
            local_60 = 0;
            local_68 = 0;
            local_50 = 0;
            local_58 = 0;
            local_40 = 0;
            local_48 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_1FD9034;
            System.Collections.Generic.Dictionary<int, CargoTraderStockLevels>.ctor(x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = x0;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FD8F08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = x0;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FD8F08:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_1FD8F28;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_1FD8F28:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FD8F3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FD8F3C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FD9034;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x360) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x360);
                goto L_1FD9034;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x360));
            x0 = t1;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.MoveNext()));
            x24 = &slot(methodof(System.Nullable<CargoTraderStockLevels>.get_Value()));
            x25 = &slot(methodof(System.Collections.Generic.Dictionary<int, CargoTraderStockLevels>.Add()));
            L_1FD8F84:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x58));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FD9008;
            }
            t3 = Pixelfactor.IP.Engine.CargoTrader.CreateStockLevelsForCargo(this, x21);
            local_40 = local_20;
            local_50 = local_30;
            if (local_20 == 0) {
                x0 = t3;
                goto L_1FD8F84;
            }
            if (x21 == 0) {
                x0 = t3;
                goto L_1FD9030;
            }
            System.Nullable<CargoTraderStockLevels>.get_Value((sp + 0x40));
            local_0 = local_20;
            local_10 = local_30;
            local_20 = local_20;
            local_30 = local_30;
            System.Collections.Generic.Dictionary<int, CargoTraderStockLevels>.Add(x19, MEM32(x21 + 0x60), (sp + 0x20));
            goto L_1FD8F84;
            L_1FD9008:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x58));
            L_1FD9014:
            return x19;
            L_1FD9030:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FD9034:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FD9048;
            L_1FD9048:
            if (x1 != 1) {
                x20 = x0;
                goto L_1FD907C;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x58));
            if (MEM64(t4) == 0) goto L_1FD9014;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x20 = x0;
            L_1FD907C:
            x21 = 0;
            goto L_1FD9088;
            L_1FD9088:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x58));
            if (x21 != 0) goto L_1FD90A0;
            _Unwind_Resume(x20);
            L_1FD90A0:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FD97B8 Offset: 0x1FD97B8
        public int GetCargoCountOf(CargoClass cargoClass)
        {
            if ((*(0x3B0B2F7) & 1) != 0) {
                x0 = this;
                x1 = cargoClass;
                x19 = cargoClass;
                x20 = this;
                goto L_1FD97E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0B2F7) = 1;
            L_1FD97E8:
            if (this.unitComponents == 0) goto L_1FD9824;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x20 = MEM64(this.unitComponents + 0x188);
                goto L_1FD980C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x20 = MEM64(this.unitComponents + 0x188);
            L_1FD980C:
            return Pixelfactor.IP.Engine.UnitExtensions.GetCargoCountOf(x20, cargoClass); // tail call
            L_1FD9824:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD9828 Offset: 0x1FD9828
        public bool HasInfiniteOf(CargoClass cargoClass)
        {
            if ((*(0x3B0B2F8) & 1) != 0) {
                x0 = this;
                x1 = cargoClass;
                x19 = cargoClass;
                x20 = this;
                goto L_1FD985C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0B2F8) = 1;
            L_1FD985C:
            local_c = 0;
            if (cargoClass == 0) goto L_1FD9918;
            if (MEM8(cargoClass + 0x48) != 0) goto L_1FD9874;
            if (MEM8(cargoClass + 0x49) == 0) goto L_1FD9900;
            L_1FD9874:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FD988C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FD988C:
            if (*(0x3B067FB) != 0) goto L_1FD98AC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FD98AC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FD98C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FD98C0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FD9918;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_1FD9918;
            }
            if (MEM8(t1 + 0x410) == 0) goto L_1FD9900;
            t2 = Pixelfactor.IP.Engine.CargoTrader.GetPriceMultiplier(this, cargoClass, 0, -1, 1, (sp + 12));
            x0 = t2;
            goto L_1FD9904;
            L_1FD9900:
            x0 = 0;
            L_1FD9904:
            return (x0 & 1);
            L_1FD9918:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD992C Offset: 0x1FD992C
        public string GetCargoCountStr(CargoClass cargoClass)
        {
            if ((*(0x3B0B2F9) & 1) != 0) {
                x19 = cargoClass;
                x20 = this;
                goto L_1FD995C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            *(0x3B0B2F9) = 1;
            L_1FD995C:
            t1 = Pixelfactor.IP.Engine.CargoTrader.HasInfiniteOf(this, cargoClass);
            if ((t1 & 1) == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
                goto L_1FD99BC;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) goto L_1FD9984;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            L_1FD9984:
            if ((*(0x3B0B2E5) & 1) != 0) {
                x20 = &slot("999" /* string literal */);
                goto L_1FD99AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT("999" /* string literal */);
            *(0x3B0B2E5) = 1;
            x20 = &slot("999" /* string literal */);
            L_1FD99AC:
            return MEM64(x20);
            L_1FD99BC:
            t2 = Pixelfactor.IP.Engine.CargoTrader.GetCargoCountOf(x20, x19);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t2;
                goto L_1FD99E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t2;
            L_1FD99E0:
            return Pixelfactor.IP.Engine.TextFormattingHelper.FormatCargoAmount(x19); // tail call
        }

        // RVA: 0x1FD99F0 Offset: 0x1FD99F0
        public HashSet<int> get_SoldCargoClasses()
        {
            Pixelfactor.IP.Engine.CargoTrader.CacheCargoTypesIfNeeded(this);
            return this.cachedSoldCargoTypes;
        }

        // RVA: 0x1FD9A08 Offset: 0x1FD9A08
        public void CacheCargoTypesIfNeeded()
        {
            if (this.hasCachedCargoTypes != 0) goto L_1FD9A2C;
            Pixelfactor.IP.Engine.CargoTrader.CacheSoldCargoTypes(this);
            Pixelfactor.IP.Engine.CargoTrader.CacheBoughtCargoTypes(this);
            this.hasCachedCargoTypes = 1;
            L_1FD9A2C:
            return;
        }

        // RVA: 0x1FD9A58 Offset: 0x1FD9A58
        public HashSet<int> get_SoldTradableCargoClasses()
        {
            if (this.hasCachedCargoTypes != 0) {
                x19 = this;
                goto L_1FD9A80;
            }
            Pixelfactor.IP.Engine.CargoTrader.CacheSoldCargoTypes(this);
            Pixelfactor.IP.Engine.CargoTrader.CacheBoughtCargoTypes(this);
            this.hasCachedCargoTypes = 1;
            L_1FD9A80:
            return this.cachedSoldTradableCargoTypes;
        }

        // RVA: 0x1FD9A8C Offset: 0x1FD9A8C
        public HashSet<int> get_BoughtTradableCargoClasses()
        {
            if (this.hasCachedCargoTypes != 0) {
                x19 = this;
                goto L_1FD9AB4;
            }
            Pixelfactor.IP.Engine.CargoTrader.CacheSoldCargoTypes(this);
            Pixelfactor.IP.Engine.CargoTrader.CacheBoughtCargoTypes(this);
            this.hasCachedCargoTypes = 1;
            L_1FD9AB4:
            return this.cachedBoughtTradableCargoTypes;
        }

        // RVA: 0x1FD9AC0 Offset: 0x1FD9AC0
        public HashSet<int> get_BoughtCargoClasses()
        {
            if (this.hasCachedCargoTypes != 0) {
                x19 = this;
                goto L_1FD9AE8;
            }
            Pixelfactor.IP.Engine.CargoTrader.CacheSoldCargoTypes(this);
            Pixelfactor.IP.Engine.CargoTrader.CacheBoughtCargoTypes(this);
            this.hasCachedCargoTypes = 1;
            L_1FD9AE8:
            return this.cachedBoughtCargoTypes;
        }

        // RVA: 0x1FD9AF4 Offset: 0x1FD9AF4
        public bool get_IsConsumer()
        {
            if ((*(0x3B0B2FA) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                x22 = &slot(methodof(UnityEngine.Component.GetComponent<UnitCargoFactory>()));
                goto L_1FD9B40;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<UnitCargoFactory>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B2FA) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            x22 = &slot(methodof(UnityEngine.Component.GetComponent<UnitCargoFactory>()));
            L_1FD9B40:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t1;
                goto L_1FD9B64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t1;
            L_1FD9B64:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_1FD9B94;
            if (x19 == 0) {
                x0 = t2;
                goto L_1FD9BA8;
            }
            return Pixelfactor.IP.Engine.CargoFactory.UnitCargoFactory.get_IsConsumer(x19); // tail call
            L_1FD9B94:
            return 0;
            L_1FD9BA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD9A34 Offset: 0x1FD9A34
        public void CacheCargoTypes()
        {
            Pixelfactor.IP.Engine.CargoTrader.CacheSoldCargoTypes(this);
            Pixelfactor.IP.Engine.CargoTrader.CacheBoughtCargoTypes(this);
            this.hasCachedCargoTypes = 1;
            return;
        }

        // RVA: 0x1FD9BAC Offset: 0x1FD9BAC
        private void CacheSoldCargoTypes()
        {
            if ((*(0x3B0B2FB) & 1) != 0) {
                x19 = this;
                goto L_1FD9C1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>.GetEnumerator()));
            *(0x3B0B2FB) = 1;
            L_1FD9C1C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.cachedSoldCargoTypes == 0) {
                x0 = this.cachedSoldCargoTypes;
                goto L_1FD9D28;
            }
            System.Collections.Generic.HashSet<int>.Clear(this.cachedSoldCargoTypes);
            if (this.cachedSoldTradableCargoTypes == 0) {
                x0 = this.cachedSoldTradableCargoTypes;
                goto L_1FD9D28;
            }
            System.Collections.Generic.HashSet<int>.Clear(this.cachedSoldTradableCargoTypes);
            if (this.unitComponents == 0) goto L_1FD9D28;
            if (MEM64(this.unitComponents + 0xF8) == 0) goto L_1FD9D28;
            if (MEM64(MEM64(this.unitComponents + 0xF8) + 0x360) == 0) {
                x0 = MEM64(MEM64(this.unitComponents + 0xF8) + 0x360);
                goto L_1FD9D28;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(this.unitComponents + 0xF8) + 0x360));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.MoveNext()));
            x23 = &slot(methodof(System.Collections.Generic.HashSet<int>.Add()));
            L_1FD9CA0:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FD9CFC;
            }
            t3 = Pixelfactor.IP.Engine.CargoTrader.IsSellerOf(this, methodof(System.Collections.Generic.HashSet<int>.Clear()));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FD9CA0;
            }
            if (&slot(methodof(System.Collections.Generic.HashSet<int>.Clear())) == 0) {
                x0 = t3;
                goto L_1FD9D1C;
            }
            if (this.cachedSoldCargoTypes == 0) {
                x0 = this.cachedSoldCargoTypes;
                goto L_1FD9D20;
            }
            t4 = System.Collections.Generic.HashSet<int>.Add(this.cachedSoldCargoTypes, MEM32(&slot(methodof(System.Collections.Generic.HashSet<int>.Clear())) + 0x60));
            if (MEM8(&slot(methodof(System.Collections.Generic.HashSet<int>.Clear())) + 0x4A) == 0) {
                x0 = t4;
                goto L_1FD9CA0;
            }
            if (this.cachedSoldTradableCargoTypes == 0) {
                x0 = this.cachedSoldTradableCargoTypes;
                goto L_1FD9D24;
            }
            t5 = System.Collections.Generic.HashSet<int>.Add(this.cachedSoldTradableCargoTypes, MEM32(&slot(methodof(System.Collections.Generic.HashSet<int>.Clear())) + 0x60));
            x0 = t5;
            goto L_1FD9CA0;
            L_1FD9CFC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1FD9D08:
            return;
            L_1FD9D1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FD9D20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FD9D24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FD9D28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FD9D44;
            L_1FD9D44:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FD9D78;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) == 0) goto L_1FD9D08;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x19 = x0;
            L_1FD9D78:
            x20 = 0;
            goto L_1FD9D84;
            L_1FD9D84:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1FD9D9C;
            _Unwind_Resume(x19);
            L_1FD9D9C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FD9DA8 Offset: 0x1FD9DA8
        private void CacheBoughtCargoTypes()
        {
            if ((*(0x3B0B2FC) & 1) != 0) {
                x19 = this;
                goto L_1FD9E28;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>.GetEnumerator()));
            *(0x3B0B2FC) = 1;
            L_1FD9E28:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.cachedBoughtCargoTypes == 0) {
                x0 = this.cachedBoughtCargoTypes;
                goto L_1FD9F58;
            }
            System.Collections.Generic.HashSet<int>.Clear(this.cachedBoughtCargoTypes);
            if (this.cachedBoughtTradableCargoTypes == 0) {
                x0 = this.cachedBoughtTradableCargoTypes;
                goto L_1FD9F58;
            }
            System.Collections.Generic.HashSet<int>.Clear(this.cachedBoughtTradableCargoTypes);
            if (this.unitComponents == 0) goto L_1FD9F58;
            if (MEM64(this.unitComponents + 0xF8) == 0) goto L_1FD9F58;
            if (MEM64(MEM64(this.unitComponents + 0xF8) + 0x360) == 0) {
                x0 = MEM64(MEM64(this.unitComponents + 0xF8) + 0x360);
                goto L_1FD9F58;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(this.unitComponents + 0xF8) + 0x360));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.MoveNext()));
            x23 = &slot(methodof(System.Collections.Generic.HashSet<int>.Add()));
            x24 = &slot(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            L_1FD9EB4:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FD9F28;
            }
            t3 = Pixelfactor.IP.Engine.CargoTrader.IsBuyerOf(this, methodof(System.Collections.Generic.HashSet<int>.Clear()));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FD9EB4;
            }
            if (&slot(methodof(System.Collections.Generic.HashSet<int>.Clear())) == 0) {
                x0 = t3;
                goto L_1FD9F4C;
            }
            if (this.cachedBoughtCargoTypes == 0) {
                x0 = this.cachedBoughtCargoTypes;
                goto L_1FD9F50;
            }
            t4 = System.Collections.Generic.HashSet<int>.Add(this.cachedBoughtCargoTypes, MEM32(&slot(methodof(System.Collections.Generic.HashSet<int>.Clear())) + 0x60));
            if (MEM8(&slot(methodof(System.Collections.Generic.HashSet<int>.Clear())) + 0x4A) == 0) {
                x0 = t4;
                goto L_1FD9EB4;
            }
            if (this.cachedBoughtTradableCargoTypes == 0) {
                x0 = this.cachedBoughtTradableCargoTypes;
                goto L_1FD9F54;
            }
            t5 = System.Collections.Generic.HashSet<int>.Contains(this.cachedBoughtTradableCargoTypes, MEM32(&slot(methodof(System.Collections.Generic.HashSet<int>.Clear())) + 0x60));
            if ((t5 & 1) != 0) {
                x0 = t5;
                goto L_1FD9EB4;
            }
            if (this.cachedBoughtTradableCargoTypes == 0) {
                x0 = this.cachedBoughtTradableCargoTypes;
                goto L_1FD9F5C;
            }
            t6 = System.Collections.Generic.HashSet<int>.Add(this.cachedBoughtTradableCargoTypes, MEM32(&slot(methodof(System.Collections.Generic.HashSet<int>.Clear())) + 0x60));
            x0 = t6;
            goto L_1FD9EB4;
            L_1FD9F28:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1FD9F34:
            return;
            L_1FD9F4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FD9F50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FD9F54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FD9F58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FD9F5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FD9F80;
            L_1FD9F80:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FD9FB4;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t7) == 0) goto L_1FD9F34;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x19 = x0;
            L_1FD9FB4:
            x20 = 0;
            goto L_1FD9FC0;
            L_1FD9FC0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1FD9FD8;
            _Unwind_Resume(x19);
            L_1FD9FD8:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FDA22C Offset: 0x1FDA22C
        public bool GetPriceMultiplier(CargoClass cargoClass, Faction tradingFaction, TradeType tradeType, int tradeQuantity, out float priceMultiplier)
        {
            if ((*(0x3B0B2FD) & 1) != 0) {
                x1 = cargoClass;
                x19 = priceMultiplier;
                x2 = tradingFaction;
                x20 = tradingFaction;
                x21 = tradeType;
                x22 = this;
                x23 = tradeQuantity;
                x24 = cargoClass;
                x3 = tradeType;
                x4 = tradeQuantity;
                x5 = priceMultiplier;
                goto L_1FDA274;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B2FD) = 1;
            L_1FDA274:
            MEM32(priceMultiplier) = 0x3f800000;
            if (tradeType == 1) goto L_1FDA294;
            if (tradeType != 1) goto L_1FDA2B4;
            x3 = -1;
            goto L_1FDA298;
            L_1FDA294:
            x3 = 1;
            L_1FDA298:
            t1 = Pixelfactor.IP.Engine.CargoTrader.CalculatePriceMultiplier(this, cargoClass, tradingFaction, x3, tradeQuantity, priceMultiplier);
            if ((t1 & 1) == 0) goto L_1FDA350;
            L_1FDA2B4:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1FDA2CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x23 = &slot(typeof(UnityEngine.Object));
            L_1FDA2CC:
            t2 = UnityEngine.Object.op_Inequality(tradingFaction, 0);
            if ((t2 & 1) == 0) goto L_1FDA348;
            if (this.unitComponents == 0) {
                x0 = t2;
                goto L_1FDA368;
            }
            if (MEM64(this.unitComponents + 0x188) == 0) {
                x0 = t2;
                goto L_1FDA368;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x23 = MEM64(MEM64(this.unitComponents + 0x188) + 0xA8);
                goto L_1FDA304;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x23 = MEM64(MEM64(this.unitComponents + 0x188) + 0xA8);
            L_1FDA304:
            t3 = UnityEngine.Object.op_Inequality(tradingFaction, x23);
            if ((t3 & 1) == 0) goto L_1FDA348;
            if (this.unitComponents == 0) {
                x0 = t3;
                goto L_1FDA368;
            }
            if (MEM64(this.unitComponents + 0x188) == 0) {
                x0 = t3;
                goto L_1FDA368;
            }
            if (MEM64(MEM64(this.unitComponents + 0x188) + 0xA8) == 0) {
                x0 = MEM64(MEM64(this.unitComponents + 0x188) + 0xA8);
                goto L_1FDA368;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.ApplyFactionOpinionToPriceMultiplier(MEM64(MEM64(this.unitComponents + 0x188) + 0xA8), tradeType, tradingFaction, 0);
            MEM32(priceMultiplier) = t4;
            L_1FDA348:
            x0 = 1;
            goto L_1FDA354;
            L_1FDA350:
            x0 = 0;
            L_1FDA354:
            return x0;
            L_1FDA368:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FDA36C Offset: 0x1FDA36C
        public bool CalculatePriceMultiplier(CargoClass cargoClass, Faction tradingFaction, TradeType tradeType, int tradeQuantity, out float priceMultiplier)
        {
            if ((*(0x3B0B2FE) & 1) != 0) {
                x0 = this;
                x1 = cargoClass;
                x19 = priceMultiplier;
                x2 = tradingFaction;
                x20 = tradeType;
                x21 = this;
                x22 = tradingFaction;
                x23 = cargoClass;
                x24 = tradeQuantity;
                x3 = tradeType;
                x4 = tradeQuantity;
                x5 = priceMultiplier;
                goto L_1FDA3C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Contains<CargoClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B2FE) = 1;
            L_1FDA3C4:
            MEM32(priceMultiplier) = 0x3f800000;
            if (this.unitComponents == 0) goto L_1FDA56C;
            if (MEM64(this.unitComponents + 0x188) == 0) goto L_1FDA56C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x25 = MEM64(MEM64(this.unitComponents + 0x188) + 0xA8);
                x26 = &slot(typeof(UnityEngine.Object));
                goto L_1FDA3F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x25 = MEM64(MEM64(this.unitComponents + 0x188) + 0xA8);
            x26 = &slot(typeof(UnityEngine.Object));
            L_1FDA3F8:
            t1 = UnityEngine.Object.op_Inequality(x25, 0);
            if ((t1 & 1) == 0) goto L_1FDA4D4;
            if (this.unitComponents == 0) {
                x0 = t1;
                goto L_1FDA56C;
            }
            if (MEM64(this.unitComponents + 0x188) == 0) {
                x0 = t1;
                goto L_1FDA56C;
            }
            if (MEM64(MEM64(this.unitComponents + 0x188) + 0xA8) == 0) {
                x0 = MEM64(MEM64(this.unitComponents + 0x188) + 0xA8);
                goto L_1FDA56C;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.WillBuyCargoType(MEM64(MEM64(this.unitComponents + 0x188) + 0xA8), cargoClass);
            if ((t2 & 1) == 0) goto L_1FDA4D4;
            if (cargoClass == 0) {
                x0 = t2;
                goto L_1FDA56C;
            }
            if (MEM8(cargoClass + 0x48) == 0) {
                x0 = t2;
                x25 = &slot(methodof(System.Linq.Enumerable.Contains<CargoClass>()));
                goto L_1FDA46C;
            }
            if (this.PriceSetter == 0) {
                x0 = t2;
                goto L_1FDA56C;
            }
            if (MEM8(this.PriceSetter + 0x18) != 0) {
                x0 = t2;
                goto L_1FDA498;
            }
            t3 = System.Linq.Enumerable.Contains<object>(MEM64(this.PriceSetter + 0x20), cargoClass);
            if ((t3 & 1) != 0) {
                x0 = t3;
                goto L_1FDA498;
            }
            x0 = t3;
            x25 = &slot(methodof(System.Linq.Enumerable.Contains<CargoClass>()));
            L_1FDA46C:
            if (MEM8(cargoClass + 0x49) == 0) goto L_1FDA4DC;
            if (this.PriceSetter == 0) goto L_1FDA56C;
            if (MEM8(this.PriceSetter + 0x19) != 0) goto L_1FDA498;
            t4 = System.Linq.Enumerable.Contains<object>(MEM64(this.PriceSetter + 0x20), cargoClass);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1FDA4DC;
            }
            x0 = t4;
            L_1FDA498:
            if (this.unitComponents == 0) goto L_1FDA56C;
            if (MEM64(this.unitComponents + 0x188) == 0) goto L_1FDA56C;
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x23 = MEM64(MEM64(this.unitComponents + 0x188) + 0xA8);
                goto L_1FDA4BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x23 = MEM64(MEM64(this.unitComponents + 0x188) + 0xA8);
            L_1FDA4BC:
            t5 = UnityEngine.Object.op_Inequality(tradingFaction, x23);
            if ((t5 & 1) != 0) {
                x0 = t5;
                goto L_1FDA524;
            }
            goto L_1FDA550;
            L_1FDA4D4:
            x0 = 0;
            goto L_1FDA554;
            L_1FDA4DC:
            if (this.unitComponents == 0) goto L_1FDA56C;
            if (MEM64(this.unitComponents + 0xC8) == 0) {
                x0 = MEM64(this.unitComponents + 0xC8);
                goto L_1FDA56C;
            }
            t6 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetCountOf(MEM64(this.unitComponents + 0xC8), x23);
            t7 = Pixelfactor.IP.Engine.CargoTrader.GetPriceMultiplierFromStockLevels(this, x23, (t6 + (tradeType == 1 ? tradeQuantity : 0)), tradeType, priceMultiplier);
            if ((t7 & 1) == 0) {
                x0 = 0;
                goto L_1FDA554;
            }
            x0 = 0;
            L_1FDA524:
            if (this.unitComponents == 0) goto L_1FDA56C;
            if (MEM64(this.unitComponents + 0x188) == 0) goto L_1FDA56C;
            if (MEM64(MEM64(this.unitComponents + 0x188) + 0xA8) == 0) {
                x0 = MEM64(MEM64(this.unitComponents + 0x188) + 0xA8);
                goto L_1FDA56C;
            }
            t8 = Pixelfactor.IP.Engine.Factions.Faction.MarkupPriceMultiplier(MEM64(MEM64(this.unitComponents + 0x188) + 0xA8), tradeType, 0);
            MEM32(priceMultiplier) = t8;
            L_1FDA550:
            x0 = 1;
            L_1FDA554:
            return x0;
            L_1FDA56C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FDA754 Offset: 0x1FDA754
        public int GetMaxBuyable(int maxPossibleBuyable, Faction buyerFaction, CargoClass cargoClass)
        {
            if ((*(0x3B0B2FF) & 1) != 0) {
                x19 = cargoClass;
                x2 = buyerFaction;
                x20 = buyerFaction;
                x21 = this;
                x22 = maxPossibleBuyable;
                x3 = cargoClass;
                goto L_1FDA7B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<CargoTraderStockLevels>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<CargoTraderStockLevels>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B2FF) = 1;
            L_1FDA7B0:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            local_4c = 0;
            t1 = Pixelfactor.IP.Engine.CargoTrader.HasInfiniteOf(this, cargoClass);
            if ((t1 & 1) != 0) {
                x0 = t1;
                goto L_1FDA878;
            }
            if (this.unitComponents == 0) {
                x0 = t1;
                goto L_1FDA968;
            }
            if (MEM64(this.unitComponents + 0xC8) == 0) {
                x0 = MEM64(this.unitComponents + 0xC8);
                goto L_1FDA968;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetFreeSpaceFor(MEM64(this.unitComponents + 0xC8), cargoClass);
            t3 = Pixelfactor.IP.Engine.CargoTrader.GetStockLevelsForCargo(this, cargoClass);
            local_20 = local_8;
            local_30 = local_18;
            if (local_8 == 0) goto L_1FDA948;
            t4 = System.Nullable<CargoTraderStockLevels>.get_Value((sp + 0x20));
            if ((local_18 & 1) == 0) goto L_1FDA948;
            t5 = System.Nullable<CargoTraderStockLevels>.get_Value((sp + 0x20));
            if (this.unitComponents == 0) {
                x0 = t5;
                goto L_1FDA968;
            }
            if (MEM64(this.unitComponents + 0xC8) == 0) {
                x0 = MEM64(this.unitComponents + 0xC8);
                goto L_1FDA968;
            }
            t6 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetCountOf(MEM64(this.unitComponents + 0xC8), cargoClass);
            x0 = t6;
            x22 = ((t2 > maxPossibleBuyable ? maxPossibleBuyable : t2) < ((&slot(methodof(System.Nullable<CargoTraderStockLevels>.get_Value())) - t6) & ~ (&slot(methodof(System.Nullable<CargoTraderStockLevels>.get_Value())) - t6)) ? (t2 > maxPossibleBuyable ? maxPossibleBuyable : t2) : ((&slot(methodof(System.Nullable<CargoTraderStockLevels>.get_Value())) - t6) & ~ (&slot(methodof(System.Nullable<CargoTraderStockLevels>.get_Value())) - t6)));
            L_1FDA878:
            if (x22 < 1) goto L_1FDA948;
            if (this.unitComponents == 0) goto L_1FDA968;
            if (MEM64(this.unitComponents + 0x188) == 0) goto L_1FDA968;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x23 = MEM64(MEM64(this.unitComponents + 0x188) + 0xA8);
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_1FDA8AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x23 = MEM64(MEM64(this.unitComponents + 0x188) + 0xA8);
            x24 = &slot(typeof(UnityEngine.Object));
            L_1FDA8AC:
            t7 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t7 & 1) == 0) goto L_1FDA948;
            if (this.unitComponents == 0) {
                x0 = t7;
                goto L_1FDA968;
            }
            if (MEM64(this.unitComponents + 0x188) == 0) {
                x0 = t7;
                goto L_1FDA968;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x23 = MEM64(MEM64(this.unitComponents + 0x188) + 0xA8);
                goto L_1FDA8E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x23 = MEM64(MEM64(this.unitComponents + 0x188) + 0xA8);
            L_1FDA8E4:
            t8 = UnityEngine.Object.op_Equality(x23, buyerFaction);
            if ((t8 & 1) != 0) goto L_1FDA94C;
            t9 = Pixelfactor.IP.Engine.CargoTrader.GetPrice(this, cargoClass, buyerFaction, 1, x22, (sp + 0x4c));
            if ((t9 & 1) == 0) goto L_1FDA948;
            if (this.unitComponents == 0) {
                x0 = t9;
                goto L_1FDA968;
            }
            if (MEM64(this.unitComponents + 0x188) == 0) {
                x0 = t9;
                goto L_1FDA968;
            }
            if (MEM64(MEM64(this.unitComponents + 0x188) + 0xA8) == 0) {
                x0 = t9;
                goto L_1FDA968;
            }
            x22 = (x22 < (MEM32(MEM64(MEM64(this.unitComponents + 0x188) + 0xA8) + 0x160) / 0) ? x22 : (MEM32(MEM64(MEM64(this.unitComponents + 0x188) + 0xA8) + 0x160) / 0));
            goto L_1FDA94C;
            L_1FDA948:
            x22 = 0;
            L_1FDA94C:
            return x22;
            L_1FDA968:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FDAA3C Offset: 0x1FDAA3C
        public bool HasSellPrice(CargoClass cargoClass)
        {
            local_c = 0;
            t1 = Pixelfactor.IP.Engine.CargoTrader.GetPriceMultiplier(this, cargoClass, 0, -1, 1, (sp + 12));
            return (t1 & 1);
        }

        // RVA: 0x1FDAA64 Offset: 0x1FDAA64
        public bool HasBuyPrice(CargoClass cargoClass)
        {
            local_c = 0;
            t1 = Pixelfactor.IP.Engine.CargoTrader.GetPriceMultiplier(this, cargoClass, 0, 1, 1, (sp + 12));
            return (t1 & 1);
        }

        // RVA: 0x1FD9FE4 Offset: 0x1FD9FE4
        public bool IsSellerOf(CargoClass cargoClass)
        {
            if ((*(0x3B0B300) & 1) != 0) {
                x0 = this;
                x1 = cargoClass;
                x19 = cargoClass;
                x20 = this;
                goto L_1FDA030;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Contains<CargoClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<CargoTraderStockLevels>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<CargoTraderStockLevels>.get_Value()));
            *(0x3B0B300) = 1;
            L_1FDA030:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (cargoClass == 0) goto L_1FDA104;
            if (MEM8(cargoClass + 0x48) == 0) {
                x21 = &slot(methodof(System.Linq.Enumerable.Contains<CargoClass>()));
                goto L_1FDA070;
            }
            if (this.PriceSetter == 0) goto L_1FDA104;
            if (MEM8(this.PriceSetter + 0x18) != 0) goto L_1FDA09C;
            t1 = System.Linq.Enumerable.Contains<object>(MEM64(this.PriceSetter + 0x20), cargoClass);
            if ((t1 & 1) != 0) goto L_1FDA09C;
            x0 = t1;
            x21 = &slot(methodof(System.Linq.Enumerable.Contains<CargoClass>()));
            L_1FDA070:
            if (MEM8(cargoClass + 0x49) == 0) {
                x8 = MEM8(cargoClass + 0x49);
                goto L_1FDA0B0;
            }
            if (this.PriceSetter == 0) goto L_1FDA104;
            if (MEM8(this.PriceSetter + 0x19) != 0) goto L_1FDA09C;
            t2 = System.Linq.Enumerable.Contains<object>(MEM64(this.PriceSetter + 0x20), cargoClass);
            if ((t2 & 1) == 0) goto L_1FDA0B0;
            L_1FDA09C:
            x0 = 1;
            L_1FDA0A0:
            return x0;
            L_1FDA0B0:
            t3 = Pixelfactor.IP.Engine.CargoTrader.GetStockLevelsForCargo(this, cargoClass);
            local_20 = local_8;
            local_30 = local_18;
            if (local_8 == 0) goto L_1FDA0FC;
            t4 = System.Nullable<CargoTraderStockLevels>.get_Value((sp + 0x20));
            x0 = (local_19 & 1);
            goto L_1FDA0A0;
            L_1FDA0FC:
            x0 = 0;
            goto L_1FDA0A0;
            L_1FDA104:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FDA108 Offset: 0x1FDA108
        public bool IsBuyerOf(CargoClass cargoClass)
        {
            if ((*(0x3B0B301) & 1) != 0) {
                x0 = this;
                x1 = cargoClass;
                x19 = cargoClass;
                x20 = this;
                goto L_1FDA154;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Contains<CargoClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<CargoTraderStockLevels>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<CargoTraderStockLevels>.get_Value()));
            *(0x3B0B301) = 1;
            L_1FDA154:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (cargoClass == 0) goto L_1FDA228;
            if (MEM8(cargoClass + 0x48) == 0) {
                x21 = &slot(methodof(System.Linq.Enumerable.Contains<CargoClass>()));
                goto L_1FDA194;
            }
            if (this.PriceSetter == 0) goto L_1FDA228;
            if (MEM8(this.PriceSetter + 0x18) != 0) goto L_1FDA1C0;
            t1 = System.Linq.Enumerable.Contains<object>(MEM64(this.PriceSetter + 0x20), cargoClass);
            if ((t1 & 1) != 0) goto L_1FDA1C0;
            x0 = t1;
            x21 = &slot(methodof(System.Linq.Enumerable.Contains<CargoClass>()));
            L_1FDA194:
            if (MEM8(cargoClass + 0x49) == 0) {
                x8 = MEM8(cargoClass + 0x49);
                goto L_1FDA1D4;
            }
            if (this.PriceSetter == 0) goto L_1FDA228;
            if (MEM8(this.PriceSetter + 0x19) != 0) goto L_1FDA1C0;
            t2 = System.Linq.Enumerable.Contains<object>(MEM64(this.PriceSetter + 0x20), cargoClass);
            if ((t2 & 1) == 0) goto L_1FDA1D4;
            L_1FDA1C0:
            x0 = 1;
            L_1FDA1C4:
            return x0;
            L_1FDA1D4:
            t3 = Pixelfactor.IP.Engine.CargoTrader.GetStockLevelsForCargo(this, cargoClass);
            local_20 = local_8;
            local_30 = local_18;
            if (local_8 == 0) goto L_1FDA220;
            t4 = System.Nullable<CargoTraderStockLevels>.get_Value((sp + 0x20));
            x0 = (local_18 & 1);
            goto L_1FDA1C4;
            L_1FDA220:
            x0 = 0;
            goto L_1FDA1C4;
            L_1FDA228:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FDAA9C Offset: 0x1FDAA9C
        public bool HasPrice(CargoClass cargoClass)
        {
            local_8 = 0;
            t1 = Pixelfactor.IP.Engine.CargoTrader.GetPriceMultiplier(this, cargoClass, 0, 1, 1, (sp + 8));
            if ((t1 & 1) != 0) {
                x0 = t1;
                x21 = 1;
                goto L_1FDAAF4;
            }
            local_c = 0;
            t2 = Pixelfactor.IP.Engine.CargoTrader.GetPriceMultiplier(this, cargoClass, 0, -1, 1, (sp + 12));
            x0 = t2;
            x21 = t2;
            L_1FDAAF4:
            return (x21 & 1);
        }

        // RVA: 0x1FDA570 Offset: 0x1FDA570
        public bool GetPriceMultiplierFromStockLevels(CargoClass cargoClass, int newQuantity, TradeType tradeType, out float priceMultiplier)
        {
            if ((*(0x3B0B302) & 1) != 0) {
                x19 = priceMultiplier;
                x2 = newQuantity;
                x20 = newQuantity;
                x21 = tradeType;
                x22 = this;
                x23 = cargoClass;
                x3 = tradeType;
                x4 = priceMultiplier;
                x8 = *(0x3B0B302);
                goto L_1FDA5C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<CargoTraderStockLevels>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<CargoTraderStockLevels>.get_Value()));
            *(0x3B0B302) = 1;
            x8 = 1;
            L_1FDA5C4:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            MEM32(priceMultiplier) = 0;
            t1 = Pixelfactor.IP.Engine.CargoTrader.GetStockLevelsForCargo(this, cargoClass);
            local_20 = local_8;
            local_30 = local_18;
            if (local_8 == 0) goto L_1FDA694;
            t2 = System.Nullable<CargoTraderStockLevels>.get_Value((sp + 0x20));
            if (tradeType == 1) {
                x0 = t2;
                x10 = local_14;
                x11 = local_c;
                x12 = local_18;
                x8 = local_10;
                x9 = local_8;
                goto L_1FDA634;
            }
            if (tradeType != 1) {
                x0 = t2;
                x10 = local_14;
                x11 = local_c;
                x8 = local_10;
                x9 = local_8;
                goto L_1FDA638;
            }
            if ((local_18 & 1) != 0) {
                x0 = t2;
                x10 = local_14;
                x11 = local_c;
                x8 = local_10;
                x9 = local_8;
                goto L_1FDA638;
            }
            goto L_1FDA694;
            L_1FDA634:
            if (((x12 >> 8) & 1) == 0) goto L_1FDA694;
            L_1FDA638:
            if (this.unitComponents == 0) goto L_1FDA750;
            if (MEM64(this.unitComponents + 0xF8) == 0) goto L_1FDA750;
            if (MEM64(MEM64(this.unitComponents + 0xF8) + 0x440) == 0) goto L_1FDA750;
            if (x11 <= newQuantity) {
                f1 = MEM32(MEM64(MEM64(this.unitComponents + 0xF8) + 0x440)[(tradeType == 1 ? 0x78 : 0x7c)]);
                x12 = MEM64(MEM64(this.unitComponents + 0xF8) + 0x440);
                x13 = (tradeType == 1 ? 0x80 : 0x84);
                goto L_1FDA680;
            }
            MEM32(priceMultiplier) = MEM32(MEM64(MEM64(this.unitComponents + 0xF8) + 0x440)[(tradeType == 1 ? 0x78 : 0x7c)]);
            goto L_1FDA734;
            L_1FDA680:
            if (x10 >= newQuantity) {
                f2 = MEM32(x12[x13]);
                goto L_1FDA69C;
            }
            if (tradeType != 1) {
                f2 = MEM32(x12[x13]);
                goto L_1FDA6EC;
            }
            L_1FDA694:
            x0 = 0;
            goto L_1FDA738;
            L_1FDA69C:
            if (x9 <= newQuantity) {
                f0 = (f2 + ((f1 - f2) * ?));
                goto L_1FDA6F4;
            }
            f0 = (f1 + ((((float)((newQuantity - x11)) / (float)((x9 - x11))) >= 0 ? min(((float)((newQuantity - x11)) / (float)((x9 - x11))), ?) : 0) * ((f2 + ((f1 - f2) * ?)) - f1)));
            goto L_1FDA730;
            L_1FDA6EC:
            MEM32(priceMultiplier) = f2;
            goto L_1FDA734;
            L_1FDA6F4:
            if (x8 > newQuantity) goto L_1FDA730;
            f0 = (f0 + ((((float)((newQuantity - x8)) / (float)((x10 - x8))) >= 0 ? min(((float)((newQuantity - x8)) / (float)((x10 - x8))), ?) : 0) * (f2 - f0)));
            L_1FDA730:
            MEM32(priceMultiplier) = f0;
            L_1FDA734:
            x0 = 1;
            L_1FDA738:
            return x0;
            L_1FDA750:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FDAB08 Offset: 0x1FDAB08
        public float GetStockLevelsForCargoPercent01(CargoClass cargoClass)
        {
            if ((*(0x3B0B303) & 1) != 0) {
                x19 = cargoClass;
                x20 = this;
                x8 = *(0x3B0B303);
                goto L_1FDAB3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<CargoTraderStockLevels>.get_Value()));
            *(0x3B0B303) = 1;
            x8 = 1;
            L_1FDAB3C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            t1 = Pixelfactor.IP.Engine.CargoTrader.GetStockLevelsForCargo(this, cargoClass);
            local_20 = local_8;
            local_30 = local_18;
            if (this.unitComponents == 0) {
                x0 = t1;
                goto L_1FDABD0;
            }
            if (MEM64(this.unitComponents + 0xC8) == 0) {
                x0 = MEM64(this.unitComponents + 0xC8);
                goto L_1FDABD0;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetCountOf(MEM64(this.unitComponents + 0xC8), cargoClass);
            t3 = System.Nullable<CargoTraderStockLevels>.get_Value((sp + 0x20));
            return t3;
            L_1FDABD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FDABD4 Offset: 0x1FDABD4
        public float GetStockLevelsForCargoPercent(CargoClass cargoClass)
        {
            if ((*(0x3B0B304) & 1) != 0) {
                x19 = cargoClass;
                x20 = this;
                x8 = *(0x3B0B304);
                goto L_1FDAC08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<CargoTraderStockLevels>.get_Value()));
            *(0x3B0B304) = 1;
            x8 = 1;
            L_1FDAC08:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            t1 = Pixelfactor.IP.Engine.CargoTrader.GetStockLevelsForCargo(this, cargoClass);
            local_20 = local_8;
            local_30 = local_18;
            if (this.unitComponents == 0) {
                x0 = t1;
                goto L_1FDAC88;
            }
            if (MEM64(this.unitComponents + 0xC8) == 0) {
                x0 = MEM64(this.unitComponents + 0xC8);
                goto L_1FDAC88;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetCountOf(MEM64(this.unitComponents + 0xC8), cargoClass);
            t3 = System.Nullable<CargoTraderStockLevels>.get_Value((sp + 0x20));
            return t3;
            L_1FDAC88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FDA96C Offset: 0x1FDA96C
        public Nullable<CargoTraderStockLevels> GetStockLevelsForCargo(CargoClass cargoClass)
        {
            if ((*(0x3B0B305) & 1) != 0) {
                x0 = this;
                x1 = cargoClass;
                x19 = x8;
                x20 = cargoClass;
                x21 = this;
                goto L_1FDA9B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, CargoTraderStockLevels>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<CargoTraderStockLevels>..ctor()));
            *(0x3B0B305) = 1;
            x19 = x8;
            L_1FDA9B4:
            local_8 = 0;
            local_10 = 0;
            local_18 = 0;
            if (cargoClass == 0) goto L_1FDAA28;
            if (this.cachedStockLevels == 0) {
                x0 = this.cachedStockLevels;
                goto L_1FDAA28;
            }
            t1 = System.Collections.Generic.Dictionary<int, CargoTraderStockLevels>.TryGetValue(this.cachedStockLevels, MEM32(cargoClass + 0x60), (sp + 8));
            MEM64(x19 + 0x8) = 0;
            MEM64(x19 + 0x10) = 0;
            MEM64(x19) = 0;
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1FDAA14;
            }
            local_20 = 0;
            local_30 = 0;
            System.Nullable<CargoTraderStockLevels>.ctor(x19, (sp + 0x20));
            L_1FDAA14:
            return x0;
            L_1FDAA28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD9394 Offset: 0x1FD9394
        public Nullable<CargoTraderStockLevels> CreateStockLevelsForCargo(CargoClass cargoClass)
        {
            if ((*(0x3B0B306) & 1) != 0) {
                x0 = this;
                x1 = cargoClass;
                x19 = x8;
                x21 = cargoClass;
                x22 = this;
                goto L_1FD93F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Contains<CargoClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<CargoTraderStockLevels>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B306) = 1;
            x19 = x8;
            L_1FD93F8:
            if (this.unitComponents == 0) goto L_1FD97B4;
            if (MEM64(this.unitComponents + 0x188) == 0) {
                x0 = MEM64(this.unitComponents + 0x188);
                goto L_1FD97B4;
            }
            if (MEM64(MEM64(this.unitComponents + 0x188) + 0x88) == 0) {
                x0 = MEM64(this.unitComponents + 0x188);
                goto L_1FD97B4;
            }
            if (MEM64(this.unitComponents + 0xF8) == 0) {
                x0 = MEM64(this.unitComponents + 0x188);
                goto L_1FD97B4;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(MEM64(this.unitComponents + 0x188));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this.unitComponents + 0xF8) + 0x440);
                x23 = MEM64(MEM64(MEM64(this.unitComponents + 0x188) + 0x88) + 0x108);
                x24 = t1;
                x26 = &slot(typeof(UnityEngine.Object));
                goto L_1FD9448;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(this.unitComponents + 0xF8) + 0x440);
            x23 = MEM64(MEM64(MEM64(this.unitComponents + 0x188) + 0x88) + 0x108);
            x24 = t1;
            x26 = &slot(typeof(UnityEngine.Object));
            L_1FD9448:
            t2 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t2 & 1) == 0) {
                x25 = &slot(methodof(System.Nullable<CargoTraderStockLevels>..ctor()));
                goto L_1FD9530;
            }
            if (x23 == 0) {
                x0 = t2;
                goto L_1FD97B4;
            }
            t3 = Pixelfactor.IP.Engine.CargoFactory.UnitCargoFactory.GetInputQuantity(x23, cargoClass);
            if (t3 < 1) {
                f9 = MEM32(x23 + 0x44);
                x25 = &slot(methodof(System.Nullable<CargoTraderStockLevels>..ctor()));
                goto L_1FD9578;
            }
            if (x20 == 0) {
                x0 = t3;
                goto L_1FD97B4;
            }
            if (x24 == 0) {
                x0 = t3;
                goto L_1FD97B4;
            }
            t4 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_Capacity(x24);
            t5 = Pixelfactor.IP.Engine.CargoFactory.UnitCargoFactory.GetInputVolume(x23, cargoClass);
            if (cargoClass == 0) goto L_1FD97B4;
            if (*(0x3B06C10) != 0) {
                f11 = MEM32(cargoClass + 0x64);
                f8 = ((MEM32(x20 + 0x3C) * t4) * (t5 / MEM32(x23 + 0x40)));
                x25 = &slot(methodof(System.Nullable<CargoTraderStockLevels>..ctor()));
                goto L_1FD94E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06C10) = 1;
            f11 = MEM32(cargoClass + 0x64);
            f8 = ((MEM32(x20 + 0x3C) * t4) * (t5 / MEM32(x23 + 0x40)));
            x25 = &slot(methodof(System.Nullable<CargoTraderStockLevels>..ctor()));
            L_1FD94E4:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f9 = (f8 / f11);
                x0 = typeof(System.Math);
                goto L_1FD9500;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f9 = (f8 / f11);
            L_1FD9500:
            modf((sp + 0x50));
            if (f9 >= 0) {
                f8 = ((int)(f9));
                goto L_1FD963C;
            }
            if (f0 != ?) {
                f1 = ?;
                f8 = ((int)(f9));
                goto L_1FD96B4;
            }
            f0 = local_50;
            f1 = ?;
            goto L_1FD9650;
            L_1FD9530:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x23 = MEM64(x22 + 0x28);
                goto L_1FD9544;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x23 = MEM64(x22 + 0x28);
            L_1FD9544:
            t6 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1FD96A8;
            }
            if (x20 == 0) {
                x0 = t6;
                goto L_1FD97B4;
            }
            if (MEM8(x20 + 0xB4) == 0) {
                x0 = t6;
                x8 = MEM64(x22 + 0x28);
                goto L_1FD9664;
            }
            if (MEM64(x22 + 0x28) == 0) {
                x0 = t6;
                goto L_1FD97B4;
            }
            if (MEM8(MEM64(x22 + 0x28) + 0x1A) != 0) {
                x8 = MEM64(x22 + 0x28);
                goto L_1FD9684;
            }
            x8 = MEM64(x22 + 0x28);
            goto L_1FD9668;
            L_1FD9578:
            t7 = Pixelfactor.IP.Engine.CargoFactory.UnitCargoFactory.GetOutputQuantity(x23, cargoClass);
            if (t7 < 1) {
                x0 = t7;
                goto L_1FD96A8;
            }
            if (x20 == 0) {
                x0 = t7;
                goto L_1FD97B4;
            }
            if (x24 == 0) {
                x0 = t7;
                goto L_1FD97B4;
            }
            t8 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_Capacity(x24);
            t9 = Pixelfactor.IP.Engine.CargoFactory.UnitCargoFactory.GetOutputVolume(x23, cargoClass);
            if (cargoClass == 0) goto L_1FD97B4;
            if (*(0x3B06C10) != 0) {
                f11 = MEM32(cargoClass + 0x64);
                f8 = ((MEM32(x20 + 0x40) * t8) * (t9 / f9));
                goto L_1FD95F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06C10) = 1;
            f11 = MEM32(cargoClass + 0x64);
            f8 = ((MEM32(x20 + 0x40) * t8) * (t9 / f9));
            L_1FD95F0:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f9 = (f8 / f11);
                x0 = typeof(System.Math);
                goto L_1FD960C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f9 = (f8 / f11);
            L_1FD960C:
            modf((sp + 0x50));
            if (f9 >= 0) {
                f8 = ((int)(f9));
                goto L_1FD96C0;
            }
            if (f0 != ?) {
                f1 = ?;
                f8 = ((int)(f9));
                goto L_1FD9728;
            }
            f0 = local_50;
            f1 = ?;
            goto L_1FD96D4;
            L_1FD963C:
            if (f0 != ?) {
                f1 = ?;
                goto L_1FD96E8;
            }
            f0 = local_50;
            f1 = ?;
            L_1FD9650:
            f0 = ((((int)(f0)) & 1) == 0 ? f0 : (f0 + f1));
            goto L_1FD96F0;
            L_1FD9664:
            if (x8 == 0) goto L_1FD97B4;
            L_1FD9668:
            t10 = System.Linq.Enumerable.Contains<object>(MEM64(x8 + 0x20), cargoClass);
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_1FD96A8;
            }
            L_1FD9684:
            Pixelfactor.IP.Engine.CargoTrader.CreateStockLevels(0x64, x20, 1, 1);
            f0 = local_8;
            x8 = local_18;
            goto L_1FD9770;
            L_1FD96A8:
            MEM64(x19) = 0;
            MEM64(x19 + 0x8) = 0;
            MEM64(x19 + 0x10) = 0;
            goto L_1FD9790;
            L_1FD96B4:
            f0 = ((int)((f8 + f1)));
            goto L_1FD96F0;
            L_1FD96C0:
            if (f0 != ?) {
                f1 = ?;
                goto L_1FD9734;
            }
            f0 = local_50;
            f1 = ?;
            L_1FD96D4:
            f0 = ((((int)(f0)) & 1) == 0 ? f0 : (f0 + f1));
            goto L_1FD973C;
            L_1FD96E8:
            f0 = ((int)((f8 + f1)));
            L_1FD96F0:
            Pixelfactor.IP.Engine.CargoTrader.CreateStockLevels((f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0))), x20, 1, 0);
            f0 = local_38;
            x8 = local_48;
            goto L_1FD9770;
            L_1FD9728:
            f0 = ((int)((f8 + f1)));
            goto L_1FD973C;
            L_1FD9734:
            f0 = ((int)((f8 + f1)));
            L_1FD973C:
            Pixelfactor.IP.Engine.CargoTrader.CreateStockLevels((f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0))), x20, 0, 1);
            f0 = local_20;
            x8 = local_30;
            L_1FD9770:
            MEM64(x19) = 0;
            MEM64(x19 + 0x8) = 0;
            MEM64(x19 + 0x10) = 0;
            local_50 = f0;
            local_60 = x8;
            System.Nullable<CargoTraderStockLevels>.ctor(x19, (sp + 0x50));
            L_1FD9790:
            return x0;
            L_1FD97B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FDAC8C Offset: 0x1FDAC8C
        public bool GetPrice(CargoClass cargoClass, Faction buyer, TradeType tradeType, int tradeQuantity, out int price)
        {
            MEM32(price) = -1;
            local_1c = 0;
            t1 = Pixelfactor.IP.Engine.CargoTrader.GetPriceMultiplier(this, cargoClass, buyer, tradeType, tradeQuantity, (sp + 0x1c));
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_1FDAD30;
            }
            if (cargoClass == 0) {
                x0 = 0;
                goto L_1FDAD40;
            }
            if (*(0x3B0729D) != 0) {
                f9 = (float)(MEM32(cargoClass + 0x28));
                x19 = price;
                goto L_1FDACF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0729D) = 1;
            f9 = (float)(MEM32(cargoClass + 0x28));
            L_1FDACF0:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f8 = (f8 * f9);
                goto L_1FDAD0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f8 = (f8 * f9);
            L_1FDAD0C:
            MEM32(price) = (((int)(f8)) == 0x7f800000 ? -0x80000000 : x8);
            x0 = 1;
            L_1FDAD30:
            return x0;
            L_1FDAD40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FDAA2C Offset: 0x1FDAA2C
        public bool GetBuyPrice(CargoClass cargoClass, Faction trader, int tradeQuantity, out int pricePerUnit)
        {
            return Pixelfactor.IP.Engine.CargoTrader.GetPrice(this, cargoClass, trader, 1, tradeQuantity, pricePerUnit); // tail call
        }

        // RVA: 0x1FDAD44 Offset: 0x1FDAD44
        public bool GetSellPrice(CargoClass cargoClass, Faction trader, int tradeQuantity, out int pricePerUnit)
        {
            return Pixelfactor.IP.Engine.CargoTrader.GetPrice(this, cargoClass, trader, -1, tradeQuantity, pricePerUnit); // tail call
        }

        // RVA: 0x1FDAA8C Offset: 0x1FDAA8C
        public bool GetBuyPriceMultiplier(CargoClass cargoClass, Faction trader, int tradeQuantity, out float price)
        {
            return Pixelfactor.IP.Engine.CargoTrader.GetPriceMultiplier(this, cargoClass, trader, 1, tradeQuantity, price); // tail call
        }

        // RVA: 0x1FD991C Offset: 0x1FD991C
        public bool GetSellPriceMultiplier(CargoClass cargoClass, Faction trader, int tradeQuantity, out float price)
        {
            return Pixelfactor.IP.Engine.CargoTrader.GetPriceMultiplier(this, cargoClass, trader, -1, tradeQuantity, price); // tail call
        }

        // RVA: 0x1FDAD54 Offset: 0x1FDAD54
        private void OnDestroy()
        {
            if ((*(0x3B0B307) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FDADA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoTrader>.Remove()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B307) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FDADA0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FDADB0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FDADB0:
            if (*(0x3B067FB) != 0) goto L_1FDADD0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FDADD0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FDADEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FDADEC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FDAE08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            L_1FDAE08:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FDAE44;
            if (x20 == 0) {
                x0 = t1;
                goto L_1FDAE50;
            }
            if (MEM64(x20 + 0x608) == 0) {
                x0 = MEM64(x20 + 0x608);
                goto L_1FDAE50;
            }
            return System.Collections.Generic.List<object>.Remove(MEM64(x20 + 0x608), this); // tail call
            L_1FDAE44:
            return;
            L_1FDAE50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FDAE54 Offset: 0x1FDAE54
        public void .ctor()
        {
            if ((*(0x3B0B308) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.HashSet<int>));
                goto L_1FDAE98;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.HashSet<int>));
            *(0x3B0B308) = 1;
            x21 = &slot(typeof(System.Collections.Generic.HashSet<int>));
            L_1FDAE98:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FDAF58;
            System.Collections.Generic.HashSet<int>.ctor(x0);
            this.cachedSoldCargoTypes = x0;
            IL2CPP_WRITE_BARRIER((this + 0x38), x0);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FDAF58;
            System.Collections.Generic.HashSet<int>.ctor(x0);
            this.cachedBoughtCargoTypes = x0;
            IL2CPP_WRITE_BARRIER((this + 0x40), x0);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FDAF58;
            System.Collections.Generic.HashSet<int>.ctor(x0);
            this.cachedSoldTradableCargoTypes = x0;
            IL2CPP_WRITE_BARRIER((this + 0x48), x0);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FDAF58;
            System.Collections.Generic.HashSet<int>.ctor(x0);
            this.cachedBoughtTradableCargoTypes = x0;
            IL2CPP_WRITE_BARRIER((this + 0x50), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1FDAF58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
