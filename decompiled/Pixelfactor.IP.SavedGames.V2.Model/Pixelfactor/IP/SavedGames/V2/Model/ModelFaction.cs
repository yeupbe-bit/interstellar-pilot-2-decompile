// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9879
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelFaction
    {
        // ---- Fields ----
        private int <Id>k__BackingField; // 0x10
        private ModelSector <HomeSector>k__BackingField; // 0x18
        private Nullable<Vec3> <HomeSectorPosition>k__BackingField; // 0x20
        private int <GeneratedNameId>k__BackingField; // 0x30
        private int <GeneratedSuffixId>k__BackingField; // 0x34
        private string <CustomName>k__BackingField; // 0x38
        private string <CustomShortName>k__BackingField; // 0x40
        private int <Credits>k__BackingField; // 0x48
        private string <Description>k__BackingField; // 0x50
        private bool <IsCivilian>k__BackingField; // 0x58
        private FactionType <FactionType>k__BackingField; // 0x5C
        private float <Aggression>k__BackingField; // 0x60
        private float <Virtue>k__BackingField; // 0x64
        private float <Greed>k__BackingField; // 0x68
        private float <Cooperation>k__BackingField; // 0x6C
        private float <TradeEfficiency>k__BackingField; // 0x70
        private bool <DynamicRelations>k__BackingField; // 0x74
        private bool <ShowJobBoards>k__BackingField; // 0x75
        private bool <CreateJobs>k__BackingField; // 0x76
        private float <RequisitionPointMultiplier>k__BackingField; // 0x78
        private bool <DestroyWhenNoUnits>k__BackingField; // 0x7C
        private float <MinNpcCombatEfficiency>k__BackingField; // 0x80
        private float <MaxNpcCombatEfficiency>k__BackingField; // 0x84
        private int <AdditionalRpProvision>k__BackingField; // 0x88
        private bool <TradeIllegalGoods>k__BackingField; // 0x8C
        private double <SpawnTime>k__BackingField; // 0x90
        private long <HighestEverNetWorth>k__BackingField; // 0x98
        private ModelFactionCustomSettings <CustomSettings>k__BackingField; // 0xA0
        private ModelFactionStats <Stats>k__BackingField; // 0xA8
        private List<ModelSector> <AutopilotExcludedSectors>k__BackingField; // 0xB0
        private ModelFactionIntel <Intel>k__BackingField; // 0xB8
        private ModelFactionRelationData <Relations>k__BackingField; // 0xC0
        private List<ModelFactionRecentDamageItem> <RecentDamageItems>k__BackingField; // 0xC8
        private ModelFactionOpinionData <Opinions>k__BackingField; // 0xD0
        private ModelPerson <Leader>k__BackingField; // 0xD8
        private ModelFactionAI <FactionAI>k__BackingField; // 0xE0
        private ModelFactionBountyBoard <BountyBoard>k__BackingField; // 0xE8
        private List<ModelFactionTransaction> <Transactions>k__BackingField; // 0xF0
        private int <RankingSystemId>k__BackingField; // 0xF8
        private int <PreferredFormationId>k__BackingField; // 0xFC
        private List<byte> <AvatarProfileIds>k__BackingField; // 0x100

        // ---- Methods ----

        // RVA: 0x1E59FAC Offset: 0x1E59FAC
        public int get_Id()
        {
            return this.<Id>k__BackingField;
        }

        // RVA: 0x1E59FB4 Offset: 0x1E59FB4
        public void set_Id(int value)
        {
            this.<Id>k__BackingField = value;
            return;
        }

        // RVA: 0x1E59FBC Offset: 0x1E59FBC
        public ModelSector get_HomeSector()
        {
            return this.<HomeSector>k__BackingField;
        }

        // RVA: 0x1E59FC4 Offset: 0x1E59FC4
        public void set_HomeSector(ModelSector value)
        {
            this.<HomeSector>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1E59FCC Offset: 0x1E59FCC
        public Nullable<Vec3> get_HomeSectorPosition()
        {
            return this.<HomeSectorPosition>k__BackingField;
        }

        // RVA: 0x1E59FD8 Offset: 0x1E59FD8
        public void set_HomeSectorPosition(Nullable<Vec3> value)
        {
            this.<HomeSectorPosition>k__BackingField = value;
            MEM64(this + 0x28) = x2;
            return;
        }

        // RVA: 0x1E59FE0 Offset: 0x1E59FE0
        public int get_GeneratedNameId()
        {
            return this.<GeneratedNameId>k__BackingField;
        }

        // RVA: 0x1E59FE8 Offset: 0x1E59FE8
        public void set_GeneratedNameId(int value)
        {
            this.<GeneratedNameId>k__BackingField = value;
            return;
        }

        // RVA: 0x1E59FF0 Offset: 0x1E59FF0
        public int get_GeneratedSuffixId()
        {
            return this.<GeneratedSuffixId>k__BackingField;
        }

        // RVA: 0x1E59FF8 Offset: 0x1E59FF8
        public void set_GeneratedSuffixId(int value)
        {
            this.<GeneratedSuffixId>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5A000 Offset: 0x1E5A000
        public string get_CustomName()
        {
            return this.<CustomName>k__BackingField;
        }

        // RVA: 0x1E5A008 Offset: 0x1E5A008
        public void set_CustomName(string value)
        {
            this.<CustomName>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x38), value); // tail call
            return;
        }

        // RVA: 0x1E5A010 Offset: 0x1E5A010
        public string get_CustomShortName()
        {
            return this.<CustomShortName>k__BackingField;
        }

        // RVA: 0x1E5A018 Offset: 0x1E5A018
        public void set_CustomShortName(string value)
        {
            this.<CustomShortName>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x40), value); // tail call
            return;
        }

        // RVA: 0x1E5A020 Offset: 0x1E5A020
        public int get_Credits()
        {
            return this.<Credits>k__BackingField;
        }

        // RVA: 0x1E5A028 Offset: 0x1E5A028
        public void set_Credits(int value)
        {
            this.<Credits>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5A030 Offset: 0x1E5A030
        public string get_Description()
        {
            return this.<Description>k__BackingField;
        }

        // RVA: 0x1E5A038 Offset: 0x1E5A038
        public void set_Description(string value)
        {
            this.<Description>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x50), value); // tail call
            return;
        }

        // RVA: 0x1E5A040 Offset: 0x1E5A040
        public bool get_IsCivilian()
        {
            return this.<IsCivilian>k__BackingField;
        }

        // RVA: 0x1E5A048 Offset: 0x1E5A048
        public void set_IsCivilian(bool value)
        {
            this.<IsCivilian>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5A054 Offset: 0x1E5A054
        public FactionType get_FactionType()
        {
            return this.<FactionType>k__BackingField;
        }

        // RVA: 0x1E5A05C Offset: 0x1E5A05C
        public void set_FactionType(FactionType value)
        {
            this.<FactionType>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5A064 Offset: 0x1E5A064
        public float get_Aggression()
        {
            return this;
        }

        // RVA: 0x1E5A06C Offset: 0x1E5A06C
        public void set_Aggression(float value)
        {
            this.<Aggression>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5A074 Offset: 0x1E5A074
        public float get_Virtue()
        {
            return this;
        }

        // RVA: 0x1E5A07C Offset: 0x1E5A07C
        public void set_Virtue(float value)
        {
            this.<Virtue>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5A084 Offset: 0x1E5A084
        public float get_Greed()
        {
            return this;
        }

        // RVA: 0x1E5A08C Offset: 0x1E5A08C
        public void set_Greed(float value)
        {
            this.<Greed>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5A094 Offset: 0x1E5A094
        public float get_Cooperation()
        {
            return this;
        }

        // RVA: 0x1E5A09C Offset: 0x1E5A09C
        public void set_Cooperation(float value)
        {
            this.<Cooperation>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5A0A4 Offset: 0x1E5A0A4
        public float get_TradeEfficiency()
        {
            return this;
        }

        // RVA: 0x1E5A0AC Offset: 0x1E5A0AC
        public void set_TradeEfficiency(float value)
        {
            this.<TradeEfficiency>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5A0B4 Offset: 0x1E5A0B4
        public bool get_DynamicRelations()
        {
            return this.<DynamicRelations>k__BackingField;
        }

        // RVA: 0x1E5A0BC Offset: 0x1E5A0BC
        public void set_DynamicRelations(bool value)
        {
            this.<DynamicRelations>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5A0C8 Offset: 0x1E5A0C8
        public bool get_ShowJobBoards()
        {
            return this.<ShowJobBoards>k__BackingField;
        }

        // RVA: 0x1E5A0D0 Offset: 0x1E5A0D0
        public void set_ShowJobBoards(bool value)
        {
            this.<ShowJobBoards>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5A0DC Offset: 0x1E5A0DC
        public bool get_CreateJobs()
        {
            return this.<CreateJobs>k__BackingField;
        }

        // RVA: 0x1E5A0E4 Offset: 0x1E5A0E4
        public void set_CreateJobs(bool value)
        {
            this.<CreateJobs>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5A0F0 Offset: 0x1E5A0F0
        public float get_RequisitionPointMultiplier()
        {
            return this;
        }

        // RVA: 0x1E5A0F8 Offset: 0x1E5A0F8
        public void set_RequisitionPointMultiplier(float value)
        {
            this.<RequisitionPointMultiplier>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5A100 Offset: 0x1E5A100
        public bool get_DestroyWhenNoUnits()
        {
            return this.<DestroyWhenNoUnits>k__BackingField;
        }

        // RVA: 0x1E5A108 Offset: 0x1E5A108
        public void set_DestroyWhenNoUnits(bool value)
        {
            this.<DestroyWhenNoUnits>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5A114 Offset: 0x1E5A114
        public float get_MinNpcCombatEfficiency()
        {
            return this;
        }

        // RVA: 0x1E5A11C Offset: 0x1E5A11C
        public void set_MinNpcCombatEfficiency(float value)
        {
            this.<MinNpcCombatEfficiency>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5A124 Offset: 0x1E5A124
        public float get_MaxNpcCombatEfficiency()
        {
            return this;
        }

        // RVA: 0x1E5A12C Offset: 0x1E5A12C
        public void set_MaxNpcCombatEfficiency(float value)
        {
            this.<MaxNpcCombatEfficiency>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5A134 Offset: 0x1E5A134
        public int get_AdditionalRpProvision()
        {
            return this.<AdditionalRpProvision>k__BackingField;
        }

        // RVA: 0x1E5A13C Offset: 0x1E5A13C
        public void set_AdditionalRpProvision(int value)
        {
            this.<AdditionalRpProvision>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5A144 Offset: 0x1E5A144
        public bool get_TradeIllegalGoods()
        {
            return this.<TradeIllegalGoods>k__BackingField;
        }

        // RVA: 0x1E5A14C Offset: 0x1E5A14C
        public void set_TradeIllegalGoods(bool value)
        {
            this.<TradeIllegalGoods>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5A158 Offset: 0x1E5A158
        public double get_SpawnTime()
        {
            return this;
        }

        // RVA: 0x1E5A160 Offset: 0x1E5A160
        public void set_SpawnTime(double value)
        {
            this.<SpawnTime>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5A168 Offset: 0x1E5A168
        public long get_HighestEverNetWorth()
        {
            return this.<HighestEverNetWorth>k__BackingField;
        }

        // RVA: 0x1E5A170 Offset: 0x1E5A170
        public void set_HighestEverNetWorth(long value)
        {
            this.<HighestEverNetWorth>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5A178 Offset: 0x1E5A178
        public ModelFactionCustomSettings get_CustomSettings()
        {
            return this.<CustomSettings>k__BackingField;
        }

        // RVA: 0x1E5A180 Offset: 0x1E5A180
        public void set_CustomSettings(ModelFactionCustomSettings value)
        {
            this.<CustomSettings>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0xA0), value); // tail call
            return;
        }

        // RVA: 0x1E5A188 Offset: 0x1E5A188
        public ModelFactionStats get_Stats()
        {
            return this.<Stats>k__BackingField;
        }

        // RVA: 0x1E5A190 Offset: 0x1E5A190
        public void set_Stats(ModelFactionStats value)
        {
            this.<Stats>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0xA8), value); // tail call
            return;
        }

        // RVA: 0x1E5A198 Offset: 0x1E5A198
        public List<ModelSector> get_AutopilotExcludedSectors()
        {
            return this.<AutopilotExcludedSectors>k__BackingField;
        }

        // RVA: 0x1E5A1A0 Offset: 0x1E5A1A0
        public void set_AutopilotExcludedSectors(List<ModelSector> value)
        {
            this.<AutopilotExcludedSectors>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0xB0), value); // tail call
            return;
        }

        // RVA: 0x1E5A1A8 Offset: 0x1E5A1A8
        public ModelFactionIntel get_Intel()
        {
            return this.<Intel>k__BackingField;
        }

        // RVA: 0x1E5A1B0 Offset: 0x1E5A1B0
        public void set_Intel(ModelFactionIntel value)
        {
            this.<Intel>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0xB8), value); // tail call
            return;
        }

        // RVA: 0x1E5A1B8 Offset: 0x1E5A1B8
        public ModelFactionRelationData get_Relations()
        {
            return this.<Relations>k__BackingField;
        }

        // RVA: 0x1E5A1C0 Offset: 0x1E5A1C0
        public void set_Relations(ModelFactionRelationData value)
        {
            this.<Relations>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0xC0), value); // tail call
            return;
        }

        // RVA: 0x1E5A1C8 Offset: 0x1E5A1C8
        public List<ModelFactionRecentDamageItem> get_RecentDamageItems()
        {
            return this.<RecentDamageItems>k__BackingField;
        }

        // RVA: 0x1E5A1D0 Offset: 0x1E5A1D0
        public void set_RecentDamageItems(List<ModelFactionRecentDamageItem> value)
        {
            this.<RecentDamageItems>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0xC8), value); // tail call
            return;
        }

        // RVA: 0x1E5A1D8 Offset: 0x1E5A1D8
        public ModelFactionOpinionData get_Opinions()
        {
            return this.<Opinions>k__BackingField;
        }

        // RVA: 0x1E5A1E0 Offset: 0x1E5A1E0
        public void set_Opinions(ModelFactionOpinionData value)
        {
            this.<Opinions>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0xD0), value); // tail call
            return;
        }

        // RVA: 0x1E5A1E8 Offset: 0x1E5A1E8
        public ModelPerson get_Leader()
        {
            return this.<Leader>k__BackingField;
        }

        // RVA: 0x1E5A1F0 Offset: 0x1E5A1F0
        public void set_Leader(ModelPerson value)
        {
            this.<Leader>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0xD8), value); // tail call
            return;
        }

        // RVA: 0x1E5A1F8 Offset: 0x1E5A1F8
        public ModelFactionAI get_FactionAI()
        {
            return this.<FactionAI>k__BackingField;
        }

        // RVA: 0x1E5A200 Offset: 0x1E5A200
        public void set_FactionAI(ModelFactionAI value)
        {
            this.<FactionAI>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0xE0), value); // tail call
            return;
        }

        // RVA: 0x1E5A208 Offset: 0x1E5A208
        public ModelFactionBountyBoard get_BountyBoard()
        {
            return this.<BountyBoard>k__BackingField;
        }

        // RVA: 0x1E5A210 Offset: 0x1E5A210
        public void set_BountyBoard(ModelFactionBountyBoard value)
        {
            this.<BountyBoard>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0xE8), value); // tail call
            return;
        }

        // RVA: 0x1E5A218 Offset: 0x1E5A218
        public List<ModelFactionTransaction> get_Transactions()
        {
            return this.<Transactions>k__BackingField;
        }

        // RVA: 0x1E5A220 Offset: 0x1E5A220
        public void set_Transactions(List<ModelFactionTransaction> value)
        {
            this.<Transactions>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0xF0), value); // tail call
            return;
        }

        // RVA: 0x1E5A228 Offset: 0x1E5A228
        public int get_RankingSystemId()
        {
            return this.<RankingSystemId>k__BackingField;
        }

        // RVA: 0x1E5A230 Offset: 0x1E5A230
        public void set_RankingSystemId(int value)
        {
            this.<RankingSystemId>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5A238 Offset: 0x1E5A238
        public int get_PreferredFormationId()
        {
            return this.<PreferredFormationId>k__BackingField;
        }

        // RVA: 0x1E5A240 Offset: 0x1E5A240
        public void set_PreferredFormationId(int value)
        {
            this.<PreferredFormationId>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5A248 Offset: 0x1E5A248
        public List<byte> get_AvatarProfileIds()
        {
            return this.<AvatarProfileIds>k__BackingField;
        }

        // RVA: 0x1E5A250 Offset: 0x1E5A250
        public void set_AvatarProfileIds(List<byte> value)
        {
            this.<AvatarProfileIds>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x100), value); // tail call
            return;
        }

        // RVA: 0x1E5A260 Offset: 0x1E5A260
        public void .ctor()
        {
            if ((*(0x3B0A3B2) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<ModelSector>));
                goto L_1E5A2F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionRecentDamageItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionTransaction>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSector>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelFactionTransaction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelSector>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelFactionRecentDamageItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionIntel));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionOpinionData));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRelationData));
            *(0x3B0A3B2) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<ModelSector>));
            L_1E5A2F4:
            this.<GeneratedNameId>k__BackingField = f1;
            this.<MinNpcCombatEfficiency>k__BackingField = *(0x2B41EF0);
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1E5A454;
            System.Collections.Generic.List<object>.ctor(x0);
            this.<AutopilotExcludedSectors>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0xB0), x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionIntel));
            if (x0 == 0) goto L_1E5A454;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionIntel.ctor(x0);
            this.<Intel>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0xB8), x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRelationData));
            if (x0 == 0) goto L_1E5A454;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRelationData.ctor(x0);
            this.<Relations>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0xC0), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ModelFactionRecentDamageItem>));
            if (x0 == 0) goto L_1E5A454;
            System.Collections.Generic.List<object>.ctor(x0);
            this.<RecentDamageItems>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0xC8), x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionOpinionData));
            if (x0 == 0) goto L_1E5A454;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionOpinionData.ctor(x0);
            this.<Opinions>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0xD0), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ModelFactionTransaction>));
            if (x0 == 0) goto L_1E5A454;
            System.Collections.Generic.List<object>.ctor(x0);
            this.<Transactions>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0xF0), x0);
            this.<RankingSystemId>k__BackingField = f0;
            System.Object.ctor(this); // tail call
            return;
            L_1E5A454:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
