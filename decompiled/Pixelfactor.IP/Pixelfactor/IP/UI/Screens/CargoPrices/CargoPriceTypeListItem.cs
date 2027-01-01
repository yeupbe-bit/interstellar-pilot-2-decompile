// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.CargoPrices
// TypeDefIndex: 827
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.CargoPrices
{
    public class CargoPriceTypeListItem : ScrollListItem<CargoPriceTypeData>
    {
        // ---- Fields ----
        public Image Icon; // 0x38
        public TextMeshProUGUI NameLabel; // 0x40
        public Color TextColorWithPrice; // 0x48
        public Color TextColorWithoutPrices; // 0x58

        // ---- Methods ----

        // RVA: 0x1E9FA18 Offset: 0x1E9FA18
        public override void Refresh()
        {
            if ((*(0x3B0A6A6) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoPriceTypeData>.Refresh()));
                goto L_1E9FA4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoPriceTypeData>.Refresh()));
            *(0x3B0A6A6) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoPriceTypeData>.Refresh()));
            L_1E9FA4C:
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this);
            Pixelfactor.IP.UI.Screens.CargoPrices.CargoPriceTypeListItem.RefreshNameLabelText(this);
            Pixelfactor.IP.UI.Screens.CargoPrices.CargoPriceTypeListItem.RereshNameLabelColor(this);
            Pixelfactor.IP.UI.Screens.CargoPrices.CargoPriceTypeListItem.RefreshIconSprite(this); // tail call
            return;
        }

        // RVA: 0x1E9FAB0 Offset: 0x1E9FAB0
        private void RereshNameLabelColor()
        {
            if (MEM64(this + 0x18) == 0) {
                x0 = this;
                goto L_1E9FB18;
            }
            if (MEM8(MEM64(this + 0x18) + 0x18) == 0) {
                x0 = this.NameLabel;
                x8 = this;
                x9 = MEM8(MEM64(this + 0x18) + 0x18);
                goto L_1E9FB04;
            }
            if (this.NameLabel == 0) {
                x0 = this.NameLabel;
                goto L_1E9FB18;
            }
            x0 = this.NameLabel;
            x10 = (this + 0x4c);
            x11 = (this + 0x50);
            x8 = (this + 0x54);
            x9 = (this + 0x48);
            L_1E9FAE0:
            goto MEM64(MEM64(x0) + 0x2A8); // indirect jump / switch
            L_1E9FB04:
            if (x0 != 0) {
                x10 = (x8 + 0x5c);
                x11 = (x8 + 0x60);
                x8 = (x8 + 0x64);
                x9 = (x8 + 0x58);
                goto L_1E9FAE0;
            }
            L_1E9FB18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9FA78 Offset: 0x1E9FA78
        private void RefreshNameLabelText()
        {
            if (MEM64(this + 0x18) == 0) {
                x0 = this;
                goto L_1E9FAAC;
            }
            if (MEM64(MEM64(this + 0x18) + 0x10) == 0) goto L_1E9FAAC;
            if (this.NameLabel == 0) {
                x0 = this.NameLabel;
                goto L_1E9FAAC;
            }
            goto MEM64(MEM64(this.NameLabel) + 0x558); // indirect jump / switch
            L_1E9FAAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9FB1C Offset: 0x1E9FB1C
        private void RefreshIconSprite()
        {
            if ((*(0x3B0A6A7) & 1) != 0) {
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E9FB54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A6A7) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E9FB54:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = this.Icon;
                goto L_1E9FB68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = this.Icon;
            L_1E9FB68:
            if (*(0x3B067FB) != 0) goto L_1E9FB88;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E9FB88:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1E9FB9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1E9FB9C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1E9FBE4;
            if (MEM64(this + 0x18) == 0) goto L_1E9FBE4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210);
                goto L_1E9FBE4;
            }
            t1 = Pixelfactor.IP.Engine.EngineResources.GetCargoSpriteOrDefault(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210), MEM64(MEM64(this + 0x18) + 0x10));
            if (x19 == 0) {
                x0 = t1;
                goto L_1E9FBE4;
            }
            UnityEngine.UI.Image.set_sprite(x19, t1); // tail call
            return;
            L_1E9FBE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9FBE8 Offset: 0x1E9FBE8
        public void .ctor()
        {
            if ((*(0x3B0A6A8) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoPriceTypeData>..ctor()));
                goto L_1E9FC1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoPriceTypeData>..ctor()));
            *(0x3B0A6A8) = 1;
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoPriceTypeData>..ctor()));
            L_1E9FC1C:
            this.TextColorWithPrice = ?;
            this.TextColorWithoutPrices = *(0x2B42000);
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }
    }
}
