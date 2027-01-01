// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9875
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelComponentUnitShieldHealthDataItem
    {
        // ---- Fields ----
        private int <ShieldPointIndex>k__BackingField; // 0x10
        private float <Health>k__BackingField; // 0x14

        // ---- Methods ----

        // RVA: 0x1E59E48 Offset: 0x1E59E48
        public int get_ShieldPointIndex()
        {
            return this.<ShieldPointIndex>k__BackingField;
        }

        // RVA: 0x1E59E50 Offset: 0x1E59E50
        public void set_ShieldPointIndex(int value)
        {
            this.<ShieldPointIndex>k__BackingField = value;
            return;
        }

        // RVA: 0x1E59E58 Offset: 0x1E59E58
        public float get_Health()
        {
            return this;
        }

        // RVA: 0x1E59E60 Offset: 0x1E59E60
        public void set_Health(float value)
        {
            this.<Health>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E59E68 Offset: 0x1E59E68
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
