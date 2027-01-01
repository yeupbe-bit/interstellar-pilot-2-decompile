// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9863
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelComponentUnitCargoDataItem
    {
        // ---- Fields ----
        private ModelCargoClass <CargoClass>k__BackingField; // 0x10
        private int <Quantity>k__BackingField; // 0x14

        // ---- Methods ----

        // RVA: 0x1E59800 Offset: 0x1E59800
        public ModelCargoClass get_CargoClass()
        {
            return this.<CargoClass>k__BackingField;
        }

        // RVA: 0x1E59808 Offset: 0x1E59808
        public void set_CargoClass(ModelCargoClass value)
        {
            this.<CargoClass>k__BackingField = value;
            return;
        }

        // RVA: 0x1E59810 Offset: 0x1E59810
        public int get_Quantity()
        {
            return this.<Quantity>k__BackingField;
        }

        // RVA: 0x1E59818 Offset: 0x1E59818
        public void set_Quantity(int value)
        {
            this.<Quantity>k__BackingField = value;
            return;
        }

        // RVA: 0x1E59820 Offset: 0x1E59820
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
