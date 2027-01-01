// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.BuySectorIntelConfirm
// TypeDefIndex: 844
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.BuySectorIntelConfirm
{
    public class BuySectorIntelConfirmItem : ScrollListItem<Unit>
    {
        // ---- Fields ----
        public UnitPathIconsDisplay UnitPathIconsDisplay; // 0x38
        public Text NameLabel; // 0x40
        public Image IconImage; // 0x48
        public Text FactionLabel; // 0x50

        // ---- Methods ----

        // RVA: 0x1EA1BC4 Offset: 0x1EA1BC4
        public override void Refresh()
        {
            if ((*(0x3B0A6CA) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<Unit>.Refresh()));
                goto L_1EA1C10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<Unit>.Refresh()));
            *(0x3B0A6CA) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<Unit>.Refresh()));
            L_1EA1C10:
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this);
            Pixelfactor.IP.UI.Screens.BuySectorIntelConfirm.BuySectorIntelConfirmItem.RefreshNameLabel(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1EA1C34;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1EA1C34:
            if (*(0x3B067FB) != 0) goto L_1EA1C54;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EA1C54:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EA1C68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EA1C68:
            Pixelfactor.IP.UI.Screens.BuySectorIntelConfirm.BuySectorIntelConfirmItem.RefreshFactionLabelColor(this, MEM64(MEM64(x0 + 0xB8) + 0x10));
            Pixelfactor.IP.UI.Screens.BuySectorIntelConfirm.BuySectorIntelConfirmItem.RefreshIconImage(this);
            Pixelfactor.IP.UI.Screens.BuySectorIntelConfirm.BuySectorIntelConfirmItem.RefreshFactionLabel(this);
            if (this.UnitPathIconsDisplay == 0) {
                x0 = this.UnitPathIconsDisplay;
                goto L_1EA1CA8;
            }
            Pixelfactor.IP.UI.UnitPathIconsDisplay.set_Unit(this.UnitPathIconsDisplay, MEM64(this + 0x18)); // tail call
            return;
            L_1EA1CA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA1CAC Offset: 0x1EA1CAC
        private void RefreshNameLabel()
        {
            if ((*(0x3B0A6CB) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                x20 = this;
                goto L_1EA1CE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0A6CB) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1EA1CE0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x19 = this.NameLabel;
                x20 = MEM64(this + 0x18);
                goto L_1EA1CF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x19 = this.NameLabel;
            x20 = MEM64(this + 0x18);
            L_1EA1CF8:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyNameForLocalFaction(x20, 0);
            if (x19 == 0) {
                x0 = t1;
                goto L_1EA1D2C;
            }
            goto MEM64(MEM64(x19) + 0x5E8); // indirect jump / switch
            L_1EA1D2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA1D8C Offset: 0x1EA1D8C
        private void RefreshIconImage()
        {
            if ((*(0x3B0A6CC) & 1) != 0) {
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EA1DC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A6CC) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EA1DC4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = this.IconImage;
                goto L_1EA1DD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = this.IconImage;
            L_1EA1DD8:
            if (*(0x3B067FB) != 0) goto L_1EA1DF8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EA1DF8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EA1E0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EA1E0C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EA1E54;
            if (MEM64(this + 0x18) == 0) goto L_1EA1E54;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210);
                goto L_1EA1E54;
            }
            t1 = Pixelfactor.IP.Engine.EngineResources.GetUnitClassIconSpriteOrDefault(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210), MEM64(MEM64(this + 0x18) + 0xE0));
            if (x19 == 0) {
                x0 = t1;
                goto L_1EA1E54;
            }
            UnityEngine.UI.Image.set_sprite(x19, t1); // tail call
            return;
            L_1EA1E54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA1D30 Offset: 0x1EA1D30
        private void RefreshFactionLabelColor(EngineASX engine)
        {
            if (MEM64(this + 0x18) == 0) {
                x0 = this;
                x1 = engine;
                goto L_1EA1D88;
            }
            if (engine == 0) {
                x0 = engine;
                goto L_1EA1D88;
            }
            if (MEM64(engine + 0x4B0) == 0) goto L_1EA1D88;
            if (MEM64(MEM64(engine + 0x4B0) + 0x48) == 0) goto L_1EA1D88;
            t1 = Pixelfactor.IP.Engine.EngineASX.GetFactionHostilityColor(engine, MEM64(MEM64(this + 0x18) + 0xA8), MEM64(MEM64(MEM64(engine + 0x4B0) + 0x48) + 0x88));
            if (this.FactionLabel == 0) {
                x0 = t1;
                goto L_1EA1D88;
            }
            goto MEM64(MEM64(this.FactionLabel) + 0x2A8); // indirect jump / switch
            L_1EA1D88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA1E58 Offset: 0x1EA1E58
        private void RefreshFactionLabel()
        {
            if ((*(0x3B0A6CD) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1EA1E90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            *(0x3B0A6CD) = 1;
            L_1EA1E90:
            if (MEM64(this + 0x18) == 0) goto L_1EA1F30;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this + 0x18) + 0xA8);
                goto L_1EA1EB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(this + 0x18) + 0xA8);
            L_1EA1EB4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                x20 = this.FactionLabel;
                goto L_1EA1EFC;
            }
            if (MEM64(this + 0x18) == 0) {
                x0 = t1;
                goto L_1EA1F30;
            }
            if (MEM64(MEM64(this + 0x18) + 0xA8) == 0) {
                x0 = MEM64(MEM64(this + 0x18) + 0xA8);
                goto L_1EA1F30;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.GetShortNameElseLong(MEM64(MEM64(this + 0x18) + 0xA8));
            if (this.FactionLabel == 0) {
                x0 = t2;
                goto L_1EA1F30;
            }
            x20 = this.FactionLabel;
            goto L_1EA1F20;
            L_1EA1EFC:
            if (x20 == 0) goto L_1EA1F30;
            L_1EA1F20:
            goto MEM64(MEM64(x20) + 0x5E8); // indirect jump / switch
            L_1EA1F30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA1F34 Offset: 0x1EA1F34
        public void .ctor()
        {
            if ((*(0x3B0A6CE) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<Unit>..ctor()));
                goto L_1EA1F68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<Unit>..ctor()));
            *(0x3B0A6CE) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<Unit>..ctor()));
            L_1EA1F68:
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }
    }
}
