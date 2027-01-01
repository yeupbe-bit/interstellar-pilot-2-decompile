// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.ActiveObjectives
// TypeDefIndex: 1847
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.ActiveObjectives
{
    public class ActiveUndockOrder : ActiveFleetOrder
    {
        // ---- Fields ----
        private float nextCheckTime; // 0x4C

        // ---- Methods ----

        // RVA: 0x2086D14 Offset: 0x2086D14
        protected override void tick(float elapsedTime)
        {
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.tick(this, 0);
            t1 = UnityEngine.Time.get_time();
            if (t1 <= this.nextCheckTime) goto L_2086D7C;
            t2 = UnityEngine.Time.get_time();
            this.nextCheckTime = (t2 + ?);
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_2086D84;
            }
            t3 = Pixelfactor.IP.Engine.Fleet.AreAllShipsUndocked(MEM64(this + 0x38));
            if ((t3 & 1) == 0) goto L_2086D7C;
            goto MEM64(MEM64(this) + 0x258); // indirect jump / switch
            L_2086D7C:
            return;
            L_2086D84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2086D88 Offset: 0x2086D88
        public override DockedPreference GetPreferToDockWhenIdle()
        {
            return 1;
        }

        // RVA: 0x2086D90 Offset: 0x2086D90
        public void .ctor()
        {
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.ctor(this); // tail call
            return;
        }
    }
}
