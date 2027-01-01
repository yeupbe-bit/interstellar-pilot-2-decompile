// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1399
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class TradeRouteCalculator : MonoBehaviour
    {
        // ---- Fields ----
        private static List<TradeRoute> tradeRouteCache; // 0x0
        public List<TradeRouteBestLocation> BestLocationCache; // 0x18
        private EngineASX engine; // 0x20
        public TradeRouteSort EditorSorter; // 0x28
        public bool recalculate; // 0x30
        public TradeRouteCalculatorSortMode EditorSortMode; // 0x34
        private static TradeRoute[] editorTradeRoutes; // 0x8
        private static List<TradeRoute> tmp; // 0x10
        public TradeRoute[] EditorTradeRoutes; // 0x38

        // ---- Methods ----

        // RVA: 0x1FDB95C Offset: 0x1FDB95C
        public void PopulateBestBuySellLocation(CargoClass cargoClass, TradeType tradeType, float minOrMaxPriceMultiplier, CargoTrader excludeTrader, int minQuantityAtLocation, Sector scene, int maxJumpDistance, Faction sourceFaction, float minOpinionFromSource)
        {
            local_68 = excludeTrader;
            local_8 = minOrMaxPriceMultiplier;
            local_14 = tradeType;
            if ((*(0x3B0B30C) & 1) != 0) {
                f8 = f1;
                f9 = f0;
                x0 = this;
                x1 = cargoClass;
                x19 = maxJumpDistance;
                x2 = tradeType;
                x20 = scene;
                x21 = minQuantityAtLocation;
                x25 = cargoClass;
                x26 = this;
                x3 = minOrMaxPriceMultiplier;
                x4 = excludeTrader;
                x5 = minQuantityAtLocation;
                x6 = scene;
                x7 = maxJumpDistance;
                goto L_1FDBA28;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoTrader>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoTrader>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoTrader>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TradeRouteBestLocation>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoTrader>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TradeRouteBestLocation>.Insert()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TradeRouteBestLocation>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TradeRouteBestLocation>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B30C) = 1;
            f8 = f1;
            f9 = f0;
            L_1FDBA28:
            local_48 = 0;
            local_50 = 0;
            local_38 = 0;
            local_40 = 0;
            local_6c = 0;
            local_30 = 0;
            if (this.BestLocationCache == 0) goto L_1FDBDA0;
            MEM32(this.BestLocationCache + 0x18) = 0;
            MEM32(this.BestLocationCache + 0x1C) = (MEM32(this.BestLocationCache + 0x1C) + 1);
            if (MEM32(this.BestLocationCache + 0x18) < 1) {
                x2 = MEM32(this.BestLocationCache + 0x18);
                goto L_1FDBA64;
            }
            System.Array.Clear(MEM64(this.BestLocationCache + 0x10), 0, MEM32(this.BestLocationCache + 0x18));
            L_1FDBA64:
            if (this.engine == 0) goto L_1FDBDA0;
            if (MEM64(this.engine + 0x608) == 0) {
                x0 = MEM64(this.engine + 0x608);
                goto L_1FDBDA0;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.engine + 0x608));
            local_40 = local_18;
            local_50 = local_28;
            x0 = t1;
            x22 = (tradeType != 1 ? 1 : 0);
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoTrader>.MoveNext()));
            x24 = &slot(typeof(UnityEngine.Object));
            L_1FDBAB4:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FDBD44;
            }
            if (x27 == 0) {
                x0 = t2;
                goto L_1FDBD80;
            }
            if (MEM64(x27 + 0x20) == 0) {
                x0 = t2;
                goto L_1FDBD84;
            }
            if (MEM64(MEM64(x27 + 0x20) + 0x188) == 0) {
                x0 = t2;
                goto L_1FDBD88;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_IsDockable(MEM64(MEM64(x27 + 0x20) + 0x188));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FDBAB4;
            }
            if (((scene >> 31) & 1) != 0) {
                x28 = MEM64(MEM64(x27 + 0x20) + 0x188);
                goto L_1FDBB40;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x28 = MEM64(MEM64(x27 + 0x20) + 0x188);
                goto L_1FDBB00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x28 = MEM64(MEM64(x27 + 0x20) + 0x188);
            L_1FDBB00:
            t4 = UnityEngine.Object.op_Equality(minQuantityAtLocation, 0);
            if ((t4 & 1) != 0) goto L_1FDBB40;
            if (MEM64(x27 + 0x20) == 0) {
                x0 = t4;
                goto L_1FDBD94;
            }
            if (MEM64(MEM64(x27 + 0x20) + 0x188) == 0) {
                x0 = t4;
                goto L_1FDBD98;
            }
            if (minQuantityAtLocation == 0) {
                x0 = t4;
                goto L_1FDBD9C;
            }
            t5 = Pixelfactor.IP.Engine.Sector.GetJumpDistanceTo(minQuantityAtLocation, MEM64(MEM64(MEM64(x27 + 0x20) + 0x188) + 0x20));
            if (t5 > scene) {
                x0 = t5;
                goto L_1FDBAB4;
            }
            L_1FDBB40:
            t6 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(x28);
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1FDBB60;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1FDBB60:
            t7 = UnityEngine.Object.op_Inequality(x29, 0);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1FDBAB4;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1FDBB84;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1FDBB84:
            t8 = UnityEngine.Object.op_Equality(maxJumpDistance, 0);
            if ((t8 & 1) != 0) goto L_1FDBBC0;
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1FDBBAC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1FDBBAC:
            t9 = UnityEngine.Object.op_Equality(x29, 0);
            if ((t9 & 1) == 0) goto L_1FDBCBC;
            L_1FDBBC0:
            t10 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(x28);
            if (t10 == 0) {
                x0 = t10;
                goto L_1FDBD8C;
            }
            t11 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetCountOf(t10, cargoClass);
            if ((((t11 < excludeTrader ? 1 : 0) & x22) & 1) != 0) {
                x0 = t11;
                goto L_1FDBAB4;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x28 = t11;
                goto L_1FDBC04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x28 = t11;
            L_1FDBC04:
            t12 = UnityEngine.Object.op_Inequality(x27, minOrMaxPriceMultiplier);
            if ((t12 & 1) == 0) {
                x0 = t12;
                goto L_1FDBAB4;
            }
            local_6c = 0;
            t13 = Pixelfactor.IP.Engine.CargoTrader.GetPriceMultiplier(x27, cargoClass, 0, tradeType, 1, (sp + 0x6c));
            if ((t13 & 1) == 0) {
                x0 = t13;
                goto L_1FDBAB4;
            }
            if ((((tradeType == 1 ? 1 : 0) & (f10 > f9 ? 1 : 0)) & 1) != 0) {
                x0 = t13;
                goto L_1FDBC70;
            }
            if (((tradeType == 1 ? 1 : 0) & (f10 < 0 ? 1 : 0)) == 0) {
                x0 = t13;
                goto L_1FDBAB4;
            }
            x0 = t13;
            L_1FDBC70:
            if (this.BestLocationCache == 0) goto L_1FDBD90;
            x8 = this.BestLocationCache;
            L_1FDBC7C:
            if (x29 >= MEM32(x8 + 0x18)) goto L_1FDBCF4;
            t14 = System.Collections.Generic.List<TradeRouteBestLocation>.get_Item(x8, x29);
            if (f10 <= x1) {
                x0 = t14;
                goto L_1FDBCF4;
            }
            if (this.BestLocationCache != 0) {
                x0 = t14;
                x8 = this.BestLocationCache;
                goto L_1FDBC7C;
            }
            x0 = t14;
            goto L_1FDBD90;
            L_1FDBCBC:
            if (MEM64(x28 + 0xA8) == 0) {
                x0 = MEM64(x28 + 0xA8);
                goto L_1FDBDB0;
            }
            t15 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileTo(MEM64(x28 + 0xA8), maxJumpDistance);
            if ((t15 & 1) != 0) {
                x0 = t15;
                goto L_1FDBAB4;
            }
            if (MEM64(x28 + 0xA8) == 0) {
                x0 = MEM64(x28 + 0xA8);
                goto L_1FDBDA4;
            }
            t16 = Pixelfactor.IP.Engine.Factions.Faction.GetOpinion(MEM64(x28 + 0xA8), maxJumpDistance);
            if (t16 < f8) goto L_1FDBAB4;
            goto L_1FDBBC0;
            L_1FDBCF4:
            local_30 = 0;
            local_38 = 0;
            if (cargoClass == 0) goto L_1FDBDA8;
            local_30 = x27;
            local_38 = (f10 * (float)(MEM32(cargoClass + 0x28)));
            IL2CPP_WRITE_BARRIER((sp + 0x30), x27);
            local_3c = x28;
            if (this.BestLocationCache == 0) {
                x0 = this.BestLocationCache;
                goto L_1FDBDAC;
            }
            System.Collections.Generic.List<TradeRouteBestLocation>.Insert(this.BestLocationCache, 0, x27);
            goto L_1FDBAB4;
            L_1FDBD44:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_1FDBD58:
            return;
            L_1FDBD80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FDBD84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FDBD88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FDBD8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FDBD90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FDBD94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FDBD98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FDBD9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FDBDA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FDBDA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FDBDA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FDBDAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FDBDB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FDBE30;
            L_1FDBE30:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FDBE6C;
            }
            t17 = __cxa_begin_catch(x0);
            t18 = __cxa_end_catch(t17);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t17) == 0) goto L_1FDBD58;
            il2cpp_helper_0xAF5570(MEM64(t17));
            x19 = x0;
            L_1FDBE6C:
            x20 = 0;
            goto L_1FDBE78;
            L_1FDBE78:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x20 != 0) goto L_1FDBE98;
            _Unwind_Resume(x19);
            L_1FDBE98:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FDBEA4 Offset: 0x1FDBEA4
        public int Recalculate(Sector scene, int maxJumpDistance, int minVolume, Faction sourceFaction, float minOpinionFromSource, bool ignoreEquipment, TradeRoute[] outputList)
        {
            local_20 = ignoreEquipment;
            local_3c = minOpinionFromSource;
            local_30 = sourceFaction;
            local_2c = maxJumpDistance;
            if ((*(0x3B0B30D) & 1) != 0) {
                f8 = f0;
                x1 = scene;
                x19 = minVolume;
                x2 = maxJumpDistance;
                x21 = this;
                x22 = scene;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.TradeRouteCalculator));
                x3 = minVolume;
                x4 = sourceFaction;
                x5 = minOpinionFromSource;
                x6 = ignoreEquipment;
                x7 = outputList;
                goto L_1FDBFDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoTrader>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoTrader>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoTrader>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TradeRoute>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoTrader>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TradeRoute>.Insert()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TradeRouteBestLocation>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TradeRoute>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TradeRoute>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TradeRouteBestLocation>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TradeRouteCalculator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TradeRoute));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0B30D) = 1;
            f8 = f0;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.TradeRouteCalculator));
            L_1FDBFDC:
            local_88 = 0;
            local_90 = 0;
            local_80 = 0;
            local_68 = 0;
            local_70 = 0;
            local_60 = 0;
            local_5c = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1FDC004;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1FDC004:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_1FDC75C;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = 0;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) < 1) {
                x2 = MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18);
                goto L_1FDC034;
            }
            System.Array.Clear(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10), 0, MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18));
            L_1FDC034:
            if (this.engine == 0) goto L_1FDC75C;
            if (MEM64(this.engine + 0x608) == 0) {
                x0 = MEM64(this.engine + 0x608);
                goto L_1FDC75C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.engine + 0x608));
            local_18 = scene;
            local_80 = local_40;
            local_90 = local_50;
            f10 = (float)(minVolume);
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List<TradeRouteBestLocation>.get_Item()));
            x24 = &slot(methodof(System.Collections.Generic.List<TradeRoute>.get_Item()));
            L_1FDC080:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x80));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FDC618;
            }
            if (x25 == 0) {
                x0 = t2;
                goto L_1FDC750;
            }
            if (MEM64(x25 + 0x20) == 0) {
                x0 = t2;
                goto L_1FDC754;
            }
            if (MEM64(MEM64(x25 + 0x20) + 0x188) == 0) {
                x0 = t2;
                goto L_1FDC758;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = MEM64(MEM64(MEM64(x25 + 0x20) + 0x188) + 0x20);
                x26 = MEM64(MEM64(x25 + 0x20) + 0x188);
                goto L_1FDC0CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = MEM64(MEM64(MEM64(x25 + 0x20) + 0x188) + 0x20);
            x26 = MEM64(MEM64(x25 + 0x20) + 0x188);
            L_1FDC0CC:
            t3 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FDC080;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) goto L_1FDC0F8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            L_1FDC0F8:
            t4 = UnityEngine.Object.op_Equality(sourceFaction, 0);
            if ((t4 & 1) != 0) goto L_1FDC13C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = MEM64(x26 + 0xA8);
                goto L_1FDC128;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = MEM64(x26 + 0xA8);
            L_1FDC128:
            t5 = UnityEngine.Object.op_Equality(x19, 0);
            if ((t5 & 1) == 0) goto L_1FDC4D0;
            L_1FDC13C:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) goto L_1FDC154;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            L_1FDC154:
            t6 = UnityEngine.Object.op_Equality(scene, 0);
            if ((((maxJumpDistance < 0 ? 1 : 0) | t6) & 1) != 0) {
                x0 = t6;
                goto L_1FDC198;
            }
            if (scene == 0) {
                x0 = t6;
                goto L_1FDC780;
            }
            t7 = Pixelfactor.IP.Engine.Sector.GetJumpDistanceTo(scene, MEM64(x26 + 0x20));
            if (t7 > maxJumpDistance) {
                x0 = t7;
                goto L_1FDC080;
            }
            x0 = t7;
            L_1FDC198:
            if (this.engine == 0) goto L_1FDC770;
            if (MEM64(this.engine + 0x360) == 0) {
                x0 = MEM64(this.engine + 0x360);
                goto L_1FDC774;
            }
            t8 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.engine + 0x360));
            local_60 = local_40;
            local_70 = local_50;
            x0 = t8;
            L_1FDC1CC:
            t9 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x60));
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_1FDC4AC;
            }
            if (x27 == 0) {
                x0 = t9;
                goto L_1FDC520;
            }
            if (MEM8(x27 + 0x25) != 0) {
                x0 = t9;
                goto L_1FDC1CC;
            }
            if (MEM8(x27 + 0x4A) == 0) {
                x0 = t9;
                goto L_1FDC1CC;
            }
            if ((minOpinionFromSource & 1) == 0) goto L_1FDC20C;
            if (MEM8(x27 + 0x48) != 0) {
                x0 = t9;
                goto L_1FDC1CC;
            }
            L_1FDC20C:
            local_5c = 0;
            t10 = Pixelfactor.IP.Engine.CargoTrader.GetPriceMultiplier(x25, x27, 0, -1, 1, (sp + 0x5c));
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_1FDC1CC;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_1FDC248;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1FDC248:
            t11 = Pixelfactor.IP.Engine.UnitExtensions.GetCargoCountOf(x26, x27);
            if (t11 < 1) {
                x0 = t11;
                goto L_1FDC1CC;
            }
            if ((MEM32(x27 + 0x64) * (float)(t11)) <= f10) {
                x0 = t11;
                goto L_1FDC1CC;
            }
            Pixelfactor.IP.Engine.TradeRouteCalculator.PopulateBestBuySellLocation(this, x27, 1, x25, 0, scene, maxJumpDistance, sourceFaction);
            if (this.BestLocationCache == 0) goto L_1FDC4A4;
            x28 = t11;
            x8 = this.BestLocationCache;
            L_1FDC2B4:
            if (x29 >= MEM32(x8 + 0x18)) goto L_1FDC1CC;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.TradeRoute));
            if (x0 == 0) {
                x19 = x0;
                goto L_1FDC528;
            }
            System.Object.ctor(x0);
            MEM64(x0 + 0x18) = x27;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), x27);
            MEM64(x0 + 0x10) = x25;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), x25);
            if (this.BestLocationCache == 0) {
                x0 = this.BestLocationCache;
                x19 = x0;
                goto L_1FDC530;
            }
            t12 = System.Collections.Generic.List<TradeRouteBestLocation>.get_Item(this.BestLocationCache, x29);
            MEM64(x0 + 0x30) = t12;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), t12);
            if (MEM64(x25 + 0x20) == 0) {
                x19 = x0;
                goto L_1FDC538;
            }
            if (MEM64(MEM64(x25 + 0x20) + 0x188) == 0) {
                x19 = x0;
                goto L_1FDC540;
            }
            if (MEM64((x0 + 0x30)) == 0) {
                x19 = x0;
                goto L_1FDC548;
            }
            if (MEM64(MEM64((x0 + 0x30)) + 0x20) == 0) {
                x19 = x0;
                goto L_1FDC550;
            }
            if (MEM64(MEM64(MEM64((x0 + 0x30)) + 0x20) + 0x188) == 0) {
                x19 = x0;
                goto L_1FDC558;
            }
            if (MEM64(MEM64(MEM64(x25 + 0x20) + 0x188) + 0x20) == 0) {
                x0 = MEM64(MEM64(MEM64(x25 + 0x20) + 0x188) + 0x20);
                x19 = x0;
                goto L_1FDC570;
            }
            t13 = Pixelfactor.IP.Engine.Sector.GetJumpDistanceTo(MEM64(MEM64(MEM64(x25 + 0x20) + 0x188) + 0x20), MEM64(MEM64(MEM64(MEM64((x0 + 0x30)) + 0x20) + 0x188) + 0x20));
            MEM32(x0 + 0x24) = t13;
            MEM32(x0 + 0x38) = x28;
            if (this.BestLocationCache == 0) {
                x0 = this.BestLocationCache;
                x19 = x0;
                goto L_1FDC560;
            }
            System.Collections.Generic.List<TradeRouteBestLocation>.get_Item(this.BestLocationCache, x29);
            MEM32(x0 + 0x2C) = (x1 - (f9 * (float)(MEM32(x27 + 0x28))));
            MEM32(x0 + 0x28) = ((x1 - (f9 * (float)(MEM32(x27 + 0x28)))) / MEM32(x27 + 0x64));
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x19 = x0;
                goto L_1FDC3C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x19 = x0;
            L_1FDC3C0:
            t14 = Pixelfactor.IP.Engine.UnitExtensions.GetCargoCountOf(x26, x27);
            MEM32(x19 + 0x20) = (MEM32(x19 + 0x2C) * (float)(t14));
            x22 = 0;
            L_1FDC3E4:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x8 = MEM64(x23);
                goto L_1FDC3FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x8 = MEM64(x23);
            L_1FDC3FC:
            if (MEM64(MEM64(x8 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x8 + 0xB8));
                goto L_1FDC508;
            }
            if (x22 >= MEM32(MEM64(MEM64(x8 + 0xB8)) + 0x18)) goto L_1FDC460;
            if (MEM32(x8 + 0xE0) != 0) {
                f11 = MEM32(x19 + 0x2C);
                x0 = MEM64(MEM64(x8 + 0xB8));
                goto L_1FDC438;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            if (MEM64(MEM64(MEM64(x23) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(MEM64(x23) + 0xB8));
                goto L_1FDC518;
            }
            f11 = MEM32(x19 + 0x2C);
            x0 = MEM64(MEM64(MEM64(x23) + 0xB8));
            L_1FDC438:
            t15 = System.Collections.Generic.List<object>.get_Item(x0, x22);
            if (t15 == 0) {
                x0 = t15;
                goto L_1FDC510;
            }
            if (f11 >= 0) goto L_1FDC45C;
            x22 = (x22 + 1);
            goto L_1FDC3E4;
            L_1FDC45C:
            x8 = MEM64(x23);
            L_1FDC460:
            if (MEM32(x8 + 0xE0) != 0) goto L_1FDC474;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x8 = MEM64(x23);
            L_1FDC474:
            if (MEM64(MEM64(x8 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x8 + 0xB8));
                goto L_1FDC568;
            }
            System.Collections.Generic.List<object>.Insert(MEM64(MEM64(x8 + 0xB8)), x22, x19);
            if (this.BestLocationCache != 0) {
                x8 = this.BestLocationCache;
                goto L_1FDC2B4;
            }
            L_1FDC4A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FDC750;
            L_1FDC4AC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            if (0 == 0) {
                x19 = 0;
                goto L_1FDC080;
            }
            x19 = 0;
            goto L_1FDC778;
            L_1FDC4D0:
            if (MEM64(x26 + 0xA8) == 0) {
                x0 = MEM64(x26 + 0xA8);
                goto L_1FDC784;
            }
            t16 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileTo(MEM64(x26 + 0xA8), sourceFaction);
            if ((t16 & 1) != 0) {
                x0 = t16;
                goto L_1FDC080;
            }
            if (MEM64(x26 + 0xA8) == 0) {
                x0 = MEM64(x26 + 0xA8);
                goto L_1FDC788;
            }
            t17 = Pixelfactor.IP.Engine.Factions.Faction.GetOpinion(MEM64(x26 + 0xA8), sourceFaction);
            if (t17 < f8) goto L_1FDC080;
            goto L_1FDC13C;
            L_1FDC508:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FDC750;
            L_1FDC510:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FDC750;
            L_1FDC518:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FDC750;
            L_1FDC520:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FDC750;
            L_1FDC528:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FDC750;
            L_1FDC530:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FDC750;
            L_1FDC538:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FDC750;
            L_1FDC540:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FDC750;
            L_1FDC548:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FDC750;
            L_1FDC550:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FDC750;
            L_1FDC558:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FDC750;
            L_1FDC560:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FDC750;
            L_1FDC568:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FDC750;
            L_1FDC570:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FDC750;
            L_1FDC618:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x80));
            L_1FDC62C:
            if (x19 == 0) goto L_1FDC75C;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x8 = MEM64(x23);
                goto L_1FDC64C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x8 = MEM64(x23);
            L_1FDC64C:
            if (MEM64(MEM64(x8 + 0xB8)) == 0) goto L_1FDC75C;
            if ((MEM32(MEM64(MEM64(x8 + 0xB8)) + 0x18) > MEM32(x19 + 0x18) ? MEM32(x19 + 0x18) : MEM32(MEM64(MEM64(x8 + 0xB8)) + 0x18)) < 1) {
                x19 = (MEM32(MEM64(MEM64(x8 + 0xB8)) + 0x18) > MEM32(x19 + 0x18) ? MEM32(x19 + 0x18) : MEM32(MEM64(MEM64(x8 + 0xB8)) + 0x18));
                goto L_1FDC700;
            }
            x19 = (MEM32(MEM64(MEM64(x8 + 0xB8)) + 0x18) > MEM32(x19 + 0x18) ? MEM32(x19 + 0x18) : MEM32(MEM64(MEM64(x8 + 0xB8)) + 0x18));
            x20 = 0;
            x21 = (ignoreEquipment + 0x20);
            x25 = (int)((MEM32(MEM64(MEM64(x8 + 0xB8)) + 0x18) > MEM32(x19 + 0x18) ? MEM32(x19 + 0x18) : MEM32(MEM64(MEM64(x8 + 0xB8)) + 0x18)));
            L_1FDC684:
            if (MEM32(x8 + 0xE0) != 0) goto L_1FDC698;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x8 = MEM64(x23);
            L_1FDC698:
            if (MEM64(MEM64(x8 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x8 + 0xB8));
                goto L_1FDC75C;
            }
            t18 = System.Collections.Generic.List<object>.get_Item(MEM64(MEM64(x8 + 0xB8)), x20);
            if (t18 == 0) {
                x0 = t18;
                x22 = t18;
                goto L_1FDC6CC;
            }
            il2cpp_helper_0xB0EA84(t18);
            if (x0 == 0) goto L_1FDC764;
            x22 = t18;
            L_1FDC6CC:
            if (x20 >= MEM32(x26 + 0x18)) goto L_1FDC760;
            MEM64(x21) = x22;
            IL2CPP_WRITE_BARRIER(x21, x22);
            if ((x20 + 1) >= x25) goto L_1FDC700;
            x20 = (x20 + 1);
            x21 = (x21 + 8);
            x8 = MEM64(x23);
            goto L_1FDC684;
            L_1FDC700:
            return x19;
            L_1FDC750:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FDC754:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FDC758:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FDC75C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FDC760:
            il2cpp_helper_0xB0EBC8(x0);
            L_1FDC764:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            L_1FDC770:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FDC774:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FDC778:
            il2cpp_helper_0xAF5570(x19);
            L_1FDC780:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FDC784:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FDC788:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FDC7F0;
            L_1FDC7F0:
            if (x1 != 1) {
                x26 = x0;
                goto L_1FDC830;
            }
            t19 = __cxa_begin_catch(x0);
            t20 = __cxa_end_catch(t19);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x80));
            if (MEM64(t19) == 0) goto L_1FDC62C;
            il2cpp_helper_0xAF5570(MEM64(t19));
            x26 = x0;
            L_1FDC830:
            x19 = 0;
            goto L_1FDC83C;
            L_1FDC83C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x80));
            if (x19 != 0) goto L_1FDC85C;
            _Unwind_Resume(x26);
            L_1FDC85C:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FDC868 Offset: 0x1FDC868
        private void Start()
        {
            if ((*(0x3B0B30E) & 1) != 0) {
                x19 = this;
                goto L_1FDC894;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0B30E) = 1;
            L_1FDC894:
            if (this.EditorSorter == 0) {
                x0 = this.EditorSorter;
                goto L_1FDC910;
            }
            MEM64(this.EditorSorter + 0x10) = this;
            IL2CPP_WRITE_BARRIER((this.EditorSorter + 0x10), this);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FDC8C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FDC8C0:
            if (*(0x3B067FB) != 0) goto L_1FDC8E0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FDC8E0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FDC8F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FDC8F4:
            this.engine = MEM64(MEM64(x0 + 0xB8) + 0x10);
            IL2CPP_WRITE_BARRIER((this + 0x20), MEM64(MEM64(x0 + 0xB8) + 0x10)); // tail call
            return;
            L_1FDC910:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FDC914 Offset: 0x1FDC914
        private void Update()
        {
            if ((*(0x3B0B30F) & 1) != 0) {
                x19 = this;
                goto L_1FDC978;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TradeRoute>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TradeRoute>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TradeRoute>.Sort()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TradeRoute>.ToArray()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TradeRouteCalculator));
            *(0x3B0B30F) = 1;
            L_1FDC978:
            if (this.recalculate == 0) goto L_1FDCAF8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.TradeRouteCalculator) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.TradeRouteCalculator);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.TradeRouteCalculator));
                goto L_1FDC99C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TradeRouteCalculator));
            x0 = typeof(Pixelfactor.IP.Engine.TradeRouteCalculator);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.TradeRouteCalculator));
            L_1FDC99C:
            t1 = Pixelfactor.IP.Engine.TradeRouteCalculator.Recalculate(this, 0, -1, 0, 0, 1, MEM64(MEM64(x0 + 0xB8) + 0x8), x7);
            if (MEM64(MEM64(MEM64(x21) + 0xB8) + 0x10) == 0) {
                x0 = t1;
                goto L_1FDCB0C;
            }
            MEM32(MEM64(MEM64(MEM64(x21) + 0xB8) + 0x10) + 0x18) = 0;
            MEM32(MEM64(MEM64(MEM64(x21) + 0xB8) + 0x10) + 0x1C) = (MEM32(MEM64(MEM64(MEM64(x21) + 0xB8) + 0x10) + 0x1C) + 1);
            if (MEM32(MEM64(MEM64(MEM64(x21) + 0xB8) + 0x10) + 0x18) < 1) {
                x2 = MEM32(MEM64(MEM64(MEM64(x21) + 0xB8) + 0x10) + 0x18);
                x20 = t1;
                goto L_1FDC9FC;
            }
            System.Array.Clear(MEM64(MEM64(MEM64(MEM64(x21) + 0xB8) + 0x10) + 0x10), 0, MEM32(MEM64(MEM64(MEM64(x21) + 0xB8) + 0x10) + 0x18));
            x20 = t1;
            L_1FDC9FC:
            x20 = (int)(x20);
            x22 = &slot(methodof(System.Collections.Generic.List<TradeRoute>.ToArray()));
            x23 = &slot(methodof(System.Collections.Generic.List<TradeRoute>.Sort()));
            x24 = 0;
            x25 = &slot(methodof(System.Collections.Generic.List<TradeRoute>.Add()));
            L_1FDCA1C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FDCA30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FDCA30:
            if (x24 >= x20) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FDCABC;
            }
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FDCB0C;
            }
            if (x24 >= MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x18)) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FDCB10;
            }
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FDCB0C;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                x1 = MEM64((MEM64(MEM64(x0 + 0xB8) + 0x8) + x24) + 0x20);
                goto L_1FDCB0C;
            }
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                x1 = MEM64((MEM64(MEM64(x0 + 0xB8) + 0x8) + x24) + 0x20);
                x9 = MEM64(x25);
                goto L_1FDCAA4;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x18) = (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x18)) + 0x20) = MEM64((MEM64(MEM64(x0 + 0xB8) + 0x8) + x24) + 0x20);
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x18)) + 0x20), MEM64((MEM64(MEM64(x0 + 0xB8) + 0x8) + x24) + 0x20));
            goto L_1FDCAB4;
            L_1FDCAA4:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1FDCAB4:
            x24 = (x24 + 1);
            goto L_1FDCA1C;
            L_1FDCABC:
            if (x0 == 0) goto L_1FDCB0C;
            System.Collections.Generic.List<object>.Sort(x0, this.EditorSorter);
            if (MEM64(MEM64(MEM64(x21) + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(MEM64(x21) + 0xB8) + 0x10);
                goto L_1FDCB0C;
            }
            t2 = System.Collections.Generic.List<object>.ToArray(MEM64(MEM64(MEM64(x21) + 0xB8) + 0x10));
            this.EditorTradeRoutes = t2;
            IL2CPP_WRITE_BARRIER((this + 0x38), t2);
            MEM8((this + 0x38) - 0x8) = 0;
            L_1FDCAF8:
            return;
            L_1FDCB0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FDCB10:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1FDCB14 Offset: 0x1FDCB14
        public void .ctor()
        {
            if ((*(0x3B0B310) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<TradeRouteBestLocation>));
                goto L_1FDCB60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TradeRouteBestLocation>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<TradeRouteBestLocation>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TradeRouteSort));
            *(0x3B0B310) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<TradeRouteBestLocation>));
            L_1FDCB60:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FDCBDC;
            System.Collections.Generic.List<TradeRouteBestLocation>.ctor(x0);
            this.BestLocationCache = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.TradeRouteSort));
            if (x0 == 0) goto L_1FDCBDC;
            System.Object.ctor(x0);
            this.EditorSorter = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            this.EditorSortMode = 2;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1FDCBDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FDCBE0 Offset: 0x1FDCBE0
        private static void .cctor()
        {
            if ((*(0x3B0B311) & 1) != 0) {
                x20 = &slot(typeof(System.Collections.Generic.List<TradeRoute>));
                goto L_1FDCC38;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TradeRoute>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<TradeRoute>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TradeRouteCalculator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TradeRoute[]));
            *(0x3B0B311) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<TradeRoute>));
            L_1FDCC38:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1FDCCE0;
            System.Collections.Generic.List<object>.ctor(x0);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.TradeRouteCalculator) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.Engine.TradeRouteCalculator) + 0xB8), x0);
            il2cpp_helper_0xB0E9F0(typeof(Pixelfactor.IP.Engine.TradeRoute[]));
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.TradeRouteCalculator) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(typeof(Pixelfactor.IP.Engine.TradeRouteCalculator) + 0xB8) + 0x8), x0);
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1FDCCE0;
            System.Collections.Generic.List<object>.ctor(x0);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.TradeRouteCalculator) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(typeof(Pixelfactor.IP.Engine.TradeRouteCalculator) + 0xB8) + 0x10), x0); // tail call
            return;
            L_1FDCCE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
