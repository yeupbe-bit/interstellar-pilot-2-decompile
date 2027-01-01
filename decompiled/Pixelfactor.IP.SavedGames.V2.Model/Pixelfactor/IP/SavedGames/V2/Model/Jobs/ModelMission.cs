// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Jobs
// TypeDefIndex: 9968
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Jobs
{
    public class ModelMission
    {
        // ---- Fields ----
        private readonly MissionType <MissionType>k__BackingField; // 0x10
        private int <Id>k__BackingField; // 0x14
        private string <Title>k__BackingField; // 0x18
        private bool <IsPrimary>k__BackingField; // 0x20
        private bool <NotificationsEnabled>k__BackingField; // 0x21
        private int <StageIndex>k__BackingField; // 0x24
        private bool <IsActive>k__BackingField; // 0x28
        private bool <IsFinished>k__BackingField; // 0x29
        private bool <CompletionSuccess>k__BackingField; // 0x2A
        private bool <ShowInJournal>k__BackingField; // 0x2B
        private ModelFaction <OwnerFaction>k__BackingField; // 0x30
        private ModelFaction <MissionGiverFaction>k__BackingField; // 0x38
        private float <CompletionOpinionChange>k__BackingField; // 0x40
        private float <FailureOpinionChange>k__BackingField; // 0x44
        private double <StartTime>k__BackingField; // 0x48
        private int <RewardCredits>k__BackingField; // 0x50
        private int <ProfitCredits>k__BackingField; // 0x54
        private List<ModelMissionObjective> <Objectives>k__BackingField; // 0x58
        private List<ModelMissionStage> <Stages>k__BackingField; // 0x60

        // ---- Methods ----

        // RVA: 0x1E5DCD4 Offset: 0x1E5DCD4
        public virtual MissionType get_MissionType()
        {
            return this.<MissionType>k__BackingField;
        }

        // RVA: 0x1E5DCDC Offset: 0x1E5DCDC
        public int get_Id()
        {
            return this.<Id>k__BackingField;
        }

        // RVA: 0x1E5DCE4 Offset: 0x1E5DCE4
        public void set_Id(int value)
        {
            this.<Id>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5DCEC Offset: 0x1E5DCEC
        public string get_Title()
        {
            return this.<Title>k__BackingField;
        }

        // RVA: 0x1E5DCF4 Offset: 0x1E5DCF4
        public void set_Title(string value)
        {
            this.<Title>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1E5DCFC Offset: 0x1E5DCFC
        public bool get_IsPrimary()
        {
            return this.<IsPrimary>k__BackingField;
        }

        // RVA: 0x1E5DD04 Offset: 0x1E5DD04
        public void set_IsPrimary(bool value)
        {
            this.<IsPrimary>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5DD10 Offset: 0x1E5DD10
        public bool get_NotificationsEnabled()
        {
            return this.<NotificationsEnabled>k__BackingField;
        }

        // RVA: 0x1E5DD18 Offset: 0x1E5DD18
        public void set_NotificationsEnabled(bool value)
        {
            this.<NotificationsEnabled>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5DD24 Offset: 0x1E5DD24
        public int get_StageIndex()
        {
            return this.<StageIndex>k__BackingField;
        }

        // RVA: 0x1E5DD2C Offset: 0x1E5DD2C
        public void set_StageIndex(int value)
        {
            this.<StageIndex>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5DD34 Offset: 0x1E5DD34
        public bool get_IsActive()
        {
            return this.<IsActive>k__BackingField;
        }

        // RVA: 0x1E5DD3C Offset: 0x1E5DD3C
        public void set_IsActive(bool value)
        {
            this.<IsActive>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5DD48 Offset: 0x1E5DD48
        public bool get_IsFinished()
        {
            return this.<IsFinished>k__BackingField;
        }

        // RVA: 0x1E5DD50 Offset: 0x1E5DD50
        public void set_IsFinished(bool value)
        {
            this.<IsFinished>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5DD5C Offset: 0x1E5DD5C
        public bool get_CompletionSuccess()
        {
            return this.<CompletionSuccess>k__BackingField;
        }

        // RVA: 0x1E5DD64 Offset: 0x1E5DD64
        public void set_CompletionSuccess(bool value)
        {
            this.<CompletionSuccess>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5DD70 Offset: 0x1E5DD70
        public bool get_ShowInJournal()
        {
            return this.<ShowInJournal>k__BackingField;
        }

        // RVA: 0x1E5DD78 Offset: 0x1E5DD78
        public void set_ShowInJournal(bool value)
        {
            this.<ShowInJournal>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5DD84 Offset: 0x1E5DD84
        public ModelFaction get_OwnerFaction()
        {
            return this.<OwnerFaction>k__BackingField;
        }

        // RVA: 0x1E5DD8C Offset: 0x1E5DD8C
        public void set_OwnerFaction(ModelFaction value)
        {
            this.<OwnerFaction>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x30), value); // tail call
            return;
        }

        // RVA: 0x1E5DD94 Offset: 0x1E5DD94
        public ModelFaction get_MissionGiverFaction()
        {
            return this.<MissionGiverFaction>k__BackingField;
        }

        // RVA: 0x1E5DD9C Offset: 0x1E5DD9C
        public void set_MissionGiverFaction(ModelFaction value)
        {
            this.<MissionGiverFaction>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x38), value); // tail call
            return;
        }

        // RVA: 0x1E5DDA4 Offset: 0x1E5DDA4
        public float get_CompletionOpinionChange()
        {
            return this;
        }

        // RVA: 0x1E5DDAC Offset: 0x1E5DDAC
        public void set_CompletionOpinionChange(float value)
        {
            this.<CompletionOpinionChange>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5DDB4 Offset: 0x1E5DDB4
        public float get_FailureOpinionChange()
        {
            return this;
        }

        // RVA: 0x1E5DDBC Offset: 0x1E5DDBC
        public void set_FailureOpinionChange(float value)
        {
            this.<FailureOpinionChange>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5DDC4 Offset: 0x1E5DDC4
        public double get_StartTime()
        {
            return this;
        }

        // RVA: 0x1E5DDCC Offset: 0x1E5DDCC
        public void set_StartTime(double value)
        {
            this.<StartTime>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5DDD4 Offset: 0x1E5DDD4
        public int get_RewardCredits()
        {
            return this.<RewardCredits>k__BackingField;
        }

        // RVA: 0x1E5DDDC Offset: 0x1E5DDDC
        public void set_RewardCredits(int value)
        {
            this.<RewardCredits>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5DDE4 Offset: 0x1E5DDE4
        public int get_ProfitCredits()
        {
            return this.<ProfitCredits>k__BackingField;
        }

        // RVA: 0x1E5DDEC Offset: 0x1E5DDEC
        public void set_ProfitCredits(int value)
        {
            this.<ProfitCredits>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5DDF4 Offset: 0x1E5DDF4
        public List<ModelMissionObjective> get_Objectives()
        {
            return this.<Objectives>k__BackingField;
        }

        // RVA: 0x1E5DDFC Offset: 0x1E5DDFC
        public void set_Objectives(List<ModelMissionObjective> value)
        {
            this.<Objectives>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x58), value); // tail call
            return;
        }

        // RVA: 0x1E5DE04 Offset: 0x1E5DE04
        public List<ModelMissionStage> get_Stages()
        {
            return this.<Stages>k__BackingField;
        }

        // RVA: 0x1E5DE0C Offset: 0x1E5DE0C
        public void set_Stages(List<ModelMissionStage> value)
        {
            this.<Stages>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x60), value); // tail call
            return;
        }

        // RVA: 0x1E5DE14 Offset: 0x1E5DE14
        public void .ctor()
        {
            if ((*(0x3B0A3C5) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<ModelMissionObjective>));
                goto L_1E5DE6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelMissionStage>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelMissionObjective>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelMissionStage>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelMissionObjective>));
            *(0x3B0A3C5) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<ModelMissionObjective>));
            L_1E5DE6C:
            this.<NotificationsEnabled>k__BackingField = 1;
            this.<ProfitCredits>k__BackingField = -1;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1E5DEF8;
            System.Collections.Generic.List<object>.ctor(x0);
            this.<Objectives>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x58), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ModelMissionStage>));
            if (x0 == 0) goto L_1E5DEF8;
            System.Collections.Generic.List<object>.ctor(x0);
            this.<Stages>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x60), x0);
            System.Object.ctor(this); // tail call
            return;
            L_1E5DEF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
