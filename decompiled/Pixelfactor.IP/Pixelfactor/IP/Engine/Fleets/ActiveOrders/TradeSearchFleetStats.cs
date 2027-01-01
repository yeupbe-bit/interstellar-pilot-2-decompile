// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.ActiveOrders
// TypeDefIndex: 1871
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.ActiveOrders
{
    public class TradeSearchFleetStats
    {
        // ---- Fields ----
        private float <FleetTotalCargoSpace>k__BackingField; // 0x10
        private float <FleetFreeCargoSpace>k__BackingField; // 0x14
        private float <DistanceScorePerMetre>k__BackingField; // 0x18

        // ---- Methods ----

        // RVA: 0x208FEF4 Offset: 0x208FEF4
        public float get_FleetTotalCargoSpace()
        {
            return this;
        }

        // RVA: 0x208FEFC Offset: 0x208FEFC
        public void set_FleetTotalCargoSpace(float value)
        {
            this.<FleetTotalCargoSpace>k__BackingField = f0;
            return;
        }

        // RVA: 0x208FF04 Offset: 0x208FF04
        public float get_FleetFreeCargoSpace()
        {
            return this;
        }

        // RVA: 0x208FF0C Offset: 0x208FF0C
        public void set_FleetFreeCargoSpace(float value)
        {
            this.<FleetFreeCargoSpace>k__BackingField = f0;
            return;
        }

        // RVA: 0x208FF14 Offset: 0x208FF14
        public float get_DistanceScorePerMetre()
        {
            return this;
        }

        // RVA: 0x208FF1C Offset: 0x208FF1C
        public void set_DistanceScorePerMetre(float value)
        {
            this.<DistanceScorePerMetre>k__BackingField = f0;
            return;
        }

        // RVA: 0x208FF24 Offset: 0x208FF24
        public static TradeSearchFleetStats Create(Fleet fleet)
        {
            if ((*(0x3B0B83D) & 1) != 0) {
                x19 = fleet;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.TradeSearchFleetStats));
                goto L_208FF58;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.TradeSearchFleetStats));
            *(0x3B0B83D) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.TradeSearchFleetStats));
            L_208FF58:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_208FF8C;
            System.Object.ctor(x0);
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.TradeSearchFleetStats.Update(x0, fleet);
            return x0;
            L_208FF8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x208FF98 Offset: 0x208FF98
        public void Update(Fleet fleet)
        {
            if (fleet == 0) {
                x0 = this;
                x1 = fleet;
                goto L_208FFF4;
            }
            t1 = Pixelfactor.IP.Engine.Fleet.CalculateTotalCargoCapacity(fleet);
            this.<FleetTotalCargoSpace>k__BackingField = t1;
            t2 = Pixelfactor.IP.Engine.Fleet.GetFreeCargoSpace(fleet);
            this.<FleetFreeCargoSpace>k__BackingField = t2;
            Pixelfactor.IP.Engine.Fleet.GetCachedMinMoveSpeed(fleet);
            t3 = Pixelfactor.IP.Engine.Fleet.GetDistanceScorePerMetreTravelled(fleet, 0);
            this.<DistanceScorePerMetre>k__BackingField = t3;
            return;
            L_208FFF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x208FF90 Offset: 0x208FF90
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
