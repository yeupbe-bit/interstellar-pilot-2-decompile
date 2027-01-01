// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes
// TypeDefIndex: 10035
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes
{
    public class ModelActiveExploreSectorOrder : ModelActiveFleetOrder
    {
        // ---- Fields ----
        private Nullable<Vec3> <CurrentTargetSectorPosition>k__BackingField; // 0x28
        private List<Vec3> <SectorPositionsToExplore>k__BackingField; // 0x38

        // ---- Methods ----

        // RVA: 0x1E5FAB8 Offset: 0x1E5FAB8
        public Nullable<Vec3> get_CurrentTargetSectorPosition()
        {
            return this.<CurrentTargetSectorPosition>k__BackingField;
        }

        // RVA: 0x1E5FAC4 Offset: 0x1E5FAC4
        public void set_CurrentTargetSectorPosition(Nullable<Vec3> value)
        {
            this.<CurrentTargetSectorPosition>k__BackingField = value;
            MEM64(this + 0x30) = x2;
            return;
        }

        // RVA: 0x1E5FACC Offset: 0x1E5FACC
        public List<Vec3> get_SectorPositionsToExplore()
        {
            return this.<SectorPositionsToExplore>k__BackingField;
        }

        // RVA: 0x1E5FAD4 Offset: 0x1E5FAD4
        public void set_SectorPositionsToExplore(List<Vec3> value)
        {
            this.<SectorPositionsToExplore>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x38), value); // tail call
            return;
        }

        // RVA: 0x1E5E7E0 Offset: 0x1E5E7E0
        public void .ctor()
        {
            if ((*(0x3B0A3CE) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<Vec3>));
                goto L_1E5E820;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Vec3>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Vec3>));
            *(0x3B0A3CE) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<Vec3>));
            L_1E5E820:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E5E868;
            System.Collections.Generic.List<Vec3>.ctor(x0, 0x14);
            this.<SectorPositionsToExplore>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x38), x0);
            System.Object.ctor(this); // tail call
            return;
            L_1E5E868:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
