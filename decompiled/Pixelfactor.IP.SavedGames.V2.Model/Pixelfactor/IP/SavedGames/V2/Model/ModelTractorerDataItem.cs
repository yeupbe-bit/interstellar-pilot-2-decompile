// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9917
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelTractorerDataItem
    {
        // ---- Fields ----
        private ModelUnit <TractoredUnit>k__BackingField; // 0x10
        private ModelUnit <TractoringUnit>k__BackingField; // 0x18

        // ---- Methods ----

        // RVA: 0x1E5C3F8 Offset: 0x1E5C3F8
        public ModelUnit get_TractoredUnit()
        {
            return this.<TractoredUnit>k__BackingField;
        }

        // RVA: 0x1E5C400 Offset: 0x1E5C400
        public void set_TractoredUnit(ModelUnit value)
        {
            this.<TractoredUnit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x1E5C408 Offset: 0x1E5C408
        public ModelUnit get_TractoringUnit()
        {
            return this.<TractoringUnit>k__BackingField;
        }

        // RVA: 0x1E5C410 Offset: 0x1E5C410
        public void set_TractoringUnit(ModelUnit value)
        {
            this.<TractoringUnit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1E5C418 Offset: 0x1E5C418
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
