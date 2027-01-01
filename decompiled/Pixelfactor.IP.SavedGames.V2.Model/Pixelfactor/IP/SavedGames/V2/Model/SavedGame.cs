// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9929
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class SavedGame : ISavedGame
    {
        // ---- Fields ----
        private ModelHeader <Header>k__BackingField; // 0x10
        private string <MissionLog>k__BackingField; // 0x18
        private readonly List<ModelPerson> <People>k__BackingField; // 0x20
        private readonly List<ModelSector> <Sectors>k__BackingField; // 0x28
        private readonly List<ModelFaction> <Factions>k__BackingField; // 0x30
        private readonly List<ModelSectorPatrolPath> <PatrolPaths>k__BackingField; // 0x38
        private readonly List<ModelUnit> <Units>k__BackingField; // 0x40
        private readonly List<ModelFleet> <Fleets>k__BackingField; // 0x48
        private readonly List<ModelFleetSpawner> <FleetSpawners>k__BackingField; // 0x50
        private ModelPlayer <Player>k__BackingField; // 0x58
        private readonly List<ModelMission> <Missions>k__BackingField; // 0x60
        private ModelUnit <CurrentHudTarget>k__BackingField; // 0x68
        private ModelScenarioData <ScenarioData>k__BackingField; // 0x70
        private readonly List<ModelMoon> <Moons>k__BackingField; // 0x78
        private ModelSeedOptions <SeedOptions>k__BackingField; // 0x80
        private List<ModelTriggerGroup> <TriggerGroups>k__BackingField; // 0x88
        private ModelEngineData <EngineData>k__BackingField; // 0x90
        public List<ModelDitchedUnit> DitchedUnitsToBeCleanedUp; // 0x98
        private List<ModelPlayerUnitFleetSettings> <PlayerUnitFleetSettingItems>k__BackingField; // 0xA0
        private ModelPlayerFleetSettingsCombined <PlayerDefaultFleetSettings>k__BackingField; // 0xA8
        private List<ModelTractorerDataItem> <TractorerDataItems>k__BackingField; // 0xB0
        private List<ModelClaim> <Claims>k__BackingField; // 0xB8
        private List<ModelDialog> <Dialog>k__BackingField; // 0xC0

        // ---- Methods ----

        // RVA: 0x1E5C964 Offset: 0x1E5C964
        public ModelHeader get_Header()
        {
            return this.<Header>k__BackingField;
        }

        // RVA: 0x1E5C96C Offset: 0x1E5C96C
        public void set_Header(ModelHeader value)
        {
            this.<Header>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x1E5C974 Offset: 0x1E5C974
        public string get_MissionLog()
        {
            return this.<MissionLog>k__BackingField;
        }

        // RVA: 0x1E5C97C Offset: 0x1E5C97C
        public void set_MissionLog(string value)
        {
            this.<MissionLog>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1E5C984 Offset: 0x1E5C984
        public List<ModelPerson> get_People()
        {
            return this.<People>k__BackingField;
        }

        // RVA: 0x1E5C98C Offset: 0x1E5C98C
        public List<ModelSector> get_Sectors()
        {
            return this.<Sectors>k__BackingField;
        }

        // RVA: 0x1E5C994 Offset: 0x1E5C994
        public List<ModelFaction> get_Factions()
        {
            return this.<Factions>k__BackingField;
        }

        // RVA: 0x1E5C99C Offset: 0x1E5C99C
        public List<ModelSectorPatrolPath> get_PatrolPaths()
        {
            return this.<PatrolPaths>k__BackingField;
        }

        // RVA: 0x1E5C9A4 Offset: 0x1E5C9A4
        public List<ModelUnit> get_Units()
        {
            return this.<Units>k__BackingField;
        }

        // RVA: 0x1E5C9AC Offset: 0x1E5C9AC
        public List<ModelFleet> get_Fleets()
        {
            return this.<Fleets>k__BackingField;
        }

        // RVA: 0x1E5C9B4 Offset: 0x1E5C9B4
        public List<ModelFleetSpawner> get_FleetSpawners()
        {
            return this.<FleetSpawners>k__BackingField;
        }

        // RVA: 0x1E5C9BC Offset: 0x1E5C9BC
        public ModelPlayer get_Player()
        {
            return this.<Player>k__BackingField;
        }

        // RVA: 0x1E5C9C4 Offset: 0x1E5C9C4
        public void set_Player(ModelPlayer value)
        {
            this.<Player>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x58), value); // tail call
            return;
        }

        // RVA: 0x1E5C9CC Offset: 0x1E5C9CC
        public List<ModelMission> get_Missions()
        {
            return this.<Missions>k__BackingField;
        }

        // RVA: 0x1E5C9D4 Offset: 0x1E5C9D4
        public ModelUnit get_CurrentHudTarget()
        {
            return this.<CurrentHudTarget>k__BackingField;
        }

        // RVA: 0x1E5C9DC Offset: 0x1E5C9DC
        public void set_CurrentHudTarget(ModelUnit value)
        {
            this.<CurrentHudTarget>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x68), value); // tail call
            return;
        }

        // RVA: 0x1E5C9E4 Offset: 0x1E5C9E4
        public ModelScenarioData get_ScenarioData()
        {
            return this.<ScenarioData>k__BackingField;
        }

        // RVA: 0x1E5C9EC Offset: 0x1E5C9EC
        public void set_ScenarioData(ModelScenarioData value)
        {
            this.<ScenarioData>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x70), value); // tail call
            return;
        }

        // RVA: 0x1E5C9F4 Offset: 0x1E5C9F4
        public List<ModelMoon> get_Moons()
        {
            return this.<Moons>k__BackingField;
        }

        // RVA: 0x1E5C9FC Offset: 0x1E5C9FC
        public ModelSeedOptions get_SeedOptions()
        {
            return this.<SeedOptions>k__BackingField;
        }

        // RVA: 0x1E5CA04 Offset: 0x1E5CA04
        public void set_SeedOptions(ModelSeedOptions value)
        {
            this.<SeedOptions>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x80), value); // tail call
            return;
        }

        // RVA: 0x1E5CA0C Offset: 0x1E5CA0C
        public List<ModelTriggerGroup> get_TriggerGroups()
        {
            return this.<TriggerGroups>k__BackingField;
        }

        // RVA: 0x1E5CA14 Offset: 0x1E5CA14
        public void set_TriggerGroups(List<ModelTriggerGroup> value)
        {
            this.<TriggerGroups>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x88), value); // tail call
            return;
        }

        // RVA: 0x1E5CA1C Offset: 0x1E5CA1C
        public ModelEngineData get_EngineData()
        {
            return this.<EngineData>k__BackingField;
        }

        // RVA: 0x1E5CA24 Offset: 0x1E5CA24
        public void set_EngineData(ModelEngineData value)
        {
            this.<EngineData>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x90), value); // tail call
            return;
        }

        // RVA: 0x1E5CA2C Offset: 0x1E5CA2C
        public List<ModelPlayerUnitFleetSettings> get_PlayerUnitFleetSettingItems()
        {
            return this.<PlayerUnitFleetSettingItems>k__BackingField;
        }

        // RVA: 0x1E5CA34 Offset: 0x1E5CA34
        public void set_PlayerUnitFleetSettingItems(List<ModelPlayerUnitFleetSettings> value)
        {
            this.<PlayerUnitFleetSettingItems>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0xA0), value); // tail call
            return;
        }

        // RVA: 0x1E5CA3C Offset: 0x1E5CA3C
        public ModelPlayerFleetSettingsCombined get_PlayerDefaultFleetSettings()
        {
            return this.<PlayerDefaultFleetSettings>k__BackingField;
        }

        // RVA: 0x1E5CA44 Offset: 0x1E5CA44
        public void set_PlayerDefaultFleetSettings(ModelPlayerFleetSettingsCombined value)
        {
            this.<PlayerDefaultFleetSettings>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0xA8), value); // tail call
            return;
        }

        // RVA: 0x1E5CA4C Offset: 0x1E5CA4C
        public List<ModelTractorerDataItem> get_TractorerDataItems()
        {
            return this.<TractorerDataItems>k__BackingField;
        }

        // RVA: 0x1E5CA54 Offset: 0x1E5CA54
        public void set_TractorerDataItems(List<ModelTractorerDataItem> value)
        {
            this.<TractorerDataItems>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0xB0), value); // tail call
            return;
        }

        // RVA: 0x1E5CA5C Offset: 0x1E5CA5C
        public List<ModelClaim> get_Claims()
        {
            return this.<Claims>k__BackingField;
        }

        // RVA: 0x1E5CA64 Offset: 0x1E5CA64
        public void set_Claims(List<ModelClaim> value)
        {
            this.<Claims>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0xB8), value); // tail call
            return;
        }

        // RVA: 0x1E5CA6C Offset: 0x1E5CA6C
        public List<ModelDialog> get_Dialog()
        {
            return this.<Dialog>k__BackingField;
        }

        // RVA: 0x1E5CA74 Offset: 0x1E5CA74
        public void set_Dialog(List<ModelDialog> value)
        {
            this.<Dialog>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0xC0), value); // tail call
            return;
        }

        // RVA: 0x1E5CA7C Offset: 0x1E5CA7C
        public void .ctor()
        {
            if ((*(0x3B0A3C1) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<ModelPerson>));
                goto L_1E5CC0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelClaim>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelDialog>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPerson>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelMission>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleetSpawner>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleet>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelTriggerGroup>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFaction>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSectorPatrolPath>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSector>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelTractorerDataItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelDitchedUnit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPlayerUnitFleetSettings>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelMoon>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelFleetSpawner>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelSectorPatrolPath>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelPerson>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelDialog>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelDitchedUnit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelUnit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelFaction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelSector>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelPlayerUnitFleetSettings>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelMoon>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelTractorerDataItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelClaim>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelTriggerGroup>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelFleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelMission>));
            *(0x3B0A3C1) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<ModelPerson>));
            L_1E5CC0C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E5CF8C;
            System.Collections.Generic.List<object>.ctor(x0, 0x3e8);
            this.<People>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ModelSector>));
            if (x0 == 0) goto L_1E5CF8C;
            System.Collections.Generic.List<object>.ctor(x0, 0x80);
            this.<Sectors>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ModelFaction>));
            if (x0 == 0) goto L_1E5CF8C;
            System.Collections.Generic.List<object>.ctor(x0, 0x3e8);
            this.<Factions>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x30), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ModelSectorPatrolPath>));
            if (x0 == 0) goto L_1E5CF8C;
            System.Collections.Generic.List<object>.ctor(x0, 0x14);
            this.<PatrolPaths>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x38), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ModelUnit>));
            if (x0 == 0) goto L_1E5CF8C;
            System.Collections.Generic.List<object>.ctor(x0, 0x7d0);
            this.<Units>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x40), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ModelFleet>));
            if (x0 == 0) goto L_1E5CF8C;
            System.Collections.Generic.List<object>.ctor(x0, 0x3e8);
            this.<Fleets>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x48), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ModelFleetSpawner>));
            if (x0 == 0) goto L_1E5CF8C;
            System.Collections.Generic.List<object>.ctor(x0, 10);
            this.<FleetSpawners>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x50), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ModelMission>));
            if (x0 == 0) goto L_1E5CF8C;
            System.Collections.Generic.List<object>.ctor(x0, 0xc8);
            this.<Missions>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x60), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ModelMoon>));
            if (x0 == 0) goto L_1E5CF8C;
            System.Collections.Generic.List<object>.ctor(x0, 0x28);
            this.<Moons>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x78), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ModelTriggerGroup>));
            if (x0 == 0) goto L_1E5CF8C;
            System.Collections.Generic.List<object>.ctor(x0);
            this.<TriggerGroups>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x88), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ModelDitchedUnit>));
            if (x0 == 0) goto L_1E5CF8C;
            System.Collections.Generic.List<object>.ctor(x0, 10);
            this.DitchedUnitsToBeCleanedUp = x0;
            IL2CPP_WRITE_BARRIER((this + 0x98), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ModelPlayerUnitFleetSettings>));
            if (x0 == 0) goto L_1E5CF8C;
            System.Collections.Generic.List<object>.ctor(x0, 8);
            this.<PlayerUnitFleetSettingItems>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0xA0), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ModelTractorerDataItem>));
            if (x0 == 0) goto L_1E5CF8C;
            System.Collections.Generic.List<object>.ctor(x0);
            this.<TractorerDataItems>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0xB0), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ModelClaim>));
            if (x0 == 0) goto L_1E5CF8C;
            System.Collections.Generic.List<object>.ctor(x0);
            this.<Claims>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0xB8), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ModelDialog>));
            if (x0 == 0) goto L_1E5CF8C;
            System.Collections.Generic.List<object>.ctor(x0);
            this.<Dialog>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0xC0), x0);
            System.Object.ctor(this); // tail call
            return;
            L_1E5CF8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
