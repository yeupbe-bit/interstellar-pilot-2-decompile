// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 1940
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public class FactionAIPassengerTransport : FactionAIBase
    {
        // ---- Methods ----

        // RVA: 0x20EA544 Offset: 0x20EA544
        public override FactionAIType get_AIType()
        {
            return 11;
        }

        // RVA: 0x20EA54C Offset: 0x20EA54C
        protected override void AssignOrdersToTimedOutFleet(Fleet fleet, Unit groupLeaderUnit)
        {
            if (fleet == 0) {
                x0 = this;
                x1 = fleet;
                x2 = groupLeaderUnit;
                goto L_20EA578;
            }
            if (MEM32(fleet + 0x40) != 0x80) goto L_20EA56C;
            Pixelfactor.IP.Engine.Factions.FactionAIBase.OrderExplore(this, fleet); // tail call
            return;
            L_20EA56C:
            Pixelfactor.IP.Engine.Factions.FactionAIBase.AssignOrdersToTimedOutFleet(this, fleet, 0); // tail call
            return;
            L_20EA578:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x20EA57C Offset: 0x20EA57C
        public void .ctor()
        {
            if ((*(0x3B0BB9E) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
                goto L_20EA5B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            *(0x3B0BB9E) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            L_20EA5B0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20EA5C0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20EA5C0:
            Pixelfactor.IP.Engine.Factions.FactionAIBase.ctor(this); // tail call
            return;
        }
    }
}
