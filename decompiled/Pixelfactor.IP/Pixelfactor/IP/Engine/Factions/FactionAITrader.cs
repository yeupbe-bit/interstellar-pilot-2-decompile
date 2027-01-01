// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 1955
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public class FactionAITrader : FactionAIBase
    {
        // ---- Fields ----
        public bool TradeOnlySpecificCargoTypes; // 0x114
        public List<CargoClass> TradeSpecificCargoTypes; // 0x118

        // ---- Methods ----

        // RVA: 0x20EE2D0 Offset: 0x20EE2D0
        public override FactionAIType get_AIType()
        {
            return 1;
        }

        // RVA: 0x20EE2D8 Offset: 0x20EE2D8
        public override int GetPreferredCountOfUnitClass(UnitClass unitClass)
        {
            if (unitClass == 0) {
                x0 = this;
                x1 = unitClass;
                goto L_20EE31C;
            }
            if (MEM32(unitClass + 0x38) != 4) goto L_20EE310;
            if (MEM64(this + 0xA8) == 0) {
                x0 = MEM64(this + 0xA8);
                goto L_20EE31C;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancer(MEM64(this + 0xA8));
            return ((t1 & 1) == 0 ? 8 : (0 + 1));
            L_20EE310:
            return Pixelfactor.IP.Engine.Factions.FactionAIBase.GetPreferredCountOfUnitClass(((t1 & 1) == 0 ? 8 : (0 + 1)), x1); // tail call
            L_20EE31C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20EE320 Offset: 0x20EE320
        public void .ctor()
        {
            if ((*(0x3B0BBBF) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<CargoClass>));
                goto L_20EE36C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<CargoClass>));
            *(0x3B0BBBF) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<CargoClass>));
            L_20EE36C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_20EE3C8;
            System.Collections.Generic.List<object>.ctor(x0);
            this.TradeSpecificCargoTypes = x0;
            IL2CPP_WRITE_BARRIER((this + 0x118), x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase) + 0xE0) != 0) goto L_20EE3B4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            L_20EE3B4:
            Pixelfactor.IP.Engine.Factions.FactionAIBase.ctor(this); // tail call
            return;
            L_20EE3C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
