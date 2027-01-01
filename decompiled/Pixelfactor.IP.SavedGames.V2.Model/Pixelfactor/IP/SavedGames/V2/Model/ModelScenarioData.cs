// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9910
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelScenarioData
    {
        // ---- Fields ----
        private double <NextRandomEventTime>k__BackingField; // 0x10
        private bool <HasRandomEvents>k__BackingField; // 0x18
        private ModelFactionSpawner <FactionSpawner>k__BackingField; // 0x20
        private ModelTradeRouteScenarioData <TradeRouteScenarioData>k__BackingField; // 0x28
        private RespawnOnDeathPreference <RespawnOnDeath>k__BackingField; // 0x30
        private bool <Permadeath>k__BackingField; // 0x34
        private bool <AllowTeleporting>k__BackingField; // 0x35
        private bool <AsteroidRespawningEnabled>k__BackingField; // 0x36
        private float <AsteroidRespawnTime>k__BackingField; // 0x38
        private float <NextProcessOtherEventsTime>k__BackingField; // 0x3C
        private bool <AllowStationCapture>k__BackingField; // 0x40
        private bool <AllowAbandonShip>k__BackingField; // 0x41
        private bool <AllowGodMode>k__BackingField; // 0x42
        private bool <PlayerPropertyAttackNotifications>k__BackingField; // 0x43

        // ---- Methods ----

        // RVA: 0x1E5BE4C Offset: 0x1E5BE4C
        public double get_NextRandomEventTime()
        {
            return this;
        }

        // RVA: 0x1E5BE54 Offset: 0x1E5BE54
        public void set_NextRandomEventTime(double value)
        {
            this.<NextRandomEventTime>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5BE5C Offset: 0x1E5BE5C
        public bool get_HasRandomEvents()
        {
            return this.<HasRandomEvents>k__BackingField;
        }

        // RVA: 0x1E5BE64 Offset: 0x1E5BE64
        public void set_HasRandomEvents(bool value)
        {
            this.<HasRandomEvents>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5BE70 Offset: 0x1E5BE70
        public ModelFactionSpawner get_FactionSpawner()
        {
            return this.<FactionSpawner>k__BackingField;
        }

        // RVA: 0x1E5BE78 Offset: 0x1E5BE78
        public void set_FactionSpawner(ModelFactionSpawner value)
        {
            this.<FactionSpawner>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x1E5BE80 Offset: 0x1E5BE80
        public ModelTradeRouteScenarioData get_TradeRouteScenarioData()
        {
            return this.<TradeRouteScenarioData>k__BackingField;
        }

        // RVA: 0x1E5BE88 Offset: 0x1E5BE88
        public void set_TradeRouteScenarioData(ModelTradeRouteScenarioData value)
        {
            this.<TradeRouteScenarioData>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x28), value); // tail call
            return;
        }

        // RVA: 0x1E5BE90 Offset: 0x1E5BE90
        public RespawnOnDeathPreference get_RespawnOnDeath()
        {
            return this.<RespawnOnDeath>k__BackingField;
        }

        // RVA: 0x1E5BE98 Offset: 0x1E5BE98
        public void set_RespawnOnDeath(RespawnOnDeathPreference value)
        {
            this.<RespawnOnDeath>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5BEA0 Offset: 0x1E5BEA0
        public bool get_Permadeath()
        {
            return this.<Permadeath>k__BackingField;
        }

        // RVA: 0x1E5BEA8 Offset: 0x1E5BEA8
        public void set_Permadeath(bool value)
        {
            this.<Permadeath>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5BEB4 Offset: 0x1E5BEB4
        public bool get_AllowTeleporting()
        {
            return this.<AllowTeleporting>k__BackingField;
        }

        // RVA: 0x1E5BEBC Offset: 0x1E5BEBC
        public void set_AllowTeleporting(bool value)
        {
            this.<AllowTeleporting>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5BEC8 Offset: 0x1E5BEC8
        public bool get_AsteroidRespawningEnabled()
        {
            return this.<AsteroidRespawningEnabled>k__BackingField;
        }

        // RVA: 0x1E5BED0 Offset: 0x1E5BED0
        public void set_AsteroidRespawningEnabled(bool value)
        {
            this.<AsteroidRespawningEnabled>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5BEDC Offset: 0x1E5BEDC
        public float get_AsteroidRespawnTime()
        {
            return this;
        }

        // RVA: 0x1E5BEE4 Offset: 0x1E5BEE4
        public void set_AsteroidRespawnTime(float value)
        {
            this.<AsteroidRespawnTime>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5BEEC Offset: 0x1E5BEEC
        public float get_NextProcessOtherEventsTime()
        {
            return this;
        }

        // RVA: 0x1E5BEF4 Offset: 0x1E5BEF4
        public void set_NextProcessOtherEventsTime(float value)
        {
            this.<NextProcessOtherEventsTime>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5BEFC Offset: 0x1E5BEFC
        public bool get_AllowStationCapture()
        {
            return this.<AllowStationCapture>k__BackingField;
        }

        // RVA: 0x1E5BF04 Offset: 0x1E5BF04
        public void set_AllowStationCapture(bool value)
        {
            this.<AllowStationCapture>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5BF10 Offset: 0x1E5BF10
        public bool get_AllowAbandonShip()
        {
            return this.<AllowAbandonShip>k__BackingField;
        }

        // RVA: 0x1E5BF18 Offset: 0x1E5BF18
        public void set_AllowAbandonShip(bool value)
        {
            this.<AllowAbandonShip>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5BF24 Offset: 0x1E5BF24
        public bool get_AllowGodMode()
        {
            return this.<AllowGodMode>k__BackingField;
        }

        // RVA: 0x1E5BF2C Offset: 0x1E5BF2C
        public void set_AllowGodMode(bool value)
        {
            this.<AllowGodMode>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5BF38 Offset: 0x1E5BF38
        public bool get_PlayerPropertyAttackNotifications()
        {
            return this.<PlayerPropertyAttackNotifications>k__BackingField;
        }

        // RVA: 0x1E5BF40 Offset: 0x1E5BF40
        public void set_PlayerPropertyAttackNotifications(bool value)
        {
            this.<PlayerPropertyAttackNotifications>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5BF4C Offset: 0x1E5BF4C
        public void .ctor()
        {
            this.<AllowTeleporting>k__BackingField = 0x101;
            this.<AsteroidRespawnTime>k__BackingField = 0x3f000000;
            this.<AllowStationCapture>k__BackingField = 0x1010101;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
