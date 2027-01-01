// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.ComponentTrade
// TypeDefIndex: 806
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.ComponentTrade
{
    public class ComponentTradeListItemUI : ScrollListItem<ComponentClass>
    {
        // ---- Fields ----
        public Image IconImage; // 0x38
        public Graphic CompatibilityColorTarget; // 0x40
        private Color defaultColor; // 0x48
        public Text InstalledLabel; // 0x58
        public Text NameLabel; // 0x60
        public Text PriceLabel; // 0x68
        private bool setDefaultColor; // 0x70

        // ---- Methods ----

        // RVA: 0x1E96C2C Offset: 0x1E96C2C
        public ComponentTradeScreen get_ParentUI()
        {
            if ((*(0x3B0A631) & 1) != 0) {
                x19 = this;
                goto L_1E96C64;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeItemList));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentClass>.get_ParentList()));
            *(0x3B0A631) = 1;
            L_1E96C64:
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_1E96CB4;
            }
            if (MEM8(MEM64(MEM64(this + 0x20)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeItemList) + 0x12C)) {
                x0 = MEM64(this + 0x20);
                x1 = typeof(Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeItemList);
                goto L_1E96CB0;
            }
            if (MEM64((MEM64(MEM64(MEM64(this + 0x20)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeItemList) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeItemList)) {
                x0 = MEM64(this + 0x20);
                x1 = typeof(Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeItemList);
                goto L_1E96CB0;
            }
            return MEM64(MEM64(this + 0x20) + 0xF8);
            L_1E96CB0:
            il2cpp_helper_0xB0EE7C(x0);
            L_1E96CB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E96CB8 Offset: 0x1E96CB8
        public Color get_IncompatibleColor()
        {
            if ((*(0x3B0A632) & 1) != 0) {
                x19 = this;
                goto L_1E96CF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeItemList));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentClass>.get_ParentList()));
            *(0x3B0A632) = 1;
            L_1E96CF0:
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_1E96D4C;
            }
            if (MEM8(MEM64(MEM64(this + 0x20)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeItemList) + 0x12C)) {
                x0 = MEM64(this + 0x20);
                x1 = typeof(Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeItemList);
                goto L_1E96D48;
            }
            if (MEM64((MEM64(MEM64(MEM64(this + 0x20)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeItemList) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeItemList)) {
                x0 = MEM64(this + 0x20);
                x1 = typeof(Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeItemList);
                goto L_1E96D48;
            }
            return MEM64(this + 0x20);
            L_1E96D48:
            il2cpp_helper_0xB0EE7C(x0);
            L_1E96D4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E96D50 Offset: 0x1E96D50
        public override void Refresh()
        {
            if ((*(0x3B0A633) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentClass>.Refresh()));
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1E96DA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentClass>.Refresh()));
            *(0x3B0A633) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentClass>.Refresh()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_1E96DA8:
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(this + 0x18);
                goto L_1E96DC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(this + 0x18);
            L_1E96DC8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E96E68;
            Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeListItemUI.UpdateDefaultColor(this);
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_1E96FDC;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(MEM64(this + 0x18)) + 0x178))(MEM64(this + 0x18), MEM64(MEM64(MEM64(this + 0x18)) + 0x180), x2, x3, x4, x5, x6, x7);
            if (this.NameLabel == 0) {
                x0 = t2;
                goto L_1E96FDC;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this.NameLabel) + 0x5E8))(this.NameLabel, t2, MEM64(MEM64(this.NameLabel) + 0x5F0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeListItemUI.UpdatePriceLabel(this);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.CompatibilityColorTarget;
                goto L_1E96E34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.CompatibilityColorTarget;
            L_1E96E34:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1E96E98;
            t5 = Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeListItemUI.IsComponentCompatible(this);
            if ((t5 & 1) == 0) {
                x20 = this.CompatibilityColorTarget;
                goto L_1E96E78;
            }
            if (this.CompatibilityColorTarget != 0) {
                x20 = this.CompatibilityColorTarget;
                goto L_1E96E84;
            }
            x0 = t5;
            goto L_1E96FDC;
            L_1E96E68:
            return;
            L_1E96E78:
            t6 = Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeListItemUI.get_IncompatibleColor(this);
            if (x20 == 0) {
                x0 = t6;
                goto L_1E96FDC;
            }
            L_1E96E84:
            t7 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x2A8))(x20, MEM64(MEM64(x20) + 0x2B0), x2, x3, x4, x5, x6, x7);
            L_1E96E98:
            t8 = Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeListItemUI.get_ParentUI(this);
            if (t8 == 0) {
                x0 = t8;
                goto L_1E96FDC;
            }
            if (MEM64(t8 + 0x110) == 0) {
                x0 = t8;
                goto L_1E96FDC;
            }
            if (this.InstalledLabel == 0) {
                x0 = this.InstalledLabel;
                goto L_1E96FDC;
            }
            t9 = UnityEngine.Component.get_gameObject(this.InstalledLabel);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t9;
                x21 = MEM64(MEM64(t8 + 0x110) + 0x38);
                goto L_1E96ED8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t9;
            x21 = MEM64(MEM64(t8 + 0x110) + 0x38);
            L_1E96ED8:
            t10 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t10 & 1) == 0) goto L_1E96F34;
            if (x21 == 0) {
                x0 = t10;
                goto L_1E96FDC;
            }
            t11 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x178))(x21, MEM64(MEM64(x21) + 0x180), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t11;
                x22 = MEM64(this + 0x18);
                goto L_1E96F1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t11;
            x22 = MEM64(this + 0x18);
            L_1E96F1C:
            t12 = UnityEngine.Object.op_Equality(x22, x21);
            if (x20 != 0) {
                x0 = t12;
                goto L_1E96F3C;
            }
            x0 = t12;
            goto L_1E96FDC;
            L_1E96F34:
            if (x20 == 0) {
                x0 = 0;
                goto L_1E96FDC;
            }
            x0 = 0;
            L_1E96F3C:
            UnityEngine.GameObject.SetActive(x20, (x0 & 1));
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = this.IconImage;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E96F68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = this.IconImage;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E96F68:
            if (*(0x3B067FB) != 0) goto L_1E96F88;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E96F88:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1E96F9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1E96F9C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1E96FDC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210);
                goto L_1E96FDC;
            }
            t13 = Pixelfactor.IP.Engine.EngineResources.GetComponentClassOrBaySpriteOrDefault(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210), MEM64(this + 0x18));
            if (x20 == 0) {
                x0 = t13;
                goto L_1E96FDC;
            }
            UnityEngine.UI.Image.set_sprite(x20, t13); // tail call
            return;
            L_1E96FDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E97284 Offset: 0x1E97284
        public override void Tick()
        {
            if ((*(0x3B0A634) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentClass>.Tick()));
                goto L_1E972DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentClass>.Tick()));
            *(0x3B0A634) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentClass>.Tick()));
            L_1E972DC:
            Pixelfactor.IP.UI.ScrollListItem<object>.Tick(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1E972FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1E972FC:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1E9734C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this + 0x18);
                goto L_1E97324;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this + 0x18);
            L_1E97324:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E9734C;
            Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeListItemUI.UpdatePriceLabel(this); // tail call
            return;
            L_1E9734C:
            return;
        }

        // RVA: 0x1E97024 Offset: 0x1E97024
        private void UpdatePriceLabel()
        {
            if ((*(0x3B0A635) & 1) != 0) {
                x19 = this;
                goto L_1E97054;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            *(0x3B0A635) = 1;
            L_1E97054:
            t1 = Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeListItemUI.get_ParentUI(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E97208;
            }
            t2 = Pixelfactor.IP.UI.EngineScreen.get_Eng(t1);
            t3 = Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeListItemUI.get_ParentUI(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E97208;
            }
            t4 = Pixelfactor.IP.UI.EngineScreen.get_DockUI(t3);
            if (t4 == 0) {
                x0 = t4;
                goto L_1E97208;
            }
            t5 = Pixelfactor.IP.UI.DockUI.get_PlayerDockUnit(t4);
            if (t5 == 0) {
                x0 = t5;
                goto L_1E97208;
            }
            t6 = Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeListItemUI.get_ParentUI(this);
            if (t6 == 0) {
                x0 = t6;
                goto L_1E97208;
            }
            t7 = Pixelfactor.IP.UI.EngineScreen.get_Eng(t6);
            if (t7 == 0) {
                x0 = t7;
                goto L_1E97208;
            }
            t8 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(t7);
            t9 = Pixelfactor.IP.Engine.ComponentTradeHelper.GetComponentClassSaleCost(t2, MEM64(this + 0x18), MEM64(t5 + 0xA8), t8);
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x20 = this.PriceLabel;
                x21 = t9;
                goto L_1E970F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x20 = this.PriceLabel;
            x21 = t9;
            L_1E970F4:
            t10 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCredits(x21, 1);
            if (x20 == 0) {
                x0 = t10;
                goto L_1E97208;
            }
            t11 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x5E8))(x20, t10, MEM64(MEM64(x20) + 0x5F0), x3, x4, x5, x6, x7);
            t12 = Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeListItemUI.get_ParentUI(this);
            if (t12 == 0) {
                x0 = t12;
                goto L_1E97208;
            }
            t13 = Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeListItemUI.get_ParentUI(this);
            if (MEM8(t12 + 0xC1) == 0) {
                x0 = t13;
                x20 = this.PriceLabel;
                goto L_1E97174;
            }
            if (t13 == 0) {
                x0 = t13;
                goto L_1E97208;
            }
            t14 = Pixelfactor.IP.UI.EngineScreen.get_Eng(t13);
            if (t14 == 0) {
                x0 = t14;
                goto L_1E97208;
            }
            if (this.PriceLabel == 0) {
                x0 = t14;
                goto L_1E97208;
            }
            x20 = this.PriceLabel;
            goto L_1E971F4;
            L_1E97174:
            if (x0 == 0) goto L_1E97208;
            t15 = Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.IsComponentAffordable(x0, MEM64(this + 0x18));
            t16 = Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeListItemUI.get_ParentUI(this);
            if (t16 == 0) {
                x0 = t16;
                goto L_1E97208;
            }
            t17 = Pixelfactor.IP.UI.EngineScreen.get_Eng(t16);
            if (t17 == 0) {
                x0 = t17;
                goto L_1E97208;
            }
            t18 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(t17);
            if (t18 == 0) {
                x0 = t18;
                goto L_1E97208;
            }
            if ((t15 & 1) == 0) {
                x0 = t18;
                goto L_1E971C4;
            }
            if (x20 != 0) {
                x10 = (t18 + 0x324);
                x11 = (t18 + 0x328);
                x8 = (t18 + 0x31c);
                x9 = (t18 + 0x320);
                goto L_1E971D8;
            }
            x0 = t18;
            goto L_1E97208;
            L_1E971C4:
            if (x20 == 0) goto L_1E97208;
            x10 = (x0 + 0x540);
            x11 = (x0 + 0x544);
            x8 = (x0 + 0x538);
            x9 = (x0 + 0x53c);
            L_1E971D8:
            L_1E971F4:
            goto MEM64(MEM64(x20) + 0x2A8); // indirect jump / switch
            L_1E97208:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9720C Offset: 0x1E9720C
        public bool IsComponentCompatible()
        {
            local_8 = 0;
            t1 = Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeListItemUI.get_ParentUI(this);
            t2 = Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeListItemUI.get_ParentUI(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E97280;
            }
            t3 = Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeListItemUI.get_ParentUI(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E97280;
            }
            if (t1 == 0) {
                x0 = t3;
                goto L_1E97280;
            }
            t4 = Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.IsComponentCompatible(t1, MEM64(t2 + 0x110), MEM64(this + 0x18), (MEM8(t3 + 0xC2) == 0 ? 1 : 0), (sp + 8));
            return (t4 & 1);
            L_1E97280:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E973C0 Offset: 0x1E973C0
        protected override void awake()
        {
            if ((*(0x3B0A636) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentClass>.awake()));
                goto L_1E973F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentClass>.awake()));
            *(0x3B0A636) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentClass>.awake()));
            L_1E973F4:
            Pixelfactor.IP.UI.ScrollListItem<object>.awake(this);
            Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeListItemUI.UpdateDefaultColor(this); // tail call
            return;
        }

        // RVA: 0x1E96FE0 Offset: 0x1E96FE0
        private void UpdateDefaultColor()
        {
            if (this.setDefaultColor != 0) goto L_1E97018;
            this.setDefaultColor = 1;
            if (this.CompatibilityColorTarget == 0) {
                x0 = this.CompatibilityColorTarget;
                goto L_1E97020;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.CompatibilityColorTarget) + 0x298))(this.CompatibilityColorTarget, MEM64(MEM64(this.CompatibilityColorTarget) + 0x2A0), x2, x3, x4, x5, x6, x7);
            this.defaultColor = f0;
            MEM64(this + 0x50) = f1;
            MEM64(this + 0x50) = f2;
            this.InstalledLabel = f3;
            L_1E97018:
            return;
            L_1E97020:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E97410 Offset: 0x1E97410
        public void .ctor()
        {
            if ((*(0x3B0A637) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentClass>..ctor()));
                goto L_1E97444;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentClass>..ctor()));
            *(0x3B0A637) = 1;
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentClass>..ctor()));
            L_1E97444:
            this.defaultColor = ?;
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }
    }
}
