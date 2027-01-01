// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 1929
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public class FactionAIBountyHunter : FactionAIBase
    {
        // ---- Methods ----

        // RVA: 0x20E3CD0 Offset: 0x20E3CD0
        public override FactionAIType get_AIType()
        {
            return 10;
        }

        // RVA: 0x20E3CD8 Offset: 0x20E3CD8
        public override float GetDamageMultiplierForIndirectFireFromNpcFaction(Faction sourceFaction)
        {
            if (sourceFaction == 0) {
                x0 = this;
                x1 = sourceFaction;
                goto L_20E3D40;
            }
            if (MEM32(sourceFaction + 0x1B4) <= 0x20) {
                x8 = MEM32(sourceFaction + 0x1B4);
                goto L_20E3D08;
            }
            if (MEM32(sourceFaction + 0x1B4) == 0x40) goto L_20E3D38;
            if (MEM32(sourceFaction + 0x1B4) == 0x800) goto L_20E3D38;
            goto L_20E3D24;
            L_20E3D08:
            if (x8 == 8) goto L_20E3D30;
            if (x8 != 0x20) goto L_20E3D24;
            goto L_20E3D38;
            L_20E3D24:
            return Pixelfactor.IP.Engine.Factions.FactionAIBase.GetDamageMultiplierForIndirectFireFromNpcFaction(this, sourceFaction); // tail call
            L_20E3D30:
            L_20E3D38:
            return this;
            L_20E3D40:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x20E3D44 Offset: 0x20E3D44
        public override float GetStationTypeBuildPriority(UnitClass unitClass)
        {
            if (unitClass == 0) {
                x0 = this;
                x1 = unitClass;
                goto L_20E3D88;
            }
            if (MEM32(unitClass + 0x38) == 8) goto L_20E3D70;
            if (MEM32(unitClass + 0x38) == 0x10) goto L_20E3D68;
            if (MEM32(unitClass + 0x38) != 0x20) goto L_20E3D7C;
            L_20E3D68:
            goto L_20E3D74;
            L_20E3D70:
            L_20E3D74:
            return this;
            L_20E3D7C:
            return Pixelfactor.IP.Engine.Factions.FactionAIBase.GetStationTypeBuildPriority(this, unitClass); // tail call
            L_20E3D88:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x20E3D8C Offset: 0x20E3D8C
        public void .ctor()
        {
            if ((*(0x3B0BB65) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
                goto L_20E3DC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            *(0x3B0BB65) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            L_20E3DC0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20E3DD0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20E3DD0:
            Pixelfactor.IP.Engine.Factions.FactionAIBase.ctor(this); // tail call
            return;
        }
    }
}
