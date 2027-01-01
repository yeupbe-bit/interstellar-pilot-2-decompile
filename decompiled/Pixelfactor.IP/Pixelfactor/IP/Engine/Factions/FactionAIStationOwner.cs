// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 1949
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public class FactionAIStationOwner : FactionAIBase
    {
        // ---- Methods ----

        // RVA: 0x20EBB18 Offset: 0x20EBB18
        public override FactionAIType get_AIType()
        {
            return 14;
        }

        // RVA: 0x20EBB20 Offset: 0x20EBB20
        protected internal override bool AllowNewStationBuild()
        {
            if ((*(0x3B0BBB0) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.FactionExtensions));
                goto L_20EBB54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            *(0x3B0BBB0) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            L_20EBB54:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(this + 0xA8);
                goto L_20EBB68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(this + 0xA8);
            L_20EBB68:
            t1 = Pixelfactor.IP.Engine.FactionExtensions.GetStationCountExcludingDefence(x20);
            if (t1 > 0) goto L_20EBB8C;
            t2 = Pixelfactor.IP.Engine.Factions.FactionAIBase.AnyFleetBuildingStations(this);
            if ((t2 & 1) == 0) goto L_20EBB9C;
            L_20EBB8C:
            return 0;
            L_20EBB9C:
            return Pixelfactor.IP.Engine.Factions.FactionAIBase.AllowNewStationBuild(this); // tail call
        }

        // RVA: 0x20EBBB0 Offset: 0x20EBBB0
        public override void OnNewStationConstructionStarted(Unit newStation)
        {
            if ((*(0x3B0BBB1) & 1) != 0) {
                x19 = newStation;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_20EBBEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BBB1) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_20EBBEC:
            Pixelfactor.IP.Engine.Factions.FactionAIBase.OnNewStationConstructionStarted(this, newStation);
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20EBC0C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20EBC0C:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.IsMinorStation(newStation);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_20EBC2C;
            }
            return;
            L_20EBC2C:
            if (newStation == 0) goto L_20EBC50;
            if (MEM64(this + 0xA8) == 0) {
                x0 = MEM64(this + 0xA8);
                goto L_20EBC50;
            }
            Pixelfactor.IP.Engine.Factions.Faction.ChangeHomeSector(MEM64(this + 0xA8), MEM64(newStation + 0x20)); // tail call
            return;
            L_20EBC50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20EBC54 Offset: 0x20EBC54
        protected internal override void OnNewStationFullyConstructed(Unit newStation)
        {
            if ((*(0x3B0BBB2) & 1) != 0) {
                x19 = newStation;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_20EBC90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BBB2) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_20EBC90:
            Pixelfactor.IP.Engine.Factions.FactionAIBase.OnNewStationFullyConstructed(this, newStation);
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20EBCB0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20EBCB0:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.IsMinorStation(newStation);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_20EBCD0;
            }
            return;
            L_20EBCD0:
            if (newStation == 0) goto L_20EBCF4;
            if (MEM64(this + 0xA8) == 0) {
                x0 = MEM64(this + 0xA8);
                goto L_20EBCF4;
            }
            Pixelfactor.IP.Engine.Factions.Faction.ChangeHomeSector(MEM64(this + 0xA8), MEM64(newStation + 0x20)); // tail call
            return;
            L_20EBCF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20EBCF8 Offset: 0x20EBCF8
        public void .ctor()
        {
            if ((*(0x3B0BBB3) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
                goto L_20EBD2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            *(0x3B0BBB3) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            L_20EBD2C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20EBD3C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20EBD3C:
            Pixelfactor.IP.Engine.Factions.FactionAIBase.ctor(this); // tail call
            return;
        }
    }
}
