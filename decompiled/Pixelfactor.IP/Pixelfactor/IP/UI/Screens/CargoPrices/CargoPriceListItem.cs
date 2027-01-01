// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.CargoPrices
// TypeDefIndex: 822
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.CargoPrices
{
    public class CargoPriceListItem : ScrollListItem<CargoPriceData>
    {
        // ---- Fields ----
        public UnitPathIconsDisplay UnitPathIconsDisplay; // 0x38
        public TextMeshProUGUI LocationLabel; // 0x40
        public TextMeshProUGUI PriceLabel; // 0x48
        public TextMeshProUGUI QuantityLabel; // 0x50
        public TextMeshProUGUI SectorLabel; // 0x58
        public bool ShortLocationName; // 0x60

        // ---- Methods ----

        // RVA: 0x1E9E068 Offset: 0x1E9E068
        public override void Refresh()
        {
            if ((*(0x3B0A690) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoPriceData>.Refresh()));
                goto L_1E9E0CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPriceItemList));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoPriceData>.Refresh()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoPriceData>.get_ParentList()));
            *(0x3B0A690) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoPriceData>.Refresh()));
            L_1E9E0CC:
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1E9E0E8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1E9E0E8:
            if (*(0x3B067FB) != 0) goto L_1E9E108;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E9E108:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1E9E11C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1E9E11C:
            if (MEM64(this + 0x20) == 0) {
                x20 = MEM64(this + 0x20);
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E9E160;
            }
            if (MEM8(MEM64(MEM64(this + 0x20)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPriceItemList) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPriceItemList);
                x20 = MEM64(this + 0x20);
                goto L_1E9E294;
            }
            if (MEM64((MEM64(MEM64(MEM64(this + 0x20)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPriceItemList) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPriceItemList)) {
                x1 = typeof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPriceItemList);
                x20 = MEM64(this + 0x20);
                goto L_1E9E294;
            }
            x1 = typeof(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPriceItemList);
            x20 = MEM64(this + 0x20);
            x21 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            L_1E9E160:
            if (MEM64(this + 0x18) == 0) goto L_1E9E290;
            if (MEM64(MEM64(this + 0x18) + 0x28) == 0) {
                x0 = MEM64(MEM64(this + 0x18) + 0x28);
                goto L_1E9E290;
            }
            t1 = Pixelfactor.IP.Engine.CargoTrader.get_Unit(MEM64(MEM64(this + 0x18) + 0x28));
            if (t1 == 0) {
                x0 = t1;
                goto L_1E9E290;
            }
            if (MEM64(this + 0x18) == 0) {
                x0 = t1;
                goto L_1E9E290;
            }
            t2 = Pixelfactor.IP.UI.Screens.CargoPrices.CargoPriceListItem.GetSectorNameAndDistance(MEM64(t1 + 0x20), MEM64(MEM64(this + 0x18) + 0x10));
            if (this.SectorLabel == 0) {
                x0 = t2;
                goto L_1E9E290;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this.SectorLabel) + 0x558))(this.SectorLabel, t2, MEM64(MEM64(this.SectorLabel) + 0x560), x3, x4, x5, x6, x7);
            if (MEM64(this + 0x18) == 0) {
                x0 = t3;
                goto L_1E9E290;
            }
            if (this.QuantityLabel == 0) {
                x0 = this.QuantityLabel;
                goto L_1E9E290;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(this.QuantityLabel) + 0x558))(this.QuantityLabel, MEM64(MEM64(this + 0x18) + 0x20), MEM64(MEM64(this.QuantityLabel) + 0x560), x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.Screens.CargoPrices.CargoPriceListItem.RefreshLocationLabelText(this);
            if (MEM64(this + 0x18) == 0) goto L_1E9E290;
            if (MEM64(MEM64(this + 0x18) + 0x28) == 0) {
                x0 = MEM64(MEM64(this + 0x18) + 0x28);
                goto L_1E9E290;
            }
            t5 = Pixelfactor.IP.Engine.CargoTrader.get_Unit(MEM64(MEM64(this + 0x18) + 0x28));
            if (t5 == 0) {
                x0 = t5;
                goto L_1E9E290;
            }
            if (x21 == 0) {
                x0 = t5;
                goto L_1E9E290;
            }
            if (MEM64(x21 + 0x4B0) == 0) {
                x0 = t5;
                goto L_1E9E290;
            }
            t6 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(x21 + 0x4B0));
            t7 = Pixelfactor.IP.Engine.EngineASX.GetFactionHostilityColor(x21, MEM64(t5 + 0xA8), t6);
            if (this.LocationLabel == 0) {
                x0 = t7;
                goto L_1E9E290;
            }
            t8 = INDIRECT_CALL(MEM64(MEM64(this.LocationLabel) + 0x2A8))(this.LocationLabel, MEM64(MEM64(this.LocationLabel) + 0x2B0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.Screens.CargoPrices.CargoPriceListItem.RefreshPriceLabel(this, x21, x20);
            if (MEM64(this + 0x18) == 0) goto L_1E9E290;
            if (MEM64(MEM64(this + 0x18) + 0x28) == 0) {
                x0 = MEM64(MEM64(this + 0x18) + 0x28);
                goto L_1E9E290;
            }
            t9 = Pixelfactor.IP.Engine.CargoTrader.get_Unit(MEM64(MEM64(this + 0x18) + 0x28));
            if (this.UnitPathIconsDisplay == 0) {
                x0 = t9;
                goto L_1E9E290;
            }
            Pixelfactor.IP.UI.UnitPathIconsDisplay.set_Unit(this.UnitPathIconsDisplay, t9); // tail call
            return;
            L_1E9E290:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E9E294:
            il2cpp_helper_0xB0EE7C(x20);
        }

        // RVA: 0x1E9E29C Offset: 0x1E9E29C
        public static string GetSectorNameAndDistance(Sector sector, Nullable<int> gateDist)
        {
            local_8 = gateDist;
            if ((*(0x3B0A691) & 1) != 0) {
                x1 = gateDist;
                x20 = gateDist;
                x21 = sector;
                x22 = &slot(typeof(System.Text.StringBuilder));
                goto L_1E9E324;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.StringBuilderExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Text.StringBuilder));
            IL2CPP_RUNTIME_CLASS_INIT(" (<sprite index= 0> " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" (<sprite index= 0> -)" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(")" /* string literal */);
            *(0x3B0A691) = 1;
            x22 = &slot(typeof(System.Text.StringBuilder));
            L_1E9E324:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E9E420;
            System.Text.StringBuilder.ctor(x0);
            System.Text.StringBuilder.set_Length(x0, 0);
            if (sector == 0) goto L_1E9E420;
            t1 = System.Text.StringBuilder.Append(x0, MEM64(sector + 0xB0));
            if ((gateDist & 0xff) == 0) {
                x19 = x0;
                goto L_1E9E3E8;
            }
            t2 = System.Nullable<int>.get_Value((sp + 8));
            if (t2 < 1) {
                x19 = x0;
                goto L_1E9E400;
            }
            t3 = System.Text.StringBuilder.Append(x0, " (<sprite index= 0> " /* string literal */);
            t4 = System.Nullable<int>.get_Value((sp + 8));
            if (MEM32(typeof(Pixelfactor.IP.StringBuilderExtensions) + 0xE0) != 0) {
                x19 = x0;
                x20 = t4;
                x21 = &slot(")" /* string literal */);
                goto L_1E9E3D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.StringBuilderExtensions));
            x19 = x0;
            x20 = t4;
            x21 = &slot(")" /* string literal */);
            L_1E9E3D0:
            Pixelfactor.IP.StringBuilderExtensions.Concat(x19, x20);
            x1 = MEM64(x21);
            goto L_1E9E3F4;
            L_1E9E3E8:
            x1 = " (<sprite index= 0> -)" /* string literal */;
            L_1E9E3F4:
            System.Text.StringBuilder.Append(x19, x1);
            L_1E9E400:
            t5 = INDIRECT_CALL(MEM64(MEM64(x19) + 0x168))(x19, MEM64(MEM64(x19) + 0x170), x2, x3, x4, x5, x6, x7);
            return t5;
            L_1E9E420:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9E424 Offset: 0x1E9E424
        private void RefreshLocationLabelText()
        {
            if ((*(0x3B0A692) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E9E468;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(" ({0})" /* string literal */);
            *(0x3B0A692) = 1;
            L_1E9E468:
            if (MEM64(this + 0x18) == 0) goto L_1E9E5E8;
            if (MEM64(MEM64(this + 0x18) + 0x28) == 0) {
                x0 = MEM64(MEM64(this + 0x18) + 0x28);
                goto L_1E9E5E8;
            }
            t1 = Pixelfactor.IP.Engine.CargoTrader.get_Unit(MEM64(MEM64(this + 0x18) + 0x28));
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x20 = t1;
                x21 = this.ShortLocationName;
                goto L_1E9E4A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x20 = t1;
            x21 = this.ShortLocationName;
            L_1E9E4A4:
            t2 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(x20, (x21 != 0 ? 1 : 0));
            if (MEM64(this + 0x18) == 0) {
                x0 = t2;
                goto L_1E9E5E8;
            }
            if (MEM64(MEM64(this + 0x18) + 0x28) == 0) {
                x0 = MEM64(MEM64(this + 0x18) + 0x28);
                goto L_1E9E5E8;
            }
            t3 = Pixelfactor.IP.Engine.CargoTrader.get_Unit(MEM64(MEM64(this + 0x18) + 0x28));
            if (t3 == 0) {
                x0 = t3;
                goto L_1E9E5E8;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t2;
                x21 = MEM64(t3 + 0xA8);
                goto L_1E9E4F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t2;
            x21 = MEM64(t3 + 0xA8);
            L_1E9E4F8:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_1E9E5C4;
            if (MEM64(this + 0x18) == 0) {
                x0 = t4;
                goto L_1E9E5E8;
            }
            if (MEM64(MEM64(this + 0x18) + 0x28) == 0) {
                x0 = MEM64(MEM64(this + 0x18) + 0x28);
                goto L_1E9E5E8;
            }
            t5 = Pixelfactor.IP.Engine.CargoTrader.get_Unit(MEM64(MEM64(this + 0x18) + 0x28));
            if (t5 == 0) {
                x0 = t5;
                goto L_1E9E5E8;
            }
            if (MEM64(this + 0x18) == 0) {
                x0 = t5;
                goto L_1E9E5E8;
            }
            if (MEM64(MEM64(this + 0x18) + 0x28) == 0) {
                x0 = t5;
                goto L_1E9E5E8;
            }
            t6 = Pixelfactor.IP.Engine.CargoTrader.get_Unit(MEM64(MEM64(this + 0x18) + 0x28));
            if (t6 == 0) {
                x0 = t6;
                goto L_1E9E5E8;
            }
            if (MEM64(t6 + 0xA8) == 0) {
                x0 = t6;
                goto L_1E9E5E8;
            }
            t7 = System.String.op_Inequality(MEM64(t5 + 0xE8), MEM64(MEM64(t6 + 0xA8) + 0x1C0));
            if ((t7 & 1) == 0) goto L_1E9E5C4;
            if (MEM64(this + 0x18) == 0) {
                x0 = t7;
                goto L_1E9E5E8;
            }
            if (MEM64(MEM64(this + 0x18) + 0x28) == 0) {
                x0 = MEM64(MEM64(this + 0x18) + 0x28);
                goto L_1E9E5E8;
            }
            t8 = Pixelfactor.IP.Engine.CargoTrader.get_Unit(MEM64(MEM64(this + 0x18) + 0x28));
            if (t8 == 0) {
                x0 = t8;
                goto L_1E9E5E8;
            }
            if (MEM64(t8 + 0xA8) == 0) {
                x0 = MEM64(t8 + 0xA8);
                goto L_1E9E5E8;
            }
            t9 = Pixelfactor.IP.Engine.Factions.Faction.GetShortNameElseLong(MEM64(t8 + 0xA8));
            t10 = System.String.Format(" ({0})" /* string literal */, t9);
            t11 = System.String.Concat(x20, t10);
            x20 = t11;
            L_1E9E5C4:
            if (this.LocationLabel == 0) {
                x0 = this.LocationLabel;
                goto L_1E9E5E8;
            }
            goto MEM64(MEM64(this.LocationLabel) + 0x558); // indirect jump / switch
            L_1E9E5E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9E5EC Offset: 0x1E9E5EC
        private void RefreshPriceLabel(EngineASX engine, CargoPriceItemList parentUI)
        {
            if ((*(0x3B0A693) & 1) != 0) {
                x0 = this;
                x1 = engine;
                x19 = engine;
                x2 = parentUI;
                x20 = parentUI;
                x21 = this;
                goto L_1E9E658;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            *(0x3B0A693) = 1;
            L_1E9E658:
            if (MEM64(this + 0x18) == 0) goto L_1E9E79C;
            if (MEM8(MEM64(this + 0x18) + 0x18) == 0) {
                x0 = (MEM64(this + 0x18) + 0x18);
                x22 = this.PriceLabel;
                x24 = &slot(methodof(System.Nullable<int>.get_Value()));
                goto L_1E9E6D0;
            }
            if (MEM8(MEM64(this + 0x18) + 0x18) == 0) {
                x0 = (MEM64(this + 0x18) + 0x18);
                x22 = this.PriceLabel;
                x24 = &slot(methodof(System.Nullable<int>.get_Value()));
                goto L_1E9E6D0;
            }
            if (MEM32(MEM64(this + 0x18) + 0x1C) <= 0) {
                x0 = (MEM64(this + 0x18) + 0x18);
                x22 = this.PriceLabel;
                x24 = &slot(methodof(System.Nullable<int>.get_Value()));
                goto L_1E9E6D0;
            }
            t1 = System.Nullable<int>.get_Value((MEM64(this + 0x18) + 0x18));
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x22 = this.PriceLabel;
                x23 = t1;
                x24 = &slot(methodof(System.Nullable<int>.get_Value()));
                goto L_1E9E6B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x22 = this.PriceLabel;
            x23 = t1;
            x24 = &slot(methodof(System.Nullable<int>.get_Value()));
            L_1E9E6B4:
            t2 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCredits(x23, 0);
            if (x22 != 0) {
                x1 = t2;
                goto L_1E9E6E0;
            }
            x0 = t2;
            x1 = t2;
            goto L_1E9E79C;
            L_1E9E6D0:
            if (x22 == 0) {
                x1 = "-" /* string literal */;
                goto L_1E9E79C;
            }
            x1 = "-" /* string literal */;
            L_1E9E6E0:
            t3 = INDIRECT_CALL(MEM64(MEM64(x22) + 0x558))(x22, x1, MEM64(MEM64(x22) + 0x560), x3, x4, x5, x6, x7);
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_1E9E79C;
            }
            if (MEM8(MEM64(this + 0x18) + 0x18) == 0) {
                x0 = (MEM64(this + 0x18) + 0x18);
                x21 = this.PriceLabel;
                goto L_1E9E764;
            }
            if (parentUI == 0) {
                x0 = (MEM64(this + 0x18) + 0x18);
                goto L_1E9E79C;
            }
            if (MEM64(parentUI + 0x100) == 0) {
                x0 = (MEM64(this + 0x18) + 0x18);
                goto L_1E9E79C;
            }
            t4 = System.Nullable<int>.get_Value((MEM64(this + 0x18) + 0x18));
            if (engine == 0) {
                x0 = t4;
                goto L_1E9E79C;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.GetPriceColor(engine, (MEM32(parentUI + 0x108) != 1 ? --1 : -1), MEM64(MEM64(parentUI + 0x100) + 0xF8), 0);
            if (this.PriceLabel == 0) {
                x0 = t5;
                goto L_1E9E79C;
            }
            goto L_1E9E788;
            L_1E9E764:
            if (x21 == 0) goto L_1E9E79C;
            L_1E9E788:
            goto MEM64(MEM64(x21) + 0x2A8); // indirect jump / switch
            L_1E9E79C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9E7A0 Offset: 0x1E9E7A0
        public void .ctor()
        {
            if ((*(0x3B0A694) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoPriceData>..ctor()));
                goto L_1E9E7D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoPriceData>..ctor()));
            *(0x3B0A694) = 1;
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoPriceData>..ctor()));
            L_1E9E7D4:
            this.ShortLocationName = 1;
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }
    }
}
