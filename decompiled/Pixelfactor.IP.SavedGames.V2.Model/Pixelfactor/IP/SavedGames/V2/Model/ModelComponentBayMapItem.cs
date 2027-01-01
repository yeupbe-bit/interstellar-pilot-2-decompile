// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9858
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelComponentBayMapItem
    {
        // ---- Fields ----
        private int <Id>k__BackingField; // 0x10
        private ModelComponentBayType <Type>k__BackingField; // 0x14
        private string <Name>k__BackingField; // 0x18

        // ---- Methods ----

        // RVA: 0x1E596E0 Offset: 0x1E596E0
        public int get_Id()
        {
            return this.<Id>k__BackingField;
        }

        // RVA: 0x1E596E8 Offset: 0x1E596E8
        public void set_Id(int value)
        {
            this.<Id>k__BackingField = value;
            return;
        }

        // RVA: 0x1E596F0 Offset: 0x1E596F0
        public ModelComponentBayType get_Type()
        {
            return this.<Type>k__BackingField;
        }

        // RVA: 0x1E596F8 Offset: 0x1E596F8
        public void set_Type(ModelComponentBayType value)
        {
            this.<Type>k__BackingField = value;
            return;
        }

        // RVA: 0x1E59700 Offset: 0x1E59700
        public string get_Name()
        {
            return this.<Name>k__BackingField;
        }

        // RVA: 0x1E59708 Offset: 0x1E59708
        public void set_Name(string value)
        {
            this.<Name>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1E593C0 Offset: 0x1E593C0
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
