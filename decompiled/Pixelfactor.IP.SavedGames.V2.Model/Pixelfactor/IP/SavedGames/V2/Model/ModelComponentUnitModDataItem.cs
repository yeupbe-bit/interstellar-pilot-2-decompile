// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9873
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelComponentUnitModDataItem
    {
        // ---- Fields ----
        private int <BayId>k__BackingField; // 0x10
        private ModelComponentClass <ComponentClass>k__BackingField; // 0x14

        // ---- Methods ----

        // RVA: 0x1E59D88 Offset: 0x1E59D88
        public int get_BayId()
        {
            return this.<BayId>k__BackingField;
        }

        // RVA: 0x1E59D90 Offset: 0x1E59D90
        public void set_BayId(int value)
        {
            this.<BayId>k__BackingField = value;
            return;
        }

        // RVA: 0x1E59D98 Offset: 0x1E59D98
        public ModelComponentClass get_ComponentClass()
        {
            return this.<ComponentClass>k__BackingField;
        }

        // RVA: 0x1E59DA0 Offset: 0x1E59DA0
        public void set_ComponentClass(ModelComponentClass value)
        {
            this.<ComponentClass>k__BackingField = value;
            return;
        }

        // RVA: 0x1E59DA8 Offset: 0x1E59DA8
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
