// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders
// TypeDefIndex: 9983
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders
{
    public abstract class ModelFleetOrder
    {
        // ---- Fields ----
        private int <AvailableCredits>k__BackingField; // 0x10
        public float Priority; // 0x14
        private int <Id>k__BackingField; // 0x18
        private FleetOrderCompletionMode <CompletionMode>k__BackingField; // 0x1C
        private bool <AllowCombatInterception>k__BackingField; // 0x20
        private FleetOrderCloakPreference <CloakPreference>k__BackingField; // 0x24
        private int <MaxJumpDistance>k__BackingField; // 0x28
        private bool <AllowTimeout>k__BackingField; // 0x2C
        private float <TimeoutTime>k__BackingField; // 0x30
        private float <MaxDuration>k__BackingField; // 0x34
        private bool <Notifications>k__BackingField; // 0x38

        // ---- Methods ----

        // RVA: 0x1E5F31C Offset: 0x1E5F31C
        public int get_AvailableCredits()
        {
            return this.<AvailableCredits>k__BackingField;
        }

        // RVA: 0x1E5F324 Offset: 0x1E5F324
        public void set_AvailableCredits(int value)
        {
            this.<AvailableCredits>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5F32C Offset: 0x1E5F32C
        public int get_Id()
        {
            return this.<Id>k__BackingField;
        }

        // RVA: 0x1E5F334 Offset: 0x1E5F334
        public void set_Id(int value)
        {
            this.<Id>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5F33C Offset: 0x1E5F33C
        public FleetOrderCompletionMode get_CompletionMode()
        {
            return this.<CompletionMode>k__BackingField;
        }

        // RVA: 0x1E5F344 Offset: 0x1E5F344
        public void set_CompletionMode(FleetOrderCompletionMode value)
        {
            this.<CompletionMode>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5F34C Offset: 0x1E5F34C
        public bool get_AllowCombatInterception()
        {
            return this.<AllowCombatInterception>k__BackingField;
        }

        // RVA: 0x1E5F354 Offset: 0x1E5F354
        public void set_AllowCombatInterception(bool value)
        {
            this.<AllowCombatInterception>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5F360 Offset: 0x1E5F360
        public FleetOrderCloakPreference get_CloakPreference()
        {
            return this.<CloakPreference>k__BackingField;
        }

        // RVA: 0x1E5F368 Offset: 0x1E5F368
        public void set_CloakPreference(FleetOrderCloakPreference value)
        {
            this.<CloakPreference>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5F370 Offset: 0x1E5F370
        public int get_MaxJumpDistance()
        {
            return this.<MaxJumpDistance>k__BackingField;
        }

        // RVA: 0x1E5F378 Offset: 0x1E5F378
        public void set_MaxJumpDistance(int value)
        {
            this.<MaxJumpDistance>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5F380 Offset: 0x1E5F380
        public bool get_AllowTimeout()
        {
            return this.<AllowTimeout>k__BackingField;
        }

        // RVA: 0x1E5F388 Offset: 0x1E5F388
        public void set_AllowTimeout(bool value)
        {
            this.<AllowTimeout>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5F394 Offset: 0x1E5F394
        public float get_TimeoutTime()
        {
            return this;
        }

        // RVA: 0x1E5F39C Offset: 0x1E5F39C
        public void set_TimeoutTime(float value)
        {
            this.<TimeoutTime>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5F3A4 Offset: 0x1E5F3A4
        public float get_MaxDuration()
        {
            return this;
        }

        // RVA: 0x1E5F3AC Offset: 0x1E5F3AC
        public void set_MaxDuration(float value)
        {
            this.<MaxDuration>k__BackingField = f0;
            return;
        }

        public abstract FleetOrderType get_OrderType();

        // RVA: 0x1E5F3B4 Offset: 0x1E5F3B4
        public bool get_Notifications()
        {
            return this.<Notifications>k__BackingField;
        }

        // RVA: 0x1E5F3BC Offset: 0x1E5F3BC
        public void set_Notifications(bool value)
        {
            this.<Notifications>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5F3C8 Offset: 0x1E5F3C8
        protected void .ctor()
        {
            this.<AvailableCredits>k__BackingField = -1;
            this.<Notifications>k__BackingField = 1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
