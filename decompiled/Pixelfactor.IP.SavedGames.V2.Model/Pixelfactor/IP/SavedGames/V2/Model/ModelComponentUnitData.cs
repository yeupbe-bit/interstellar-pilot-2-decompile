// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9867
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelComponentUnitData
    {
        // ---- Fields ----
        private Nullable<double> <CaptureCooldownTime>k__BackingField; // 0x10
        private string <CustomShipName>k__BackingField; // 0x20
        private Nullable<float> <CargoCapacity>k__BackingField; // 0x28
        private Nullable<float> <TurnRate>k__BackingField; // 0x30
        private Nullable<float> <TurnAcceleration>k__BackingField; // 0x38
        private Nullable<int> <ScanRange>k__BackingField; // 0x40
        private ModelComponentUnitFactoryData <FactoryData>k__BackingField; // 0x48
        private ConstructionState <ConstructionState>k__BackingField; // 0x50
        private float <ConstructionProgress>k__BackingField; // 0x54
        private ModelComponentUnitModData <ModData>k__BackingField; // 0x58
        private Nullable<float> <CapacitorCharge>k__BackingField; // 0x60
        private bool <IsCloaked>k__BackingField; // 0x68
        private List<int> <PoweredDownBayIds>k__BackingField; // 0x70
        private List<int> <AutoFireBayIds>k__BackingField; // 0x78
        private Nullable<float> <EngineThrottle>k__BackingField; // 0x80
        private ModelComponentUnitCargoData <CargoData>k__BackingField; // 0x88
        private ModelComponentUnitShieldHealthData <ShieldData>k__BackingField; // 0x90
        private ModelComponentUnitComponentHealthData <ComponentHealthData>k__BackingField; // 0x98
        private ModelComponentUnitDockData <DockData>k__BackingField; // 0xA0
        private ModelPerson <Pilot>k__BackingField; // 0xA8
        private List<ModelPerson> <People>k__BackingField; // 0xB0
        private int <ShipNameIndex>k__BackingField; // 0xB8
        private Nullable<AutoTurretFireMode> <AutoTurretFireMode>k__BackingField; // 0xBC
        private List<ModelComponentBayUpgrade> <ComponentBayUpgrades>k__BackingField; // 0xC8

        // ---- Methods ----

        // RVA: 0x1E598E8 Offset: 0x1E598E8
        public Nullable<double> get_CaptureCooldownTime()
        {
            return this.<CaptureCooldownTime>k__BackingField;
        }

        // RVA: 0x1E598F4 Offset: 0x1E598F4
        public void set_CaptureCooldownTime(Nullable<double> value)
        {
            this.<CaptureCooldownTime>k__BackingField = value;
            MEM64(this + 0x18) = x2;
            return;
        }

        // RVA: 0x1E598FC Offset: 0x1E598FC
        public string get_CustomShipName()
        {
            return this.<CustomShipName>k__BackingField;
        }

        // RVA: 0x1E59904 Offset: 0x1E59904
        public void set_CustomShipName(string value)
        {
            this.<CustomShipName>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x1E5990C Offset: 0x1E5990C
        public Nullable<float> get_CargoCapacity()
        {
            return this.<CargoCapacity>k__BackingField;
        }

        // RVA: 0x1E59914 Offset: 0x1E59914
        public void set_CargoCapacity(Nullable<float> value)
        {
            this.<CargoCapacity>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5991C Offset: 0x1E5991C
        public Nullable<float> get_TurnRate()
        {
            return this.<TurnRate>k__BackingField;
        }

        // RVA: 0x1E59924 Offset: 0x1E59924
        public void set_TurnRate(Nullable<float> value)
        {
            this.<TurnRate>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5992C Offset: 0x1E5992C
        public Nullable<float> get_TurnAcceleration()
        {
            return this.<TurnAcceleration>k__BackingField;
        }

        // RVA: 0x1E59934 Offset: 0x1E59934
        public void set_TurnAcceleration(Nullable<float> value)
        {
            this.<TurnAcceleration>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5993C Offset: 0x1E5993C
        public Nullable<int> get_ScanRange()
        {
            return this.<ScanRange>k__BackingField;
        }

        // RVA: 0x1E59944 Offset: 0x1E59944
        public void set_ScanRange(Nullable<int> value)
        {
            this.<ScanRange>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5994C Offset: 0x1E5994C
        public ModelComponentUnitFactoryData get_FactoryData()
        {
            return this.<FactoryData>k__BackingField;
        }

        // RVA: 0x1E59954 Offset: 0x1E59954
        public void set_FactoryData(ModelComponentUnitFactoryData value)
        {
            this.<FactoryData>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x48), value); // tail call
            return;
        }

        // RVA: 0x1E5995C Offset: 0x1E5995C
        public ConstructionState get_ConstructionState()
        {
            return this.<ConstructionState>k__BackingField;
        }

        // RVA: 0x1E59964 Offset: 0x1E59964
        public void set_ConstructionState(ConstructionState value)
        {
            this.<ConstructionState>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5996C Offset: 0x1E5996C
        public float get_ConstructionProgress()
        {
            return this;
        }

        // RVA: 0x1E59974 Offset: 0x1E59974
        public void set_ConstructionProgress(float value)
        {
            this.<ConstructionProgress>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5997C Offset: 0x1E5997C
        public ModelComponentUnitModData get_ModData()
        {
            return this.<ModData>k__BackingField;
        }

        // RVA: 0x1E59984 Offset: 0x1E59984
        public void set_ModData(ModelComponentUnitModData value)
        {
            this.<ModData>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x58), value); // tail call
            return;
        }

        // RVA: 0x1E5998C Offset: 0x1E5998C
        public Nullable<float> get_CapacitorCharge()
        {
            return this.<CapacitorCharge>k__BackingField;
        }

        // RVA: 0x1E59994 Offset: 0x1E59994
        public void set_CapacitorCharge(Nullable<float> value)
        {
            this.<CapacitorCharge>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5999C Offset: 0x1E5999C
        public bool get_IsCloaked()
        {
            return this.<IsCloaked>k__BackingField;
        }

        // RVA: 0x1E599A4 Offset: 0x1E599A4
        public void set_IsCloaked(bool value)
        {
            this.<IsCloaked>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E599B0 Offset: 0x1E599B0
        public List<int> get_PoweredDownBayIds()
        {
            return this.<PoweredDownBayIds>k__BackingField;
        }

        // RVA: 0x1E599B8 Offset: 0x1E599B8
        public void set_PoweredDownBayIds(List<int> value)
        {
            this.<PoweredDownBayIds>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x70), value); // tail call
            return;
        }

        // RVA: 0x1E599C0 Offset: 0x1E599C0
        public List<int> get_AutoFireBayIds()
        {
            return this.<AutoFireBayIds>k__BackingField;
        }

        // RVA: 0x1E599C8 Offset: 0x1E599C8
        public void set_AutoFireBayIds(List<int> value)
        {
            this.<AutoFireBayIds>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x78), value); // tail call
            return;
        }

        // RVA: 0x1E599D0 Offset: 0x1E599D0
        public Nullable<float> get_EngineThrottle()
        {
            return this.<EngineThrottle>k__BackingField;
        }

        // RVA: 0x1E599D8 Offset: 0x1E599D8
        public void set_EngineThrottle(Nullable<float> value)
        {
            this.<EngineThrottle>k__BackingField = value;
            return;
        }

        // RVA: 0x1E599E0 Offset: 0x1E599E0
        public ModelComponentUnitCargoData get_CargoData()
        {
            return this.<CargoData>k__BackingField;
        }

        // RVA: 0x1E599E8 Offset: 0x1E599E8
        public void set_CargoData(ModelComponentUnitCargoData value)
        {
            this.<CargoData>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x88), value); // tail call
            return;
        }

        // RVA: 0x1E599F0 Offset: 0x1E599F0
        public ModelComponentUnitShieldHealthData get_ShieldData()
        {
            return this.<ShieldData>k__BackingField;
        }

        // RVA: 0x1E599F8 Offset: 0x1E599F8
        public void set_ShieldData(ModelComponentUnitShieldHealthData value)
        {
            this.<ShieldData>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x90), value); // tail call
            return;
        }

        // RVA: 0x1E59A00 Offset: 0x1E59A00
        public ModelComponentUnitComponentHealthData get_ComponentHealthData()
        {
            return this.<ComponentHealthData>k__BackingField;
        }

        // RVA: 0x1E59A08 Offset: 0x1E59A08
        public void set_ComponentHealthData(ModelComponentUnitComponentHealthData value)
        {
            this.<ComponentHealthData>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x98), value); // tail call
            return;
        }

        // RVA: 0x1E59A10 Offset: 0x1E59A10
        public ModelComponentUnitDockData get_DockData()
        {
            return this.<DockData>k__BackingField;
        }

        // RVA: 0x1E59A18 Offset: 0x1E59A18
        public void set_DockData(ModelComponentUnitDockData value)
        {
            this.<DockData>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0xA0), value); // tail call
            return;
        }

        // RVA: 0x1E59A20 Offset: 0x1E59A20
        public ModelPerson get_Pilot()
        {
            return this.<Pilot>k__BackingField;
        }

        // RVA: 0x1E59A28 Offset: 0x1E59A28
        public void set_Pilot(ModelPerson value)
        {
            this.<Pilot>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0xA8), value); // tail call
            return;
        }

        // RVA: 0x1E59A30 Offset: 0x1E59A30
        public List<ModelPerson> get_People()
        {
            return this.<People>k__BackingField;
        }

        // RVA: 0x1E59A38 Offset: 0x1E59A38
        public void set_People(List<ModelPerson> value)
        {
            this.<People>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0xB0), value); // tail call
            return;
        }

        // RVA: 0x1E59A40 Offset: 0x1E59A40
        public int get_ShipNameIndex()
        {
            return this.<ShipNameIndex>k__BackingField;
        }

        // RVA: 0x1E59A48 Offset: 0x1E59A48
        public void set_ShipNameIndex(int value)
        {
            this.<ShipNameIndex>k__BackingField = value;
            return;
        }

        // RVA: 0x1E59A50 Offset: 0x1E59A50
        public Nullable<AutoTurretFireMode> get_AutoTurretFireMode()
        {
            return this.<AutoTurretFireMode>k__BackingField;
        }

        // RVA: 0x1E59A58 Offset: 0x1E59A58
        public void set_AutoTurretFireMode(Nullable<AutoTurretFireMode> value)
        {
            this.<AutoTurretFireMode>k__BackingField = value;
            return;
        }

        // RVA: 0x1E59A60 Offset: 0x1E59A60
        public List<ModelComponentBayUpgrade> get_ComponentBayUpgrades()
        {
            return this.<ComponentBayUpgrades>k__BackingField;
        }

        // RVA: 0x1E59A68 Offset: 0x1E59A68
        public void set_ComponentBayUpgrades(List<ModelComponentBayUpgrade> value)
        {
            this.<ComponentBayUpgrades>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0xC8), value); // tail call
            return;
        }

        // RVA: 0x1E59A70 Offset: 0x1E59A70
        public void .ctor()
        {
            if ((*(0x3B0A3AD) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<int>));
                goto L_1E59ACC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPerson>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<int>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelPerson>));
            *(0x3B0A3AD) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<int>));
            L_1E59ACC:
            this.<ConstructionProgress>k__BackingField = 0x3f800000;
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E59B7C;
            System.Collections.Generic.List<int>.ctor(x0);
            this.<PoweredDownBayIds>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x70), x0);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E59B7C;
            System.Collections.Generic.List<int>.ctor(x0);
            this.<AutoFireBayIds>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x78), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ModelPerson>));
            if (x0 == 0) goto L_1E59B7C;
            System.Collections.Generic.List<object>.ctor(x0);
            this.<People>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0xB0), x0);
            System.Object.ctor(this); // tail call
            return;
            L_1E59B7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
