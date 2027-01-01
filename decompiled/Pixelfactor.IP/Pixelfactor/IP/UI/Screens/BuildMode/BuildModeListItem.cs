// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.BuildMode
// TypeDefIndex: 859
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.BuildMode
{
    public class BuildModeListItem : ScrollListItem<BuildModeItemWrapper>
    {
        // ---- Fields ----
        public TextMeshProUGUI ClassLabel; // 0x38
        public TextMeshProUGUI CostLabel; // 0x40
        public TextMeshProUGUI NameLabel; // 0x48
        public TextMeshProUGUI DescriptionLabel; // 0x50
        public Image StationImage; // 0x58
        public RequiredProductItem RequiredProductItem; // 0x60

        // ---- Methods ----

        // RVA: 0x1EA6684 Offset: 0x1EA6684
        public override void Refresh()
        {
            if ((*(0x3B0A6FF) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<BuildModeItemWrapper>.Refresh()));
                goto L_1EA66B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<BuildModeItemWrapper>.Refresh()));
            *(0x3B0A6FF) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<BuildModeItemWrapper>.Refresh()));
            L_1EA66B8:
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this);
            if (MEM64(this + 0x18) == 0) goto L_1EA670C;
            Pixelfactor.IP.UI.Screens.BuildMode.BuildModeListItem.RefreshIconSprite(this);
            Pixelfactor.IP.UI.Screens.BuildMode.BuildModeListItem.RefreshNameLabel(this);
            Pixelfactor.IP.UI.Screens.BuildMode.BuildModeListItem.RefreshDescriptionLabel(this);
            Pixelfactor.IP.UI.Screens.BuildMode.BuildModeListItem.RefreshCostLabel(this);
            Pixelfactor.IP.UI.Screens.BuildMode.BuildModeListItem.RefreshAffordableLabelColor(this);
            Pixelfactor.IP.UI.Screens.BuildMode.BuildModeListItem.RefreshClassLabel(this);
            Pixelfactor.IP.UI.Screens.BuildMode.BuildModeListItem.RefreshProductInfo(this); // tail call
            return;
            L_1EA670C:
            if (this.NameLabel == 0) {
                x0 = this.NameLabel;
                goto L_1EA6730;
            }
            goto MEM64(MEM64(this.NameLabel) + 0x558); // indirect jump / switch
            L_1EA6730:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA6A90 Offset: 0x1EA6A90
        private void RefreshClassLabel()
        {
            if (MEM64(this + 0x18) == 0) {
                x0 = this;
                goto L_1EA6AD0;
            }
            if (MEM64(MEM64(this + 0x18) + 0x18) == 0) goto L_1EA6AD0;
            t1 = Pixelfactor.IP.UI.Screens.BuildMode.BuildModeListItem.GetStationClassName(MEM64(MEM64(MEM64(this + 0x18) + 0x18) + 0xC8));
            if (this.ClassLabel == 0) {
                x0 = t1;
                goto L_1EA6AD0;
            }
            goto MEM64(MEM64(this.ClassLabel) + 0x558); // indirect jump / switch
            L_1EA6AD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E935B4 Offset: 0x1E935B4
        public static string GetStationClassName(Unit unitPrefab)
        {
            if ((*(0x3B0A700) & 1) != 0) {
                x0 = unitPrefab;
                x19 = unitPrefab;
                goto L_1E935F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Factory" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Satellite" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Defence" /* string literal */);
            *(0x3B0A700) = 1;
            L_1E935F8:
            if (unitPrefab == 0) goto L_1E9366C;
            if (MEM64(unitPrefab + 0xE0) == 0) goto L_1E9366C;
            if (MEM32(MEM64(unitPrefab + 0xE0) + 0x38) <= 0x40) {
                x8 = MEM32(MEM64(unitPrefab + 0xE0) + 0x38);
                goto L_1E93628;
            }
            if (MEM32(MEM64(unitPrefab + 0xE0) + 0x38) == 0x100) goto L_1E93654;
            if (MEM32(MEM64(unitPrefab + 0xE0) + 0x38) == 1) goto L_1E93630;
            x0 = 0;
            goto L_1E93660;
            L_1E93628:
            if (x8 != 4) goto L_1E9363C;
            L_1E93630:
            x8 = &slot("Factory" /* string literal */);
            goto L_1E9365C;
            L_1E9363C:
            x0 = (x8 == 0x40 ? "Defence" /* string literal */ : 0);
            goto L_1E93660;
            L_1E93654:
            x8 = &slot("Satellite" /* string literal */);
            L_1E9365C:
            x0 = MEM64(x8);
            L_1E93660:
            return x0;
            L_1E9366C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA6734 Offset: 0x1EA6734
        private void RefreshIconSprite()
        {
            if ((*(0x3B0A701) & 1) != 0) {
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EA676C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A701) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EA676C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = this.StationImage;
                goto L_1EA6780;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = this.StationImage;
            L_1EA6780:
            if (*(0x3B067FB) != 0) goto L_1EA67A0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EA67A0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EA67B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EA67B4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EA67FC;
            if (MEM64(this + 0x18) == 0) goto L_1EA67FC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210);
                goto L_1EA67FC;
            }
            t1 = Pixelfactor.IP.Engine.EngineResources.GetUnitClassRenderSpriteOrDefault(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210), MEM64(MEM64(this + 0x18) + 0x18));
            if (x19 == 0) {
                x0 = t1;
                goto L_1EA67FC;
            }
            UnityEngine.UI.Image.set_sprite(x19, t1); // tail call
            return;
            L_1EA67FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA6800 Offset: 0x1EA6800
        private void RefreshNameLabel()
        {
            if (MEM64(this + 0x18) == 0) {
                x0 = this;
                goto L_1EA6838;
            }
            t1 = Pixelfactor.IP.UI.Screens.BuildMode.BuildModeItemWrapper.GetClassAndSeriesName(MEM64(MEM64(this + 0x18) + 0x18), MEM64(MEM64(this + 0x18) + 0x10));
            if (this.NameLabel == 0) {
                x0 = t1;
                goto L_1EA6838;
            }
            goto MEM64(MEM64(this.NameLabel) + 0x558); // indirect jump / switch
            L_1EA6838:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA683C Offset: 0x1EA683C
        private void RefreshDescriptionLabel()
        {
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_1EA6874;
            }
            t1 = Pixelfactor.IP.UI.Screens.BuildMode.BuildModeItemWrapper.GetShortDescriptionElseLong(MEM64(this + 0x18));
            if (this.DescriptionLabel == 0) {
                x0 = t1;
                goto L_1EA6874;
            }
            goto MEM64(MEM64(this.DescriptionLabel) + 0x558); // indirect jump / switch
            L_1EA6874:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA6878 Offset: 0x1EA6878
        private void RefreshCostLabel()
        {
            if ((*(0x3B0A702) & 1) != 0) {
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
                goto L_1EA68AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            *(0x3B0A702) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            L_1EA68AC:
            t1 = Pixelfactor.IP.UI.Screens.BuildMode.BuildModeListItem.GetCost(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = this.CostLabel;
                x20 = t1;
                goto L_1EA68D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = this.CostLabel;
            x20 = t1;
            L_1EA68D0:
            t2 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCredits(x20, 1);
            if (x19 == 0) {
                x0 = t2;
                goto L_1EA6904;
            }
            goto MEM64(MEM64(x19) + 0x558); // indirect jump / switch
            L_1EA6904:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA6C38 Offset: 0x1EA6C38
        private int GetCost()
        {
            if ((*(0x3B0A703) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EA6C6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A703) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EA6C6C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = MEM64(this + 0x18);
                goto L_1EA6C80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = MEM64(this + 0x18);
            L_1EA6C80:
            if (*(0x3B067FB) != 0) goto L_1EA6CA0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EA6CA0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EA6CB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EA6CB4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EA6CE4;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x19 == 0) {
                x0 = t1;
                goto L_1EA6CE4;
            }
            return Pixelfactor.IP.UI.Screens.BuildMode.BuildModeItemWrapper.GetCost(0, t1, MEM64(x19 + 0x18), MEM64(x19 + 0x10)); // tail call
            L_1EA6CE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA6908 Offset: 0x1EA6908
        private void RefreshAffordableLabelColor()
        {
            if ((*(0x3B0A704) & 1) != 0) {
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EA694C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0A704) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EA694C:
            t1 = Pixelfactor.IP.UI.Screens.BuildMode.BuildModeListItem.GetCost(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t1;
                goto L_1EA696C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t1;
            L_1EA696C:
            if (*(0x3B067FB) != 0) goto L_1EA698C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EA698C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EA69A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EA69A0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EA6A8C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
                goto L_1EA6A8C;
            }
            t2 = Pixelfactor.IP.Engine.GamePlayer.get_Credits(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0));
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = this.CostLabel;
                x21 = t2;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x9 = MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0);
                goto L_1EA69E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = this.CostLabel;
            x21 = t2;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1EA69E0:
            if (*(0x3B07B16) != 0) goto L_1EA6A00;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1EA6A00:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1EA6A14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1EA6A14:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EA6A8C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1EA6A8C;
            if (x21 >= x19) {
                x11 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268);
                x8 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1EA6A48;
            }
            if (x20 != 0) {
                x10 = (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x540);
                x11 = (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x544);
                x8 = (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x538);
                x9 = (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x53c);
                goto L_1EA6A5C;
            }
            goto L_1EA6A8C;
            L_1EA6A48:
            if (x20 == 0) goto L_1EA6A8C;
            x10 = (x11 + 0x324);
            x11 = (x11 + 0x328);
            x8 = (x11 + 0x31c);
            x9 = (x11 + 0x320);
            L_1EA6A5C:
            goto MEM64(MEM64(x20) + 0x2A8); // indirect jump / switch
            L_1EA6A8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA6CE8 Offset: 0x1EA6CE8
        private void Update()
        {
            if (MEM64(this + 0x18) == 0) goto L_1EA6D08;
            Pixelfactor.IP.UI.Screens.BuildMode.BuildModeListItem.RefreshCostLabel(this);
            Pixelfactor.IP.UI.Screens.BuildMode.BuildModeListItem.RefreshAffordableLabelColor(this); // tail call
            return;
            L_1EA6D08:
            return;
        }

        // RVA: 0x1EA6AD4 Offset: 0x1EA6AD4
        private void RefreshProductInfo()
        {
            if ((*(0x3B0A705) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1EA6B18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<IPProduct>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<IPProduct>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<IPProduct>));
            *(0x3B0A705) = 1;
            L_1EA6B18:
            if (MEM64(this + 0x18) == 0) goto L_1EA6C34;
            t1 = Pixelfactor.IP.UI.Screens.BuildMode.BuildModeHelper.ItemRequiresIAP(MEM64(MEM64(this + 0x18) + 0x18));
            if (this.RequiredProductItem == 0) {
                x0 = t1;
                goto L_1EA6C34;
            }
            t2 = UnityEngine.Component.get_gameObject(this.RequiredProductItem);
            if (t2 == 0) {
                x0 = t2;
                goto L_1EA6C34;
            }
            UnityEngine.GameObject.SetActive(t2, (t1 & 1));
            if ((t1 & 1) == 0) goto L_1EA6BFC;
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<IPProduct>));
            if (x0 == 0) goto L_1EA6C34;
            System.Collections.Generic.List<object>.ctor(x0);
            if (this.RequiredProductItem == 0) goto L_1EA6C34;
            MEM64(this.RequiredProductItem + 0x28) = x0;
            IL2CPP_WRITE_BARRIER((this.RequiredProductItem + 0x28), x0);
            if (this.RequiredProductItem == 0) goto L_1EA6C34;
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_1EA6C34;
            }
            t3 = Pixelfactor.IP.UI.Screens.BuildMode.BuildModeItemWrapper.get_RequiredProduct(MEM64(this + 0x18));
            if (MEM64(this.RequiredProductItem + 0x28) == 0) {
                x0 = t3;
                goto L_1EA6C34;
            }
            MEM32(MEM64(this.RequiredProductItem + 0x28) + 0x1C) = (MEM32(MEM64(this.RequiredProductItem + 0x28) + 0x1C) + 1);
            if (MEM64(MEM64(this.RequiredProductItem + 0x28) + 0x10) == 0) {
                x0 = t3;
                goto L_1EA6C34;
            }
            if (MEM64(MEM64(this.RequiredProductItem + 0x28) + 0x18) >= MEM32(MEM64(MEM64(this.RequiredProductItem + 0x28) + 0x10) + 0x18)) {
                x1 = t3;
                x20 = MEM64(this.RequiredProductItem + 0x28);
                x9 = methodof(System.Collections.Generic.List<IPProduct>.Add());
                goto L_1EA6C08;
            }
            MEM32(MEM64(this.RequiredProductItem + 0x28) + 0x18) = (MEM64(MEM64(this.RequiredProductItem + 0x28) + 0x18) + 1);
            MEM64((MEM64(MEM64(this.RequiredProductItem + 0x28) + 0x10) + MEM64(MEM64(this.RequiredProductItem + 0x28) + 0x18)) + 0x20) = t3;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(this.RequiredProductItem + 0x28) + 0x10) + MEM64(MEM64(this.RequiredProductItem + 0x28) + 0x18)) + 0x20), t3);
            goto L_1EA6C1C;
            L_1EA6BFC:
            return;
            L_1EA6C08:
            System.Collections.Generic.List<object>.AddWithResize(x20, x1);
            L_1EA6C1C:
            if (this.RequiredProductItem == 0) {
                x0 = this.RequiredProductItem;
                goto L_1EA6C34;
            }
            Pixelfactor.IP.UI.IAP.RequiredProductItem.Refresh(this.RequiredProductItem); // tail call
            return;
            L_1EA6C34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA6D10 Offset: 0x1EA6D10
        protected override void OnButtonClick()
        {
            if ((*(0x3B0A706) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<BuildModeItemWrapper>.OnButtonClick()));
                goto L_1EA6D44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<BuildModeItemWrapper>.OnButtonClick()));
            *(0x3B0A706) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<BuildModeItemWrapper>.OnButtonClick()));
            L_1EA6D44:
            Pixelfactor.IP.UI.ScrollListItem<object>.OnButtonClick(this); // tail call
            return;
        }

        // RVA: 0x1EA6D58 Offset: 0x1EA6D58
        public void .ctor()
        {
            if ((*(0x3B0A707) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<BuildModeItemWrapper>..ctor()));
                goto L_1EA6D8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<BuildModeItemWrapper>..ctor()));
            *(0x3B0A707) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<BuildModeItemWrapper>..ctor()));
            L_1EA6D8C:
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }
    }
}
