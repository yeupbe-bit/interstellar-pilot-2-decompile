// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9871
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelComponentUnitFactoryItemData
    {
        // ---- Fields ----
        private CargoFactoryItemState <State>k__BackingField; // 0x10
        private float <ProductionElapsed>k__BackingField; // 0x14

        // ---- Methods ----

        // RVA: 0x1E59CD8 Offset: 0x1E59CD8
        public CargoFactoryItemState get_State()
        {
            return this.<State>k__BackingField;
        }

        // RVA: 0x1E59CE0 Offset: 0x1E59CE0
        public void set_State(CargoFactoryItemState value)
        {
            this.<State>k__BackingField = value;
            return;
        }

        // RVA: 0x1E59CE8 Offset: 0x1E59CE8
        public float get_ProductionElapsed()
        {
            return this;
        }

        // RVA: 0x1E59CF0 Offset: 0x1E59CF0
        public void set_ProductionElapsed(float value)
        {
            this.<ProductionElapsed>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E59CF8 Offset: 0x1E59CF8
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
