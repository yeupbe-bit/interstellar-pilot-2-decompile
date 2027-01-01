// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9894
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelFleetSpawnParams
    {
        // ---- Fields ----
        private ModelFaction <Faction>k__BackingField; // 0x10
        private string <FleetResourceName>k__BackingField; // 0x18
        private ModelUnit <HomeBaseUnit>k__BackingField; // 0x20
        private ModelSector <HomeSector>k__BackingField; // 0x28
        private string <ShipDesignation>k__BackingField; // 0x30
        public List<ModelFleetSpawnParamsItem> Items; // 0x38
        private ModelUnit <TargetDockUnit>k__BackingField; // 0x40
        private Vec3 <TargetPosition>k__BackingField; // 0x48
        private ModelSector <TargetSector>k__BackingField; // 0x58

        // ---- Methods ----

        // RVA: 0x1E5B330 Offset: 0x1E5B330
        public ModelFaction get_Faction()
        {
            return this.<Faction>k__BackingField;
        }

        // RVA: 0x1E5B338 Offset: 0x1E5B338
        public void set_Faction(ModelFaction value)
        {
            this.<Faction>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x1E5B340 Offset: 0x1E5B340
        public string get_FleetResourceName()
        {
            return this.<FleetResourceName>k__BackingField;
        }

        // RVA: 0x1E5B348 Offset: 0x1E5B348
        public void set_FleetResourceName(string value)
        {
            this.<FleetResourceName>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1E5B350 Offset: 0x1E5B350
        public ModelUnit get_HomeBaseUnit()
        {
            return this.<HomeBaseUnit>k__BackingField;
        }

        // RVA: 0x1E5B358 Offset: 0x1E5B358
        public void set_HomeBaseUnit(ModelUnit value)
        {
            this.<HomeBaseUnit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x1E5B360 Offset: 0x1E5B360
        public ModelSector get_HomeSector()
        {
            return this.<HomeSector>k__BackingField;
        }

        // RVA: 0x1E5B368 Offset: 0x1E5B368
        public void set_HomeSector(ModelSector value)
        {
            this.<HomeSector>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x28), value); // tail call
            return;
        }

        // RVA: 0x1E5B370 Offset: 0x1E5B370
        public string get_ShipDesignation()
        {
            return this.<ShipDesignation>k__BackingField;
        }

        // RVA: 0x1E5B378 Offset: 0x1E5B378
        public void set_ShipDesignation(string value)
        {
            this.<ShipDesignation>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x30), value); // tail call
            return;
        }

        // RVA: 0x1E5B380 Offset: 0x1E5B380
        public ModelUnit get_TargetDockUnit()
        {
            return this.<TargetDockUnit>k__BackingField;
        }

        // RVA: 0x1E5B388 Offset: 0x1E5B388
        public void set_TargetDockUnit(ModelUnit value)
        {
            this.<TargetDockUnit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x40), value); // tail call
            return;
        }

        // RVA: 0x1E5B390 Offset: 0x1E5B390
        public Vec3 get_TargetPosition()
        {
            return this;
        }

        // RVA: 0x1E5B39C Offset: 0x1E5B39C
        public void set_TargetPosition(Vec3 value)
        {
            this.<TargetPosition>k__BackingField = f0;
            MEM64(this + 0x50) = f1;
            MEM32(this + 0x50) = f2;
            return;
        }

        // RVA: 0x1E5B3A8 Offset: 0x1E5B3A8
        public ModelSector get_TargetSector()
        {
            return this.<TargetSector>k__BackingField;
        }

        // RVA: 0x1E5B3B0 Offset: 0x1E5B3B0
        public void set_TargetSector(ModelSector value)
        {
            this.<TargetSector>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x58), value); // tail call
            return;
        }

        // RVA: 0x1E5B3B8 Offset: 0x1E5B3B8
        public void .ctor()
        {
            if ((*(0x3B0A3BB) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<ModelFleetSpawnParamsItem>));
                goto L_1E5B3F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleetSpawnParamsItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelFleetSpawnParamsItem>));
            *(0x3B0A3BB) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<ModelFleetSpawnParamsItem>));
            L_1E5B3F8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E5B43C;
            System.Collections.Generic.List<object>.ctor(x0);
            this.Items = x0;
            IL2CPP_WRITE_BARRIER((this + 0x38), x0);
            System.Object.ctor(this); // tail call
            return;
            L_1E5B43C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
