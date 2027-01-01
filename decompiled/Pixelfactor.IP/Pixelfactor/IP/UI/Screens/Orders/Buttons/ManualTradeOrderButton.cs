// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Orders.Buttons
// TypeDefIndex: 613
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Orders.Buttons
{
    public class ManualTradeOrderButton : OrderButton
    {
        // ---- Fields ----
        private Unit buyLocation; // 0x48
        private Unit sellLocation; // 0x50

        // ---- Methods ----

        // RVA: 0x21DAEB8 Offset: 0x21DAEB8
        protected override void OnButtonClick()
        {
            if ((*(0x3B0C4D9) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Action<UniverseMapScreen, Sector>));
                goto L_21DAF04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<UniverseMapScreen, Sector>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualTradeOrderButton.BuyLocationSectorPicked()));
            IL2CPP_RUNTIME_CLASS_INIT("Select buy location sector" /* string literal */);
            *(0x3B0C4D9) = 1;
            x21 = &slot(typeof(System.Action<UniverseMapScreen, Sector>));
            L_21DAF04:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21DAF4C;
            System.Action<object, object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualTradeOrderButton.BuyLocationSectorPicked()));
            Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualTradeOrderButton.ShowUniverseMap(this, "Select buy location sector" /* string literal */, x0); // tail call
            return;
            L_21DAF4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21DAF50 Offset: 0x21DAF50
        private void ShowUniverseMap(string title, Action<UniverseMapScreen, Sector> callback)
        {
            if ((*(0x3B0C4DA) & 1) != 0) {
                x1 = title;
                x2 = callback;
                x20 = this;
                x21 = callback;
                x22 = title;
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualTradeOrderButton.<>c__DisplayClass3_0));
                goto L_21DAFA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<UniverseMapScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualTradeOrderButton.<>c__DisplayClass3_0.<ShowUniverseMap>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualTradeOrderButton.<>c__DisplayClass3_0));
            *(0x3B0C4DA) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualTradeOrderButton.<>c__DisplayClass3_0));
            L_21DAFA8:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_21DB07C;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = title;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), title);
            MEM64(x0 + 0x18) = callback;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), callback);
            MEM64(x0 + 0x20) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), this);
            if (*(0x3B067FC) != 0) {
                x19 = x0;
                goto L_21DB010;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x19 = x0;
            L_21DB010:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21DB07C;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<UniverseMapScreen>));
            if (x0 == 0) goto L_21DB07C;
            System.Action<object>.ctor(x0, x19, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualTradeOrderButton.<>c__DisplayClass3_0.<ShowUniverseMap>b__0()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCustomUniverseMapScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), x0, 0); // tail call
            return;
            L_21DB07C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21DB088 Offset: 0x21DB088
        private void BuyLocationSectorPicked(UniverseMapScreen sender, Sector selectedSector)
        {
            if ((*(0x3B0C4DB) & 1) != 0) {
                x1 = sender;
                x19 = this;
                x2 = selectedSector;
                x20 = selectedSector;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21DB110;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<SectorMapForm, SectorMapSelectionItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualTradeOrderButton.BuyLocationSectorMapItemPicked()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualTradeOrderButton.<>c.<BuyLocationSectorPicked>b__4_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualTradeOrderButton.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("Select buy location" /* string literal */);
            *(0x3B0C4DB) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_21DB110:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_21DB120;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_21DB120:
            t1 = UnityEngine.Object.op_Inequality(selectedSector, 0);
            if ((t1 & 1) == 0) goto L_21DB224;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<SectorMapForm, SectorMapSelectionItem>));
            if (x0 == 0) goto L_21DB264;
            System.Action<object, SectorMapSelectionItem>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualTradeOrderButton.BuyLocationSectorMapItemPicked()));
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualTradeOrderButton.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualTradeOrderButton.<>c);
                x21 = x0;
                x22 = &slot("Select buy location" /* string literal */);
                x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualTradeOrderButton.<>c));
                goto L_21DB188;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualTradeOrderButton.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualTradeOrderButton.<>c);
            x21 = x0;
            x22 = &slot("Select buy location" /* string literal */);
            x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualTradeOrderButton.<>c));
            L_21DB188:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x22 = MEM64(x22);
                x23 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_21DB1F4;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x22 = MEM64(x22);
                x23 = &slot(typeof(System.Func<Unit, bool>));
                goto L_21DB1B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x25);
            x22 = MEM64(x22);
            x23 = &slot(typeof(System.Func<Unit, bool>));
            L_21DB1B0:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_21DB264;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualTradeOrderButton.<>c.<BuyLocationSectorPicked>b__4_0()));
            MEM64(MEM64(MEM64(x25) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x25) + 0xB8) + 0x8), x0);
            x23 = x0;
            L_21DB1F4:
            if (this == 0) goto L_21DB264;
            Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualTradeOrderButton.ShowSectorMap(this, selectedSector, x22, x21, x23, 0); // tail call
            return;
            L_21DB224:
            if (MEM64(this + 0x30) == 0) goto L_21DB250;
            goto MEM64(MEM64(this + 0x30) + 0x18); // indirect jump / switch
            L_21DB250:
            return;
            L_21DB264:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21DB3D4 Offset: 0x21DB3D4
        private void SellLocationSectorPicked(UniverseMapScreen sender, Sector selectedSector)
        {
            if ((*(0x3B0C4DC) & 1) != 0) {
                x1 = sender;
                x19 = this;
                x2 = selectedSector;
                x20 = selectedSector;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21DB45C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<SectorMapForm, SectorMapSelectionItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualTradeOrderButton.SellLocationSectorMapItemPicked()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualTradeOrderButton.<SellLocationSectorPicked>b__5_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualTradeOrderButton.<SellLocationSectorPicked>b__5_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Select sell location" /* string literal */);
            *(0x3B0C4DC) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_21DB45C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_21DB46C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_21DB46C:
            t1 = UnityEngine.Object.op_Inequality(selectedSector, 0);
            if ((t1 & 1) == 0) goto L_21DB53C;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<SectorMapForm, SectorMapSelectionItem>));
            if (x0 == 0) goto L_21DB57C;
            System.Action<object, SectorMapSelectionItem>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualTradeOrderButton.SellLocationSectorMapItemPicked()));
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Unit, bool>));
            if (x0 == 0) goto L_21DB57C;
            System.Func<object, bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualTradeOrderButton.<SellLocationSectorPicked>b__5_0()));
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Unit, bool>));
            if (x0 == 0) goto L_21DB57C;
            System.Func<object, bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualTradeOrderButton.<SellLocationSectorPicked>b__5_1()));
            Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualTradeOrderButton.ShowSectorMap(this, selectedSector, "Select sell location" /* string literal */, x0, x0, x0); // tail call
            return;
            L_21DB53C:
            if (MEM64(this + 0x30) == 0) goto L_21DB568;
            goto MEM64(MEM64(this + 0x30) + 0x18); // indirect jump / switch
            L_21DB568:
            return;
            L_21DB57C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21DB580 Offset: 0x21DB580
        private bool UnitWillBuyOurCargoClass(Unit unit)
        {
            if ((*(0x3B0C4DD) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = this;
                x20 = unit;
                goto L_21DB5D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<int>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<int, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualTradeOrderButton.<UnitWillBuyOurCargoClass>b__6_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C4DD) = 1;
            L_21DB5D8:
            if (unit == 0) goto L_21DB6A4;
            t1 = Pixelfactor.IP.Engine.Unit.get_CargoTrader(unit);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t1;
                goto L_21DB608;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t1;
            L_21DB608:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_21DB690;
            t3 = Pixelfactor.IP.Engine.Unit.get_CargoTrader(unit);
            if (t3 == 0) {
                x0 = t3;
                goto L_21DB6A4;
            }
            t4 = Pixelfactor.IP.Engine.CargoTrader.get_BoughtTradableCargoClasses(t3);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<int, bool>));
            if (x0 == 0) goto L_21DB6A4;
            System.Func<int, bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualTradeOrderButton.<UnitWillBuyOurCargoClass>b__6_0()));
            return System.Linq.Enumerable.Any<int>(t4, x0); // tail call
            L_21DB690:
            return 0;
            L_21DB6A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21DB268 Offset: 0x21DB268
        private void ShowSectorMap(Sector selectedSector, string title, Action<SectorMapForm, SectorMapSelectionItem> callback, Func<Unit, bool> selectionPredicate, Func<Unit, bool> importantPredicate)
        {
            if ((*(0x3B0C4DE) & 1) != 0) {
                x1 = selectedSector;
                x19 = selectedSector;
                x2 = title;
                x21 = importantPredicate;
                x22 = callback;
                x23 = selectionPredicate;
                x24 = this;
                x25 = title;
                x26 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualTradeOrderButton.<>c__DisplayClass7_0));
                x3 = callback;
                x4 = selectionPredicate;
                x5 = importantPredicate;
                goto L_21DB2D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<SectorMapScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualTradeOrderButton.<>c__DisplayClass7_0.<ShowSectorMap>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualTradeOrderButton.<>c__DisplayClass7_0));
            *(0x3B0C4DE) = 1;
            x26 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualTradeOrderButton.<>c__DisplayClass7_0));
            L_21DB2D4:
            il2cpp_helper_0xB0EBB0(MEM64(x26));
            if (x0 == 0) goto L_21DB3D0;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = title;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), title);
            MEM64(x0 + 0x18) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), this);
            MEM64(x0 + 0x20) = selectionPredicate;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), selectionPredicate);
            MEM64(x0 + 0x28) = callback;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), callback);
            MEM64(x0 + 0x30) = importantPredicate;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), importantPredicate);
            if (*(0x3B067FC) != 0) {
                x20 = x0;
                goto L_21DB35C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x20 = x0;
            L_21DB35C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21DB3D0;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<SectorMapScreen>));
            if (x0 == 0) goto L_21DB3D0;
            System.Action<object>.ctor(x0, x20, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualTradeOrderButton.<>c__DisplayClass7_0.<ShowSectorMap>b__0()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowSectorMapScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), selectedSector, x0); // tail call
            return;
            L_21DB3D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21DB6B0 Offset: 0x21DB6B0
        private void BuyLocationSectorMapItemPicked(SectorMapForm sender, SectorMapSelectionItem selected)
        {
            if ((*(0x3B0C4DF) & 1) != 0) {
                x1 = sender;
                x19 = this;
                x2 = selected;
                x20 = selected;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21DB710;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<UniverseMapScreen, Sector>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualTradeOrderButton.SellLocationSectorPicked()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Select sell location sector" /* string literal */);
            *(0x3B0C4DF) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21DB710:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(selected);
                goto L_21DB724;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(selected);
            L_21DB724:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21DB79C;
            this.buyLocation = x20;
            IL2CPP_WRITE_BARRIER((this + 0x48), x20);
            il2cpp_helper_0xB0EBB0(typeof(System.Action<UniverseMapScreen, Sector>));
            if (x0 == 0) goto L_21DB7D4;
            System.Action<object, object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualTradeOrderButton.SellLocationSectorPicked()));
            Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualTradeOrderButton.ShowUniverseMap(this, "Select sell location sector" /* string literal */, x0); // tail call
            return;
            L_21DB79C:
            if (MEM64(this + 0x30) == 0) goto L_21DB7C4;
            goto MEM64(MEM64(this + 0x30) + 0x18); // indirect jump / switch
            L_21DB7C4:
            return;
            L_21DB7D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21DB7D8 Offset: 0x21DB7D8
        private void SellLocationSectorMapItemPicked(SectorMapForm sender, SectorMapSelectionItem selected)
        {
            if ((*(0x3B0C4E0) & 1) != 0) {
                x1 = sender;
                x19 = this;
                x2 = selected;
                x20 = selected;
                x27 = &slot(typeof(UnityEngine.Object));
                goto L_21DB908;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<CargoPickerScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.CargoPicker.CargoPickerScreen.CargoPickerFinishedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.CargoPicker.CargoPickerItem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<int>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<int>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<int>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoPickerItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoPickerItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoPickerItem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<CargoPickerItem>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualTradeOrderButton.CargoPickerItemPicked()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualTradeOrderButton.<>c.<SellLocationSectorMapItemPicked>b__9_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualTradeOrderButton.<>c));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("There is no cargo that can be traded" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Select cargo to trade...." /* string literal */);
            *(0x3B0C4E0) = 1;
            x27 = &slot(typeof(UnityEngine.Object));
            L_21DB908:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x20 = MEM64(selected);
                goto L_21DB924;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x20 = MEM64(selected);
            L_21DB924:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21DBB64;
            this.sellLocation = x20;
            IL2CPP_WRITE_BARRIER((this + 0x50), x20);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<CargoPickerItem>));
            if (x0 == 0) goto L_21DBD78;
            System.Collections.Generic.List<object>.ctor(x0);
            if (this.buyLocation == 0) {
                x20 = x0;
                goto L_21DBD78;
            }
            if (MEM64(this.buyLocation + 0x88) == 0) {
                x20 = x0;
                goto L_21DBD78;
            }
            if (MEM64(MEM64(this.buyLocation + 0x88) + 0x198) == 0) {
                x0 = MEM64(MEM64(this.buyLocation + 0x88) + 0x198);
                x20 = x0;
                goto L_21DBD78;
            }
            t2 = Pixelfactor.IP.Engine.CargoTrader.get_SoldTradableCargoClasses(MEM64(MEM64(this.buyLocation + 0x88) + 0x198));
            if (t2 == 0) {
                x0 = t2;
                x20 = x0;
                goto L_21DBD78;
            }
            t3 = System.Collections.Generic.HashSet<int>.GetEnumerator(t2);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t3;
            x20 = x0;
            x21 = (this + 0x50);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x26 = &slot(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            x28 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<int>.MoveNext()));
            L_21DB9D8:
            t4 = System.Collections.Generic.HashSet.Enumerator<int>.MoveNext((sp + 0x20));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_21DBB84;
            }
            if (MEM64(x21) == 0) {
                x0 = MEM64(x21);
                goto L_21DBD60;
            }
            t5 = Pixelfactor.IP.Engine.Unit.get_CargoTrader(MEM64(x21));
            if (t5 == 0) {
                x0 = t5;
                goto L_21DBD64;
            }
            t6 = Pixelfactor.IP.Engine.CargoTrader.get_BoughtTradableCargoClasses(t5);
            if (t6 == 0) {
                x0 = t6;
                goto L_21DBD68;
            }
            t7 = System.Collections.Generic.HashSet<int>.Contains(t6, x23);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_21DB9D8;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_21DBA2C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_21DBA2C:
            if (local_b7fb != 0) goto L_21DBA44;
            IL2CPP_RUNTIME_CLASS_INIT(x22);
            local_b7fb = 1;
            L_21DBA44:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_21DBA58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_21DBA58:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21DBD6C;
            }
            t8 = Pixelfactor.IP.Engine.EngineASX.GetCargoClassById(MEM64(MEM64(x0 + 0xB8) + 0x10), x23);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x24 = t8;
                goto L_21DBA84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x24 = t8;
            L_21DBA84:
            t9 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_21DB9D8;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.CargoPicker.CargoPickerItem));
            if (x0 == 0) goto L_21DBD70;
            Pixelfactor.IP.UI.Screens.CargoPicker.CargoPickerItem.ctor(x0);
            MEM64(x0 + 0x10) = x24;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), x24);
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x23 = x0;
                x25 = this.buyLocation;
                goto L_21DBAE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x23 = x0;
            x25 = this.buyLocation;
            L_21DBAE8:
            t10 = Pixelfactor.IP.Engine.UnitExtensions.GetCargoCountOf(x25, x24);
            MEM32(x23 + 0x1C) = t10;
            MEM32(x20 + 0x1C) = (MEM32(x20 + 0x1C) + 1);
            if (MEM64(x20 + 0x10) == 0) {
                x0 = t10;
                goto L_21DBD74;
            }
            if (MEM64(x20 + 0x18) >= MEM32(MEM64(x20 + 0x10) + 0x18)) {
                x9 = methodof(System.Collections.Generic.List<CargoPickerItem>.Add());
                goto L_21DBB48;
            }
            MEM32(x20 + 0x18) = (MEM64(x20 + 0x18) + 1);
            MEM64((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x20) = x23;
            IL2CPP_WRITE_BARRIER(((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x20), x23);
            goto L_21DB9D8;
            L_21DBB48:
            System.Collections.Generic.List<object>.AddWithResize(x20, x23);
            goto L_21DB9D8;
            L_21DBB64:
            if (MEM64(this + 0x30) == 0) goto L_21DBD40;
            t11 = INDIRECT_CALL(MEM64(MEM64(this + 0x30) + 0x18))(MEM64(MEM64(this + 0x30) + 0x40), this, MEM64(MEM64(this + 0x30) + 0x28), x3, x4, x5, x6, x7);
            goto L_21DBD40;
            L_21DBB84:
            System.Collections.Generic.HashSet.Enumerator<int>.Dispose((sp + 0x20));
            L_21DBB98:
            if (MEM32(x20 + 0x18) < 1) goto L_21DBCC4;
            if (*(0x3B067FC) != 0) {
                x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualTradeOrderButton.<>c));
                goto L_21DBBCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualTradeOrderButton.<>c));
            L_21DBBCC:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21DBD78;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.CargoPicker.CargoPickerScreen.CargoPickerFinishedHandler));
            if (x0 == 0) goto L_21DBD78;
            Pixelfactor.IP.UI.Screens.CargoPicker.CargoPickerScreen.CargoPickerFinishedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualTradeOrderButton.CargoPickerItemPicked()));
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                x21 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                x22 = x0;
                goto L_21DBC2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            x21 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
            x22 = x0;
            L_21DBC2C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) != 0) {
                x19 = "Select cargo to trade...." /* string literal */;
                x23 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21DBCA0;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x19 = "Select cargo to trade...." /* string literal */;
                goto L_21DBC54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x25);
            x19 = "Select cargo to trade...." /* string literal */;
            L_21DBC54:
            il2cpp_helper_0xB0EBB0(typeof(System.Action<CargoPickerScreen>));
            if (x0 == 0) goto L_21DBD78;
            System.Action<object>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualTradeOrderButton.<>c.<SellLocationSectorMapItemPicked>b__9_0()));
            MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x25) + 0xB8) + 0x10), x0);
            x23 = x0;
            L_21DBCA0:
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCargoPickerScreen(x21, x20, x22, x19, 0, x23);
            goto L_21DBD40;
            L_21DBCC4:
            if (MEM64(x19 + 0x30) == 0) goto L_21DBCE0;
            t12 = INDIRECT_CALL(MEM64(MEM64(x19 + 0x30) + 0x18))(MEM64(MEM64(x19 + 0x30) + 0x40), x19, MEM64(MEM64(x19 + 0x30) + 0x28), x3, x4, x5, x6, x7);
            L_21DBCE0:
            if (*(0x3B067FC) != 0) {
                x19 = 0x3b06000;
                goto L_21DBD00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x19 = 0x3b06000;
            L_21DBD00:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_21DBD78;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), "There is no cargo that can be traded" /* string literal */, 1, 0, 1, 0, 0x202);
            L_21DBD40:
            return;
            L_21DBD60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21DBD64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21DBD68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21DBD6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21DBD70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21DBD74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21DBD78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21DBDC4;
            L_21DBDC4:
            if (x1 != 1) {
                x21 = x0;
                goto L_21DBE00;
            }
            t13 = __cxa_begin_catch(x0);
            t14 = __cxa_end_catch(t13);
            System.Collections.Generic.HashSet.Enumerator<int>.Dispose((sp + 0x20));
            if (MEM64(t13) == 0) goto L_21DBB98;
            il2cpp_helper_0xAF5570(MEM64(t13));
            x21 = x0;
            L_21DBE00:
            x22 = 0;
            goto L_21DBE0C;
            L_21DBE0C:
            System.Collections.Generic.HashSet.Enumerator<int>.Dispose((sp + 0x20));
            if (x22 != 0) goto L_21DBE2C;
            _Unwind_Resume(x21);
            L_21DBE2C:
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x21DBE38 Offset: 0x21DBE38
        private void CargoPickerItemPicked(CargoPickerScreen sender, CargoPickerResult result)
        {
            if ((*(0x3B0C4E1) & 1) != 0) {
                x0 = this;
                x1 = sender;
                x19 = this;
                x2 = result;
                x20 = result;
                x21 = sender;
                goto L_21DBE80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C4E1) = 1;
            L_21DBE80:
            local_c = 0;
            if (result == 0) goto L_21DBF4C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = MEM64(result + 0x10);
                goto L_21DBEA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = MEM64(result + 0x10);
            L_21DBEA4:
            t1 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_21DBF4C;
            }
            local_c = 1;
            if (MEM64(this + 0x38) == 0) {
                x21 = 1;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
                goto L_21DBEF4;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this + 0x38) + 0x18))(MEM64(MEM64(this + 0x38) + 0x40), this, (sp + 12), MEM64(MEM64(this + 0x38) + 0x28), x4, x5, x6, x7);
            x21 = (1 != 0 ? 1 : 0);
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_21DBEF4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(result + 0x10);
                x22 = this.sellLocation;
                x23 = this.buyLocation;
                x24 = MEM64(this + 0x28);
                goto L_21DBF10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(result + 0x10);
            x22 = this.sellLocation;
            x23 = this.buyLocation;
            x24 = MEM64(this + 0x28);
            L_21DBF10:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderManualTrade(x24, x23, x22, x20, x21);
            if (MEM64(this + 0x30) == 0) goto L_21DBF6C;
            t3 = INDIRECT_CALL(MEM64(MEM64(this + 0x30) + 0x18))(MEM64(MEM64(this + 0x30) + 0x40), this, MEM64(MEM64(this + 0x30) + 0x28), x3, x4, x5, x6, x7);
            goto L_21DBF6C;
            L_21DBF4C:
            if (x21 == 0) goto L_21DBF80;
            t4 = Pixelfactor.IP.UI.Screens.ScreenBase.get_IsCurrentScreen(x21);
            if ((t4 & 1) == 0) goto L_21DBF6C;
            Pixelfactor.IP.UI.Screens.ScreenBase.NavigateBack(x21);
            L_21DBF6C:
            return;
            L_21DBF80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21DBF84 Offset: 0x21DBF84
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x21DBF8C Offset: 0x21DBF8C
        private bool <SellLocationSectorPicked>b__5_0(Unit unit)
        {
            return Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualTradeOrderButton.UnitWillBuyOurCargoClass(this, unit); // tail call
        }

        // RVA: 0x21DBF90 Offset: 0x21DBF90
        private bool <SellLocationSectorPicked>b__5_1(Unit unit)
        {
            return Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualTradeOrderButton.UnitWillBuyOurCargoClass(this, unit); // tail call
        }

        // RVA: 0x21DBF94 Offset: 0x21DBF94
        private bool <UnitWillBuyOurCargoClass>b__6_0(int cargoClassId)
        {
            if ((*(0x3B0C4E2) & 1) != 0) {
                x1 = cargoClassId;
                x19 = cargoClassId;
                x20 = this;
                goto L_21DBFC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C4E2) = 1;
            L_21DBFC8:
            if (this.buyLocation == 0) {
                x0 = this.buyLocation;
                goto L_21DC064;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_CargoTrader(this.buyLocation);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21DBFF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = t1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21DBFF8:
            if (*(0x3B067FB) != 0) goto L_21DC018;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21DC018:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21DC02C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21DC02C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21DC064;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.GetCargoClassById(MEM64(MEM64(x0 + 0xB8) + 0x10), cargoClassId);
            if (x20 == 0) {
                x0 = t2;
                goto L_21DC064;
            }
            return Pixelfactor.IP.Engine.CargoTrader.IsSellerOf(x20, t2); // tail call
            L_21DC064:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
