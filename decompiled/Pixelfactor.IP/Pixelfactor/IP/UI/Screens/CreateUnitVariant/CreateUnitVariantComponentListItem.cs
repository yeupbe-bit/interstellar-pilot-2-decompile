// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.CreateUnitVariant
// TypeDefIndex: 788
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.CreateUnitVariant
{
    public class CreateUnitVariantComponentListItem : ScrollListItem<ComponentClass>
    {
        // ---- Fields ----
        public Image IconImage; // 0x38
        public Text InstalledLabel; // 0x40
        public Text NameLabel; // 0x48
        public Text PriceLabel; // 0x50

        // ---- Methods ----

        // RVA: 0x1E8E264 Offset: 0x1E8E264
        public CreateUnitVariantComponentsScreen get_ParentScreen()
        {
            if ((*(0x3B0A5D5) & 1) != 0) {
                x19 = this;
                goto L_1E8E29C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentList));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentClass>.get_ParentList()));
            *(0x3B0A5D5) = 1;
            L_1E8E29C:
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_1E8E2EC;
            }
            if (MEM8(MEM64(MEM64(this + 0x20)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentList) + 0x12C)) {
                x0 = MEM64(this + 0x20);
                x1 = typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentList);
                goto L_1E8E2E8;
            }
            if (MEM64((MEM64(MEM64(MEM64(this + 0x20)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentList) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentList)) {
                x0 = MEM64(this + 0x20);
                x1 = typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentList);
                goto L_1E8E2E8;
            }
            return MEM64(MEM64(this + 0x20) + 0xF8);
            L_1E8E2E8:
            il2cpp_helper_0xB0EE7C(x0);
            L_1E8E2EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8E2F0 Offset: 0x1E8E2F0
        public override void Refresh()
        {
            if ((*(0x3B0A5D6) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentClass>.Refresh()));
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1E8E348;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentClass>.Refresh()));
            *(0x3B0A5D6) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentClass>.Refresh()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_1E8E348:
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(this + 0x18);
                goto L_1E8E368;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(this + 0x18);
            L_1E8E368:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E8E454;
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_1E8E50C;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(MEM64(this + 0x18)) + 0x178))(MEM64(this + 0x18), MEM64(MEM64(MEM64(this + 0x18)) + 0x180), x2, x3, x4, x5, x6, x7);
            if (this.NameLabel == 0) {
                x0 = t2;
                goto L_1E8E50C;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this.NameLabel) + 0x5E8))(this.NameLabel, t2, MEM64(MEM64(this.NameLabel) + 0x5F0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentListItem.UpdatePriceLabel(this);
            t4 = Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentListItem.get_ParentScreen(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_1E8E50C;
            }
            if (MEM64(t4 + 0x100) == 0) {
                x0 = t4;
                goto L_1E8E50C;
            }
            if (this.InstalledLabel == 0) {
                x0 = this.InstalledLabel;
                goto L_1E8E50C;
            }
            t5 = UnityEngine.Component.get_gameObject(this.InstalledLabel);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t5;
                x21 = MEM64(MEM64(t4 + 0x100) + 0x38);
                goto L_1E8E3F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t5;
            x21 = MEM64(MEM64(t4 + 0x100) + 0x38);
            L_1E8E3F8:
            t6 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t6 & 1) == 0) goto L_1E8E464;
            if (x21 == 0) {
                x0 = t6;
                goto L_1E8E50C;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x178))(x21, MEM64(MEM64(x21) + 0x180), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t7;
                x22 = MEM64(this + 0x18);
                goto L_1E8E43C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t7;
            x22 = MEM64(this + 0x18);
            L_1E8E43C:
            t8 = UnityEngine.Object.op_Equality(x22, x21);
            if (x20 != 0) {
                x0 = t8;
                goto L_1E8E46C;
            }
            x0 = t8;
            goto L_1E8E50C;
            L_1E8E454:
            return;
            L_1E8E464:
            if (x20 == 0) {
                x0 = 0;
                goto L_1E8E50C;
            }
            x0 = 0;
            L_1E8E46C:
            UnityEngine.GameObject.SetActive(x20, (x0 & 1));
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = this.IconImage;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E8E498;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = this.IconImage;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E8E498:
            if (*(0x3B067FB) != 0) goto L_1E8E4B8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E8E4B8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1E8E4CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1E8E4CC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1E8E50C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210);
                goto L_1E8E50C;
            }
            t9 = Pixelfactor.IP.Engine.EngineResources.GetComponentClassOrBaySpriteOrDefault(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210), MEM64(this + 0x18));
            if (x20 == 0) {
                x0 = t9;
                goto L_1E8E50C;
            }
            UnityEngine.UI.Image.set_sprite(x20, t9); // tail call
            return;
            L_1E8E50C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8E5C4 Offset: 0x1E8E5C4
        private void Update()
        {
            if ((*(0x3B0A5D7) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E8E5F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A5D7) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E8E5F8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(this + 0x18);
                goto L_1E8E60C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(this + 0x18);
            L_1E8E60C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E8E630;
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentListItem.UpdatePriceLabel(this); // tail call
            return;
            L_1E8E630:
            return;
        }

        // RVA: 0x1E8E510 Offset: 0x1E8E510
        private void UpdatePriceLabel()
        {
            if ((*(0x3B0A5D8) & 1) != 0) {
                x19 = this;
                goto L_1E8E53C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            *(0x3B0A5D8) = 1;
            L_1E8E53C:
            t1 = Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentListItem.get_ParentScreen(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E8E5C0;
            }
            t2 = Pixelfactor.IP.UI.EngineScreen.get_Eng(t1);
            t3 = Pixelfactor.IP.Engine.ComponentTradeHelper.GetComponentClassSaleCost(t2, MEM64(this + 0x18), 0, 0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x19 = this.PriceLabel;
                x20 = t3;
                goto L_1E8E58C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x19 = this.PriceLabel;
            x20 = t3;
            L_1E8E58C:
            t4 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCredits(x20, 1);
            if (x19 == 0) {
                x0 = t4;
                goto L_1E8E5C0;
            }
            goto MEM64(MEM64(x19) + 0x5E8); // indirect jump / switch
            L_1E8E5C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8E664 Offset: 0x1E8E664
        public void .ctor()
        {
            if ((*(0x3B0A5D9) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentClass>..ctor()));
                goto L_1E8E698;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentClass>..ctor()));
            *(0x3B0A5D9) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentClass>..ctor()));
            L_1E8E698:
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }
    }
}
