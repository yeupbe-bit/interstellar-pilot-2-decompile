// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 287
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class TradePriceDisplay : MonoBehaviour
    {
        // ---- Fields ----
        public bool RefreshOnUpdate; // 0x18
        public TradePriceDisplayChangeIndicator PriceChangeIndicator; // 0x20
        public Text PriceText; // 0x28
        private Nullable<int> oldPrice; // 0x30
        public TradeType TraderTradeType; // 0x38
        private CargoTrader <UnitTrader>k__BackingField; // 0x40
        private Faction <TradingFaction>k__BackingField; // 0x48
        private CargoClass <CargoClass>k__BackingField; // 0x50

        // ---- Methods ----

        // RVA: 0x20B2918 Offset: 0x20B2918
        public CargoTrader get_UnitTrader()
        {
            return this.<UnitTrader>k__BackingField;
        }

        // RVA: 0x20B2920 Offset: 0x20B2920
        public void set_UnitTrader(CargoTrader value)
        {
            this.<UnitTrader>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x40), value); // tail call
            return;
        }

        // RVA: 0x20B2928 Offset: 0x20B2928
        public Faction get_TradingFaction()
        {
            return this.<TradingFaction>k__BackingField;
        }

        // RVA: 0x20B2930 Offset: 0x20B2930
        public void set_TradingFaction(Faction value)
        {
            this.<TradingFaction>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x48), value); // tail call
            return;
        }

        // RVA: 0x20B2938 Offset: 0x20B2938
        public CargoClass get_CargoClass()
        {
            return this.<CargoClass>k__BackingField;
        }

        // RVA: 0x20B2940 Offset: 0x20B2940
        public void set_CargoClass(CargoClass value)
        {
            this.<CargoClass>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x50), value); // tail call
            return;
        }

        // RVA: 0x20B2948 Offset: 0x20B2948
        private void Awake()
        {
            Pixelfactor.IP.UI.TradePriceDisplay.SetPriceLabelPrice(this, 0);
            if (this.PriceChangeIndicator == 0) {
                x0 = this.PriceChangeIndicator;
                goto L_20B297C;
            }
            t1 = UnityEngine.Component.get_gameObject(this.PriceChangeIndicator);
            if (t1 == 0) {
                x0 = t1;
                goto L_20B297C;
            }
            UnityEngine.GameObject.SetActive(t1, 0); // tail call
            return;
            L_20B297C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B2BA0 Offset: 0x20B2BA0
        private void Update()
        {
            if (this.RefreshOnUpdate == 0) goto L_20B2BAC;
            Pixelfactor.IP.UI.TradePriceDisplay.Refresh(this); // tail call
            return;
            L_20B2BAC:
            return;
        }

        // RVA: 0x20B2BB0 Offset: 0x20B2BB0
        public void Refresh()
        {
            if ((*(0x3B0B9AD) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20B2BE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B9AD) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_20B2BE4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.<UnitTrader>k__BackingField;
                goto L_20B2BF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.<UnitTrader>k__BackingField;
            L_20B2BF8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20B2C6C;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.<TradingFaction>k__BackingField;
                goto L_20B2C20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.<TradingFaction>k__BackingField;
            L_20B2C20:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_20B2C6C;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.<CargoClass>k__BackingField;
                goto L_20B2C48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.<CargoClass>k__BackingField;
            L_20B2C48:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_20B2C6C;
            Pixelfactor.IP.UI.TradePriceDisplay.RefreshPriceLabel(this); // tail call
            return;
            L_20B2C6C:
            Pixelfactor.IP.UI.TradePriceDisplay.SetPriceLabelPrice(this, 0); // tail call
            return;
        }

        // RVA: 0x20B2E30 Offset: 0x20B2E30
        private Nullable<int> GetPrice()
        {
            if ((*(0x3B0B9AE) & 1) != 0) {
                x19 = this;
                goto L_20B2E60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            *(0x3B0B9AE) = 1;
            L_20B2E60:
            local_c = 0;
            if (this.<UnitTrader>k__BackingField == 0) {
                x0 = this.<UnitTrader>k__BackingField;
                goto L_20B2EC4;
            }
            t1 = Pixelfactor.IP.Engine.CargoTrader.GetPrice(this.<UnitTrader>k__BackingField, this.<CargoClass>k__BackingField, this.<TradingFaction>k__BackingField, this.TraderTradeType, 1, (sp + 12));
            if ((t1 & 1) == 0) goto L_20B2EAC;
            local_18 = 0;
            System.Nullable<int>.ctor((sp + 0x18), 0);
            x0 = 0;
            goto L_20B2EB4;
            L_20B2EAC:
            local_18 = 0;
            x0 = 0;
            L_20B2EB4:
            return x0;
            L_20B2EC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B2980 Offset: 0x20B2980
        private void SetPriceLabelPrice(Nullable<int> price)
        {
            local_8 = price;
            if ((*(0x3B0B9AF) & 1) != 0) {
                x0 = this;
                x1 = price;
                x19 = this;
                x20 = price;
                goto L_20B29EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            *(0x3B0B9AF) = 1;
            L_20B29EC:
            if ((price & 0xff) == 0) goto L_20B2AD0;
            if (this.<TradingFaction>k__BackingField == 0) goto L_20B2B9C;
            t1 = System.Nullable<int>.get_Value((sp + 8));
            if (MEM64(this.<TradingFaction>k__BackingField + 0x198) == 0) {
                x0 = t1;
                goto L_20B2B9C;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.GetPriceColor(MEM64(this.<TradingFaction>k__BackingField + 0x198), (this.TraderTradeType != 1 ? --1 : -1), this.<CargoClass>k__BackingField, 0);
            if (this.PriceText == 0) {
                x0 = t2;
                goto L_20B2B9C;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this.PriceText) + 0x2A8))(this.PriceText, MEM64(MEM64(this.PriceText) + 0x2B0), x2, x3, x4, x5, x6, x7);
            t4 = System.Nullable<int>.get_Value((sp + 8));
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x19 = this.PriceText;
                x20 = t4;
                goto L_20B2A90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x19 = this.PriceText;
            x20 = t4;
            L_20B2A90:
            t5 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCredits(x20, 0);
            if (x19 == 0) {
                x0 = t5;
                goto L_20B2B9C;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(x19) + 0x5E8))(x19, t5, MEM64(MEM64(x19) + 0x5F0), x3, x4, x5, x6, x7);
            return;
            L_20B2AD0:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(x19 + 0x48);
                goto L_20B2AEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(x19 + 0x48);
            L_20B2AEC:
            t7 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t7 & 1) == 0) {
                x0 = t7;
                x8 = MEM64(x19 + 0x28);
                goto L_20B2B40;
            }
            if (MEM64(x19 + 0x48) == 0) {
                x0 = t7;
                goto L_20B2B9C;
            }
            if (MEM64(MEM64(x19 + 0x48) + 0x198) == 0) {
                x0 = t7;
                goto L_20B2B9C;
            }
            if (MEM64(x19 + 0x28) == 0) {
                x0 = t7;
                goto L_20B2B9C;
            }
            t8 = INDIRECT_CALL(MEM64(MEM64(MEM64(x19 + 0x28)) + 0x2A8))(MEM64(x19 + 0x28), MEM64(MEM64(MEM64(x19 + 0x28)) + 0x2B0), x2, x3, x4, x5, x6, x7);
            goto L_20B2B68;
            L_20B2B40:
            if (x8 == 0) goto L_20B2B9C;
            t9 = INDIRECT_CALL(MEM64(MEM64(x8) + 0x2A8))(x8, MEM64(MEM64(x8) + 0x2B0), x2, x3, x4, x5, x6, x7);
            L_20B2B68:
            if (MEM64(x19 + 0x28) == 0) {
                x0 = MEM64(x19 + 0x28);
                goto L_20B2B9C;
            }
            goto MEM64(MEM64(MEM64(x19 + 0x28)) + 0x5E8); // indirect jump / switch
            L_20B2B9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B2C80 Offset: 0x20B2C80
        private void RefreshPriceLabel()
        {
            if ((*(0x3B0B9B0) & 1) != 0) {
                x19 = this;
                goto L_20B2CCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_Value()));
            *(0x3B0B9B0) = 1;
            L_20B2CCC:
            t1 = Pixelfactor.IP.UI.TradePriceDisplay.GetPrice(this);
            local_8 = t1;
            if (this.oldPrice == 0) {
                x20 = (this + 0x30);
                x21 = t1;
                goto L_20B2D10;
            }
            if ((t1 >> 32) != MEM32((this + 0x30) + 0x4)) {
                x20 = (this + 0x30);
                x21 = t1;
                goto L_20B2D10;
            }
            if (((((t1 & 0xff) == 0 ? 1 : 0) ^ ((MEM32((this + 0x30)) & 0xff) != 0 ? 1 : 0)) & 1) != 0) goto L_20B2E18;
            x20 = (this + 0x30);
            x21 = t1;
            L_20B2D10:
            Pixelfactor.IP.UI.TradePriceDisplay.SetPriceLabelPrice(this, x21);
            if ((x21 & 0xff) == 0) goto L_20B2E14;
            if (MEM8(x20) == 0) goto L_20B2E14;
            if (this.TraderTradeType != 1) {
                x22 = &slot(methodof(System.Nullable<int>.get_Value()));
                x23 = this.PriceChangeIndicator;
                x8 = this.TraderTradeType;
                goto L_20B2D78;
            }
            t2 = System.Nullable<int>.get_Value((sp + 8));
            t3 = System.Nullable<int>.get_Value(x20);
            if (t2 >= t3) {
                x0 = t3;
                x22 = &slot(methodof(System.Nullable<int>.get_Value()));
                x23 = this.PriceChangeIndicator;
                goto L_20B2D74;
            }
            if (this.PriceChangeIndicator != 0) {
                x0 = t3;
                x22 = &slot(methodof(System.Nullable<int>.get_Value()));
                x23 = this.PriceChangeIndicator;
                x8 = 1;
                goto L_20B2DB4;
            }
            x0 = t3;
            goto L_20B2E2C;
            L_20B2D74:
            x8 = this.TraderTradeType;
            L_20B2D78:
            if (x8 != 1) goto L_20B2DAC;
            t4 = System.Nullable<int>.get_Value((sp + 8));
            t5 = System.Nullable<int>.get_Value(x20);
            if (x23 != 0) {
                x0 = t5;
                x8 = (t4 > t5 ? 1 : 0);
                goto L_20B2DB4;
            }
            x0 = t5;
            goto L_20B2E2C;
            L_20B2DAC:
            if (x23 == 0) goto L_20B2E2C;
            x8 = 0;
            L_20B2DB4:
            MEM8(x23 + 0x21) = x8;
            t6 = System.Nullable<int>.get_Value((sp + 8));
            t7 = System.Nullable<int>.get_Value(x20);
            if (this.PriceChangeIndicator == 0) {
                x0 = t7;
                goto L_20B2E2C;
            }
            MEM8(this.PriceChangeIndicator + 0x20) = (t6 > t7 ? 1 : 0);
            if (this.<TradingFaction>k__BackingField == 0) {
                x0 = t7;
                goto L_20B2E2C;
            }
            if (this.PriceChangeIndicator == 0) {
                x0 = this.PriceChangeIndicator;
                goto L_20B2E2C;
            }
            MEM64(this.PriceChangeIndicator + 0x38) = MEM64(this.<TradingFaction>k__BackingField + 0x198);
            IL2CPP_WRITE_BARRIER((this.PriceChangeIndicator + 0x38), MEM64(this.<TradingFaction>k__BackingField + 0x198));
            if (this.PriceChangeIndicator == 0) {
                x0 = this.PriceChangeIndicator;
                goto L_20B2E2C;
            }
            Pixelfactor.IP.UI.TradePriceDisplayChangeIndicator.Show(this.PriceChangeIndicator);
            x21 = t6;
            L_20B2E14:
            MEM64(x20) = x21;
            L_20B2E18:
            return;
            L_20B2E2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B2F28 Offset: 0x20B2F28
        public void ResetCachedPrice()
        {
            this.oldPrice = 0;
            return;
        }

        // RVA: 0x20B2F30 Offset: 0x20B2F30
        public void .ctor()
        {
            this.RefreshOnUpdate = 1;
            this.TraderTradeType = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
