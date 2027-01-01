// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.UnitCargo
// TypeDefIndex: 411
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.UnitCargo
{
    public class ShipCargoPanelItemUI : ScrollListItem<CargoBayItem>
    {
        // ---- Fields ----
        public Image Icon; // 0x38
        public Text NameLabel; // 0x40
        public Text QuantityLabel; // 0x48
        public Text TotalVolumeLabel; // 0x50

        // ---- Methods ----

        // RVA: 0x218F030 Offset: 0x218F030
        public override void Refresh()
        {
            if ((*(0x3B0C1DC) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoBayItem>.Refresh()));
                goto L_218F080;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoBayItem>.Refresh()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            *(0x3B0C1DC) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoBayItem>.Refresh()));
            L_218F080:
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this);
            if (MEM64(this + 0x18) == 0) goto L_218F1D8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x20 = this.QuantityLabel;
                x21 = MEM32(MEM64(this + 0x18) + 0x18);
                goto L_218F0B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x20 = this.QuantityLabel;
            x21 = MEM32(MEM64(this + 0x18) + 0x18);
            L_218F0B4:
            t1 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatNumber(x21);
            if (x20 == 0) {
                x0 = t1;
                goto L_218F1D8;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x5E8))(x20, t1, MEM64(MEM64(x20) + 0x5F0), x3, x4, x5, x6, x7);
            if (MEM64(this + 0x18) == 0) {
                x0 = t2;
                goto L_218F1D8;
            }
            if (MEM64(MEM64(this + 0x18) + 0x10) == 0) {
                x0 = t2;
                goto L_218F1D8;
            }
            if (this.NameLabel == 0) {
                x0 = this.NameLabel;
                goto L_218F1D8;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this.NameLabel) + 0x5E8))(this.NameLabel, MEM64(MEM64(MEM64(this + 0x18) + 0x10) + 0x30), MEM64(MEM64(this.NameLabel) + 0x5F0), x3, x4, x5, x6, x7);
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_218F1D8;
            }
            Pixelfactor.IP.Engine.CargoBayItem.get_Load(MEM64(this + 0x18));
            t4 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCargoVolume(0);
            if (this.TotalVolumeLabel == 0) {
                x0 = t4;
                goto L_218F1D8;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(this.TotalVolumeLabel) + 0x5E8))(this.TotalVolumeLabel, t4, MEM64(MEM64(this.TotalVolumeLabel) + 0x5F0), x3, x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = this.Icon;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_218F15C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = this.Icon;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_218F15C:
            if (*(0x3B067FB) != 0) goto L_218F17C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_218F17C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_218F190;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_218F190:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_218F1D8;
            if (MEM64(this + 0x18) == 0) goto L_218F1D8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210);
                goto L_218F1D8;
            }
            t6 = Pixelfactor.IP.Engine.EngineResources.GetCargoSpriteOrDefault(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210), MEM64(MEM64(this + 0x18) + 0x10));
            if (x20 == 0) {
                x0 = t6;
                goto L_218F1D8;
            }
            UnityEngine.UI.Image.set_sprite(x20, t6); // tail call
            return;
            L_218F1D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218F1DC Offset: 0x218F1DC
        public void .ctor()
        {
            if ((*(0x3B0C1DD) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoBayItem>..ctor()));
                goto L_218F210;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoBayItem>..ctor()));
            *(0x3B0C1DD) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoBayItem>..ctor()));
            L_218F210:
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }
    }
}
