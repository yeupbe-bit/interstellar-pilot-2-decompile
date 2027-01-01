// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.UnitClassPicker
// TypeDefIndex: 406
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.UnitClassPicker
{
    public class UnitClassPickerListItem : ScrollListItem<UnitClass>
    {
        // ---- Fields ----
        public TextMeshProUGUI ClassLabel; // 0x38
        public TextMeshProUGUI NameLabel; // 0x40
        public Image ShipImage; // 0x48

        // ---- Methods ----

        // RVA: 0x218D188 Offset: 0x218D188
        public override void Refresh()
        {
            if ((*(0x3B0C1D1) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<UnitClass>.Refresh()));
                goto L_218D1D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<UnitClass>.Refresh()));
            *(0x3B0C1D1) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<UnitClass>.Refresh()));
            L_218D1D4:
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(this + 0x18);
                goto L_218D1F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(this + 0x18);
            L_218D1F4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_218D22C;
            Pixelfactor.IP.UI.Screens.UnitClassPicker.UnitClassPickerListItem.RefreshIconSprite(this);
            Pixelfactor.IP.UI.Screens.UnitClassPicker.UnitClassPickerListItem.RefreshNameLabel(this);
            Pixelfactor.IP.UI.Screens.UnitClassPicker.UnitClassPickerListItem.RefreshClassLabel(this); // tail call
            return;
            L_218D22C:
            if (this.NameLabel == 0) {
                x0 = this.NameLabel;
                goto L_218D254;
            }
            goto MEM64(MEM64(this.NameLabel) + 0x558); // indirect jump / switch
            L_218D254:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218D360 Offset: 0x218D360
        private void RefreshClassLabel()
        {
            t1 = Pixelfactor.IP.UI.Screens.UnitClassPicker.UnitClassPickerListItem.GetClassLabelText(this);
            if (this.ClassLabel == 0) {
                x0 = t1;
                goto L_218D38C;
            }
            goto MEM64(MEM64(this.ClassLabel) + 0x558); // indirect jump / switch
            L_218D38C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218D390 Offset: 0x218D390
        private string GetClassLabelText()
        {
            if ((*(0x3B0C1D2) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_218D3BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            *(0x3B0C1D2) = 1;
            L_218D3BC:
            if (MEM64(this + 0x18) == 0) goto L_218D430;
            if (MEM32(MEM64(this + 0x18) + 0xE0) == 1) {
                x8 = MEM64(this + 0x18);
                goto L_218D3EC;
            }
            if (MEM32(MEM64(this + 0x18) + 0xE0) != 2) goto L_218D40C;
            return Pixelfactor.IP.UI.Screens.BuildMode.BuildModeListItem.GetStationClassName(MEM64(MEM64(this + 0x18) + 0xC8)); // tail call
            L_218D3EC:
            if (MEM32(x8 + 0xA0) == 0) goto L_218D41C;
            x0 = MEM64(MEM64(typeof(string) + 0xB8));
            goto L_218D410;
            L_218D40C:
            x0 = 0;
            L_218D410:
            return x0;
            L_218D41C:
            return Pixelfactor.IP.UI.Screens.ShipBuyScreen.GetUnitClassification(MEM64(x8 + 0xC8)); // tail call
            L_218D430:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218D258 Offset: 0x218D258
        private void RefreshIconSprite()
        {
            if ((*(0x3B0C1D3) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_218D290;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C1D3) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_218D290:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.ShipImage;
                goto L_218D2A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.ShipImage;
            L_218D2A4:
            if (*(0x3B067FB) != 0) goto L_218D2C4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_218D2C4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_218D2D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_218D2D8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_218D318;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210);
                goto L_218D318;
            }
            t1 = Pixelfactor.IP.Engine.EngineResources.GetUnitClassRenderSpriteOrDefault(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210), MEM64(this + 0x18));
            if (x20 == 0) {
                x0 = t1;
                goto L_218D318;
            }
            UnityEngine.UI.Image.set_sprite(x20, t1); // tail call
            return;
            L_218D318:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218D31C Offset: 0x218D31C
        private void RefreshNameLabel()
        {
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_218D35C;
            }
            t1 = Pixelfactor.IP.Engine.UnitClass.GetClassAndSeriesName(MEM64(this + 0x18), 0);
            if (this.NameLabel == 0) {
                x0 = t1;
                goto L_218D35C;
            }
            goto MEM64(MEM64(this.NameLabel) + 0x558); // indirect jump / switch
            L_218D35C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218D434 Offset: 0x218D434
        public void .ctor()
        {
            if ((*(0x3B0C1D4) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<UnitClass>..ctor()));
                goto L_218D468;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<UnitClass>..ctor()));
            *(0x3B0C1D4) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<UnitClass>..ctor()));
            L_218D468:
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }
    }
}
