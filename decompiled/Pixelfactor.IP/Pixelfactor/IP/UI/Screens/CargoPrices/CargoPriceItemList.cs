// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.CargoPrices
// TypeDefIndex: 821
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.CargoPrices
{
    public class CargoPriceItemList : ScrollList<CargoPriceData>
    {
        // ---- Fields ----
        private static List<CargoPriceData> traderCache; // 0x0
        public int SortDirection; // 0xF8
        public SortPriceMode SortMode; // 0xFC
        public CargoPricesScreen TradePricesUI; // 0x100
        public TradeType TradeType; // 0x108

        // ---- Methods ----

        // RVA: 0x1E9CE88 Offset: 0x1E9CE88
        public void GetTraders(CargoClass cargoClass)
        {
            if ((*(0x3B0A685) & 1) != 0) {
                x1 = cargoClass;
                x19 = this;
                x20 = cargoClass;
                x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPriceItemList));
                goto L_1E9D06C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPriceData));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPriceItemList));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderByDescending<CargoPriceData, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderByDescending<CargoPriceData, Nullable<int>>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderBy<CargoPriceData, bool>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderBy<CargoPriceData, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ThenBy<CargoPriceData, bool>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ThenBy<CargoPriceData, Nullable<int>>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<CargoPriceData>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoTrader>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoTrader>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoTrader>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<CargoPriceData, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<CargoPriceData, Nullable<int>>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<CargoPriceData, int>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoPriceData>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoPriceData>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoTrader>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoPriceData>.get_Engine()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPriceItemList.<>c.<GetTraders>b__5_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPriceItemList.<>c.<GetTraders>b__5_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPriceItemList.<>c.<GetTraders>b__5_2()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPriceItemList.<>c.<GetTraders>b__5_3()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPriceItemList.<>c.<GetTraders>b__5_4()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPriceItemList.<>c.<GetTraders>b__5_5()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPriceItemList.<>c.<GetTraders>b__5_6()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPriceItemList.<>c.<GetTraders>b__5_7()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPriceItemList.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("" /* string literal */);
            *(0x3B0A685) = 1;
            x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPriceItemList));
            L_1E9D06C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            local_1c = 0;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_1E9D08C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_1E9D08C:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_1E9DA58;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = 0;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) < 1) {
                x2 = MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18);
                goto L_1E9D0BC;
            }
            System.Array.Clear(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10), 0, MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18));
            L_1E9D0BC:
            if (MEM64(this + 0x50) == 0) goto L_1E9DA58;
            if (MEM64(MEM64(this + 0x50) + 0x608) == 0) {
                x0 = MEM64(MEM64(this + 0x50) + 0x608);
                goto L_1E9DA58;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(this + 0x50) + 0x608));
            local_20 = local_0;
            local_30 = local_10;
            x0 = t1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x26 = 0x3b06000;
            x27 = &slot(typeof(UnityEngine.Object));
            L_1E9D10C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1E9D4A8;
            }
            local_1c = 0;
            if (MEM32(MEM64(x27) + 0xE0) != 0) goto L_1E9D134;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_1E9D134:
            t3 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1E9D10C;
            }
            if (x22 == 0) {
                x0 = t3;
                goto L_1E9DA3C;
            }
            t4 = Pixelfactor.IP.Engine.CargoTrader.get_Unit(x22);
            if (t4 == 0) {
                x0 = t4;
                goto L_1E9DA40;
            }
            if (MEM8(t4 + 0x30) == 0) {
                x0 = t4;
                goto L_1E9D10C;
            }
            if (MEM64(this + 0x50) == 0) {
                x0 = t4;
                goto L_1E9DA44;
            }
            if (MEM64(MEM64(this + 0x50) + 0x4B0) == 0) {
                x0 = MEM64(MEM64(this + 0x50) + 0x4B0);
                goto L_1E9DA48;
            }
            t5 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(MEM64(this + 0x50) + 0x4B0));
            if (t5 == 0) {
                x0 = t5;
                goto L_1E9DA4C;
            }
            t6 = Pixelfactor.IP.Engine.CargoTrader.get_Unit(x22);
            if (MEM64(t5 + 0xA0) == 0) {
                x0 = t6;
                x1 = t6;
                goto L_1E9DA50;
            }
            t7 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsUnitDiscoveredOrOwned(MEM64(t5 + 0xA0), t6, 0);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1E9D10C;
            }
            t8 = Pixelfactor.IP.Engine.CargoTrader.get_Unit(x22);
            if (t8 == 0) {
                x0 = t8;
                goto L_1E9DA54;
            }
            t9 = Pixelfactor.IP.Engine.Unit.get_IsDockable(t8);
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_1E9D10C;
            }
            if (this.TradeType != 1) {
                x0 = t9;
                x8 = this.TradeType;
                goto L_1E9D1EC;
            }
            t10 = Pixelfactor.IP.Engine.CargoTrader.IsBuyerOf(x22, cargoClass);
            if ((t10 & 1) != 0) goto L_1E9D208;
            x0 = t10;
            x8 = this.TradeType;
            L_1E9D1EC:
            if (x8 != 1) goto L_1E9D10C;
            t11 = Pixelfactor.IP.Engine.CargoTrader.IsSellerOf(x22, cargoClass);
            if ((t11 & 1) == 0) {
                x0 = t11;
                goto L_1E9D10C;
            }
            L_1E9D208:
            t12 = Pixelfactor.IP.Engine.CargoTrader.HasInfiniteOf(x22, cargoClass);
            if ((t12 & 1) == 0) goto L_1E9D240;
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) goto L_1E9D234;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            L_1E9D234:
            t13 = Pixelfactor.IP.Engine.TextFormattingHelper.get_UnlimitedCargoText();
            x0 = t13;
            goto L_1E9D294;
            L_1E9D240:
            t14 = Pixelfactor.IP.Engine.CargoTrader.get_Unit(x22);
            if (t14 == 0) {
                x0 = t14;
                goto L_1E9DA64;
            }
            if (MEM64(t14 + 0x88) == 0) {
                x0 = t14;
                goto L_1E9DA60;
            }
            if (MEM64(MEM64(t14 + 0x88) + 0xC8) == 0) {
                x0 = MEM64(MEM64(t14 + 0x88) + 0xC8);
                goto L_1E9DA5C;
            }
            t15 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetCountOf(MEM64(MEM64(t14 + 0x88) + 0xC8), cargoClass);
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x23 = t15;
                goto L_1E9D288;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x23 = t15;
            L_1E9D288:
            t16 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCargoAmount(x23);
            x0 = t16;
            L_1E9D294:
            if (MEM64(this + 0x50) == 0) {
                x0 = MEM64(this + 0x50);
                goto L_1E9DA68;
            }
            t17 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(this + 0x50));
            t18 = Pixelfactor.IP.Engine.CargoTrader.GetPrice(x22, cargoClass, t17, this.TradeType, 1, (sp + 0x1c));
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPriceData));
            if (x0 == 0) {
                x28 = x25;
                goto L_1E9DA6C;
            }
            System.Object.ctor(x0);
            MEM64(x0 + 0x28) = x22;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), x22);
            if ((t18 & 1) == 0) {
                x23 = x0;
                x24 = x0;
                x28 = x25;
                goto L_1E9D32C;
            }
            local_0 = 0;
            System.Nullable<int>.ctor(sp, 0);
            x23 = x0;
            x24 = x0;
            x28 = x25;
            x8 = 0;
            goto L_1E9D330;
            L_1E9D32C:
            x8 = 0;
            L_1E9D330:
            MEM64(x23 + 0x20) = x24;
            MEM64((x23 + 0x20) - 0x8) = x8;
            IL2CPP_WRITE_BARRIER((x23 + 0x20), x24);
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1E9D354;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1E9D354:
            if (MEM8(x26 + 0x7FB) != 0) goto L_1E9D36C;
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x26 + 0x7FB) = 1;
            L_1E9D36C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1E9D380;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1E9D380:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E9DA70;
            }
            t19 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t19 == 0) {
                x0 = t19;
                goto L_1E9DA74;
            }
            if (MEM64(this + 0x50) == 0) {
                x0 = t19;
                goto L_1E9DA78;
            }
            t20 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(this + 0x50));
            if (t20 == 0) {
                x0 = t20;
                goto L_1E9DA7C;
            }
            t21 = Pixelfactor.IP.Engine.CargoTrader.get_Unit(x22);
            if (t21 == 0) {
                x0 = t21;
                goto L_1E9DA80;
            }
            if (MEM64(t19 + 0xA0) == 0) {
                x0 = t21;
                goto L_1E9DA84;
            }
            t22 = Pixelfactor.IP.Engine.Factions.FactionIntel.GetMinSectorJumpCount(MEM64(t19 + 0xA0), MEM64(t20 + 0x20), MEM64(t21 + 0x20));
            local_0 = 0;
            System.Nullable<int>.ctor(sp, t22);
            MEM64(x23 + 0x10) = 0;
            if ((((0 & 0xff) != 0 ? 1 : 0) & 0) == 0) {
                x25 = x28;
                goto L_1E9D420;
            }
            MEM64(x23 + 0x10) = 0;
            x25 = x28;
            L_1E9D420:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_1E9D434;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_1E9D434:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_1E9DA88;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_1E9DA8C;
            }
            if (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                x9 = methodof(System.Collections.Generic.List<CargoPriceData>.Add());
                goto L_1E9D490;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18)) + 0x20) = x23;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18)) + 0x20), x23);
            goto L_1E9D10C;
            L_1E9D490:
            System.Collections.Generic.List<object>.AddWithResize(x0, x23);
            goto L_1E9D10C;
            L_1E9D4A8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPriceItemList.<>c));
            L_1E9D4C4:
            if (this.SortMode == 0) goto L_1E9D6D8;
            if (this.SortMode != 1) goto L_1E9DA1C;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = this.SortDirection;
                x8 = MEM64(x25);
                goto L_1E9D4F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = this.SortDirection;
            x8 = MEM64(x25);
            L_1E9D4F0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                x19 = MEM64(MEM64(x8 + 0xB8));
                goto L_1E9D50C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            x19 = MEM64(MEM64(x8 + 0xB8));
            L_1E9D50C:
            if (x20 != 1) {
                x8 = MEM64(x0 + 0xB8);
                goto L_1E9D79C;
            }
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1E9D57C;
            }
            if (MEM32(x0 + 0xE0) != 0) goto L_1E9D530;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            L_1E9D530:
            il2cpp_helper_0xB0EBB0(typeof(System.Func<CargoPriceData, bool>));
            if (x0 == 0) goto L_1E9DA58;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPriceItemList.<>c.<GetTraders>b__5_0()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x8), x0);
            x20 = x0;
            L_1E9D57C:
            t23 = System.Linq.Enumerable.OrderBy<object, bool>(x19, x20);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = t23;
                x8 = MEM64(x22);
                goto L_1E9D5B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = t23;
            x8 = MEM64(x22);
            L_1E9D5B0:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x20 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_1E9D61C;
            }
            if (MEM32(x8 + 0xE0) != 0) goto L_1E9D5D0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x8 = MEM64(x22);
            L_1E9D5D0:
            il2cpp_helper_0xB0EBB0(typeof(System.Func<CargoPriceData, bool>));
            if (x0 == 0) goto L_1E9DA58;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPriceItemList.<>c.<GetTraders>b__5_1()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x10), x0);
            x20 = x0;
            L_1E9D61C:
            t24 = System.Linq.Enumerable.ThenBy<object, bool>(x19, x20);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = t24;
                x8 = MEM64(x22);
                goto L_1E9D650;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = t24;
            x8 = MEM64(x22);
            L_1E9D650:
            if (MEM64(MEM64(x8 + 0xB8) + 0x18) != 0) {
                x20 = MEM64(MEM64(x8 + 0xB8) + 0x18);
                goto L_1E9D6BC;
            }
            if (MEM32(x8 + 0xE0) != 0) goto L_1E9D670;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x8 = MEM64(x22);
            L_1E9D670:
            il2cpp_helper_0xB0EBB0(typeof(System.Func<CargoPriceData, Nullable<int>>));
            if (x0 == 0) goto L_1E9DA58;
            System.Func<object, Nullable<int>>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPriceItemList.<>c.<GetTraders>b__5_2()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x18), x0);
            x20 = x0;
            L_1E9D6BC:
            t25 = System.Linq.Enumerable.ThenBy<object, Nullable<int>>(x19, x20);
            x0 = t25;
            goto L_1E9D9D8;
            L_1E9D6D8:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = MEM32(x19 + 0xF8);
                x8 = MEM64(x25);
                goto L_1E9D6F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = MEM32(x19 + 0xF8);
            x8 = MEM64(x25);
            L_1E9D6F4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                x19 = MEM64(MEM64(x8 + 0xB8));
                goto L_1E9D710;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            x19 = MEM64(MEM64(x8 + 0xB8));
            L_1E9D710:
            if (x20 != 1) {
                x8 = MEM64(x0 + 0xB8);
                goto L_1E9D95C;
            }
            if (MEM64(MEM64(x0 + 0xB8) + 0x38) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x38);
                goto L_1E9D780;
            }
            if (MEM32(x0 + 0xE0) != 0) goto L_1E9D734;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            L_1E9D734:
            il2cpp_helper_0xB0EBB0(typeof(System.Func<CargoPriceData, int>));
            if (x0 == 0) goto L_1E9DA58;
            System.Func<object, int>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPriceItemList.<>c.<GetTraders>b__5_6()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x38) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x38), x0);
            x20 = x0;
            L_1E9D780:
            t26 = System.Linq.Enumerable.OrderBy<object, int>(x19, x20);
            x0 = t26;
            goto L_1E9D9D8;
            L_1E9D79C:
            if (MEM64(x8 + 0x20) != 0) {
                x20 = MEM64(x8 + 0x20);
                goto L_1E9D800;
            }
            if (MEM32(x0 + 0xE0) != 0) goto L_1E9D7B4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            L_1E9D7B4:
            il2cpp_helper_0xB0EBB0(typeof(System.Func<CargoPriceData, bool>));
            if (x0 == 0) goto L_1E9DA58;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPriceItemList.<>c.<GetTraders>b__5_3()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x20), x0);
            x20 = x0;
            L_1E9D800:
            t27 = System.Linq.Enumerable.OrderBy<object, bool>(x19, x20);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = t27;
                x8 = MEM64(x22);
                goto L_1E9D834;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = t27;
            x8 = MEM64(x22);
            L_1E9D834:
            if (MEM64(MEM64(x8 + 0xB8) + 0x28) != 0) {
                x20 = MEM64(MEM64(x8 + 0xB8) + 0x28);
                goto L_1E9D8A0;
            }
            if (MEM32(x8 + 0xE0) != 0) goto L_1E9D854;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x8 = MEM64(x22);
            L_1E9D854:
            il2cpp_helper_0xB0EBB0(typeof(System.Func<CargoPriceData, bool>));
            if (x0 == 0) goto L_1E9DA58;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPriceItemList.<>c.<GetTraders>b__5_4()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x28) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x28), x0);
            x20 = x0;
            L_1E9D8A0:
            t28 = System.Linq.Enumerable.ThenBy<object, bool>(x19, x20);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = t28;
                x8 = MEM64(x22);
                goto L_1E9D8D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = t28;
            x8 = MEM64(x22);
            L_1E9D8D4:
            if (MEM64(MEM64(x8 + 0xB8) + 0x30) != 0) {
                x20 = MEM64(MEM64(x8 + 0xB8) + 0x30);
                goto L_1E9D940;
            }
            if (MEM32(x8 + 0xE0) != 0) goto L_1E9D8F4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x8 = MEM64(x22);
            L_1E9D8F4:
            il2cpp_helper_0xB0EBB0(typeof(System.Func<CargoPriceData, Nullable<int>>));
            if (x0 == 0) goto L_1E9DA58;
            System.Func<object, Nullable<int>>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPriceItemList.<>c.<GetTraders>b__5_5()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x30) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x30), x0);
            x20 = x0;
            L_1E9D940:
            t29 = System.Linq.Enumerable.OrderByDescending<object, Nullable<int>>(x19, x20);
            x0 = t29;
            goto L_1E9D9D8;
            L_1E9D95C:
            if (MEM64(x8 + 0x40) != 0) {
                x20 = MEM64(x8 + 0x40);
                goto L_1E9D9C0;
            }
            if (MEM32(x0 + 0xE0) != 0) goto L_1E9D974;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            L_1E9D974:
            il2cpp_helper_0xB0EBB0(typeof(System.Func<CargoPriceData, int>));
            if (x0 == 0) goto L_1E9DA58;
            System.Func<object, int>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPriceItemList.<>c.<GetTraders>b__5_7()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x40) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x40), x0);
            x20 = x0;
            L_1E9D9C0:
            t30 = System.Linq.Enumerable.OrderByDescending<object, int>(x19, x20);
            x0 = t30;
            L_1E9D9D8:
            t31 = System.Linq.Enumerable.ToList<object>(x0);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x19 = t31;
                x8 = MEM64(x25);
                goto L_1E9DA04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x19 = t31;
            x8 = MEM64(x25);
            L_1E9DA04:
            MEM64(MEM64(x8 + 0xB8)) = x19;
            IL2CPP_WRITE_BARRIER(MEM64(MEM64(x25) + 0xB8), x19);
            L_1E9DA1C:
            return;
            L_1E9DA3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E9DA40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E9DA44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E9DA48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E9DA4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E9DA50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E9DA54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E9DA58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E9DA5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E9DA60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E9DA64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E9DA68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E9DA6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E9DA70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E9DA74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E9DA78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E9DA7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E9DA80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E9DA84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E9DA88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E9DA8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1E9DB30;
            L_1E9DB30:
            x20 = x0;
            x25 = x28;
            x8 = x1;
            goto L_1E9DB68;
            L_1E9DB68:
            if (x8 != 1) goto L_1E9DBA8;
            t32 = __cxa_begin_catch(x20);
            t33 = __cxa_end_catch(t32);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t32) == 0) {
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPriceItemList.<>c));
                goto L_1E9D4C4;
            }
            il2cpp_helper_0xAF5570(MEM64(t32));
            L_1E9DBA8:
            x21 = 0;
            goto L_1E9DBB4;
            L_1E9DBB4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_1E9DBD4;
            _Unwind_Resume(x20);
            L_1E9DBD4:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1E9DBE0 Offset: 0x1E9DBE0
        protected override void OnRefreshing()
        {
            if ((*(0x3B0A686) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E9DC24;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPriceItemList));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoPriceData>.OnRefreshing()));
            *(0x3B0A686) = 1;
            L_1E9DC24:
            if (this.TradePricesUI == 0) goto L_1E9DCC0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.TradePricesUI + 0xF8);
                goto L_1E9DC48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.TradePricesUI + 0xF8);
            L_1E9DC48:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E9DCA4;
            if (this.TradePricesUI == 0) {
                x0 = t1;
                goto L_1E9DCC0;
            }
            Pixelfactor.IP.UI.Screens.CargoPrices.CargoPriceItemList.GetTraders(this, MEM64(this.TradePricesUI + 0xF8));
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPriceItemList) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPriceItemList);
                goto L_1E9DC8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPriceItemList));
            x0 = typeof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPriceItemList);
            L_1E9DC8C:
            t2 = INDIRECT_CALL(MEM64(this.traderCache + 0x1E8))(this, MEM64(MEM64(x0 + 0xB8)), MEM64(this.traderCache + 0x1F0), x3, x4, x5, x6, x7);
            L_1E9DCA4:
            Pixelfactor.IP.UI.ScrollList<object>.OnRefreshing(this); // tail call
            return;
            L_1E9DCC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9DCC4 Offset: 0x1E9DCC4
        public void .ctor()
        {
            if ((*(0x3B0A687) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<CargoPriceData>));
                goto L_1E9DD04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoPriceData>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<CargoPriceData>));
            *(0x3B0A687) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<CargoPriceData>));
            L_1E9DD04:
            this.SortDirection = f0;
            this.TradeType = 1;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<CargoPriceData>..ctor()));
                goto L_1E9DD2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<CargoPriceData>..ctor()));
            L_1E9DD2C:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
        }

        // RVA: 0x1E9DD40 Offset: 0x1E9DD40
        private static void .cctor()
        {
            if ((*(0x3B0A688) & 1) != 0) {
                x20 = &slot(typeof(System.Collections.Generic.List<CargoPriceData>));
                goto L_1E9DD88;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPriceItemList));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoPriceData>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<CargoPriceData>));
            *(0x3B0A688) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<CargoPriceData>));
            L_1E9DD88:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1E9DDD4;
            System.Collections.Generic.List<object>.ctor(x0);
            MEM64(MEM64(typeof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPriceItemList) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPriceItemList) + 0xB8), x0); // tail call
            return;
            L_1E9DDD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
