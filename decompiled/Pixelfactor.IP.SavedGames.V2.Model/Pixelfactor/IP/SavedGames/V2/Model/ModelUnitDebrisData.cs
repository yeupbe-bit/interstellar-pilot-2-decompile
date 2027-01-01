// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9923
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelUnitDebrisData
    {
        // ---- Fields ----
        private int <ScrapQuantity>k__BackingField; // 0x10
        private bool <Expires>k__BackingField; // 0x14
        private double <ExpiryTime>k__BackingField; // 0x18
        private ModelUnitClass <RelatedUnitClass>k__BackingField; // 0x20

        // ---- Methods ----

        // RVA: 0x1E5C748 Offset: 0x1E5C748
        public int get_ScrapQuantity()
        {
            return this.<ScrapQuantity>k__BackingField;
        }

        // RVA: 0x1E5C750 Offset: 0x1E5C750
        public void set_ScrapQuantity(int value)
        {
            this.<ScrapQuantity>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5C758 Offset: 0x1E5C758
        public bool get_Expires()
        {
            return this.<Expires>k__BackingField;
        }

        // RVA: 0x1E5C760 Offset: 0x1E5C760
        public void set_Expires(bool value)
        {
            this.<Expires>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5C76C Offset: 0x1E5C76C
        public double get_ExpiryTime()
        {
            return this;
        }

        // RVA: 0x1E5C774 Offset: 0x1E5C774
        public void set_ExpiryTime(double value)
        {
            this.<ExpiryTime>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5C77C Offset: 0x1E5C77C
        public ModelUnitClass get_RelatedUnitClass()
        {
            return this.<RelatedUnitClass>k__BackingField;
        }

        // RVA: 0x1E5C784 Offset: 0x1E5C784
        public void set_RelatedUnitClass(ModelUnitClass value)
        {
            this.<RelatedUnitClass>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5C78C Offset: 0x1E5C78C
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
