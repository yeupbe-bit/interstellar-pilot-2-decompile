// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9877
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelDitchedUnit
    {
        // ---- Fields ----
        private ModelUnit <Unit>k__BackingField; // 0x10
        private int <ExpiryTime>k__BackingField; // 0x18

        // ---- Methods ----

        // RVA: 0x1E59EA8 Offset: 0x1E59EA8
        public ModelUnit get_Unit()
        {
            return this.<Unit>k__BackingField;
        }

        // RVA: 0x1E59EB0 Offset: 0x1E59EB0
        public void set_Unit(ModelUnit value)
        {
            this.<Unit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x1E59EB8 Offset: 0x1E59EB8
        public int get_ExpiryTime()
        {
            return this.<ExpiryTime>k__BackingField;
        }

        // RVA: 0x1E59EC0 Offset: 0x1E59EC0
        public void set_ExpiryTime(int value)
        {
            this.<ExpiryTime>k__BackingField = value;
            return;
        }

        // RVA: 0x1E59EC8 Offset: 0x1E59EC8
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
