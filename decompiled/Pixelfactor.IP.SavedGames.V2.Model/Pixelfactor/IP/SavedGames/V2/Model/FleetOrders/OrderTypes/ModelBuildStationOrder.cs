// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
// TypeDefIndex: 9987
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
{
    public class ModelBuildStationOrder : ModelFleetOrder
    {
        // ---- Fields ----
        private ModelCustomUnitVariant <CustomUnitVariant>k__BackingField; // 0x40
        private ModelUnitClass <UnitClass>k__BackingField; // 0x48
        private ModelSector <Sector>k__BackingField; // 0x50
        private Vec3 <SectorPosition>k__BackingField; // 0x58
        private InsufficientCreditsMode <InsufficientCreditsMode>k__BackingField; // 0x64

        // ---- Methods ----

        // RVA: 0x1E5F460 Offset: 0x1E5F460
        public ModelCustomUnitVariant get_CustomUnitVariant()
        {
            return this.<CustomUnitVariant>k__BackingField;
        }

        // RVA: 0x1E5F468 Offset: 0x1E5F468
        public void set_CustomUnitVariant(ModelCustomUnitVariant value)
        {
            this.<CustomUnitVariant>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x40), value); // tail call
            return;
        }

        // RVA: 0x1E5F470 Offset: 0x1E5F470
        public ModelUnitClass get_UnitClass()
        {
            return this.<UnitClass>k__BackingField;
        }

        // RVA: 0x1E5F478 Offset: 0x1E5F478
        public void set_UnitClass(ModelUnitClass value)
        {
            this.<UnitClass>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5F480 Offset: 0x1E5F480
        public ModelSector get_Sector()
        {
            return this.<Sector>k__BackingField;
        }

        // RVA: 0x1E5F488 Offset: 0x1E5F488
        public void set_Sector(ModelSector value)
        {
            this.<Sector>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x50), value); // tail call
            return;
        }

        // RVA: 0x1E5F490 Offset: 0x1E5F490
        public Vec3 get_SectorPosition()
        {
            return this;
        }

        // RVA: 0x1E5F49C Offset: 0x1E5F49C
        public void set_SectorPosition(Vec3 value)
        {
            this.<SectorPosition>k__BackingField = f0;
            MEM64(this + 0x60) = f1;
            MEM32(this + 0x60) = f2;
            return;
        }

        // RVA: 0x1E5F4A8 Offset: 0x1E5F4A8
        public InsufficientCreditsMode get_InsufficientCreditsMode()
        {
            return this.<InsufficientCreditsMode>k__BackingField;
        }

        // RVA: 0x1E5F4B0 Offset: 0x1E5F4B0
        public void set_InsufficientCreditsMode(InsufficientCreditsMode value)
        {
            this.<InsufficientCreditsMode>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5F4B8 Offset: 0x1E5F4B8
        public override FleetOrderType get_OrderType()
        {
            return 0x22;
        }

        // RVA: 0x1E5F268 Offset: 0x1E5F268
        public void .ctor()
        {
            this.<InsufficientCreditsMode>k__BackingField = 1;
            MEM32(this + 0x10) = -1;
            MEM8(this + 0x38) = 1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
