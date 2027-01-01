// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 1945
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public class FactionAIScavenger : FactionAIBase
    {
        // ---- Methods ----

        // RVA: 0x20EB838 Offset: 0x20EB838
        public override FactionAIType get_AIType()
        {
            return 9;
        }

        // RVA: 0x20EB840 Offset: 0x20EB840
        public override float GetDamageMultiplierForIndirectFireFromNpcFaction(Faction sourceFaction)
        {
            if (sourceFaction == 0) {
                x0 = this;
                x1 = sourceFaction;
                goto L_20EB89C;
            }
            if (MEM32(sourceFaction + 0x1B4) <= 8) {
                x8 = MEM32(sourceFaction + 0x1B4);
                goto L_20EB86C;
            }
            if (MEM32(sourceFaction + 0x1B4) == 0x40) goto L_20EB894;
            if (MEM32(sourceFaction + 0x1B4) == 0x800) goto L_20EB894;
            goto L_20EB884;
            L_20EB86C:
            if (x8 == 2) goto L_20EB890;
            if (x8 != 8) goto L_20EB884;
            goto L_20EB894;
            L_20EB884:
            return Pixelfactor.IP.Engine.Factions.FactionAIBase.GetDamageMultiplierForIndirectFireFromNpcFaction(this, sourceFaction); // tail call
            L_20EB890:
            L_20EB894:
            return this;
            L_20EB89C:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x20EB8A0 Offset: 0x20EB8A0
        protected override bool ShouldApplyCargoStolenDamage(Faction thievingFaction)
        {
            if (thievingFaction == 0) {
                x0 = this;
                x1 = thievingFaction;
                goto L_20EB8CC;
            }
            if (MEM32(thievingFaction + 0x1B4) != 0x20) goto L_20EB8C0;
            return 0;
            L_20EB8C0:
            return Pixelfactor.IP.Engine.Factions.FactionAIBase.ShouldApplyCargoStolenDamage(0, thievingFaction); // tail call
            L_20EB8CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20EB8D0 Offset: 0x20EB8D0
        public override float GetStationTypeBuildPriority(UnitClass unitClass)
        {
            if (unitClass == 0) {
                x0 = this;
                x1 = unitClass;
                goto L_20EB90C;
            }
            if (MEM32(unitClass + 0x38) == 0x20) goto L_20EB8F4;
            if (MEM32(unitClass + 0x38) != 1) goto L_20EB900;
            goto L_20EB8F8;
            L_20EB8F4:
            L_20EB8F8:
            return this;
            L_20EB900:
            return Pixelfactor.IP.Engine.Factions.FactionAIBase.GetStationTypeBuildPriority(this, unitClass); // tail call
            L_20EB90C:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x20EB910 Offset: 0x20EB910
        public void .ctor()
        {
            if ((*(0x3B0BBAD) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
                goto L_20EB944;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            *(0x3B0BBAD) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            L_20EB944:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20EB954;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20EB954:
            Pixelfactor.IP.Engine.Factions.FactionAIBase.ctor(this); // tail call
            return;
        }
    }
}
