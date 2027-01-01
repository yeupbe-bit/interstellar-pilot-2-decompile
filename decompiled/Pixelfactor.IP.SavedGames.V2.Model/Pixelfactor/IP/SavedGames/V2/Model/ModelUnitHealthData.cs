// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9924
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelUnitHealthData
    {
        // ---- Fields ----
        private bool <IsDestroyed>k__BackingField; // 0x10
        private float <Health>k__BackingField; // 0x14
        private Nullable<float> <MaxHealth>k__BackingField; // 0x18

        // ---- Methods ----

        // RVA: 0x1E5C794 Offset: 0x1E5C794
        public bool get_IsDestroyed()
        {
            return this.<IsDestroyed>k__BackingField;
        }

        // RVA: 0x1E5C79C Offset: 0x1E5C79C
        public void set_IsDestroyed(bool value)
        {
            this.<IsDestroyed>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5C7A8 Offset: 0x1E5C7A8
        public float get_Health()
        {
            return this;
        }

        // RVA: 0x1E5C7B0 Offset: 0x1E5C7B0
        public void set_Health(float value)
        {
            this.<Health>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5C7B8 Offset: 0x1E5C7B8
        public Nullable<float> get_MaxHealth()
        {
            return this.<MaxHealth>k__BackingField;
        }

        // RVA: 0x1E5C7C0 Offset: 0x1E5C7C0
        public void set_MaxHealth(Nullable<float> value)
        {
            this.<MaxHealth>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5C7C8 Offset: 0x1E5C7C8
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
