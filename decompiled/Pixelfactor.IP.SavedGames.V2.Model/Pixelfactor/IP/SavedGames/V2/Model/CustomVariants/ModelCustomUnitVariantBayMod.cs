// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.CustomVariants
// TypeDefIndex: 10084
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.CustomVariants
{
    public class ModelCustomUnitVariantBayMod
    {
        // ---- Fields ----
        private int <BayId>k__BackingField; // 0x10
        private ModelComponentClass <ComponentClass>k__BackingField; // 0x14

        // ---- Methods ----

        // RVA: 0x1E605F4 Offset: 0x1E605F4
        public int get_BayId()
        {
            return this.<BayId>k__BackingField;
        }

        // RVA: 0x1E605FC Offset: 0x1E605FC
        public void set_BayId(int value)
        {
            this.<BayId>k__BackingField = value;
            return;
        }

        // RVA: 0x1E60604 Offset: 0x1E60604
        public ModelComponentClass get_ComponentClass()
        {
            return this.<ComponentClass>k__BackingField;
        }

        // RVA: 0x1E6060C Offset: 0x1E6060C
        public void set_ComponentClass(ModelComponentClass value)
        {
            this.<ComponentClass>k__BackingField = value;
            return;
        }

        // RVA: 0x1E60614 Offset: 0x1E60614
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
