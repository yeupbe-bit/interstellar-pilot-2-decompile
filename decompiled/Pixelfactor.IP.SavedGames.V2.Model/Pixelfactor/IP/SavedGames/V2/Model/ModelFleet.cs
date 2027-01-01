// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9891
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelFleet
    {
        // ---- Fields ----
        private int <Id>k__BackingField; // 0x10
        private string <Name>k__BackingField; // 0x18
        private Vec3 <Position>k__BackingField; // 0x20
        private Vec4 <Rotation>k__BackingField; // 0x2C
        private ModelSector <Sector>k__BackingField; // 0x40
        private ModelFaction <Faction>k__BackingField; // 0x48
        private ModelSectorTarget <HomeBase>k__BackingField; // 0x50
        private bool <ExcludeFromFactionAI>k__BackingField; // 0x58
        private ModelFleetSettings <FleetSettings>k__BackingField; // 0x60
        private ModelFleetOrderCollection <OrdersCollection>k__BackingField; // 0x68
        private bool <IsActive>k__BackingField; // 0x70
        private List<ModelNpcPilot> <Npcs>k__BackingField; // 0x78
        private int <Seed>k__BackingField; // 0x80
        private FactionStrategy <Strategy>k__BackingField; // 0x84
        private int <FormationId>k__BackingField; // 0x88

        // ---- Methods ----

        // RVA: 0x1E5ABBC Offset: 0x1E5ABBC
        public int get_Id()
        {
            return this.<Id>k__BackingField;
        }

        // RVA: 0x1E5ABC4 Offset: 0x1E5ABC4
        public void set_Id(int value)
        {
            this.<Id>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5ABCC Offset: 0x1E5ABCC
        public string get_Name()
        {
            return this.<Name>k__BackingField;
        }

        // RVA: 0x1E5ABD4 Offset: 0x1E5ABD4
        public void set_Name(string value)
        {
            this.<Name>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1E5ABDC Offset: 0x1E5ABDC
        public Vec3 get_Position()
        {
            return this;
        }

        // RVA: 0x1E5ABE8 Offset: 0x1E5ABE8
        public void set_Position(Vec3 value)
        {
            this.<Position>k__BackingField = f0;
            MEM64(this + 0x28) = f1;
            MEM32(this + 0x28) = f2;
            return;
        }

        // RVA: 0x1E5ABF4 Offset: 0x1E5ABF4
        public Vec4 get_Rotation()
        {
            return this;
        }

        // RVA: 0x1E5AC00 Offset: 0x1E5AC00
        public void set_Rotation(Vec4 value)
        {
            this.<Rotation>k__BackingField = f0;
            MEM64(this + 0x34) = f1;
            MEM64(this + 0x34) = f2;
            MEM64(this + 0x3C) = f3;
            return;
        }

        // RVA: 0x1E5AC0C Offset: 0x1E5AC0C
        public ModelSector get_Sector()
        {
            return this.<Sector>k__BackingField;
        }

        // RVA: 0x1E5AC14 Offset: 0x1E5AC14
        public void set_Sector(ModelSector value)
        {
            this.<Sector>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x40), value); // tail call
            return;
        }

        // RVA: 0x1E5AC1C Offset: 0x1E5AC1C
        public ModelFaction get_Faction()
        {
            return this.<Faction>k__BackingField;
        }

        // RVA: 0x1E5AC24 Offset: 0x1E5AC24
        public void set_Faction(ModelFaction value)
        {
            this.<Faction>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x48), value); // tail call
            return;
        }

        // RVA: 0x1E5AC2C Offset: 0x1E5AC2C
        public ModelSectorTarget get_HomeBase()
        {
            return this.<HomeBase>k__BackingField;
        }

        // RVA: 0x1E5AC34 Offset: 0x1E5AC34
        public void set_HomeBase(ModelSectorTarget value)
        {
            this.<HomeBase>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x50), value); // tail call
            return;
        }

        // RVA: 0x1E5AC3C Offset: 0x1E5AC3C
        public bool get_ExcludeFromFactionAI()
        {
            return this.<ExcludeFromFactionAI>k__BackingField;
        }

        // RVA: 0x1E5AC44 Offset: 0x1E5AC44
        public void set_ExcludeFromFactionAI(bool value)
        {
            this.<ExcludeFromFactionAI>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5AC50 Offset: 0x1E5AC50
        public ModelFleetSettings get_FleetSettings()
        {
            return this.<FleetSettings>k__BackingField;
        }

        // RVA: 0x1E5AC58 Offset: 0x1E5AC58
        public void set_FleetSettings(ModelFleetSettings value)
        {
            this.<FleetSettings>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x60), value); // tail call
            return;
        }

        // RVA: 0x1E5AC60 Offset: 0x1E5AC60
        public ModelFleetOrderCollection get_OrdersCollection()
        {
            return this.<OrdersCollection>k__BackingField;
        }

        // RVA: 0x1E5AC68 Offset: 0x1E5AC68
        public void set_OrdersCollection(ModelFleetOrderCollection value)
        {
            this.<OrdersCollection>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x68), value); // tail call
            return;
        }

        // RVA: 0x1E5AC70 Offset: 0x1E5AC70
        public bool get_IsActive()
        {
            return this.<IsActive>k__BackingField;
        }

        // RVA: 0x1E5AC78 Offset: 0x1E5AC78
        public void set_IsActive(bool value)
        {
            this.<IsActive>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5AC84 Offset: 0x1E5AC84
        public List<ModelNpcPilot> get_Npcs()
        {
            return this.<Npcs>k__BackingField;
        }

        // RVA: 0x1E5AC8C Offset: 0x1E5AC8C
        public void set_Npcs(List<ModelNpcPilot> value)
        {
            this.<Npcs>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x78), value); // tail call
            return;
        }

        // RVA: 0x1E5AC94 Offset: 0x1E5AC94
        public int get_Seed()
        {
            return this.<Seed>k__BackingField;
        }

        // RVA: 0x1E5AC9C Offset: 0x1E5AC9C
        public void set_Seed(int value)
        {
            this.<Seed>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5ACA4 Offset: 0x1E5ACA4
        public FactionStrategy get_Strategy()
        {
            return this.<Strategy>k__BackingField;
        }

        // RVA: 0x1E5ACAC Offset: 0x1E5ACAC
        public void set_Strategy(FactionStrategy value)
        {
            this.<Strategy>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5ACB4 Offset: 0x1E5ACB4
        public int get_FormationId()
        {
            return this.<FormationId>k__BackingField;
        }

        // RVA: 0x1E5ACBC Offset: 0x1E5ACBC
        public void set_FormationId(int value)
        {
            this.<FormationId>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5ACC4 Offset: 0x1E5ACC4
        public void .ctor()
        {
            if ((*(0x3B0A3B9) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ModelFleetOrderCollection));
                goto L_1E5AD14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelNpcPilot>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelNpcPilot>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ModelFleetOrderCollection));
            *(0x3B0A3B9) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ModelFleetOrderCollection));
            L_1E5AD14:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E5ADA0;
            Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ModelFleetOrderCollection.ctor(x0);
            this.<OrdersCollection>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x68), x0);
            MEM8((this + 0x68) + 0x8) = 1;
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ModelNpcPilot>));
            if (x0 == 0) goto L_1E5ADA0;
            System.Collections.Generic.List<object>.ctor(x0);
            this.<Npcs>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x78), x0);
            this.<Seed>k__BackingField = -1;
            this.<FormationId>k__BackingField = -1;
            System.Object.ctor(this); // tail call
            return;
            L_1E5ADA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
