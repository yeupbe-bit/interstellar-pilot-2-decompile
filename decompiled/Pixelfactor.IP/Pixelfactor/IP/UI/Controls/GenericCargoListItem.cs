// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Controls
// TypeDefIndex: 913
// ============================================================================
namespace Pixelfactor.IP.UI.Controls
{
    public class GenericCargoListItem : ScrollListItem<CargoBayItem>
    {
        // ---- Fields ----
        public Image Icon; // 0x38
        public Text NameLabel; // 0x40
        public Text QuantityLabel; // 0x48
        public Text TotalVolumeLabel; // 0x50

        // ---- Methods ----

        // RVA: 0x1EB9384 Offset: 0x1EB9384
        public override void Refresh()
        {
            if ((*(0x3B0A7C4) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoBayItem>.Refresh()));
                goto L_1EB93D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoBayItem>.Refresh()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            *(0x3B0A7C4) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoBayItem>.Refresh()));
            L_1EB93D4:
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this);
            if (MEM64(this + 0x18) == 0) goto L_1EB952C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x20 = this.QuantityLabel;
                x21 = MEM32(MEM64(this + 0x18) + 0x18);
                goto L_1EB9408;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x20 = this.QuantityLabel;
            x21 = MEM32(MEM64(this + 0x18) + 0x18);
            L_1EB9408:
            t1 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatNumber(x21);
            if (x20 == 0) {
                x0 = t1;
                goto L_1EB952C;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x5E8))(x20, t1, MEM64(MEM64(x20) + 0x5F0), x3, x4, x5, x6, x7);
            if (MEM64(this + 0x18) == 0) {
                x0 = t2;
                goto L_1EB952C;
            }
            if (MEM64(MEM64(this + 0x18) + 0x10) == 0) {
                x0 = t2;
                goto L_1EB952C;
            }
            if (this.NameLabel == 0) {
                x0 = this.NameLabel;
                goto L_1EB952C;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this.NameLabel) + 0x5E8))(this.NameLabel, MEM64(MEM64(MEM64(this + 0x18) + 0x10) + 0x30), MEM64(MEM64(this.NameLabel) + 0x5F0), x3, x4, x5, x6, x7);
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_1EB952C;
            }
            Pixelfactor.IP.Engine.CargoBayItem.get_Load(MEM64(this + 0x18));
            t4 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCargoVolume(0);
            if (this.TotalVolumeLabel == 0) {
                x0 = t4;
                goto L_1EB952C;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(this.TotalVolumeLabel) + 0x5E8))(this.TotalVolumeLabel, t4, MEM64(MEM64(this.TotalVolumeLabel) + 0x5F0), x3, x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = this.Icon;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EB94B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = this.Icon;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EB94B0:
            if (*(0x3B067FB) != 0) goto L_1EB94D0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EB94D0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EB94E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EB94E4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EB952C;
            if (MEM64(this + 0x18) == 0) goto L_1EB952C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210);
                goto L_1EB952C;
            }
            t6 = Pixelfactor.IP.Engine.EngineResources.GetCargoSpriteOrDefault(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210), MEM64(MEM64(this + 0x18) + 0x10));
            if (x20 == 0) {
                x0 = t6;
                goto L_1EB952C;
            }
            UnityEngine.UI.Image.set_sprite(x20, t6); // tail call
            return;
            L_1EB952C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB9530 Offset: 0x1EB9530
        public void .ctor()
        {
            if ((*(0x3B0A7C5) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoBayItem>..ctor()));
                goto L_1EB9564;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoBayItem>..ctor()));
            *(0x3B0A7C5) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoBayItem>..ctor()));
            L_1EB9564:
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }
    }
}
