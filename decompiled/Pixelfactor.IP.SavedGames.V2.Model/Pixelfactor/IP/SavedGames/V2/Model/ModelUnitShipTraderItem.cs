// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9927
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelUnitShipTraderItem
    {
        // ---- Fields ----
        private float <SellMultiplier>k__BackingField; // 0x10
        private ModelUnitClass <UnitClass>k__BackingField; // 0x14

        // ---- Methods ----

        // RVA: 0x1E5C8C0 Offset: 0x1E5C8C0
        public float get_SellMultiplier()
        {
            return this;
        }

        // RVA: 0x1E5C8C8 Offset: 0x1E5C8C8
        public void set_SellMultiplier(float value)
        {
            this.<SellMultiplier>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5C8D0 Offset: 0x1E5C8D0
        public ModelUnitClass get_UnitClass()
        {
            return this.<UnitClass>k__BackingField;
        }

        // RVA: 0x1E5C8D8 Offset: 0x1E5C8D8
        public void set_UnitClass(ModelUnitClass value)
        {
            this.<UnitClass>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5C8E0 Offset: 0x1E5C8E0
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
