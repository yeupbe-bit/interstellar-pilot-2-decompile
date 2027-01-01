// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.CustomVariants
// TypeDefIndex: 10085
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.CustomVariants
{
    public class ModelCustomUnitVariantCargoBayItem
    {
        // ---- Fields ----
        private ModelCargoClass <CargoClass>k__BackingField; // 0x10
        public int Quantity; // 0x14

        // ---- Methods ----

        // RVA: 0x1E6061C Offset: 0x1E6061C
        public ModelCargoClass get_CargoClass()
        {
            return this.<CargoClass>k__BackingField;
        }

        // RVA: 0x1E60624 Offset: 0x1E60624
        public void set_CargoClass(ModelCargoClass value)
        {
            this.<CargoClass>k__BackingField = value;
            return;
        }

        // RVA: 0x1E6062C Offset: 0x1E6062C
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
