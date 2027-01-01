// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 1934
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public class FactionAIEmpire : FactionAIBase
    {
        // ---- Methods ----

        // RVA: 0x20E4CB4 Offset: 0x20E4CB4
        public override FactionAIType get_AIType()
        {
            return 6;
        }

        // RVA: 0x20E4CBC Offset: 0x20E4CBC
        public override bool CanBuildShipsInSector(Sector sector)
        {
            if ((*(0x3B0BB6F) & 1) != 0) {
                x0 = this;
                x1 = sector;
                x19 = sector;
                x20 = this;
                goto L_20E4CF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BB6F) = 1;
            L_20E4CF0:
            if (sector == 0) goto L_20E4D58;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(sector + 0x110);
                x22 = MEM64(this + 0xA8);
                goto L_20E4D14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(sector + 0x110);
            x22 = MEM64(this + 0xA8);
            L_20E4D14:
            t1 = UnityEngine.Object.op_Inequality(x21, x22);
            if ((t1 & 1) == 0) goto L_20E4D3C;
            return 0;
            L_20E4D3C:
            return Pixelfactor.IP.Engine.Factions.FactionAIBase.CanBuildShipsInSector(this, sector); // tail call
            L_20E4D58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E4D5C Offset: 0x20E4D5C
        public override bool CanBuildStationInSector(Sector sector, UnitClass unitClass)
        {
            if ((*(0x3B0BB70) & 1) != 0) {
                x0 = this;
                x1 = sector;
                x19 = sector;
                x2 = unitClass;
                x20 = unitClass;
                x21 = this;
                goto L_20E4D98;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BB70) = 1;
            L_20E4D98:
            if (sector == 0) goto L_20E4E98;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = MEM64(sector + 0x110);
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_20E4DB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = MEM64(sector + 0x110);
            x24 = &slot(typeof(UnityEngine.Object));
            L_20E4DB8:
            t1 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t1 & 1) == 0) goto L_20E4DF8;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = MEM64(sector + 0x110);
                x23 = MEM64(this + 0xA8);
                goto L_20E4DE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = MEM64(sector + 0x110);
            x23 = MEM64(this + 0xA8);
            L_20E4DE4:
            t2 = UnityEngine.Object.op_Inequality(x22, x23);
            if ((t2 & 1) != 0) goto L_20E4E5C;
            L_20E4DF8:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = MEM64(sector + 0x110);
                goto L_20E4E0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = MEM64(sector + 0x110);
            L_20E4E0C:
            t3 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t3 & 1) == 0) goto L_20E4E38;
            if (unitClass == 0) {
                x0 = t3;
                goto L_20E4E98;
            }
            if (MEM32(unitClass + 0x38) == 0x100) goto L_20E4E74;
            if (MEM32(unitClass + 0x38) != 0x800) goto L_20E4E5C;
            L_20E4E38:
            return Pixelfactor.IP.Engine.Factions.FactionAIBase.CanBuildStationInSector(this, sector, unitClass); // tail call
            L_20E4E5C:
            return 0;
            L_20E4E74:
            return Pixelfactor.IP.Engine.Sector.IsSectorANeighbourOfControllingFaction(sector, MEM64(this + 0xA8), 0); // tail call
            L_20E4E98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E4E9C Offset: 0x20E4E9C
        public override int GetPreferredCountOfUnitClass(UnitClass unitClass)
        {
            if ((*(0x3B0BB71) & 1) != 0) {
                x0 = this;
                x1 = unitClass;
                x19 = unitClass;
                x20 = this;
                goto L_20E4EDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.get_Count()));
            *(0x3B0BB71) = 1;
            L_20E4EDC:
            if (unitClass == 0) goto L_20E4FE4;
            if (MEM32(unitClass + 0x38) != 0x400) goto L_20E4FC8;
            if (MEM64(this + 0xA8) == 0) goto L_20E4FE4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f8 = MEM32(MEM64(this + 0xA8) + 0x154);
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20E4F10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f8 = MEM32(MEM64(this + 0xA8) + 0x154);
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20E4F10:
            if (*(0x3B067FB) != 0) goto L_20E4F30;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20E4F30:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_20E4F44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_20E4F44:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20E4FE4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) goto L_20E4FE4;
            if (*(0x3B0729D) != 0) {
                f9 = (float)(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) + 0x18));
                goto L_20E4F80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0729D) = 1;
            f9 = (float)(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) + 0x18));
            L_20E4F80:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f8 = (f8 * f9);
                goto L_20E4F9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f8 = (f8 * f9);
            L_20E4F9C:
            return (((int)(f8)) == 0x7f800000 ? -0x80000000 : x9);
            L_20E4FC8:
            return Pixelfactor.IP.Engine.Factions.FactionAIBase.GetPreferredCountOfUnitClass(x20, x19); // tail call
            L_20E4FE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E4FE8 Offset: 0x20E4FE8
        public override float GetDamageMultiplierForIndirectFireFromNpcFaction(Faction sourceFaction)
        {
            if (sourceFaction == 0) {
                x0 = this;
                x1 = sourceFaction;
                goto L_20E5048;
            }
            if (MEM32(sourceFaction + 0x1B4) <= 0x20) {
                x8 = MEM32(sourceFaction + 0x1B4);
                goto L_20E5014;
            }
            if (MEM32(sourceFaction + 0x1B4) == 0x40) goto L_20E5040;
            if (MEM32(sourceFaction + 0x1B4) == 0x800) goto L_20E5040;
            goto L_20E5030;
            L_20E5014:
            if (x8 == 8) goto L_20E503C;
            if (x8 != 0x20) goto L_20E5030;
            goto L_20E5040;
            L_20E5030:
            return Pixelfactor.IP.Engine.Factions.FactionAIBase.GetDamageMultiplierForIndirectFireFromNpcFaction(this, sourceFaction); // tail call
            L_20E503C:
            L_20E5040:
            return this;
            L_20E5048:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x20E504C Offset: 0x20E504C
        public override Nullable<float> GetStationScoreAsFleetHomeBase(Unit unit, Fleet fleet, float maxRandomness = 1)
        {
            if ((*(0x3B0BB72) & 1) != 0) {
                f8 = f0;
                x0 = this;
                x1 = unit;
                x19 = fleet;
                x2 = fleet;
                x20 = unit;
                x21 = this;
                x3 = maxRandomness;
                goto L_20E5090;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BB72) = 1;
            f8 = f0;
            L_20E5090:
            if (unit == 0) goto L_20E5168;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = MEM64(unit + 0xA8);
                x23 = MEM64(this + 0xA8);
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_20E50B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = MEM64(unit + 0xA8);
            x23 = MEM64(this + 0xA8);
            x24 = &slot(typeof(UnityEngine.Object));
            L_20E50B4:
            t1 = UnityEngine.Object.op_Inequality(x22, x23);
            if ((t1 & 1) == 0) goto L_20E513C;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = MEM64(unit + 0xA8);
                goto L_20E50DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = MEM64(unit + 0xA8);
            L_20E50DC:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_20E513C;
            if (MEM64(unit + 0xA8) == 0) {
                x0 = t2;
                x1 = MEM64(unit + 0xA8);
                goto L_20E5168;
            }
            if (MEM32(MEM64(unit + 0xA8) + 0x1B4) != 0x20) goto L_20E513C;
            if (MEM64(this + 0xA8) == 0) {
                x0 = MEM64(this + 0xA8);
                x1 = MEM64(unit + 0xA8);
                goto L_20E5168;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.GetOpinion(MEM64(this + 0xA8), MEM64(unit + 0xA8));
            if (t3 >= 0) goto L_20E513C;
            return 0;
            L_20E513C:
            return Pixelfactor.IP.Engine.Factions.FactionAIBase.GetStationScoreAsFleetHomeBase(this, unit, fleet, 0); // tail call
            L_20E5168:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E516C Offset: 0x20E516C
        public void .ctor()
        {
            if ((*(0x3B0BB73) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
                goto L_20E51A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            *(0x3B0BB73) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            L_20E51A0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20E51B0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20E51B0:
            Pixelfactor.IP.Engine.Factions.FactionAIBase.ctor(this); // tail call
            return;
        }
    }
}
