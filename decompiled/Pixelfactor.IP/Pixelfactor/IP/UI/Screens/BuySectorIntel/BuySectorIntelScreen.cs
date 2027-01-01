// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.BuySectorIntel
// TypeDefIndex: 848
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.BuySectorIntel
{
    public class BuySectorIntelScreen : EngineScreen
    {
        // ---- Fields ----
        public Button BuyButton; // 0xB8
        public Text PromptText; // 0xC0
        public Unit CurrentLocation; // 0xC8
        public GamePlayer BuyingPlayer; // 0xD0
        private int cachedCost; // 0xD8
        private List<Unit> undiscoveredUnits; // 0xE0

        // ---- Methods ----

        // RVA: 0x1EA21C8 Offset: 0x1EA21C8
        public int GetTotalCost()
        {
            if ((*(0x3B0A6D3) & 1) != 0) {
                x19 = this;
                goto L_1EA2228;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.BuySectorIntel.BuySectorIntelScreen.<>c.<GetTotalCost>b__6_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.BuySectorIntel.BuySectorIntelScreen.<>c));
            *(0x3B0A6D3) = 1;
            L_1EA2228:
            if (this.BuyingPlayer == 0) {
                x0 = this.BuyingPlayer;
                goto L_1EA2350;
            }
            t1 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(this.BuyingPlayer);
            if (t1 == 0) {
                x0 = t1;
                goto L_1EA2350;
            }
            if (this.CurrentLocation == 0) {
                x0 = t1;
                goto L_1EA2350;
            }
            if (MEM64(t1 + 0xA0) == 0) {
                x0 = MEM64(t1 + 0xA0);
                goto L_1EA2350;
            }
            t2 = Pixelfactor.IP.Engine.Factions.FactionIntel.GetUndiscoveredUnitsInScene(MEM64(t1 + 0xA0), MEM64(this.CurrentLocation + 0x20));
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.BuySectorIntel.BuySectorIntelScreen.<>c) + 0xE0) != 0) {
                x20 = t2;
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.BuySectorIntel.BuySectorIntelScreen.<>c));
                x8 = typeof(Pixelfactor.IP.UI.Screens.BuySectorIntel.BuySectorIntelScreen.<>c);
                goto L_1EA227C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.BuySectorIntel.BuySectorIntelScreen.<>c));
            x20 = t2;
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.BuySectorIntel.BuySectorIntelScreen.<>c));
            x8 = typeof(Pixelfactor.IP.UI.Screens.BuySectorIntel.BuySectorIntelScreen.<>c);
            L_1EA227C:
            if (MEM64(MEM64(x8 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x8);
                goto L_1EA22E8;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<Unit, bool>));
                goto L_1EA22A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x21 = &slot(typeof(System.Func<Unit, bool>));
            x8 = MEM64(x23);
            L_1EA22A4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1EA2350;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.BuySectorIntel.BuySectorIntelScreen.<>c.<GetTotalCost>b__6_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_1EA22E8:
            t3 = System.Linq.Enumerable.Where<object>(x20, x21);
            t4 = System.Linq.Enumerable.ToList<object>(t3);
            this.undiscoveredUnits = t4;
            IL2CPP_WRITE_BARRIER((this + 0xE0), t4);
            if (MEM64((this + 0xE0) - 0x10) == 0) {
                x0 = MEM64((this + 0xE0) - 0x10);
                goto L_1EA2350;
            }
            t5 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64((this + 0xE0) - 0x10));
            return Pixelfactor.IP.Engine.Intel.IntelHelper.GetCostToDiscoverUnits(MEM64((this + 0xE0)), t5); // tail call
            L_1EA2350:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA2354 Offset: 0x1EA2354
        public static bool CanPlayerBuySectorIntelOnUnit(Unit unit)
        {
            if (unit == 0) {
                x0 = unit;
                goto L_1EA23C4;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_IsDiscoverableType(unit);
            if ((t1 & 1) == 0) goto L_1EA2394;
            t2 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t2 == 1) goto L_1EA2394;
            t3 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t3 != 4) {
                x0 = t3;
                x19 = unit;
                goto L_1EA23A0;
            }
            L_1EA2394:
            x0 = 0;
            L_1EA2398:
            return x0;
            L_1EA23A0:
            if (MEM64(unit + 0xE0) == 0) goto L_1EA23C4;
            x0 = ((MEM32(MEM64(unit + 0xE0) + 0x38) != 0x100 ? 1 : 0) & (MEM32(MEM64(unit + 0xE0) + 0x38) != 0x40 ? 1 : 0));
            goto L_1EA2398;
            L_1EA23C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA23C8 Offset: 0x1EA23C8
        public void Buy()
        {
            if ((*(0x3B0A6D4) & 1) != 0) {
                x19 = this;
                goto L_1EA2438;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.TrimNulls<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
            *(0x3B0A6D4) = 1;
            L_1EA2438:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (this.CurrentLocation == 0) {
                x0 = t1;
                goto L_1EA257C;
            }
            t2 = Pixelfactor.IP.Engine.Unit.GetRootUnit(this.CurrentLocation);
            if (t1 == 0) {
                x0 = t2;
                goto L_1EA257C;
            }
            Pixelfactor.IP.Engine.EngineASX.RegisterTaxedPlayerTrade(t1, t2, 9, 0, 0, 0, 0);
            Pixelfactor.Unity.Utils.CollectionExtensions.TrimNulls<object>(this.undiscoveredUnits);
            if (this.undiscoveredUnits == 0) {
                x0 = this.undiscoveredUnits;
                x22 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.TrimNulls<Unit>()));
                goto L_1EA257C;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(this.undiscoveredUnits);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t3;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            L_1EA24EC:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1EA2530;
            }
            if (this.BuyingPlayer == 0) {
                x0 = this.BuyingPlayer;
                goto L_1EA2574;
            }
            t5 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(this.BuyingPlayer);
            if (t5 == 0) {
                x0 = t5;
                goto L_1EA2578;
            }
            if (MEM64(t5 + 0xA0) == 0) {
                x0 = MEM64(t5 + 0xA0);
                goto L_1EA2570;
            }
            t6 = Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverUnit(MEM64(t5 + 0xA0), t1, 1);
            x0 = t6;
            goto L_1EA24EC;
            L_1EA2530:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1EA253C:
            Pixelfactor.IP.Engine.Intel.IntelHelper.AddIntelPurchasedQuickMessage();
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowBuySectorIntelConfirmScreen(MEM64(MEM64(MEM64(x22) + 0xB8)), this.undiscoveredUnits);
            return;
            L_1EA2570:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EA2574:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EA2578:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EA257C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1EA2594;
            L_1EA2594:
            if (x1 != 1) {
                x20 = x0;
                goto L_1EA25D0;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t7) == 0) goto L_1EA253C;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x20 = x0;
            L_1EA25D0:
            x21 = 0;
            goto L_1EA25DC;
            L_1EA25DC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_1EA25FC;
            _Unwind_Resume(x20);
            L_1EA25FC:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1EA2608 Offset: 0x1EA2608
        protected override void awake()
        {
            if ((*(0x3B0A6D5) & 1) != 0) {
                x19 = this;
                goto L_1EA2640;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.BuySectorIntel.BuySectorIntelScreen.TryBuy()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0A6D5) = 1;
            L_1EA2640:
            Pixelfactor.IP.UI.EngineScreen.awake(this);
            if (this.BuyButton == 0) goto L_1EA26A4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1EA26A4;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.BuySectorIntel.BuySectorIntelScreen.TryBuy()));
            if (MEM64(this.BuyButton + 0xF8) == 0) goto L_1EA26A4;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.BuyButton + 0xF8), x0); // tail call
            return;
            L_1EA26A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA26A8 Offset: 0x1EA26A8
        protected override void update()
        {
            if ((*(0x3B0A6D6) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1EA26E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A6D6) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1EA26E8:
            Pixelfactor.IP.UI.Screens.ScreenBase.update(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.BuyButton;
                goto L_1EA2708;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.BuyButton;
            L_1EA2708:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1EA276C;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.BuyButton;
                x21 = this.BuyingPlayer;
                goto L_1EA2734;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.BuyButton;
            x21 = this.BuyingPlayer;
            L_1EA2734:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1EA2778;
            if (this.undiscoveredUnits == 0) {
                x0 = t2;
                goto L_1EA2798;
            }
            if (MEM32(this.undiscoveredUnits + 0x18) < 1) goto L_1EA2778;
            t3 = Pixelfactor.IP.UI.Screens.BuySectorIntel.BuySectorIntelScreen.CanAffordPurchase(this);
            if (x20 != 0) {
                x0 = t3;
                goto L_1EA2780;
            }
            x0 = t3;
            goto L_1EA2798;
            L_1EA276C:
            return;
            L_1EA2778:
            if (x20 == 0) {
                x0 = 0;
                goto L_1EA2798;
            }
            x0 = 0;
            L_1EA2780:
            UnityEngine.UI.Selectable.set_interactable(x20, (x0 & 1)); // tail call
            return;
            L_1EA2798:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA27D4 Offset: 0x1EA27D4
        protected override void refresh()
        {
            if ((*(0x3B0A6D7) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1EA2808;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A6D7) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1EA2808:
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.CurrentLocation;
                goto L_1EA2828;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.CurrentLocation;
            L_1EA2828:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1EA2880;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.BuyingPlayer;
                goto L_1EA2850;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.BuyingPlayer;
            L_1EA2850:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1EA2880;
            t3 = Pixelfactor.IP.UI.Screens.BuySectorIntel.BuySectorIntelScreen.GetTotalCost(this);
            this.cachedCost = t3;
            Pixelfactor.IP.UI.Screens.BuySectorIntel.BuySectorIntelScreen.RefreshPrompt(this); // tail call
            return;
            L_1EA2880:
            return;
        }

        // RVA: 0x1EA28BC Offset: 0x1EA28BC
        private void TryBuy()
        {
            if (this.cachedCost < 1) goto L_1EA28E4;
            t1 = Pixelfactor.IP.UI.Screens.BuySectorIntel.BuySectorIntelScreen.CanAffordPurchase(this);
            if ((t1 & 1) == 0) goto L_1EA28EC;
            Pixelfactor.IP.UI.Screens.BuySectorIntel.BuySectorIntelScreen.Buy(this); // tail call
            return;
            L_1EA28E4:
            return;
            L_1EA28EC:
            if (*(0x3B067FC) != 0) goto L_1EA290C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1EA290C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_1EA2930;
            }
            Pixelfactor.IP.UI.UIController.ShowInsufficientCreditsMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8))); // tail call
            return;
            L_1EA2930:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA2944 Offset: 0x1EA2944
        private string GetPromptText()
        {
            if ((*(0x3B0A6D8) & 1) != 0) {
                x19 = this;
                goto L_1EA29A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT("No intel is available at this time." /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("\n\nYou cannot afford this" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("A traveller is offering to add the locations of stations in this sector to your database for {0} credits" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("\n\nWould you like to buy this?" /* string literal */);
            *(0x3B0A6D8) = 1;
            L_1EA29A0:
            if (this.cachedCost < 1) goto L_1EA2A0C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x20 = this.cachedCost;
                x21 = &slot("A traveller is offering to add the locations of stations in this sector to your database for {0} credits" /* string literal */);
                goto L_1EA29CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x20 = this.cachedCost;
            x21 = &slot("A traveller is offering to add the locations of stations in this sector to your database for {0} credits" /* string literal */);
            L_1EA29CC:
            t1 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCredits(x20, 0);
            t2 = System.String.Format(MEM64(x21), t1);
            t3 = Pixelfactor.IP.UI.Screens.BuySectorIntel.BuySectorIntelScreen.CanAffordPurchase(this);
            if ((t3 & 1) == 0) {
                x20 = t2;
                goto L_1EA2A24;
            }
            x20 = t2;
            x8 = &slot("\n\nWould you like to buy this?" /* string literal */);
            goto L_1EA2A2C;
            L_1EA2A0C:
            return "No intel is available at this time." /* string literal */;
            L_1EA2A24:
            x8 = &slot("\n\nYou cannot afford this" /* string literal */);
            L_1EA2A2C:
            return System.String.Concat(x20, MEM64(x8)); // tail call
        }

        // RVA: 0x1EA288C Offset: 0x1EA288C
        private void RefreshPrompt()
        {
            t1 = Pixelfactor.IP.UI.Screens.BuySectorIntel.BuySectorIntelScreen.GetPromptText(this);
            if (this.PromptText == 0) {
                x0 = t1;
                goto L_1EA28B8;
            }
            goto MEM64(MEM64(this.PromptText) + 0x5E8); // indirect jump / switch
            L_1EA28B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA279C Offset: 0x1EA279C
        private bool CanAffordPurchase()
        {
            if (this.BuyingPlayer == 0) {
                x0 = this.BuyingPlayer;
                goto L_1EA27D0;
            }
            t1 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(this.BuyingPlayer);
            if (t1 == 0) {
                x0 = t1;
                goto L_1EA27D0;
            }
            return (MEM32(t1 + 0x160) >= this.cachedCost ? 1 : 0);
            L_1EA27D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA2934 Offset: 0x1EA2934
        private bool CanPurchase()
        {
            return (this.cachedCost > 0 ? 1 : 0);
        }

        // RVA: 0x1EA2A44 Offset: 0x1EA2A44
        public void .ctor()
        {
            if ((*(0x3B0A6D9) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<Unit>));
                goto L_1EA2A84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Unit>));
            *(0x3B0A6D9) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<Unit>));
            L_1EA2A84:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1EA2AC8;
            System.Collections.Generic.List<object>.ctor(x0);
            this.undiscoveredUnits = x0;
            IL2CPP_WRITE_BARRIER((this + 0xE0), x0);
            Pixelfactor.IP.UI.EngineScreen.ctor(this); // tail call
            return;
            L_1EA2AC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
