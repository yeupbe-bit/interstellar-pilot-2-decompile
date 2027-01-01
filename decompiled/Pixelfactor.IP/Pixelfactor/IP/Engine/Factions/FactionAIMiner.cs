// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 1938
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public class FactionAIMiner : FactionAIBase
    {
        // ---- Methods ----

        // RVA: 0x20E8F38 Offset: 0x20E8F38
        public override FactionAIType get_AIType()
        {
            return 2;
        }

        // RVA: 0x20E8F40 Offset: 0x20E8F40
        public void .ctor()
        {
            if ((*(0x3B0BB91) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
                goto L_20E8F74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            *(0x3B0BB91) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            L_20E8F74:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20E8F84;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20E8F84:
            Pixelfactor.IP.Engine.Factions.FactionAIBase.ctor(this); // tail call
            return;
        }
    }
}
