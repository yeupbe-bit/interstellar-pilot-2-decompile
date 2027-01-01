// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9901
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelPerson
    {
        // ---- Fields ----
        private int <Seed>k__BackingField; // 0x10
        private bool <IsMale>k__BackingField; // 0x14
        private bool <IsAutoPilot>k__BackingField; // 0x15
        private ModelNpcPilotSettings <NpcPilotSettings>k__BackingField; // 0x18
        private int <Id>k__BackingField; // 0x20
        private int <GeneratedFirstNameId>k__BackingField; // 0x24
        private int <GeneratedLastNameId>k__BackingField; // 0x28
        private string <CustomName>k__BackingField; // 0x30
        private string <CustomShortName>k__BackingField; // 0x38
        private string <CustomTitle>k__BackingField; // 0x40
        private ModelDialog <Dialog>k__BackingField; // 0x48
        private ModelFaction <Faction>k__BackingField; // 0x50
        private bool <DestroyGameObjectOnKill>k__BackingField; // 0x58
        private int <Kills>k__BackingField; // 0x5C
        private int <Deaths>k__BackingField; // 0x60
        private ModelUnit <CurrentUnit>k__BackingField; // 0x68
        private bool <IsPilot>k__BackingField; // 0x70
        private ModelNpcPilot <NpcPilot>k__BackingField; // 0x78
        private float <Properness>k__BackingField; // 0x80
        private float <Aggression>k__BackingField; // 0x84
        private float <Greed>k__BackingField; // 0x88
        private int <RankId>k__BackingField; // 0x8C
        private int <AvatarProfileId>k__BackingField; // 0x90
        private sbyte <DialogProfileId>k__BackingField; // 0x94

        // ---- Methods ----

        // RVA: 0x1E5B758 Offset: 0x1E5B758
        public int get_Seed()
        {
            return this.<Seed>k__BackingField;
        }

        // RVA: 0x1E5B760 Offset: 0x1E5B760
        public void set_Seed(int value)
        {
            this.<Seed>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5B768 Offset: 0x1E5B768
        public bool get_IsMale()
        {
            return this.<IsMale>k__BackingField;
        }

        // RVA: 0x1E5B770 Offset: 0x1E5B770
        public void set_IsMale(bool value)
        {
            this.<IsMale>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5B77C Offset: 0x1E5B77C
        public bool get_IsAutoPilot()
        {
            return this.<IsAutoPilot>k__BackingField;
        }

        // RVA: 0x1E5B784 Offset: 0x1E5B784
        public void set_IsAutoPilot(bool value)
        {
            this.<IsAutoPilot>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5B790 Offset: 0x1E5B790
        public ModelNpcPilotSettings get_NpcPilotSettings()
        {
            return this.<NpcPilotSettings>k__BackingField;
        }

        // RVA: 0x1E5B798 Offset: 0x1E5B798
        public void set_NpcPilotSettings(ModelNpcPilotSettings value)
        {
            this.<NpcPilotSettings>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1E5B7A0 Offset: 0x1E5B7A0
        public int get_Id()
        {
            return this.<Id>k__BackingField;
        }

        // RVA: 0x1E5B7A8 Offset: 0x1E5B7A8
        public void set_Id(int value)
        {
            this.<Id>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5B7B0 Offset: 0x1E5B7B0
        public int get_GeneratedFirstNameId()
        {
            return this.<GeneratedFirstNameId>k__BackingField;
        }

        // RVA: 0x1E5B7B8 Offset: 0x1E5B7B8
        public void set_GeneratedFirstNameId(int value)
        {
            this.<GeneratedFirstNameId>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5B7C0 Offset: 0x1E5B7C0
        public int get_GeneratedLastNameId()
        {
            return this.<GeneratedLastNameId>k__BackingField;
        }

        // RVA: 0x1E5B7C8 Offset: 0x1E5B7C8
        public void set_GeneratedLastNameId(int value)
        {
            this.<GeneratedLastNameId>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5B7D0 Offset: 0x1E5B7D0
        public string get_CustomName()
        {
            return this.<CustomName>k__BackingField;
        }

        // RVA: 0x1E5B7D8 Offset: 0x1E5B7D8
        public void set_CustomName(string value)
        {
            this.<CustomName>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x30), value); // tail call
            return;
        }

        // RVA: 0x1E5B7E0 Offset: 0x1E5B7E0
        public string get_CustomShortName()
        {
            return this.<CustomShortName>k__BackingField;
        }

        // RVA: 0x1E5B7E8 Offset: 0x1E5B7E8
        public void set_CustomShortName(string value)
        {
            this.<CustomShortName>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x38), value); // tail call
            return;
        }

        // RVA: 0x1E5B7F0 Offset: 0x1E5B7F0
        public string get_CustomTitle()
        {
            return this.<CustomTitle>k__BackingField;
        }

        // RVA: 0x1E5B7F8 Offset: 0x1E5B7F8
        public void set_CustomTitle(string value)
        {
            this.<CustomTitle>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x40), value); // tail call
            return;
        }

        // RVA: 0x1E5B800 Offset: 0x1E5B800
        public ModelDialog get_Dialog()
        {
            return this.<Dialog>k__BackingField;
        }

        // RVA: 0x1E5B808 Offset: 0x1E5B808
        public void set_Dialog(ModelDialog value)
        {
            this.<Dialog>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x48), value); // tail call
            return;
        }

        // RVA: 0x1E5B810 Offset: 0x1E5B810
        public ModelFaction get_Faction()
        {
            return this.<Faction>k__BackingField;
        }

        // RVA: 0x1E5B818 Offset: 0x1E5B818
        public void set_Faction(ModelFaction value)
        {
            this.<Faction>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x50), value); // tail call
            return;
        }

        // RVA: 0x1E5B820 Offset: 0x1E5B820
        public bool get_DestroyGameObjectOnKill()
        {
            return this.<DestroyGameObjectOnKill>k__BackingField;
        }

        // RVA: 0x1E5B828 Offset: 0x1E5B828
        public void set_DestroyGameObjectOnKill(bool value)
        {
            this.<DestroyGameObjectOnKill>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5B834 Offset: 0x1E5B834
        public int get_Kills()
        {
            return this.<Kills>k__BackingField;
        }

        // RVA: 0x1E5B83C Offset: 0x1E5B83C
        public void set_Kills(int value)
        {
            this.<Kills>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5B844 Offset: 0x1E5B844
        public int get_Deaths()
        {
            return this.<Deaths>k__BackingField;
        }

        // RVA: 0x1E5B84C Offset: 0x1E5B84C
        public void set_Deaths(int value)
        {
            this.<Deaths>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5B854 Offset: 0x1E5B854
        public ModelUnit get_CurrentUnit()
        {
            return this.<CurrentUnit>k__BackingField;
        }

        // RVA: 0x1E5B85C Offset: 0x1E5B85C
        public void set_CurrentUnit(ModelUnit value)
        {
            this.<CurrentUnit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x68), value); // tail call
            return;
        }

        // RVA: 0x1E5B864 Offset: 0x1E5B864
        public bool get_IsPilot()
        {
            return this.<IsPilot>k__BackingField;
        }

        // RVA: 0x1E5B86C Offset: 0x1E5B86C
        public void set_IsPilot(bool value)
        {
            this.<IsPilot>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5B878 Offset: 0x1E5B878
        public ModelNpcPilot get_NpcPilot()
        {
            return this.<NpcPilot>k__BackingField;
        }

        // RVA: 0x1E5B880 Offset: 0x1E5B880
        public void set_NpcPilot(ModelNpcPilot value)
        {
            this.<NpcPilot>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x78), value); // tail call
            return;
        }

        // RVA: 0x1E5B888 Offset: 0x1E5B888
        public float get_Properness()
        {
            return this;
        }

        // RVA: 0x1E5B890 Offset: 0x1E5B890
        public void set_Properness(float value)
        {
            this.<Properness>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5B898 Offset: 0x1E5B898
        public float get_Aggression()
        {
            return this;
        }

        // RVA: 0x1E5B8A0 Offset: 0x1E5B8A0
        public void set_Aggression(float value)
        {
            this.<Aggression>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5B8A8 Offset: 0x1E5B8A8
        public float get_Greed()
        {
            return this;
        }

        // RVA: 0x1E5B8B0 Offset: 0x1E5B8B0
        public void set_Greed(float value)
        {
            this.<Greed>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5B8B8 Offset: 0x1E5B8B8
        public int get_RankId()
        {
            return this.<RankId>k__BackingField;
        }

        // RVA: 0x1E5B8C0 Offset: 0x1E5B8C0
        public void set_RankId(int value)
        {
            this.<RankId>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5B8C8 Offset: 0x1E5B8C8
        public int get_AvatarProfileId()
        {
            return this.<AvatarProfileId>k__BackingField;
        }

        // RVA: 0x1E5B8D0 Offset: 0x1E5B8D0
        public void set_AvatarProfileId(int value)
        {
            this.<AvatarProfileId>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5B8D8 Offset: 0x1E5B8D8
        public sbyte get_DialogProfileId()
        {
            return this.<DialogProfileId>k__BackingField;
        }

        // RVA: 0x1E5B8E0 Offset: 0x1E5B8E0
        public void set_DialogProfileId(sbyte value)
        {
            this.<DialogProfileId>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5B8E8 Offset: 0x1E5B8E8
        public void .ctor()
        {
            this.<GeneratedFirstNameId>k__BackingField = f0;
            this.<DestroyGameObjectOnKill>k__BackingField = 1;
            this.<Properness>k__BackingField = f1;
            this.<Greed>k__BackingField = 0x3f000000;
            this.<RankId>k__BackingField = -1;
            this.<DialogProfileId>k__BackingField = -1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
