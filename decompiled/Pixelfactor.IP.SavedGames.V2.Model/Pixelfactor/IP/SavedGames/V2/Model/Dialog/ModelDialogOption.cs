// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Dialog
// TypeDefIndex: 10081
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Dialog
{
    public class ModelDialogOption
    {
        // ---- Fields ----
        private int <CreditsCost>k__BackingField; // 0x10
        private ModelDialogStage <TargetDialogStage>k__BackingField; // 0x18
        private string <Text>k__BackingField; // 0x20
        private int <NumTimesSelected>k__BackingField; // 0x28
        private int <Id>k__BackingField; // 0x2C

        // ---- Methods ----

        // RVA: 0x1E602DC Offset: 0x1E602DC
        public int get_CreditsCost()
        {
            return this.<CreditsCost>k__BackingField;
        }

        // RVA: 0x1E602E4 Offset: 0x1E602E4
        public void set_CreditsCost(int value)
        {
            this.<CreditsCost>k__BackingField = value;
            return;
        }

        // RVA: 0x1E602EC Offset: 0x1E602EC
        public ModelDialogStage get_TargetDialogStage()
        {
            return this.<TargetDialogStage>k__BackingField;
        }

        // RVA: 0x1E602F4 Offset: 0x1E602F4
        public void set_TargetDialogStage(ModelDialogStage value)
        {
            this.<TargetDialogStage>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1E602FC Offset: 0x1E602FC
        public string get_Text()
        {
            return this.<Text>k__BackingField;
        }

        // RVA: 0x1E60304 Offset: 0x1E60304
        public void set_Text(string value)
        {
            this.<Text>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x1E6030C Offset: 0x1E6030C
        public int get_NumTimesSelected()
        {
            return this.<NumTimesSelected>k__BackingField;
        }

        // RVA: 0x1E60314 Offset: 0x1E60314
        public void set_NumTimesSelected(int value)
        {
            this.<NumTimesSelected>k__BackingField = value;
            return;
        }

        // RVA: 0x1E6031C Offset: 0x1E6031C
        public int get_Id()
        {
            return this.<Id>k__BackingField;
        }

        // RVA: 0x1E60324 Offset: 0x1E60324
        public void set_Id(int value)
        {
            this.<Id>k__BackingField = value;
            return;
        }

        // RVA: 0x1E6032C Offset: 0x1E6032C
        public void .ctor()
        {
            this.<Id>k__BackingField = -1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
