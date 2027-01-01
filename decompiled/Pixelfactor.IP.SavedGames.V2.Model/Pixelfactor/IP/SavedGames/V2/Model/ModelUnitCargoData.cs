// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9921
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelUnitCargoData
    {
        // ---- Fields ----
        private ModelCargoClass <CargoClass>k__BackingField; // 0x10
        private int <Quantity>k__BackingField; // 0x14
        private bool <Expires>k__BackingField; // 0x18
        private double <SpawnTime>k__BackingField; // 0x20

        // ---- Methods ----

        // RVA: 0x1E5C6FC Offset: 0x1E5C6FC
        public ModelCargoClass get_CargoClass()
        {
            return this.<CargoClass>k__BackingField;
        }

        // RVA: 0x1E5C704 Offset: 0x1E5C704
        public void set_CargoClass(ModelCargoClass value)
        {
            this.<CargoClass>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5C70C Offset: 0x1E5C70C
        public int get_Quantity()
        {
            return this.<Quantity>k__BackingField;
        }

        // RVA: 0x1E5C714 Offset: 0x1E5C714
        public void set_Quantity(int value)
        {
            this.<Quantity>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5C71C Offset: 0x1E5C71C
        public bool get_Expires()
        {
            return this.<Expires>k__BackingField;
        }

        // RVA: 0x1E5C724 Offset: 0x1E5C724
        public void set_Expires(bool value)
        {
            this.<Expires>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5C730 Offset: 0x1E5C730
        public double get_SpawnTime()
        {
            return this;
        }

        // RVA: 0x1E5C738 Offset: 0x1E5C738
        public void set_SpawnTime(double value)
        {
            this.<SpawnTime>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5C740 Offset: 0x1E5C740
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
