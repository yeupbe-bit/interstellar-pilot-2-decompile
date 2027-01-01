// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Jobs
// TypeDefIndex: 9967
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Jobs
{
    public class ModelJob
    {
        // ---- Fields ----
        private int <Id>k__BackingField; // 0x10
        private double <ExpiryTime>k__BackingField; // 0x18
        private int <RewardCredits>k__BackingField; // 0x20
        private int <ProfitCredits>k__BackingField; // 0x24
        private ModelFaction <Faction>k__BackingField; // 0x28
        private ModelUnit <Unit>k__BackingField; // 0x30

        // ---- Methods ----

        // RVA: 0x1E5DC64 Offset: 0x1E5DC64
        public int get_Id()
        {
            return this.<Id>k__BackingField;
        }

        // RVA: 0x1E5DC6C Offset: 0x1E5DC6C
        public void set_Id(int value)
        {
            this.<Id>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5DC74 Offset: 0x1E5DC74
        public double get_ExpiryTime()
        {
            return this;
        }

        // RVA: 0x1E5DC7C Offset: 0x1E5DC7C
        public void set_ExpiryTime(double value)
        {
            this.<ExpiryTime>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5DC84 Offset: 0x1E5DC84
        public int get_RewardCredits()
        {
            return this.<RewardCredits>k__BackingField;
        }

        // RVA: 0x1E5DC8C Offset: 0x1E5DC8C
        public void set_RewardCredits(int value)
        {
            this.<RewardCredits>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5DC94 Offset: 0x1E5DC94
        public int get_ProfitCredits()
        {
            return this.<ProfitCredits>k__BackingField;
        }

        // RVA: 0x1E5DC9C Offset: 0x1E5DC9C
        public void set_ProfitCredits(int value)
        {
            this.<ProfitCredits>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5DCA4 Offset: 0x1E5DCA4
        public ModelFaction get_Faction()
        {
            return this.<Faction>k__BackingField;
        }

        // RVA: 0x1E5DCAC Offset: 0x1E5DCAC
        public void set_Faction(ModelFaction value)
        {
            this.<Faction>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x28), value); // tail call
            return;
        }

        // RVA: 0x1E5DCB4 Offset: 0x1E5DCB4
        public ModelUnit get_Unit()
        {
            return this.<Unit>k__BackingField;
        }

        // RVA: 0x1E5DCBC Offset: 0x1E5DCBC
        public void set_Unit(ModelUnit value)
        {
            this.<Unit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x30), value); // tail call
            return;
        }

        // RVA: 0x1E5DCC4 Offset: 0x1E5DCC4
        public virtual JobType get_JobType()
        {
            return -1;
        }

        // RVA: 0x1E5DCCC Offset: 0x1E5DCCC
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
