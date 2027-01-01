// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 286
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class TradeItemListUI : ScrollList<CargoClass>
    {
        // ---- Fields ----
        public CargoTradeScreen TradeMenuUI; // 0xF8

        // ---- Methods ----

        // RVA: 0x20B1148 Offset: 0x20B1148
        protected override void OnRefreshing()
        {
            if ((*(0x3B0B9A4) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<CargoClass>));
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<CargoClass>.OnRefreshing()));
                x22 = 0x3b0b000;
                goto L_20B1258;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<KeyValuePair<CargoClass, int>, CargoClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<CargoClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<CargoClass, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<KeyValuePair<CargoClass, int>, CargoClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<CargoClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<CargoClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<CargoClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoClass>.OnRefreshing()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.TradeItemListUI.<>c.<OnRefreshing>b__1_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.TradeItemListUI.<>c.<OnRefreshing>b__1_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.TradeItemListUI.<>c));
            *(0x3B0B9A4) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<CargoClass>));
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<CargoClass>.OnRefreshing()));
            x22 = 0x3b0b000;
            L_20B1258:
            local_c = 0;
            Pixelfactor.IP.UI.ScrollList<object>.OnRefreshing(this);
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_20B1AE0;
            System.Collections.Generic.List<object>.ctor(x0);
            if (this.TradeMenuUI == 0) {
                x20 = x0;
                goto L_20B1AE0;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = x0;
                x21 = MEM64(this.TradeMenuUI + 0x100);
                x23 = MEM64(this.TradeMenuUI + 0x108);
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_20B12AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = x0;
            x21 = MEM64(this.TradeMenuUI + 0x100);
            x23 = MEM64(this.TradeMenuUI + 0x108);
            x24 = &slot(typeof(UnityEngine.Object));
            L_20B12AC:
            t1 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_20B1AA0;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_20B12D0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_20B12D0:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20B1AA0;
            }
            if (x23 == 0) {
                x0 = t2;
                goto L_20B1AE0;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(x23);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = t3;
                goto L_20B130C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = t3;
            L_20B130C:
            t4 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20B1AA0;
            }
            if (this.TradeMenuUI == 0) {
                x0 = t4;
                goto L_20B1AE0;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = MEM64(this.TradeMenuUI + 0x140);
                goto L_20B133C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = MEM64(this.TradeMenuUI + 0x140);
            L_20B133C:
            t5 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_20B1AA0;
            }
            local_c = 0;
            if (this.TradeMenuUI == 0) {
                x0 = this.TradeMenuUI;
                goto L_20B1AE0;
            }
            t6 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this.TradeMenuUI);
            if (t6 == 0) {
                x0 = t6;
                goto L_20B1AE0;
            }
            if (MEM32(typeof(Pixelfactor.IP.UI.TradeItemListUI.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.TradeItemListUI.<>c);
                x22 = MEM64(t6 + 0x360);
                x26 = &slot(typeof(Pixelfactor.IP.UI.TradeItemListUI.<>c));
                goto L_20B138C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.TradeItemListUI.<>c));
            x0 = typeof(Pixelfactor.IP.UI.TradeItemListUI.<>c);
            x22 = MEM64(t6 + 0x360);
            x26 = &slot(typeof(Pixelfactor.IP.UI.TradeItemListUI.<>c));
            L_20B138C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x24 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_20B13F4;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x24 = &slot(typeof(System.Func<CargoClass, bool>));
                goto L_20B13B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x26);
            x24 = &slot(typeof(System.Func<CargoClass, bool>));
            L_20B13B0:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_20B1AE0;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.TradeItemListUI.<>c.<OnRefreshing>b__1_0()));
            MEM64(MEM64(MEM64(x26) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x26) + 0xB8) + 0x8), x0);
            x24 = x0;
            L_20B13F4:
            t7 = System.Linq.Enumerable.Where<object>(x22, x24);
            if (t7 == 0) {
                x0 = t7;
                goto L_20B1AE0;
            }
            if (MEM16(MEM64(t7) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<CargoClass>);
                x22 = t7;
                goto L_20B144C;
            }
            x0 = t7;
            x1 = typeof(System.Collections.Generic.IEnumerable<CargoClass>);
            x10 = (MEM64(MEM64(t7) + 0xB0) + 8);
            x22 = t7;
            x8 = MEM64(t7);
            x9 = MEM16(MEM64(t7) + 0x12A);
            L_20B1434:
            if (MEM64(x10 - 0x8) == x1) goto L_20B145C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20B1434;
            }
            L_20B144C:
            il2cpp_helper_0xB00148(x22);
            goto L_20B1468;
            L_20B145C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20B1468:
            t8 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t8 == 0) {
                x0 = t8;
                x22 = t8;
                goto L_20B1B2C;
            }
            x0 = t8;
            x22 = t8;
            x27 = &slot(typeof(System.Collections.IEnumerator));
            x28 = &slot(methodof(System.Collections.Generic.List<CargoClass>.Add()));
            L_20B1494:
            if (MEM16(MEM64(x22) + 0x12A) == 0) {
                x1 = MEM64(x27);
                goto L_20B14C4;
            }
            x1 = MEM64(x27);
            x10 = (MEM64(MEM64(x22) + 0xB0) + 8);
            x8 = MEM64(x22);
            x9 = MEM16(MEM64(x22) + 0x12A);
            L_20B14AC:
            if (MEM64(x10 - 0x8) == x1) goto L_20B14D4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20B14AC;
            }
            L_20B14C4:
            il2cpp_helper_0xB00148(x22);
            goto L_20B14E0;
            L_20B14D4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20B14E0:
            t9 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_20B1704;
            }
            if (MEM16(MEM64(x22) + 0x12A) == 0) {
                x1 = local_b0;
                goto L_20B1520;
            }
            x0 = t9;
            x1 = local_b0;
            x10 = (MEM64(MEM64(x22) + 0xB0) + 8);
            x8 = MEM64(x22);
            x9 = MEM16(MEM64(x22) + 0x12A);
            L_20B1508:
            if (MEM64(x10 - 0x8) == x1) goto L_20B1530;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20B1508;
            }
            L_20B1520:
            il2cpp_helper_0xB00148(x22);
            goto L_20B153C;
            L_20B1530:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20B153C:
            t10 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            t11 = INDIRECT_CALL(MEM64(MEM64(this) + 0x258))(this, t10, MEM64(MEM64(this) + 0x260), x3, x4, x5, x6, x7);
            if ((t11 & 1) == 0) {
                x0 = t11;
                goto L_20B1494;
            }
            if (x21 == 0) {
                x0 = t11;
                x24 = t10;
                goto L_20B1AE4;
            }
            t12 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(x21);
            if (t12 == 0) {
                x0 = t12;
                x24 = t10;
                goto L_20B1AE8;
            }
            t13 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.HasCargo(t12, t10);
            t14 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(x23);
            if (t14 == 0) {
                x0 = t14;
                x24 = t10;
                goto L_20B1AEC;
            }
            t15 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.HasCargo(t14, t10);
            if (this.TradeMenuUI == 0) {
                x0 = t15;
                x24 = t10;
                goto L_20B1AF0;
            }
            if (MEM64(this.TradeMenuUI + 0x140) == 0) {
                x0 = MEM64(this.TradeMenuUI + 0x140);
                x24 = t10;
                goto L_20B1AF4;
            }
            t16 = Pixelfactor.IP.Engine.CargoTrader.HasSellPrice(MEM64(this.TradeMenuUI + 0x140), t10);
            if ((t16 & 1) == 0) {
                x24 = t10;
                x25 = t13;
                goto L_20B15D0;
            }
            x0 = t16;
            x24 = t10;
            x25 = t13;
            x26 = 1;
            goto L_20B161C;
            L_20B15D0:
            if (this.TradeMenuUI == 0) {
                x0 = this.TradeMenuUI;
                goto L_20B1B1C;
            }
            t17 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this.TradeMenuUI);
            if (t17 == 0) {
                x0 = t17;
                goto L_20B1B20;
            }
            if (MEM64(t17 + 0x4B0) == 0) {
                x0 = MEM64(t17 + 0x4B0);
                goto L_20B1B24;
            }
            t18 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(t17 + 0x4B0));
            if (MEM64(this.TradeMenuUI + 0x140) == 0) {
                x0 = t18;
                goto L_20B1B04;
            }
            t19 = Pixelfactor.IP.Engine.CargoTrader.GetSellPriceMultiplier(MEM64(this.TradeMenuUI + 0x140), x24, t18, 1, (sp + 12));
            x0 = t19;
            x26 = (t19 & 1);
            L_20B161C:
            if (this.TradeMenuUI == 0) goto L_20B1AF8;
            if (MEM64(this.TradeMenuUI + 0x140) == 0) {
                x0 = MEM64(this.TradeMenuUI + 0x140);
                goto L_20B1AFC;
            }
            t20 = Pixelfactor.IP.Engine.CargoTrader.HasBuyPrice(MEM64(this.TradeMenuUI + 0x140), x24);
            if (((t20 | ~ x25) & 1) != 0) {
                x0 = t20;
                goto L_20B1688;
            }
            if (this.TradeMenuUI == 0) {
                x0 = this.TradeMenuUI;
                goto L_20B1B08;
            }
            t21 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this.TradeMenuUI);
            if (t21 == 0) {
                x0 = t21;
                goto L_20B1B0C;
            }
            if (MEM64(t21 + 0x4B0) == 0) {
                x0 = MEM64(t21 + 0x4B0);
                goto L_20B1B10;
            }
            t22 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(t21 + 0x4B0));
            if (MEM64(this.TradeMenuUI + 0x140) == 0) {
                x0 = t22;
                goto L_20B1B14;
            }
            t23 = Pixelfactor.IP.Engine.CargoTrader.GetBuyPriceMultiplier(MEM64(this.TradeMenuUI + 0x140), x24, t22, 1, (sp + 12));
            x0 = t23;
            L_20B1688:
            if (this.TradeMenuUI == 0) goto L_20B1B00;
            if (((x26 | (x0 & 1)) | MEM8(this.TradeMenuUI + 0x130)) == 0) goto L_20B1494;
            MEM32(x20 + 0x1C) = (MEM32(x20 + 0x1C) + 1);
            if (MEM64(x20 + 0x10) == 0) goto L_20B1B18;
            if (MEM64(x20 + 0x18) >= MEM32(MEM64(x20 + 0x10) + 0x18)) {
                x9 = MEM64(x28);
                goto L_20B16E8;
            }
            MEM32(x20 + 0x18) = (MEM64(x20 + 0x18) + 1);
            MEM64((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x20) = x24;
            IL2CPP_WRITE_BARRIER(((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x20), x24);
            goto L_20B1494;
            L_20B16E8:
            System.Collections.Generic.List<object>.AddWithResize(x20, x24);
            goto L_20B1494;
            L_20B1704:
            if (x22 == 0) {
                x23 = 11;
                x24 = 0;
                x25 = &slot(typeof(Pixelfactor.IP.UI.TradeItemListUI.<>c));
                x27 = &slot(typeof(System.IDisposable));
                goto L_20B1778;
            }
            if (MEM16(MEM64(x22) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                x23 = 11;
                x24 = 0;
                x25 = &slot(typeof(Pixelfactor.IP.UI.TradeItemListUI.<>c));
                x27 = &slot(typeof(System.IDisposable));
                goto L_20B1750;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x22) + 0xB0) + 8);
            x23 = 11;
            x24 = 0;
            x25 = &slot(typeof(Pixelfactor.IP.UI.TradeItemListUI.<>c));
            x27 = &slot(typeof(System.IDisposable));
            x8 = MEM64(x22);
            x9 = MEM16(MEM64(x22) + 0x12A);
            L_20B1738:
            if (MEM64(x10 - 0x8) == x1) goto L_20B1760;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20B1738;
            }
            L_20B1750:
            il2cpp_helper_0xB00148(x22);
            goto L_20B176C;
            L_20B1760:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20B176C:
            t24 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t24;
            L_20B1778:
            if (x24 != 0) goto L_20B1B30;
            if (x23 == 11) goto L_20B1788;
            if (x23 != 0) goto L_20B1AC0;
            L_20B1788:
            if (x21 == 0) goto L_20B1AE0;
            t25 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(x21);
            if (t25 == 0) {
                x0 = t25;
                goto L_20B1AE0;
            }
            t26 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_Cargos(t25);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t26;
                x8 = MEM64(x25);
                goto L_20B17C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t26;
            x8 = MEM64(x25);
            L_20B17C0:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x22 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_20B182C;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x22 = &slot(typeof(System.Func<KeyValuePair<CargoClass, int>, CargoClass>));
                goto L_20B17E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x22 = &slot(typeof(System.Func<KeyValuePair<CargoClass, int>, CargoClass>));
            x8 = MEM64(x25);
            L_20B17E8:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_20B1AE0;
            System.Func<KeyValuePair<object, int>, object>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.TradeItemListUI.<>c.<OnRefreshing>b__1_1()));
            MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x25) + 0xB8) + 0x10), x0);
            x22 = x0;
            L_20B182C:
            t27 = System.Linq.Enumerable.Select<KeyValuePair<object, int>, object>(x21, x22);
            if (t27 == 0) {
                x0 = t27;
                goto L_20B1AE0;
            }
            if (MEM16(MEM64(t27) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<CargoClass>);
                x21 = t27;
                goto L_20B1884;
            }
            x0 = t27;
            x1 = typeof(System.Collections.Generic.IEnumerable<CargoClass>);
            x10 = (MEM64(MEM64(t27) + 0xB0) + 8);
            x21 = t27;
            x8 = MEM64(t27);
            x9 = MEM16(MEM64(t27) + 0x12A);
            L_20B186C:
            if (MEM64(x10 - 0x8) == x1) goto L_20B1894;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20B186C;
            }
            L_20B1884:
            il2cpp_helper_0xB00148(x21);
            goto L_20B18A0;
            L_20B1894:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20B18A0:
            t28 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t28 == 0) {
                x0 = t28;
                x21 = t28;
                goto L_20B1B38;
            }
            x0 = t28;
            x21 = t28;
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<CargoClass>));
            x25 = &slot(methodof(System.Collections.Generic.List<CargoClass>.Contains()));
            x26 = &slot(methodof(System.Collections.Generic.List<CargoClass>.Add()));
            L_20B18D4:
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_20B1904;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_20B18EC:
            if (MEM64(x10 - 0x8) == x1) goto L_20B1914;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20B18EC;
            }
            L_20B1904:
            il2cpp_helper_0xB00148(x21);
            goto L_20B1920;
            L_20B1914:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20B1920:
            t29 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t29 & 1) == 0) {
                x0 = t29;
                goto L_20B1A1C;
            }
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_20B1960;
            }
            x0 = t29;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_20B1948:
            if (MEM64(x10 - 0x8) == x1) goto L_20B1970;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20B1948;
            }
            L_20B1960:
            il2cpp_helper_0xB00148(x21);
            goto L_20B197C;
            L_20B1970:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20B197C:
            t30 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            t31 = INDIRECT_CALL(MEM64(MEM64(this) + 0x258))(this, t30, MEM64(MEM64(this) + 0x260), x3, x4, x5, x6, x7);
            if ((t31 & 1) == 0) {
                x0 = t31;
                goto L_20B18D4;
            }
            t32 = System.Collections.Generic.List<object>.Contains(x20, t30);
            if ((t32 & 1) != 0) {
                x0 = t32;
                goto L_20B18D4;
            }
            MEM32(x20 + 0x1C) = (MEM32(x20 + 0x1C) + 1);
            if (MEM64(x20 + 0x10) == 0) {
                x0 = t32;
                x22 = t30;
                goto L_20B1B28;
            }
            if (MEM64(x20 + 0x18) >= MEM32(MEM64(x20 + 0x10) + 0x18)) {
                x22 = t30;
                x9 = MEM64(x26);
                goto L_20B1A00;
            }
            MEM32(x20 + 0x18) = (MEM64(x20 + 0x18) + 1);
            MEM64((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x20) = t30;
            IL2CPP_WRITE_BARRIER(((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x20), t30);
            goto L_20B18D4;
            L_20B1A00:
            System.Collections.Generic.List<object>.AddWithResize(x20, x22);
            goto L_20B18D4;
            L_20B1A1C:
            if (x21 == 0) {
                x22 = 0;
                x23 = 15;
                goto L_20B1A80;
            }
            x22 = 0;
            x23 = 15;
            L_20B1A28:
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x27);
                goto L_20B1A58;
            }
            x1 = MEM64(x27);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_20B1A40:
            if (MEM64(x10 - 0x8) == x1) goto L_20B1A68;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20B1A40;
            }
            L_20B1A58:
            il2cpp_helper_0xB00148(x21);
            goto L_20B1A74;
            L_20B1A68:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20B1A74:
            t33 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_20B1A80:
            if (x22 != 0) goto L_20B1B3C;
            if (x23 == 15) goto L_20B1A90;
            if (x23 != 0) goto L_20B1AC0;
            L_20B1A90:
            t34 = Pixelfactor.IP.UI.TradeItemListUI.SortItems(this, x20);
            x0 = t34;
            x20 = t34;
            L_20B1AA0:
            if (this.TradeMenuUI == 0) goto L_20B1AE0;
            MEM8(this.TradeMenuUI + 0x120) = 0;
            t35 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1E8))(this, x20, MEM64(MEM64(this) + 0x1F0), x3, x4, x5, x6, x7);
            L_20B1AC0:
            return;
            L_20B1AE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B1AE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B1AE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B1AEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B1AF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B1AF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B1AF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B1AFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B1B00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B1B04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B1B08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B1B0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B1B10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B1B14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B1B18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B1B1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B1B20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B1B24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B1B28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B1B2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B1B30:
            il2cpp_helper_0xAF5570(x24);
            L_20B1B38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B1B3C:
            il2cpp_helper_0xAF5570(x22);
            goto L_20B1BDC;
            L_20B1BDC:
            if (x1 != 1) {
                x23 = x0;
                goto L_20B1C0C;
            }
            t36 = __cxa_begin_catch(x0);
            t37 = __cxa_end_catch(t36);
            if (x21 != 0) {
                x0 = t37;
                x22 = MEM64(t36);
                x23 = 0;
                x27 = &slot(typeof(System.IDisposable));
                goto L_20B1A28;
            }
            x22 = MEM64(t36);
            x23 = 0;
            goto L_20B1A80;
            L_20B1C0C:
            if (x21 == 0) {
                x22 = 0;
                goto L_20B1C74;
            }
            x22 = 0;
            L_20B1C14:
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_20B1C4C;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_20B1C34:
            if (MEM64(x10 - 0x8) == x1) goto L_20B1C5C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20B1C34;
            }
            L_20B1C4C:
            il2cpp_helper_0xB00148(x21);
            goto L_20B1C68;
            L_20B1C5C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20B1C68:
            t38 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_20B1C74:
            if (x22 == 0) goto L_20B1D20;
            il2cpp_helper_0xAF5570(x22);
            if (x21 != 0) {
                x23 = x0;
                goto L_20B1C14;
            }
            x23 = x0;
            goto L_20B1C74;
            L_20B1CBC:
            if (MEM16(MEM64(x22) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_20B1CF4;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x22) + 0xB0) + 8);
            x8 = MEM64(x22);
            x9 = MEM16(MEM64(x22) + 0x12A);
            L_20B1CDC:
            if (MEM64(x10 - 0x8) == x1) goto L_20B1D04;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20B1CDC;
            }
            L_20B1CF4:
            il2cpp_helper_0xB00148(x22);
            goto L_20B1D10;
            L_20B1D04:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20B1D10:
            t39 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_20B1D1C:
            if (x24 != 0) goto L_20B1D28;
            L_20B1D20:
            _Unwind_Resume(x23);
            L_20B1D28:
            il2cpp_helper_0xAF5570(x24);
            if (x22 != 0) {
                x23 = x0;
                goto L_20B1CBC;
            }
            x23 = x0;
            goto L_20B1D1C;
        }

        // RVA: 0x20B22B4 Offset: 0x20B22B4
        protected override bool DetermineIsStale()
        {
            if (this.TradeMenuUI == 0) {
                x0 = this;
                goto L_20B22CC;
            }
            return MEM8(this.TradeMenuUI + 0x120);
            L_20B22CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B22D0 Offset: 0x20B22D0
        protected override bool IsItemFiltered(CargoClass item)
        {
            if ((*(0x3B0B9A5) & 1) != 0) {
                x1 = item;
                x19 = item;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20B230C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B9A5) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_20B230C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20B231C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20B231C:
            t1 = UnityEngine.Object.op_Equality(item, 0);
            if ((t1 & 1) != 0) goto L_20B23D0;
            if (item == 0) {
                x0 = t1;
                goto L_20B23CC;
            }
            if (MEM8(item + 0x48) == 0) {
                x0 = t1;
                goto L_20B2374;
            }
            if (this.TradeMenuUI == 0) {
                x0 = t1;
                goto L_20B23CC;
            }
            if (MEM64(this.TradeMenuUI + 0xD8) == 0) {
                x0 = t1;
                goto L_20B23CC;
            }
            if (MEM8(MEM64(this.TradeMenuUI + 0xD8) + 0x118) == 0) {
                x0 = t1;
                goto L_20B2374;
            }
            if (MEM64(this.TradeMenuUI + 0x100) == 0) {
                x0 = t1;
                goto L_20B23CC;
            }
            if (MEM64(MEM64(this.TradeMenuUI + 0x100) + 0x88) == 0) {
                x0 = MEM64(MEM64(this.TradeMenuUI + 0x100) + 0x88);
                goto L_20B23CC;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponentHolder.IsCargoClassCompatibleWithAnyComponent(MEM64(MEM64(this.TradeMenuUI + 0x100) + 0x88), item);
            if ((t2 & 1) == 0) goto L_20B23B8;
            x0 = t2;
            L_20B2374:
            if (this.TradeMenuUI == 0) goto L_20B23CC;
            if (MEM32(this.TradeMenuUI + 0xF0) == 2) goto L_20B23A0;
            if (MEM32(this.TradeMenuUI + 0xF0) != 1) goto L_20B23B0;
            x0 = (MEM8(item + 0x48) == 0 ? 1 : 0);
            goto L_20B23BC;
            L_20B23A0:
            x0 = (MEM8(item + 0x48) != 0 ? 1 : 0);
            goto L_20B23BC;
            L_20B23B0:
            x0 = 1;
            goto L_20B23BC;
            L_20B23B8:
            x0 = 0;
            L_20B23BC:
            return x0;
            L_20B23CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B23D0:
            il2cpp_helper_0xB0E95C(typeof(System.NullReferenceException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("item" /* string literal */);
            System.NullReferenceException.ctor(x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.UI.TradeItemListUI.IsItemFiltered()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x20B241C Offset: 0x20B241C
        private int GetEquipmentSortOrder(CargoClass cargoClass)
        {
            if ((*(0x3B0B9A6) & 1) != 0) {
                x0 = this;
                x1 = cargoClass;
                x19 = cargoClass;
                goto L_20B246C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Missile>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponent<Countermeasure>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponent<Projectile>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B9A6) = 1;
            L_20B246C:
            if (cargoClass == 0) goto L_20B25A4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(cargoClass + 0x58);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20B248C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(cargoClass + 0x58);
            x21 = &slot(typeof(UnityEngine.Object));
            L_20B248C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20B252C;
            if (x20 == 0) {
                x0 = t1;
                goto L_20B25A4;
            }
            t2 = UnityEngine.GameObject.GetComponent<object>(x20);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t2;
                goto L_20B24D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t2;
            L_20B24D0:
            t3 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t3 & 1) == 0) goto L_20B252C;
            t4 = UnityEngine.GameObject.GetComponent<object>(x20);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t4;
                goto L_20B2510;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t4;
            L_20B2510:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_20B253C;
            }
            x0 = 1;
            goto L_20B2530;
            L_20B252C:
            x0 = 0;
            L_20B2530:
            return x0;
            L_20B253C:
            if (x19 == 0) goto L_20B25A4;
            if (MEM64(x19 + 0x40) == 0) goto L_20B25A4;
            if (MEM8(MEM64(x19 + 0x40) + 0x7D) == 0) goto L_20B2558;
            x0 = 2;
            goto L_20B2530;
            L_20B2558:
            t6 = UnityEngine.Component.GetComponent<object>(x19);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t6;
                goto L_20B2584;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t6;
            L_20B2584:
            t7 = UnityEngine.Object.op_Inequality(x19, 0);
            x0 = ((t7 & 1) == 0 ? (3 + 1) : 3);
            goto L_20B2530;
            L_20B25A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B1D40 Offset: 0x20B1D40
        private List<CargoClass> SortItems(IEnumerable<CargoClass> items)
        {
            if ((*(0x3B0B9A7) & 1) != 0) {
                x0 = this;
                x1 = items;
                x19 = items;
                x20 = this;
                goto L_20B1E6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderByDescending<CargoClass, string>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderBy<CargoClass, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderBy<CargoClass, string>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ThenBy<CargoClass, bool>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ThenBy<CargoClass, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ThenBy<CargoClass, string>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<CargoClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<CargoClass, string>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<CargoClass, int>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<CargoClass, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.TradeItemListUI.<SortItems>b__5_2()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.TradeItemListUI.<SortItems>b__5_3()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.TradeItemListUI.<SortItems>b__5_6()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.TradeItemListUI.<SortItems>b__5_8()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.TradeItemListUI.<SortItems>b__5_9()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.TradeItemListUI.<>c.<SortItems>b__5_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.TradeItemListUI.<>c.<SortItems>b__5_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.TradeItemListUI.<>c.<SortItems>b__5_4()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.TradeItemListUI.<>c.<SortItems>b__5_5()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.TradeItemListUI.<>c.<SortItems>b__5_7()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.TradeItemListUI.<>c));
            *(0x3B0B9A7) = 1;
            L_20B1E6C:
            if (this.TradeMenuUI == 0) goto L_20B22B0;
            if (MEM32(this.TradeMenuUI + 0x138) > 4) goto L_20B2288;
            goto (0x20b1eb8 + MEM8(0x2b445b8[MEM32(this.TradeMenuUI + 0x138)])); // indirect jump / switch
            L_20B2288:
            return System.Linq.Enumerable.ToList<object>(items); // tail call
            L_20B22B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B25A8 Offset: 0x20B25A8
        public void .ctor()
        {
            if ((*(0x3B0B9A8) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<CargoClass>));
                goto L_20B25E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoClass>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<CargoClass>));
            *(0x3B0B9A8) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<CargoClass>));
            L_20B25E8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<CargoClass>..ctor()));
                goto L_20B2600;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<CargoClass>..ctor()));
            L_20B2600:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
        }

        // RVA: 0x20B2614 Offset: 0x20B2614
        private int <SortItems>b__5_2(CargoClass e)
        {
            if ((*(0x3B0B9A9) & 1) != 0) {
                x1 = e;
                x19 = this;
                x20 = e;
                goto L_20B2644;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0B9A9) = 1;
            L_20B2644:
            if (this.TradeMenuUI == 0) {
                x0 = this.TradeMenuUI;
                goto L_20B26C0;
            }
            t1 = Pixelfactor.IP.UI.EngineScreen.get_DockUI(this.TradeMenuUI);
            if (t1 == 0) {
                x0 = t1;
                goto L_20B26C0;
            }
            t2 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_20B26C0;
            }
            if (MEM64(t2 + 0x88) == 0) {
                x0 = MEM64(t2 + 0x88);
                goto L_20B26C0;
            }
            t3 = Pixelfactor.IP.Engine.UnitComponentHolder.get_DockUnit(MEM64(t2 + 0x88));
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x21 = t3;
                goto L_20B2694;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x21 = t3;
            L_20B2694:
            t4 = Pixelfactor.IP.Engine.UnitExtensions.GetCargoCountOf(x21, e);
            if (this.TradeMenuUI == 0) {
                x0 = t4;
                goto L_20B26C0;
            }
            return (MEM32(this.TradeMenuUI + 0x134) * t4);
            L_20B26C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B26C4 Offset: 0x20B26C4
        private int <SortItems>b__5_3(CargoClass e)
        {
            if ((*(0x3B0B9AA) & 1) != 0) {
                x1 = e;
                x19 = this;
                x20 = e;
                goto L_20B26F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0B9AA) = 1;
            L_20B26F4:
            if (this.TradeMenuUI == 0) {
                x0 = this.TradeMenuUI;
                goto L_20B275C;
            }
            t1 = Pixelfactor.IP.UI.EngineScreen.get_DockUI(this.TradeMenuUI);
            if (t1 == 0) {
                x0 = t1;
                goto L_20B275C;
            }
            t2 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(t1);
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x21 = t2;
                goto L_20B2730;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x21 = t2;
            L_20B2730:
            t3 = Pixelfactor.IP.Engine.UnitExtensions.GetCargoCountOf(x21, e);
            if (this.TradeMenuUI == 0) {
                x0 = t3;
                goto L_20B275C;
            }
            return (MEM32(this.TradeMenuUI + 0x134) * t3);
            L_20B275C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B2760 Offset: 0x20B2760
        private int <SortItems>b__5_6(CargoClass e)
        {
            return Pixelfactor.IP.UI.TradeItemListUI.GetEquipmentSortOrder(this, e); // tail call
        }

        // RVA: 0x20B2764 Offset: 0x20B2764
        private int <SortItems>b__5_8(CargoClass e)
        {
            if (this.TradeMenuUI == 0) {
                x0 = this.TradeMenuUI;
                x1 = e;
                goto L_20B2794;
            }
            t1 = Pixelfactor.IP.UI.Screens.CargoTrade.CargoTradeScreen.GetBuyPrice(this.TradeMenuUI, e);
            if (this.TradeMenuUI == 0) {
                x0 = t1;
                goto L_20B2794;
            }
            return (MEM32(this.TradeMenuUI + 0x134) * t1);
            L_20B2794:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B2798 Offset: 0x20B2798
        private int <SortItems>b__5_9(CargoClass e)
        {
            if (this.TradeMenuUI == 0) {
                x0 = this.TradeMenuUI;
                x1 = e;
                goto L_20B27C8;
            }
            t1 = Pixelfactor.IP.UI.Screens.CargoTrade.CargoTradeScreen.GetSellPrice(this.TradeMenuUI, e);
            if (this.TradeMenuUI == 0) {
                x0 = t1;
                goto L_20B27C8;
            }
            return (MEM32(this.TradeMenuUI + 0x134) * t1);
            L_20B27C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
