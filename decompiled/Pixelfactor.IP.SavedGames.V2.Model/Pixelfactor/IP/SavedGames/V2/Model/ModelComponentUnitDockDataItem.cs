// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9869
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelComponentUnitDockDataItem
    {
        // ---- Fields ----
        private ModelUnit <DockedUnit>k__BackingField; // 0x10
        private int <BayId>k__BackingField; // 0x18

        // ---- Methods ----

        // RVA: 0x1E59C18 Offset: 0x1E59C18
        public ModelUnit get_DockedUnit()
        {
            return this.<DockedUnit>k__BackingField;
        }

        // RVA: 0x1E59C20 Offset: 0x1E59C20
        public void set_DockedUnit(ModelUnit value)
        {
            this.<DockedUnit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x1E59C28 Offset: 0x1E59C28
        public int get_BayId()
        {
            return this.<BayId>k__BackingField;
        }

        // RVA: 0x1E59C30 Offset: 0x1E59C30
        public void set_BayId(int value)
        {
            this.<BayId>k__BackingField = value;
            return;
        }

        // RVA: 0x1E59C38 Offset: 0x1E59C38
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
