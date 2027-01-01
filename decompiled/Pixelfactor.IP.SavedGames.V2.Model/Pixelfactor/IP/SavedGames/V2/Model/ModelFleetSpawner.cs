// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9893
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelFleetSpawner
    {
        // ---- Fields ----
        private string <Name>k__BackingField; // 0x10
        private Vec3 <Position>k__BackingField; // 0x18
        private Vec4 <Rotation>k__BackingField; // 0x24
        private float <InitialSpawnTimeRandomness>k__BackingField; // 0x34
        private float <SpawnTimeRandomness>k__BackingField; // 0x38
        private string <ShipDesignation>k__BackingField; // 0x40
        private string <ShipName>k__BackingField; // 0x48
        private string <NamePrefix>k__BackingField; // 0x50
        private int <SpawnCounter>k__BackingField; // 0x58
        private bool <RespawnWhenNoObjectives>k__BackingField; // 0x5C
        private bool <RespawnWhenNoPilots>k__BackingField; // 0x5D
        private bool <AllowRespawnInActiveScene>k__BackingField; // 0x5E
        private ModelUnit <FleetHomeBase>k__BackingField; // 0x60
        private ModelSector <FleetHomeSector>k__BackingField; // 0x68
        private ModelFaction <OwnerFaction>k__BackingField; // 0x70
        private ModelSector <Sector>k__BackingField; // 0x78
        private ModelUnit <SpawnDock>k__BackingField; // 0x80
        private double <NextSpawnTime>k__BackingField; // 0x88
        private float <MinTimeBeforeSpawn>k__BackingField; // 0x90
        private float <MaxTimeBeforeSpawn>k__BackingField; // 0x94
        private int <MinGroupUnitCount>k__BackingField; // 0x98
        private int <MaxGroupUnitCount>k__BackingField; // 0x9C
        private ModelFleet <SpawnedFleet>k__BackingField; // 0xA0
        private List<ModelUnitClass> <UnitClasses>k__BackingField; // 0xA8
        private List<string> <PilotResourceNames>k__BackingField; // 0xB0
        private string <FleetResourceName>k__BackingField; // 0xB8
        private List<ModelFleetOrder> <Orders>k__BackingField; // 0xC0

        // ---- Methods ----

        // RVA: 0x1E5B03C Offset: 0x1E5B03C
        public string get_Name()
        {
            return this.<Name>k__BackingField;
        }

        // RVA: 0x1E5B044 Offset: 0x1E5B044
        public void set_Name(string value)
        {
            this.<Name>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x1E5B04C Offset: 0x1E5B04C
        public Vec3 get_Position()
        {
            return this;
        }

        // RVA: 0x1E5B058 Offset: 0x1E5B058
        public void set_Position(Vec3 value)
        {
            this.<Position>k__BackingField = f0;
            MEM64(this + 0x20) = f1;
            MEM32(this + 0x20) = f2;
            return;
        }

        // RVA: 0x1E5B064 Offset: 0x1E5B064
        public Vec4 get_Rotation()
        {
            return this;
        }

        // RVA: 0x1E5B070 Offset: 0x1E5B070
        public void set_Rotation(Vec4 value)
        {
            this.<Rotation>k__BackingField = f0;
            MEM64(this + 0x2C) = f1;
            MEM64(this + 0x2C) = f2;
            this.<InitialSpawnTimeRandomness>k__BackingField = f3;
            return;
        }

        // RVA: 0x1E5B07C Offset: 0x1E5B07C
        public float get_InitialSpawnTimeRandomness()
        {
            return this;
        }

        // RVA: 0x1E5B084 Offset: 0x1E5B084
        public void set_InitialSpawnTimeRandomness(float value)
        {
            this.<InitialSpawnTimeRandomness>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5B08C Offset: 0x1E5B08C
        public float get_SpawnTimeRandomness()
        {
            return this;
        }

        // RVA: 0x1E5B094 Offset: 0x1E5B094
        public void set_SpawnTimeRandomness(float value)
        {
            this.<SpawnTimeRandomness>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5B09C Offset: 0x1E5B09C
        public string get_ShipDesignation()
        {
            return this.<ShipDesignation>k__BackingField;
        }

        // RVA: 0x1E5B0A4 Offset: 0x1E5B0A4
        public void set_ShipDesignation(string value)
        {
            this.<ShipDesignation>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x40), value); // tail call
            return;
        }

        // RVA: 0x1E5B0AC Offset: 0x1E5B0AC
        public string get_ShipName()
        {
            return this.<ShipName>k__BackingField;
        }

        // RVA: 0x1E5B0B4 Offset: 0x1E5B0B4
        public void set_ShipName(string value)
        {
            this.<ShipName>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x48), value); // tail call
            return;
        }

        // RVA: 0x1E5B0BC Offset: 0x1E5B0BC
        public string get_NamePrefix()
        {
            return this.<NamePrefix>k__BackingField;
        }

        // RVA: 0x1E5B0C4 Offset: 0x1E5B0C4
        public void set_NamePrefix(string value)
        {
            this.<NamePrefix>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x50), value); // tail call
            return;
        }

        // RVA: 0x1E5B0CC Offset: 0x1E5B0CC
        public int get_SpawnCounter()
        {
            return this.<SpawnCounter>k__BackingField;
        }

        // RVA: 0x1E5B0D4 Offset: 0x1E5B0D4
        public void set_SpawnCounter(int value)
        {
            this.<SpawnCounter>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5B0DC Offset: 0x1E5B0DC
        public bool get_RespawnWhenNoObjectives()
        {
            return this.<RespawnWhenNoObjectives>k__BackingField;
        }

        // RVA: 0x1E5B0E4 Offset: 0x1E5B0E4
        public void set_RespawnWhenNoObjectives(bool value)
        {
            this.<RespawnWhenNoObjectives>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5B0F0 Offset: 0x1E5B0F0
        public bool get_RespawnWhenNoPilots()
        {
            return this.<RespawnWhenNoPilots>k__BackingField;
        }

        // RVA: 0x1E5B0F8 Offset: 0x1E5B0F8
        public void set_RespawnWhenNoPilots(bool value)
        {
            this.<RespawnWhenNoPilots>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5B104 Offset: 0x1E5B104
        public bool get_AllowRespawnInActiveScene()
        {
            return this.<AllowRespawnInActiveScene>k__BackingField;
        }

        // RVA: 0x1E5B10C Offset: 0x1E5B10C
        public void set_AllowRespawnInActiveScene(bool value)
        {
            this.<AllowRespawnInActiveScene>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5B118 Offset: 0x1E5B118
        public ModelUnit get_FleetHomeBase()
        {
            return this.<FleetHomeBase>k__BackingField;
        }

        // RVA: 0x1E5B120 Offset: 0x1E5B120
        public void set_FleetHomeBase(ModelUnit value)
        {
            this.<FleetHomeBase>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x60), value); // tail call
            return;
        }

        // RVA: 0x1E5B128 Offset: 0x1E5B128
        public ModelSector get_FleetHomeSector()
        {
            return this.<FleetHomeSector>k__BackingField;
        }

        // RVA: 0x1E5B130 Offset: 0x1E5B130
        public void set_FleetHomeSector(ModelSector value)
        {
            this.<FleetHomeSector>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x68), value); // tail call
            return;
        }

        // RVA: 0x1E5B138 Offset: 0x1E5B138
        public ModelFaction get_OwnerFaction()
        {
            return this.<OwnerFaction>k__BackingField;
        }

        // RVA: 0x1E5B140 Offset: 0x1E5B140
        public void set_OwnerFaction(ModelFaction value)
        {
            this.<OwnerFaction>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x70), value); // tail call
            return;
        }

        // RVA: 0x1E5B148 Offset: 0x1E5B148
        public ModelSector get_Sector()
        {
            return this.<Sector>k__BackingField;
        }

        // RVA: 0x1E5B150 Offset: 0x1E5B150
        public void set_Sector(ModelSector value)
        {
            this.<Sector>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x78), value); // tail call
            return;
        }

        // RVA: 0x1E5B158 Offset: 0x1E5B158
        public ModelUnit get_SpawnDock()
        {
            return this.<SpawnDock>k__BackingField;
        }

        // RVA: 0x1E5B160 Offset: 0x1E5B160
        public void set_SpawnDock(ModelUnit value)
        {
            this.<SpawnDock>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x80), value); // tail call
            return;
        }

        // RVA: 0x1E5B168 Offset: 0x1E5B168
        public double get_NextSpawnTime()
        {
            return this;
        }

        // RVA: 0x1E5B170 Offset: 0x1E5B170
        public void set_NextSpawnTime(double value)
        {
            this.<NextSpawnTime>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5B178 Offset: 0x1E5B178
        public float get_MinTimeBeforeSpawn()
        {
            return this;
        }

        // RVA: 0x1E5B180 Offset: 0x1E5B180
        public void set_MinTimeBeforeSpawn(float value)
        {
            this.<MinTimeBeforeSpawn>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5B188 Offset: 0x1E5B188
        public float get_MaxTimeBeforeSpawn()
        {
            return this;
        }

        // RVA: 0x1E5B190 Offset: 0x1E5B190
        public void set_MaxTimeBeforeSpawn(float value)
        {
            this.<MaxTimeBeforeSpawn>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5B198 Offset: 0x1E5B198
        public int get_MinGroupUnitCount()
        {
            return this.<MinGroupUnitCount>k__BackingField;
        }

        // RVA: 0x1E5B1A0 Offset: 0x1E5B1A0
        public void set_MinGroupUnitCount(int value)
        {
            this.<MinGroupUnitCount>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5B1A8 Offset: 0x1E5B1A8
        public int get_MaxGroupUnitCount()
        {
            return this.<MaxGroupUnitCount>k__BackingField;
        }

        // RVA: 0x1E5B1B0 Offset: 0x1E5B1B0
        public void set_MaxGroupUnitCount(int value)
        {
            this.<MaxGroupUnitCount>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5B1B8 Offset: 0x1E5B1B8
        public ModelFleet get_SpawnedFleet()
        {
            return this.<SpawnedFleet>k__BackingField;
        }

        // RVA: 0x1E5B1C0 Offset: 0x1E5B1C0
        public void set_SpawnedFleet(ModelFleet value)
        {
            this.<SpawnedFleet>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0xA0), value); // tail call
            return;
        }

        // RVA: 0x1E5B1C8 Offset: 0x1E5B1C8
        public List<ModelUnitClass> get_UnitClasses()
        {
            return this.<UnitClasses>k__BackingField;
        }

        // RVA: 0x1E5B1D0 Offset: 0x1E5B1D0
        public void set_UnitClasses(List<ModelUnitClass> value)
        {
            this.<UnitClasses>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0xA8), value); // tail call
            return;
        }

        // RVA: 0x1E5B1D8 Offset: 0x1E5B1D8
        public List<string> get_PilotResourceNames()
        {
            return this.<PilotResourceNames>k__BackingField;
        }

        // RVA: 0x1E5B1E0 Offset: 0x1E5B1E0
        public void set_PilotResourceNames(List<string> value)
        {
            this.<PilotResourceNames>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0xB0), value); // tail call
            return;
        }

        // RVA: 0x1E5B1E8 Offset: 0x1E5B1E8
        public string get_FleetResourceName()
        {
            return this.<FleetResourceName>k__BackingField;
        }

        // RVA: 0x1E5B1F0 Offset: 0x1E5B1F0
        public void set_FleetResourceName(string value)
        {
            this.<FleetResourceName>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0xB8), value); // tail call
            return;
        }

        // RVA: 0x1E5B1F8 Offset: 0x1E5B1F8
        public List<ModelFleetOrder> get_Orders()
        {
            return this.<Orders>k__BackingField;
        }

        // RVA: 0x1E5B200 Offset: 0x1E5B200
        public void set_Orders(List<ModelFleetOrder> value)
        {
            this.<Orders>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0xC0), value); // tail call
            return;
        }

        // RVA: 0x1E5B208 Offset: 0x1E5B208
        public void .ctor()
        {
            if ((*(0x3B0A3BA) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<ModelUnitClass>));
                goto L_1E5B278;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleetOrder>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnitClass>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<string>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelUnitClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelFleetOrder>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<string>));
            *(0x3B0A3BA) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<ModelUnitClass>));
            L_1E5B278:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E5B32C;
            System.Collections.Generic.List<Int32Enum>.ctor(x0);
            this.<UnitClasses>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0xA8), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<string>));
            if (x0 == 0) goto L_1E5B32C;
            System.Collections.Generic.List<object>.ctor(x0);
            this.<PilotResourceNames>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0xB0), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ModelFleetOrder>));
            if (x0 == 0) goto L_1E5B32C;
            System.Collections.Generic.List<object>.ctor(x0);
            this.<Orders>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0xC0), x0);
            System.Object.ctor(this); // tail call
            return;
            L_1E5B32C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
