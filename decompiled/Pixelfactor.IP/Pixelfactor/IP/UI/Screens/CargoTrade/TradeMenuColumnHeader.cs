// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.CargoTrade
// TypeDefIndex: 818
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.CargoTrade
{
    public class TradeMenuColumnHeader : MonoBehaviour
    {
        // ---- Fields ----
        private Button button; // 0x18
        public CargoTradeScreen.SortPriceMode SortMode; // 0x20
        private CargoTradeScreen tradeMenuUI; // 0x28

        // ---- Methods ----

        // RVA: 0x1E9C0E0 Offset: 0x1E9C0E0
        public void PositionFilterGraphic()
        {
            if ((*(0x3B0A683) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E9C140;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Could not position filter widget. No reference to trade menu" /* string literal */);
            *(0x3B0A683) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E9C140:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.tradeMenuUI;
                goto L_1E9C154;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.tradeMenuUI;
            L_1E9C154:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E9C170;
            Pixelfactor.IP.UI.Screens.CargoTrade.TradeMenuColumnHeader.Awake(this);
            L_1E9C170:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.tradeMenuUI;
                goto L_1E9C184;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.tradeMenuUI;
            L_1E9C184:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1E9C2A0;
            if (this.tradeMenuUI == 0) {
                x0 = t2;
                goto L_1E9C318;
            }
            if (MEM64(this.tradeMenuUI + 0x128) == 0) {
                x0 = t2;
                goto L_1E9C318;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this.tradeMenuUI + 0x128) + 0x58);
                goto L_1E9C1BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(this.tradeMenuUI + 0x128) + 0x58);
            L_1E9C1BC:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1E9C304;
            if (x20 == 0) {
                x0 = t3;
                goto L_1E9C318;
            }
            t4 = UnityEngine.UI.Graphic.get_rectTransform(x20);
            t5 = UnityEngine.Component.get_transform(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_1E9C318;
            }
            t6 = UnityEngine.Transform.get_localPosition(t5);
            if (this.tradeMenuUI == 0) {
                x0 = t6;
                goto L_1E9C318;
            }
            if (MEM64(this.tradeMenuUI + 0x128) == 0) {
                x0 = t6;
                goto L_1E9C318;
            }
            if (t4 == 0) {
                x0 = t6;
                goto L_1E9C318;
            }
            UnityEngine.RectTransform.set_anchoredPosition3D(t4, 0);
            t7 = UnityEngine.Component.get_transform(x20);
            if (t7 == 0) {
                x0 = t7;
                goto L_1E9C318;
            }
            t8 = UnityEngine.Transform.get_localScale(t7);
            if (this.tradeMenuUI == 0) {
                x0 = t8;
                goto L_1E9C318;
            }
            t9 = UnityEngine.Component.get_transform(x20);
            if (t9 == 0) {
                x0 = t9;
                goto L_1E9C318;
            }
            UnityEngine.Transform.set_localScale(t9, 0); // tail call
            return;
            L_1E9C2A0:
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) goto L_1E9C2B8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            L_1E9C2B8:
            t10 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t10 & 1) == 0) goto L_1E9C304;
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Could not position filter widget. No reference to trade menu" /* string literal */);
                goto L_1E9C2E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Could not position filter widget. No reference to trade menu" /* string literal */);
            L_1E9C2E4:
            UnityEngine.Debug.LogWarning(MEM64(x20), x19); // tail call
            return;
            L_1E9C304:
            return;
            L_1E9C318:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9CC14 Offset: 0x1E9CC14
        private void Awake()
        {
            if ((*(0x3B0A684) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<CargoTradeScreen>()));
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1E9CCA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentInChildren<Button>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CargoTrade.TradeMenuColumnHeader.OnClick()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<CargoTradeScreen>()));
            IL2CPP_RUNTIME_CLASS_INIT("Column header missing button" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Could not find TradeScreen in parents" /* string literal */);
            *(0x3B0A684) = 1;
            x20 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<CargoTradeScreen>()));
            x22 = &slot(typeof(UnityEngine.Object));
            L_1E9CCA8:
            t1 = UnityEngine.Component.get_gameObject(this);
            t2 = Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<object>(t1);
            this.tradeMenuUI = t2;
            IL2CPP_WRITE_BARRIER((this + 0x28), t2);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0x28);
                x21 = MEM64((this + 0x28));
                goto L_1E9CCE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0x28);
            x21 = MEM64((this + 0x28));
            L_1E9CCE4:
            t3 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t3 & 1) == 0) {
                x23 = &slot(typeof(UnityEngine.Debug));
                goto L_1E9CD2C;
            }
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Could not find TradeScreen in parents" /* string literal */);
                x23 = &slot(typeof(UnityEngine.Debug));
                goto L_1E9CD18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Could not find TradeScreen in parents" /* string literal */);
            x23 = &slot(typeof(UnityEngine.Debug));
            L_1E9CD18:
            UnityEngine.Debug.LogWarning(MEM64(x20), this);
            goto L_1E9CD40;
            L_1E9CD2C:
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1E9CE20;
            }
            Pixelfactor.IP.UI.Screens.CargoTrade.CargoTradeScreen.RegisterColumnHeader(MEM64(x20), this.SortMode, this);
            L_1E9CD40:
            t4 = UnityEngine.Component.GetComponentInChildren<object>(this);
            this.button = t4;
            IL2CPP_WRITE_BARRIER((this + 0x18), t4);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0x18);
                x21 = MEM64((this + 0x18));
                goto L_1E9CD7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0x18);
            x21 = MEM64((this + 0x18));
            L_1E9CD7C:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) goto L_1E9CDEC;
            if (MEM64(x20) == 0) {
                x0 = t5;
                goto L_1E9CE20;
            }
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E9CE20;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CargoTrade.TradeMenuColumnHeader.OnClick()));
            if (MEM64(MEM64(x20) + 0xF8) == 0) goto L_1E9CE20;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(MEM64(x20) + 0xF8), x0); // tail call
            return;
            L_1E9CDEC:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = &slot("Column header missing button" /* string literal */);
                goto L_1E9CE04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = &slot("Column header missing button" /* string literal */);
            L_1E9CE04:
            UnityEngine.Debug.LogWarning(MEM64(x20), this); // tail call
            return;
            L_1E9CE20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9CE24 Offset: 0x1E9CE24
        private void OnClick()
        {
            if (this.tradeMenuUI == 0) {
                x0 = this.tradeMenuUI;
                goto L_1E9CE6C;
            }
            if (MEM32(this.tradeMenuUI + 0x138) != this.SortMode) {
                x0 = this.tradeMenuUI;
                x19 = this;
                x8 = this.SortMode;
                goto L_1E9CE54;
            }
            MEM32(this.tradeMenuUI + 0x134) = (-MEM32(this.tradeMenuUI + 0x134));
            x0 = this.tradeMenuUI;
            goto L_1E9CE58;
            L_1E9CE54:
            MEM32(x0 + 0x138) = x8;
            L_1E9CE58:
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(x0);
            Pixelfactor.IP.UI.Screens.CargoTrade.TradeMenuColumnHeader.PositionFilterGraphic(this); // tail call
            return;
            L_1E9CE6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9CE70 Offset: 0x1E9CE70
        public void .ctor()
        {
            this.SortMode = 3;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
