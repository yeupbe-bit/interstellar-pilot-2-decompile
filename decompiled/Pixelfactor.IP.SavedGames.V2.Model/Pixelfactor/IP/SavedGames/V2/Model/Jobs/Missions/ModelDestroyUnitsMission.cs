// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions
// TypeDefIndex: 9974
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions
{
    public class ModelDestroyUnitsMission : ModelMission
    {
        // ---- Fields ----
        private List<ModelUnit> <TargetUnits>k__BackingField; // 0x68
        private bool <HasSetGroupHostileToPlayer>k__BackingField; // 0x70
        private ModelFaction <TargetFaction>k__BackingField; // 0x78
        private ModelSector <TargetSector>k__BackingField; // 0x80
        private ModelFleet <TargetFleet>k__BackingField; // 0x88

        // ---- Methods ----

        // RVA: 0x1E5E0A8 Offset: 0x1E5E0A8
        public override MissionType get_MissionType()
        {
            return 3;
        }

        // RVA: 0x1E5E0B0 Offset: 0x1E5E0B0
        public List<ModelUnit> get_TargetUnits()
        {
            return this.<TargetUnits>k__BackingField;
        }

        // RVA: 0x1E5E0B8 Offset: 0x1E5E0B8
        public void set_TargetUnits(List<ModelUnit> value)
        {
            this.<TargetUnits>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x68), value); // tail call
            return;
        }

        // RVA: 0x1E5E0C0 Offset: 0x1E5E0C0
        public bool get_HasSetGroupHostileToPlayer()
        {
            return this.<HasSetGroupHostileToPlayer>k__BackingField;
        }

        // RVA: 0x1E5E0C8 Offset: 0x1E5E0C8
        public void set_HasSetGroupHostileToPlayer(bool value)
        {
            this.<HasSetGroupHostileToPlayer>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5E0D4 Offset: 0x1E5E0D4
        public ModelFaction get_TargetFaction()
        {
            return this.<TargetFaction>k__BackingField;
        }

        // RVA: 0x1E5E0DC Offset: 0x1E5E0DC
        public void set_TargetFaction(ModelFaction value)
        {
            this.<TargetFaction>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x78), value); // tail call
            return;
        }

        // RVA: 0x1E5E0E4 Offset: 0x1E5E0E4
        public ModelSector get_TargetSector()
        {
            return this.<TargetSector>k__BackingField;
        }

        // RVA: 0x1E5E0EC Offset: 0x1E5E0EC
        public void set_TargetSector(ModelSector value)
        {
            this.<TargetSector>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x80), value); // tail call
            return;
        }

        // RVA: 0x1E5E0F4 Offset: 0x1E5E0F4
        public ModelFleet get_TargetFleet()
        {
            return this.<TargetFleet>k__BackingField;
        }

        // RVA: 0x1E5E0FC Offset: 0x1E5E0FC
        public void set_TargetFleet(ModelFleet value)
        {
            this.<TargetFleet>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x88), value); // tail call
            return;
        }

        // RVA: 0x1E5E104 Offset: 0x1E5E104
        public void .ctor()
        {
            if ((*(0x3B0A3C6) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<ModelUnit>));
                goto L_1E5E144;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelUnit>));
            *(0x3B0A3C6) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<ModelUnit>));
            L_1E5E144:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E5E184;
            System.Collections.Generic.List<object>.ctor(x0);
            this.<TargetUnits>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x68), x0);
            Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMission.ctor(this); // tail call
            return;
            L_1E5E184:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
