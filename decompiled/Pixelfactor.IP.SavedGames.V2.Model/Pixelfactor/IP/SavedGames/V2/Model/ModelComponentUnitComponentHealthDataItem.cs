// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9866
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelComponentUnitComponentHealthDataItem
    {
        // ---- Fields ----
        private int <BayId>k__BackingField; // 0x10
        private float <Health>k__BackingField; // 0x14

        // ---- Methods ----

        // RVA: 0x1E598C0 Offset: 0x1E598C0
        public int get_BayId()
        {
            return this.<BayId>k__BackingField;
        }

        // RVA: 0x1E598C8 Offset: 0x1E598C8
        public void set_BayId(int value)
        {
            this.<BayId>k__BackingField = value;
            return;
        }

        // RVA: 0x1E598D0 Offset: 0x1E598D0
        public float get_Health()
        {
            return this;
        }

        // RVA: 0x1E598D8 Offset: 0x1E598D8
        public void set_Health(float value)
        {
            this.<Health>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E598E0 Offset: 0x1E598E0
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
