// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9918
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelUnit
    {
        // ---- Fields ----
        private int <Id>k__BackingField; // 0x10
        private int <Seed>k__BackingField; // 0x14
        private ModelUnitClass <Class>k__BackingField; // 0x18
        private ModelSector <Sector>k__BackingField; // 0x20
        private Vec3 <Position>k__BackingField; // 0x28
        private Vec3 <Rotation>k__BackingField; // 0x34
        private ModelFaction <Faction>k__BackingField; // 0x40
        private ModelUnitCargoData <CargoData>k__BackingField; // 0x48
        private ModelUnitDebrisData <DebrisData>k__BackingField; // 0x50
        private ModelUnitShipTraderData <ShipTraderData>k__BackingField; // 0x58
        private ModelUnitProjectileData <ProjectileData>k__BackingField; // 0x60
        private ModelUnitAsteroidData <AsteroidData>k__BackingField; // 0x68
        private string <Name>k__BackingField; // 0x70
        private string <ShortName>k__BackingField; // 0x78
        private ModelComponentUnitData <ComponentUnitData>k__BackingField; // 0x80
        private ModelUnitHealthData <HealthData>k__BackingField; // 0x88
        private bool <IsInvulnerable>k__BackingField; // 0x90
        private bool <AvoidDestruction>k__BackingField; // 0x91
        private float <TotalDamagedReceived>k__BackingField; // 0x94
        private List<ModelPassengerGroup> <PassengerGroups>k__BackingField; // 0x98
        private ModelUnitWormholeData <WormholeData>k__BackingField; // 0xA0
        private List<ModelJob> <Jobs>k__BackingField; // 0xA8
        private ModelUnitActiveData <ActiveData>k__BackingField; // 0xB0
        private Nullable<float> <Radius>k__BackingField; // 0xB8
        private Nullable<float> <Mass>k__BackingField; // 0xC0
        private string <CustomClassName>k__BackingField; // 0xC8

        // ---- Methods ----

        // RVA: 0x1E5C420 Offset: 0x1E5C420
        public int get_Id()
        {
            return this.<Id>k__BackingField;
        }

        // RVA: 0x1E5C428 Offset: 0x1E5C428
        public void set_Id(int value)
        {
            this.<Id>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5C430 Offset: 0x1E5C430
        public int get_Seed()
        {
            return this.<Seed>k__BackingField;
        }

        // RVA: 0x1E5C438 Offset: 0x1E5C438
        public void set_Seed(int value)
        {
            this.<Seed>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5C440 Offset: 0x1E5C440
        public ModelUnitClass get_Class()
        {
            return this.<Class>k__BackingField;
        }

        // RVA: 0x1E5C448 Offset: 0x1E5C448
        public void set_Class(ModelUnitClass value)
        {
            this.<Class>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5C450 Offset: 0x1E5C450
        public ModelSector get_Sector()
        {
            return this.<Sector>k__BackingField;
        }

        // RVA: 0x1E5C458 Offset: 0x1E5C458
        public void set_Sector(ModelSector value)
        {
            this.<Sector>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x1E5C460 Offset: 0x1E5C460
        public Vec3 get_Position()
        {
            return this;
        }

        // RVA: 0x1E5C46C Offset: 0x1E5C46C
        public void set_Position(Vec3 value)
        {
            this.<Position>k__BackingField = f0;
            MEM64(this + 0x30) = f1;
            MEM32(this + 0x30) = f2;
            return;
        }

        // RVA: 0x1E5C478 Offset: 0x1E5C478
        public Vec3 get_Rotation()
        {
            return this;
        }

        // RVA: 0x1E5C484 Offset: 0x1E5C484
        public void set_Rotation(Vec3 value)
        {
            this.<Rotation>k__BackingField = f0;
            MEM64(this + 0x3C) = f1;
            MEM32(this + 0x3C) = f2;
            return;
        }

        // RVA: 0x1E5C490 Offset: 0x1E5C490
        public ModelFaction get_Faction()
        {
            return this.<Faction>k__BackingField;
        }

        // RVA: 0x1E5C498 Offset: 0x1E5C498
        public void set_Faction(ModelFaction value)
        {
            this.<Faction>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x40), value); // tail call
            return;
        }

        // RVA: 0x1E5C4A0 Offset: 0x1E5C4A0
        public ModelUnitCargoData get_CargoData()
        {
            return this.<CargoData>k__BackingField;
        }

        // RVA: 0x1E5C4A8 Offset: 0x1E5C4A8
        public void set_CargoData(ModelUnitCargoData value)
        {
            this.<CargoData>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x48), value); // tail call
            return;
        }

        // RVA: 0x1E5C4B0 Offset: 0x1E5C4B0
        public ModelUnitDebrisData get_DebrisData()
        {
            return this.<DebrisData>k__BackingField;
        }

        // RVA: 0x1E5C4B8 Offset: 0x1E5C4B8
        public void set_DebrisData(ModelUnitDebrisData value)
        {
            this.<DebrisData>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x50), value); // tail call
            return;
        }

        // RVA: 0x1E5C4C0 Offset: 0x1E5C4C0
        public ModelUnitShipTraderData get_ShipTraderData()
        {
            return this.<ShipTraderData>k__BackingField;
        }

        // RVA: 0x1E5C4C8 Offset: 0x1E5C4C8
        public void set_ShipTraderData(ModelUnitShipTraderData value)
        {
            this.<ShipTraderData>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x58), value); // tail call
            return;
        }

        // RVA: 0x1E5C4D0 Offset: 0x1E5C4D0
        public ModelUnitProjectileData get_ProjectileData()
        {
            return this.<ProjectileData>k__BackingField;
        }

        // RVA: 0x1E5C4D8 Offset: 0x1E5C4D8
        public void set_ProjectileData(ModelUnitProjectileData value)
        {
            this.<ProjectileData>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x60), value); // tail call
            return;
        }

        // RVA: 0x1E5C4E0 Offset: 0x1E5C4E0
        public ModelUnitAsteroidData get_AsteroidData()
        {
            return this.<AsteroidData>k__BackingField;
        }

        // RVA: 0x1E5C4E8 Offset: 0x1E5C4E8
        public void set_AsteroidData(ModelUnitAsteroidData value)
        {
            this.<AsteroidData>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x68), value); // tail call
            return;
        }

        // RVA: 0x1E5C4F0 Offset: 0x1E5C4F0
        public string get_Name()
        {
            return this.<Name>k__BackingField;
        }

        // RVA: 0x1E5C4F8 Offset: 0x1E5C4F8
        public void set_Name(string value)
        {
            this.<Name>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x70), value); // tail call
            return;
        }

        // RVA: 0x1E5C500 Offset: 0x1E5C500
        public string get_ShortName()
        {
            return this.<ShortName>k__BackingField;
        }

        // RVA: 0x1E5C508 Offset: 0x1E5C508
        public void set_ShortName(string value)
        {
            this.<ShortName>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x78), value); // tail call
            return;
        }

        // RVA: 0x1E5C510 Offset: 0x1E5C510
        public ModelComponentUnitData get_ComponentUnitData()
        {
            return this.<ComponentUnitData>k__BackingField;
        }

        // RVA: 0x1E5C518 Offset: 0x1E5C518
        public void set_ComponentUnitData(ModelComponentUnitData value)
        {
            this.<ComponentUnitData>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x80), value); // tail call
            return;
        }

        // RVA: 0x1E5C520 Offset: 0x1E5C520
        public ModelUnitHealthData get_HealthData()
        {
            return this.<HealthData>k__BackingField;
        }

        // RVA: 0x1E5C528 Offset: 0x1E5C528
        public void set_HealthData(ModelUnitHealthData value)
        {
            this.<HealthData>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x88), value); // tail call
            return;
        }

        // RVA: 0x1E5C530 Offset: 0x1E5C530
        public bool get_IsInvulnerable()
        {
            return this.<IsInvulnerable>k__BackingField;
        }

        // RVA: 0x1E5C538 Offset: 0x1E5C538
        public void set_IsInvulnerable(bool value)
        {
            this.<IsInvulnerable>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5C544 Offset: 0x1E5C544
        public bool get_AvoidDestruction()
        {
            return this.<AvoidDestruction>k__BackingField;
        }

        // RVA: 0x1E5C54C Offset: 0x1E5C54C
        public void set_AvoidDestruction(bool value)
        {
            this.<AvoidDestruction>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5C558 Offset: 0x1E5C558
        public float get_TotalDamagedReceived()
        {
            return this;
        }

        // RVA: 0x1E5C560 Offset: 0x1E5C560
        public void set_TotalDamagedReceived(float value)
        {
            this.<TotalDamagedReceived>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5C568 Offset: 0x1E5C568
        public List<ModelPassengerGroup> get_PassengerGroups()
        {
            return this.<PassengerGroups>k__BackingField;
        }

        // RVA: 0x1E5C570 Offset: 0x1E5C570
        public void set_PassengerGroups(List<ModelPassengerGroup> value)
        {
            this.<PassengerGroups>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x98), value); // tail call
            return;
        }

        // RVA: 0x1E5C578 Offset: 0x1E5C578
        public ModelUnitWormholeData get_WormholeData()
        {
            return this.<WormholeData>k__BackingField;
        }

        // RVA: 0x1E5C580 Offset: 0x1E5C580
        public void set_WormholeData(ModelUnitWormholeData value)
        {
            this.<WormholeData>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0xA0), value); // tail call
            return;
        }

        // RVA: 0x1E5C588 Offset: 0x1E5C588
        public List<ModelJob> get_Jobs()
        {
            return this.<Jobs>k__BackingField;
        }

        // RVA: 0x1E5C590 Offset: 0x1E5C590
        public void set_Jobs(List<ModelJob> value)
        {
            this.<Jobs>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0xA8), value); // tail call
            return;
        }

        // RVA: 0x1E5C598 Offset: 0x1E5C598
        public ModelUnitActiveData get_ActiveData()
        {
            return this.<ActiveData>k__BackingField;
        }

        // RVA: 0x1E5C5A0 Offset: 0x1E5C5A0
        public void set_ActiveData(ModelUnitActiveData value)
        {
            this.<ActiveData>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0xB0), value); // tail call
            return;
        }

        // RVA: 0x1E5C5A8 Offset: 0x1E5C5A8
        public Nullable<float> get_Radius()
        {
            return this.<Radius>k__BackingField;
        }

        // RVA: 0x1E5C5B0 Offset: 0x1E5C5B0
        public void set_Radius(Nullable<float> value)
        {
            this.<Radius>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5C5B8 Offset: 0x1E5C5B8
        public Nullable<float> get_Mass()
        {
            return this.<Mass>k__BackingField;
        }

        // RVA: 0x1E5C5C0 Offset: 0x1E5C5C0
        public void set_Mass(Nullable<float> value)
        {
            this.<Mass>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5C5C8 Offset: 0x1E5C5C8
        public string get_CustomClassName()
        {
            return this.<CustomClassName>k__BackingField;
        }

        // RVA: 0x1E5C5D0 Offset: 0x1E5C5D0
        public void set_CustomClassName(string value)
        {
            this.<CustomClassName>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0xC8), value); // tail call
            return;
        }

        // RVA: 0x1E5C5D8 Offset: 0x1E5C5D8
        public void .ctor()
        {
            if ((*(0x3B0A3BF) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<ModelPassengerGroup>));
                goto L_1E5C630;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelJob>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPassengerGroup>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelJob>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelPassengerGroup>));
            *(0x3B0A3BF) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<ModelPassengerGroup>));
            L_1E5C630:
            this.<Seed>k__BackingField = -1;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1E5C6B8;
            System.Collections.Generic.List<object>.ctor(x0, 10);
            this.<PassengerGroups>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x98), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ModelJob>));
            if (x0 == 0) goto L_1E5C6B8;
            System.Collections.Generic.List<object>.ctor(x0);
            this.<Jobs>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0xA8), x0);
            System.Object.ctor(this); // tail call
            return;
            L_1E5C6B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
