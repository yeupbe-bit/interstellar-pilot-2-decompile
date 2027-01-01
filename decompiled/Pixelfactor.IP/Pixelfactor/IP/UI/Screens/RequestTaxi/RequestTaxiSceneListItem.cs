// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.RequestTaxi
// TypeDefIndex: 537
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.RequestTaxi
{
    public class RequestTaxiSceneListItem : ScrollListItem<Sector>
    {
        // ---- Fields ----
        public Text SceneNameLabel; // 0x38
        public SectorDisplayIcons SectorDisplayIcons; // 0x40
        public SectorPathIconsDisplay SectorPathIconsDisplay; // 0x48

        // ---- Methods ----

        // RVA: 0x21C3A80 Offset: 0x21C3A80
        public override void Refresh()
        {
            if ((*(0x3B0C3DB) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<Sector>.Refresh()));
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21C3AD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<Sector>.Refresh()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            *(0x3B0C3DB) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<Sector>.Refresh()));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21C3AD8:
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.SceneNameLabel;
                x21 = MEM64(this + 0x18);
                goto L_21C3AFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.SceneNameLabel;
            x21 = MEM64(this + 0x18);
            L_21C3AFC:
            if (*(0x3B067FB) != 0) goto L_21C3B1C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21C3B1C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_21C3B30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_21C3B30:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21C3BD8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x22 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                goto L_21C3B58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x22 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
            L_21C3B58:
            t1 = Pixelfactor.IP.Engine.TextFormattingHelper.GetSectorNameAndDistance(x21, x22);
            if (x20 == 0) {
                x0 = t1;
                goto L_21C3BD8;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x5E8))(x20, t1, MEM64(MEM64(x20) + 0x5F0), x3, x4, x5, x6, x7);
            if (this.SectorDisplayIcons == 0) {
                x0 = this.SectorDisplayIcons;
                goto L_21C3BD8;
            }
            MEM64(this.SectorDisplayIcons + 0x58) = MEM64(this + 0x18);
            IL2CPP_WRITE_BARRIER((this.SectorDisplayIcons + 0x58), MEM64(this + 0x18));
            if (this.SectorDisplayIcons == 0) {
                x0 = this.SectorDisplayIcons;
                goto L_21C3BD8;
            }
            Pixelfactor.IP.UI.SectorDisplayIcons.Refresh(this.SectorDisplayIcons);
            if (this.SectorPathIconsDisplay == 0) {
                x0 = this.SectorPathIconsDisplay;
                goto L_21C3BD8;
            }
            Pixelfactor.IP.UI.SectorPathIconsDisplay.set_Sector(this.SectorPathIconsDisplay, MEM64(this + 0x18));
            if (this.SectorPathIconsDisplay == 0) {
                x0 = this.SectorPathIconsDisplay;
                goto L_21C3BD8;
            }
            Pixelfactor.IP.UI.SectorPathIconsDisplay.Refresh(this.SectorPathIconsDisplay); // tail call
            return;
            L_21C3BD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C3BDC Offset: 0x21C3BDC
        public void .ctor()
        {
            if ((*(0x3B0C3DC) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<Sector>..ctor()));
                goto L_21C3C10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<Sector>..ctor()));
            *(0x3B0C3DC) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<Sector>..ctor()));
            L_21C3C10:
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }
    }
}
