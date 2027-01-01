// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 1948
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public class FactionAIStationBuilder : FactionAIBase
    {
        // ---- Methods ----

        // RVA: 0x20EBAB8 Offset: 0x20EBAB8
        public override FactionAIType get_AIType()
        {
            return 4;
        }

        // RVA: 0x20EBAC0 Offset: 0x20EBAC0
        public void .ctor()
        {
            if ((*(0x3B0BBAF) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
                goto L_20EBAF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            *(0x3B0BBAF) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            L_20EBAF4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20EBB04;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20EBB04:
            Pixelfactor.IP.Engine.Factions.FactionAIBase.ctor(this); // tail call
            return;
        }
    }
}
