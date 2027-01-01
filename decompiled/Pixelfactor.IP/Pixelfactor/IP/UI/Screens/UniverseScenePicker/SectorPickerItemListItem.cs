// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.UniverseScenePicker
// TypeDefIndex: 372
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.UniverseScenePicker
{
    public class SectorPickerItemListItem : ScrollListItem<SectorPickerItem>
    {
        // ---- Fields ----
        public SectorDisplayIcons SectorDisplayIcons; // 0x38
        public SectorPathIconsDisplay SectorPathIconsDisplay; // 0x40
        public Text NameLabel; // 0x48

        // ---- Methods ----

        // RVA: 0x21773F4 Offset: 0x21773F4
        public override void Refresh()
        {
            if ((*(0x3B0C0FA) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<SectorPickerItem>.Refresh()));
                goto L_2177460;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<SectorPickerItem>.Refresh()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT("[None]" /* string literal */);
            *(0x3B0C0FA) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<SectorPickerItem>.Refresh()));
            L_2177460:
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this);
            if (MEM64(this + 0x18) == 0) goto L_2177704;
            if (MEM8(MEM64(this + 0x18) + 0x10) == 0) {
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21774C8;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this + 0x18) + 0x18);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2177498;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(this + 0x18) + 0x18);
            x21 = &slot(typeof(UnityEngine.Object));
            L_2177498:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_21774D0;
            }
            if (MEM64(this + 0x18) == 0) {
                x0 = t1;
                goto L_2177704;
            }
            t2 = Pixelfactor.IP.Engine.SectorExtensions.IsDiscoveredByLocalFaction(MEM64(MEM64(this + 0x18) + 0x18));
            x0 = t2;
            x20 = t2;
            goto L_21774D4;
            L_21774C8:
            x20 = 1;
            goto L_21774D4;
            L_21774D0:
            x20 = 0;
            L_21774D4:
            if (MEM64(this + 0x18) == 0) goto L_2177704;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(MEM64(this + 0x18) + 0x18);
                goto L_21774F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(MEM64(this + 0x18) + 0x18);
            L_21774F0:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                x21 = this.NameLabel;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x25 = 0x3b06000;
                goto L_21775AC;
            }
            if (MEM64(this + 0x18) == 0) {
                x0 = t3;
                goto L_2177704;
            }
            if ((x20 & 1) == 0) {
                x0 = t3;
                x21 = this.NameLabel;
                x22 = MEM64(MEM64(this + 0x18) + 0x18);
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x25 = 0x3b06000;
                goto L_21775C4;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = this.NameLabel;
                x22 = MEM64(MEM64(this + 0x18) + 0x18);
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x25 = 0x3b06000;
                goto L_2177534;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = this.NameLabel;
            x22 = MEM64(MEM64(this + 0x18) + 0x18);
            x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x25 = 0x3b06000;
            L_2177534:
            if (MEM8(x25 + 0x7FB) != 0) goto L_2177550;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_2177550:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_2177564;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_2177564:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2177704;
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x23 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                goto L_217758C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x23 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
            L_217758C:
            t4 = Pixelfactor.IP.Engine.TextFormattingHelper.GetSectorNameAndDistance(x22, x23);
            if (x21 == 0) {
                x0 = t4;
                goto L_2177704;
            }
            x1 = t4;
            x8 = MEM64(x21);
            goto L_21775D4;
            L_21775AC:
            if (x21 == 0) goto L_2177704;
            x1 = "[None]" /* string literal */;
            x8 = MEM64(x21);
            goto L_21775D4;
            L_21775C4:
            if (x22 == 0) goto L_2177704;
            if (x21 == 0) goto L_2177704;
            x1 = MEM64(x22 + 0xB0);
            x8 = MEM64(x21);
            L_21775D4:
            t5 = INDIRECT_CALL(MEM64(x8 + 0x5E8))(x21, x1, MEM64(x8 + 0x5F0), x3, x4, x5, x6, x7);
            if (MEM64(this + 0x18) == 0) {
                x0 = t5;
                goto L_2177704;
            }
            if (this.SectorPathIconsDisplay == 0) {
                x0 = this.SectorPathIconsDisplay;
                goto L_2177704;
            }
            Pixelfactor.IP.UI.SectorPathIconsDisplay.set_Sector(this.SectorPathIconsDisplay, MEM64(MEM64(this + 0x18) + 0x18));
            if (this.SectorPathIconsDisplay == 0) {
                x0 = this.SectorPathIconsDisplay;
                goto L_2177704;
            }
            Pixelfactor.IP.UI.SectorPathIconsDisplay.Refresh(this.SectorPathIconsDisplay);
            if ((x20 & 1) == 0) {
                x0 = this.SectorDisplayIcons;
                goto L_2177630;
            }
            if (MEM64(this + 0x18) == 0) {
                x0 = this.SectorDisplayIcons;
                goto L_2177704;
            }
            if (this.SectorDisplayIcons == 0) {
                x0 = this.SectorDisplayIcons;
                goto L_2177704;
            }
            MEM64(this.SectorDisplayIcons + 0x58) = MEM64(MEM64(this + 0x18) + 0x18);
            x0 = (this.SectorDisplayIcons + 0x58);
            x1 = MEM64(MEM64(this + 0x18) + 0x18);
            goto L_217763C;
            L_2177630:
            if (x0 == 0) goto L_2177704;
            MEM64(x0 + 0x58) = 0;
            x0 = (x0 + 0x58);
            x1 = 0;
            L_217763C:
            IL2CPP_WRITE_BARRIER(x0, x1);
            if (this.SectorDisplayIcons == 0) {
                x0 = this.SectorDisplayIcons;
                goto L_2177704;
            }
            Pixelfactor.IP.UI.SectorDisplayIcons.Refresh(this.SectorDisplayIcons);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x19 = this.NameLabel;
                goto L_2177664;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x19 = this.NameLabel;
            L_2177664:
            if (MEM8(x25 + 0x7FB) != 0) goto L_2177680;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_2177680:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_2177694;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_2177694:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2177704;
            if ((x20 & 1) == 0) {
                x11 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                x8 = MEM64(x0 + 0xB8);
                goto L_21776BC;
            }
            if (x19 != 0) {
                x10 = (MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x1b8);
                x11 = (MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x1bc);
                x8 = (MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x1b0);
                x9 = (MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x1b4);
                goto L_21776D0;
            }
            goto L_2177704;
            L_21776BC:
            if (x19 == 0) goto L_2177704;
            x10 = (x11 + 0x1c8);
            x11 = (x11 + 0x1cc);
            x8 = (x11 + 0x1c0);
            x9 = (x11 + 0x1c4);
            L_21776D0:
            goto MEM64(MEM64(x19) + 0x2A8); // indirect jump / switch
            L_2177704:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2177708 Offset: 0x2177708
        public void .ctor()
        {
            if ((*(0x3B0C0FB) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<SectorPickerItem>..ctor()));
                goto L_217773C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<SectorPickerItem>..ctor()));
            *(0x3B0C0FB) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<SectorPickerItem>..ctor()));
            L_217773C:
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }
    }
}
