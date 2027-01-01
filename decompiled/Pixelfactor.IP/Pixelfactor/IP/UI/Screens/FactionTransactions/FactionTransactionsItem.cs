// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.FactionTransactions
// TypeDefIndex: 764
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.FactionTransactions
{
    public class FactionTransactionsItem : ScrollListItem<FactionTransaction>
    {
        // ---- Fields ----
        public Text ValueText; // 0x38
        public Text BalanceText; // 0x40
        public TextMeshProUGUI DescriptionText; // 0x48
        public Text LocationText; // 0x50
        public Text FactionText; // 0x58

        // ---- Methods ----

        // RVA: 0x1E86E50 Offset: 0x1E86E50
        public override void Refresh()
        {
            if ((*(0x3B0A580) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<FactionTransaction>.Refresh()));
                goto L_1E86EC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<FactionTransaction>.Refresh()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            *(0x3B0A580) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<FactionTransaction>.Refresh()));
            L_1E86EC4:
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this);
            if (MEM64(this + 0x18) == 0) goto L_1E87134;
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x20 = this.ValueText;
                x21 = MEM32(MEM64(this + 0x18) + 0x1C);
                goto L_1E86EF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x20 = this.ValueText;
            x21 = MEM32(MEM64(this + 0x18) + 0x1C);
            L_1E86EF8:
            t1 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCredits(x21, 0);
            if (x20 == 0) {
                x0 = t1;
                goto L_1E87134;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x5E8))(x20, t1, MEM64(MEM64(x20) + 0x5F0), x3, x4, x5, x6, x7);
            if (MEM64(this + 0x18) == 0) {
                x0 = t2;
                goto L_1E87134;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = this.ValueText;
                x21 = MEM32(MEM64(this + 0x18) + 0x1C);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E86F4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = this.ValueText;
            x21 = MEM32(MEM64(this + 0x18) + 0x1C);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E86F4C:
            if (*(0x3B067FB) != 0) goto L_1E86F6C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E86F6C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1E86F80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1E86F80:
            t3 = Pixelfactor.IP.UI.Screens.FactionTransactions.FactionTransactionsItem.GetItemColor(x0, x21, MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x20 == 0) {
                x0 = t3;
                goto L_1E87134;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x2A8))(x20, MEM64(MEM64(x20) + 0x2B0), x2, x3, x4, x5, x6, x7);
            if (MEM64(this + 0x18) == 0) {
                x0 = t4;
                goto L_1E87134;
            }
            t5 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCredits(MEM32(MEM64(this + 0x18) + 0x20), 0);
            if (this.BalanceText == 0) {
                x0 = t5;
                goto L_1E87134;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(this.BalanceText) + 0x5E8))(this.BalanceText, t5, MEM64(MEM64(this.BalanceText) + 0x5F0), x3, x4, x5, x6, x7);
            if (MEM64(this + 0x18) == 0) {
                x0 = t6;
                goto L_1E87134;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.LocationText;
                x21 = MEM64(MEM64(this + 0x18) + 0x28);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1E87008;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.LocationText;
            x21 = MEM64(MEM64(this + 0x18) + 0x28);
            x22 = &slot(typeof(UnityEngine.Object));
            L_1E87008:
            t7 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1E8705C;
            }
            if (MEM64(this + 0x18) == 0) {
                x0 = t7;
                goto L_1E87134;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x21 = MEM64(MEM64(this + 0x18) + 0x28);
                goto L_1E87040;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x21 = MEM64(MEM64(this + 0x18) + 0x28);
            L_1E87040:
            t8 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(x21, 0);
            if (x20 != 0) {
                x1 = t8;
                goto L_1E8706C;
            }
            x0 = t8;
            x1 = t8;
            goto L_1E87134;
            L_1E8705C:
            if (x20 == 0) {
                x1 = "-" /* string literal */;
                goto L_1E87134;
            }
            x1 = "-" /* string literal */;
            L_1E8706C:
            t9 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x5E8))(x20, x1, MEM64(MEM64(x20) + 0x5F0), x3, x4, x5, x6, x7);
            if (MEM64(this + 0x18) == 0) {
                x0 = t9;
                x1 = MEM64(this + 0x18);
                goto L_1E87134;
            }
            t10 = Pixelfactor.IP.UI.Screens.FactionTransactions.FactionTransactionsItem.GetTransactionDescription(t9, MEM64(this + 0x18), (MEM32(MEM64(this + 0x18) + 0x1C) >> 31));
            if (this.DescriptionText == 0) {
                x0 = t10;
                goto L_1E87134;
            }
            t11 = INDIRECT_CALL(MEM64(MEM64(this.DescriptionText) + 0x558))(this.DescriptionText, t10, MEM64(MEM64(this.DescriptionText) + 0x560), x3, x4, x5, x6, x7);
            if (MEM64(this + 0x18) == 0) {
                x0 = t11;
                goto L_1E87134;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.FactionText;
                x21 = MEM64(MEM64(this + 0x18) + 0x30);
                goto L_1E870D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.FactionText;
            x21 = MEM64(MEM64(this + 0x18) + 0x30);
            L_1E870D4:
            t12 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t12 & 1) == 0) {
                x0 = t12;
                goto L_1E87104;
            }
            if (MEM64(this + 0x18) == 0) {
                x0 = t12;
                goto L_1E87134;
            }
            if (MEM64(MEM64(this + 0x18) + 0x30) == 0) {
                x0 = t12;
                goto L_1E87134;
            }
            if (x20 != 0) {
                x8 = (MEM64(MEM64(this + 0x18) + 0x30) + 0x1e8);
                goto L_1E87110;
            }
            x0 = t12;
            goto L_1E87134;
            L_1E87104:
            if (x20 == 0) goto L_1E87134;
            x8 = &slot("-" /* string literal */);
            L_1E87110:
            goto MEM64(MEM64(x20) + 0x5E8); // indirect jump / switch
            L_1E87134:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E87138 Offset: 0x1E87138
        public Color GetItemColor(int value, EngineASX engine)
        {
            if (((value >> 31) & 1) != 0) {
                x0 = this;
                x1 = value;
                x2 = engine;
                goto L_1E8715C;
            }
            if (engine == 0) goto L_1E8719C;
            if (value == 0) goto L_1E87174;
            x10 = (engine + 0x310);
            x11 = (engine + 0x314);
            x8 = (engine + 0x308);
            x9 = (engine + 0x30c);
            goto L_1E87184;
            L_1E8715C:
            if (engine == 0) goto L_1E8719C;
            x10 = (engine + 0x330);
            x11 = (engine + 0x334);
            x8 = (engine + 0x328);
            x9 = (engine + 0x32c);
            goto L_1E87184;
            L_1E87174:
            x10 = (engine + 0x320);
            x11 = (engine + 0x324);
            x8 = (engine + 0x318);
            x9 = (engine + 0x31c);
            L_1E87184:
            return this;
            L_1E8719C:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x1E871A0 Offset: 0x1E871A0
        public string GetTransactionDescription(FactionTransaction transaction, bool isPurchase)
        {
            if ((*(0x3B0A581) & 1) != 0) {
                x0 = this;
                x1 = transaction;
                x19 = transaction;
                x2 = isPurchase;
                goto L_1E87374;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Enum));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.Common.Factions.FactionTransactionType));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Common.Factions.FactionTransactionType));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Type));
            IL2CPP_RUNTIME_CLASS_INIT("Dismantled " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Purchase" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Scratchcard" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Trade " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Tax on ship sale" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Sale" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Equipment Sale" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Fleet transfer" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Tax" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Unknown" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Build Station" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Miscellaneous" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Equipment Purchase" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Build " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Ship " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Mission Reward" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Dismantled unit" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Repairs" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Tax on goods" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Deduction" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Tax on sale of " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("passenger fares" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Sector income" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Tax on " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Fares" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Gift" /* string literal */);
            *(0x3B0A581) = 1;
            L_1E87374:
            local_18 = 0;
            if (transaction == 0) goto L_1E87860;
            if (MEM32(transaction + 0x18) > 0x11) goto L_1E875C0;
            goto (0x1e873c0 + MEM8(0x2b42190[MEM32(transaction + 0x18)])); // indirect jump / switch
            L_1E875C0:
            x8 = &slot("Unknown" /* string literal */);
            goto L_1E87844;
            L_1E87844:
            return MEM64(x8);
            L_1E87860:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E87864 Offset: 0x1E87864
        private static string GetTransactionCountText(FactionTransaction transaction)
        {
            if (transaction == 0) {
                x0 = transaction;
                goto L_1E87878;
            }
            return Pixelfactor.IP.UI.Screens.FactionTransactions.FactionTransactionsItem.GetTransactionCountText(MEM64(transaction + 0x4C)); // tail call
            L_1E87878:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8787C Offset: 0x1E8787C
        private static string GetTransactionCountText(Nullable<int> count)
        {
            local_10 = x20;
            local_18 = count;
            if ((*(0x3B0A582) & 1) != 0) {
                x0 = count;
                x19 = count;
                goto L_1E878DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            IL2CPP_RUNTIME_CLASS_INIT("x " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("N0" /* string literal */);
            *(0x3B0A582) = 1;
            L_1E878DC:
            local_c = 0;
            if ((count & 0xff) == 0) goto L_1E87930;
            t1 = System.Nullable<int>.get_Value((sp + 0x18));
            local_c = t1;
            t2 = System.Int32.ToString((sp + 12), "N0" /* string literal */);
            t3 = System.String.Concat(t2, "x " /* string literal */);
            x0 = t3;
            goto L_1E87944;
            L_1E87930:
            x0 = MEM64(MEM64(typeof(string) + 0xB8));
            L_1E87944:
            return x0;
        }

        // RVA: 0x1E87954 Offset: 0x1E87954
        public void .ctor()
        {
            if ((*(0x3B0A583) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<FactionTransaction>..ctor()));
                goto L_1E87988;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<FactionTransaction>..ctor()));
            *(0x3B0A583) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<FactionTransaction>..ctor()));
            L_1E87988:
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }
    }
}
