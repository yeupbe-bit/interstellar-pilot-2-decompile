// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.RequestTaxi
// TypeDefIndex: 540
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.RequestTaxi
{
    public class RequestTaxiStationListItem : ScrollListItem<Unit>
    {
        // ---- Fields ----
        public Text FactionLabel; // 0x38
        public Text StationNameLabel; // 0x40
        public Image IconImage; // 0x48

        // ---- Methods ----

        // RVA: 0x21C44AC Offset: 0x21C44AC
        public override void Refresh()
        {
            if ((*(0x3B0C3E4) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<Unit>.Refresh()));
                goto L_21C44F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<Unit>.Refresh()));
            *(0x3B0C3E4) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<Unit>.Refresh()));
            L_21C44F8:
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this);
            Pixelfactor.IP.UI.Screens.RequestTaxi.RequestTaxiStationListItem.RefreshNameLabel(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21C451C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21C451C:
            if (*(0x3B067FB) != 0) goto L_21C453C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21C453C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21C4550;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21C4550:
            Pixelfactor.IP.UI.Screens.RequestTaxi.RequestTaxiStationListItem.RefreshFactionLabelColor(this, MEM64(MEM64(x0 + 0xB8) + 0x10));
            Pixelfactor.IP.UI.Screens.RequestTaxi.RequestTaxiStationListItem.RefreshIconImage(this);
            Pixelfactor.IP.UI.Screens.RequestTaxi.RequestTaxiStationListItem.RefreshFactionLabel(this); // tail call
            return;
        }

        // RVA: 0x21C457C Offset: 0x21C457C
        private void RefreshNameLabel()
        {
            if ((*(0x3B0C3E5) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                x20 = this;
                goto L_21C45B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C3E5) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_21C45B0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x19 = this.StationNameLabel;
                x20 = MEM64(this + 0x18);
                goto L_21C45C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x19 = this.StationNameLabel;
            x20 = MEM64(this + 0x18);
            L_21C45C8:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(x20, 0);
            if (x19 == 0) {
                x0 = t1;
                goto L_21C45FC;
            }
            goto MEM64(MEM64(x19) + 0x5E8); // indirect jump / switch
            L_21C45FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C465C Offset: 0x21C465C
        private void RefreshIconImage()
        {
            if ((*(0x3B0C3E6) & 1) != 0) {
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21C4694;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C3E6) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21C4694:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = this.IconImage;
                goto L_21C46A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = this.IconImage;
            L_21C46A8:
            if (*(0x3B067FB) != 0) goto L_21C46C8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21C46C8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21C46DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21C46DC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21C4724;
            if (MEM64(this + 0x18) == 0) goto L_21C4724;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210);
                goto L_21C4724;
            }
            t1 = Pixelfactor.IP.Engine.EngineResources.GetUnitClassIconSpriteOrDefault(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210), MEM64(MEM64(this + 0x18) + 0xE0));
            if (x19 == 0) {
                x0 = t1;
                goto L_21C4724;
            }
            UnityEngine.UI.Image.set_sprite(x19, t1); // tail call
            return;
            L_21C4724:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C4600 Offset: 0x21C4600
        private void RefreshFactionLabelColor(EngineASX engine)
        {
            if (MEM64(this + 0x18) == 0) {
                x0 = this;
                x1 = engine;
                goto L_21C4658;
            }
            if (engine == 0) {
                x0 = engine;
                goto L_21C4658;
            }
            if (MEM64(engine + 0x4B0) == 0) goto L_21C4658;
            if (MEM64(MEM64(engine + 0x4B0) + 0x48) == 0) goto L_21C4658;
            t1 = Pixelfactor.IP.Engine.EngineASX.GetFactionHostilityColor(engine, MEM64(MEM64(this + 0x18) + 0xA8), MEM64(MEM64(MEM64(engine + 0x4B0) + 0x48) + 0x88));
            if (this.FactionLabel == 0) {
                x0 = t1;
                goto L_21C4658;
            }
            goto MEM64(MEM64(this.FactionLabel) + 0x2A8); // indirect jump / switch
            L_21C4658:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C4728 Offset: 0x21C4728
        private void RefreshFactionLabel()
        {
            if ((*(0x3B0C3E7) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21C4760;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            *(0x3B0C3E7) = 1;
            L_21C4760:
            if (MEM64(this + 0x18) == 0) goto L_21C47F0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this + 0x18) + 0xA8);
                goto L_21C4784;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(this + 0x18) + 0xA8);
            L_21C4784:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                x20 = this.FactionLabel;
                goto L_21C47C4;
            }
            if (MEM64(this + 0x18) == 0) {
                x0 = t1;
                goto L_21C47F0;
            }
            if (MEM64(MEM64(this + 0x18) + 0xA8) == 0) {
                x0 = MEM64(MEM64(this + 0x18) + 0xA8);
                goto L_21C47F0;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.GetShortNameElseLong(MEM64(MEM64(this + 0x18) + 0xA8));
            if (this.FactionLabel == 0) {
                x0 = t2;
                goto L_21C47F0;
            }
            x20 = this.FactionLabel;
            x8 = MEM64(this.FactionLabel);
            goto L_21C47D8;
            L_21C47C4:
            if (x20 == 0) goto L_21C47F0;
            x8 = MEM64(x20);
            L_21C47D8:
            goto MEM64(x8 + 0x5E8); // indirect jump / switch
            L_21C47F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C47F4 Offset: 0x21C47F4
        public void .ctor()
        {
            if ((*(0x3B0C3E8) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<Unit>..ctor()));
                goto L_21C4828;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<Unit>..ctor()));
            *(0x3B0C3E8) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<Unit>..ctor()));
            L_21C4828:
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }
    }
}
