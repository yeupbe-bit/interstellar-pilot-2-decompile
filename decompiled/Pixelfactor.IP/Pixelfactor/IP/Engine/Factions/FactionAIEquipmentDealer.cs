// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 1935
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public class FactionAIEquipmentDealer : FactionAIBase
    {
        // ---- Methods ----

        // RVA: 0x20E51C4 Offset: 0x20E51C4
        public override FactionAIType get_AIType()
        {
            return 13;
        }

        // RVA: 0x20E51CC Offset: 0x20E51CC
        public void .ctor()
        {
            if ((*(0x3B0BB74) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
                goto L_20E5200;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            *(0x3B0BB74) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            L_20E5200:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20E5210;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20E5210:
            Pixelfactor.IP.Engine.Factions.FactionAIBase.ctor(this); // tail call
            return;
        }
    }
}
