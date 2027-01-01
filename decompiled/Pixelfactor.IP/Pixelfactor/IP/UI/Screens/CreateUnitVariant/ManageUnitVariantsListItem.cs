// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.CreateUnitVariant
// TypeDefIndex: 796
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.CreateUnitVariant
{
    public class ManageUnitVariantsListItem : ScrollListItem<ManageUnitVariantItemWrapper>
    {
        // ---- Fields ----
        public TextMeshProUGUI ClassLabel; // 0x38
        public TextMeshProUGUI CostLabel; // 0x40
        public TextMeshProUGUI NameLabel; // 0x48
        public TextMeshProUGUI DescriptionLabel; // 0x50
        public Image ShipImage; // 0x58

        // ---- Methods ----

        // RVA: 0x1E9320C Offset: 0x1E9320C
        public override void Refresh()
        {
            if ((*(0x3B0A605) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ManageUnitVariantItemWrapper>.Refresh()));
                goto L_1E9324C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<ManageUnitVariantItemWrapper>.Refresh()));
            *(0x3B0A605) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ManageUnitVariantItemWrapper>.Refresh()));
            L_1E9324C:
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this);
            if (MEM64(this + 0x18) == 0) goto L_1E932C8;
            if (MEM64(MEM64(this + 0x18) + 0x10) == 0) goto L_1E932EC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(this + 0x18) + 0x10) + 0x20);
                goto L_1E93284;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(MEM64(this + 0x18) + 0x10) + 0x20);
            L_1E93284:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E932C8;
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsListItem.RefreshIconSprite(this);
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsListItem.RefreshNameLabel(this);
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsListItem.RefreshDescriptionLabel(this);
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsListItem.RefreshCostLabel(this);
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsListItem.RefreshClassLabel(this); // tail call
            return;
            L_1E932C8:
            if (this.NameLabel == 0) {
                x0 = this.NameLabel;
                goto L_1E932EC;
            }
            goto MEM64(MEM64(this.NameLabel) + 0x558); // indirect jump / switch
            L_1E932EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E934D4 Offset: 0x1E934D4
        private void RefreshClassLabel()
        {
            t1 = Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsListItem.GetClassLabelText(this);
            if (this.ClassLabel == 0) {
                x0 = t1;
                goto L_1E93500;
            }
            goto MEM64(MEM64(this.ClassLabel) + 0x558); // indirect jump / switch
            L_1E93500:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E93504 Offset: 0x1E93504
        private string GetClassLabelText()
        {
            if ((*(0x3B0A606) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E93530;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            *(0x3B0A606) = 1;
            L_1E93530:
            if (MEM64(this + 0x18) == 0) goto L_1E935B0;
            if (MEM64(MEM64(this + 0x18) + 0x10) == 0) goto L_1E935B0;
            if (MEM64(MEM64(MEM64(this + 0x18) + 0x10) + 0x20) == 0) goto L_1E935B0;
            if (MEM32(MEM64(MEM64(MEM64(this + 0x18) + 0x10) + 0x20) + 0xE0) == 1) {
                x8 = MEM64(MEM64(MEM64(this + 0x18) + 0x10) + 0x20);
                goto L_1E9356C;
            }
            if (MEM32(MEM64(MEM64(MEM64(this + 0x18) + 0x10) + 0x20) + 0xE0) != 2) goto L_1E9358C;
            return Pixelfactor.IP.UI.Screens.BuildMode.BuildModeListItem.GetStationClassName(MEM64(MEM64(MEM64(MEM64(this + 0x18) + 0x10) + 0x20) + 0xC8)); // tail call
            L_1E9356C:
            if (MEM32(x8 + 0xA0) == 0) goto L_1E9359C;
            x0 = MEM64(MEM64(typeof(string) + 0xB8));
            goto L_1E93590;
            L_1E9358C:
            x0 = 0;
            L_1E93590:
            return x0;
            L_1E9359C:
            return Pixelfactor.IP.UI.Screens.ShipBuyScreen.GetUnitClassification(MEM64(x8 + 0xC8)); // tail call
            L_1E935B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E932F0 Offset: 0x1E932F0
        private void RefreshIconSprite()
        {
            if ((*(0x3B0A607) & 1) != 0) {
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E93328;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A607) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E93328:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = this.ShipImage;
                goto L_1E9333C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = this.ShipImage;
            L_1E9333C:
            if (*(0x3B067FB) != 0) goto L_1E9335C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E9335C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1E93370;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1E93370:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1E933C0;
            if (MEM64(this + 0x18) == 0) goto L_1E933C0;
            if (MEM64(MEM64(this + 0x18) + 0x10) == 0) goto L_1E933C0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210);
                goto L_1E933C0;
            }
            t1 = Pixelfactor.IP.Engine.EngineResources.GetUnitClassIconSpriteOrDefault(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210), MEM64(MEM64(MEM64(this + 0x18) + 0x10) + 0x20));
            if (x19 == 0) {
                x0 = t1;
                goto L_1E933C0;
            }
            UnityEngine.UI.Image.set_sprite(x19, t1); // tail call
            return;
            L_1E933C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E933C4 Offset: 0x1E933C4
        private void RefreshNameLabel()
        {
            if (MEM64(this + 0x18) == 0) {
                x0 = this;
                goto L_1E93408;
            }
            if (MEM64(MEM64(this + 0x18) + 0x10) == 0) goto L_1E93408;
            t1 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant.get_FullName(MEM64(MEM64(this + 0x18) + 0x10));
            if (this.NameLabel == 0) {
                x0 = t1;
                goto L_1E93408;
            }
            goto MEM64(MEM64(this.NameLabel) + 0x558); // indirect jump / switch
            L_1E93408:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9340C Offset: 0x1E9340C
        private void RefreshDescriptionLabel()
        {
            if (MEM64(this + 0x18) == 0) {
                x0 = this;
                goto L_1E93440;
            }
            if (MEM64(MEM64(this + 0x18) + 0x10) == 0) goto L_1E93440;
            if (this.DescriptionLabel == 0) {
                x0 = this.DescriptionLabel;
                goto L_1E93440;
            }
            goto MEM64(MEM64(this.DescriptionLabel) + 0x558); // indirect jump / switch
            L_1E93440:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E93444 Offset: 0x1E93444
        private void RefreshCostLabel()
        {
            if ((*(0x3B0A608) & 1) != 0) {
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
                goto L_1E93478;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            *(0x3B0A608) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            L_1E93478:
            t1 = Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsListItem.GetCost(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = this.CostLabel;
                x20 = t1;
                goto L_1E9349C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = this.CostLabel;
            x20 = t1;
            L_1E9349C:
            t2 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCredits(x20, 1);
            if (x19 == 0) {
                x0 = t2;
                goto L_1E934D0;
            }
            goto MEM64(MEM64(x19) + 0x558); // indirect jump / switch
            L_1E934D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E93670 Offset: 0x1E93670
        private int GetCost()
        {
            if ((*(0x3B0A609) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E936A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A609) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E936A4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1E936B4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1E936B4:
            if (*(0x3B067FB) != 0) goto L_1E936D4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E936D4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1E936E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1E936E8:
            if (MEM64(this + 0x18) == 0) goto L_1E93724;
            t1 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.CalculateMoneyValue(MEM64(MEM64(this + 0x18) + 0x10));
            return Pixelfactor.IP.UI.Screens.ShipBuyScreen.GetItemSaleCostPerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10), t1, 0, 0); // tail call
            L_1E93724:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E93728 Offset: 0x1E93728
        public void .ctor()
        {
            if ((*(0x3B0A60A) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ManageUnitVariantItemWrapper>..ctor()));
                goto L_1E9375C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<ManageUnitVariantItemWrapper>..ctor()));
            *(0x3B0A60A) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ManageUnitVariantItemWrapper>..ctor()));
            L_1E9375C:
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }
    }
}
