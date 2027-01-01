// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Dialog
// TypeDefIndex: 10079
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Dialog
{
    public class ModelDialog
    {
        // ---- Fields ----
        private bool <AllowShow>k__BackingField; // 0x10
        private ModelDialogStage <EntryStage>k__BackingField; // 0x18
        private int <Id>k__BackingField; // 0x20
        private List<ModelDialogStage> <Stages>k__BackingField; // 0x28
        private ModelPerson <Owner>k__BackingField; // 0x30

        // ---- Methods ----

        // RVA: 0x1E60190 Offset: 0x1E60190
        public bool get_AllowShow()
        {
            return this.<AllowShow>k__BackingField;
        }

        // RVA: 0x1E60198 Offset: 0x1E60198
        public void set_AllowShow(bool value)
        {
            this.<AllowShow>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E601A4 Offset: 0x1E601A4
        public ModelDialogStage get_EntryStage()
        {
            return this.<EntryStage>k__BackingField;
        }

        // RVA: 0x1E601AC Offset: 0x1E601AC
        public void set_EntryStage(ModelDialogStage value)
        {
            this.<EntryStage>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1E601B4 Offset: 0x1E601B4
        public int get_Id()
        {
            return this.<Id>k__BackingField;
        }

        // RVA: 0x1E601BC Offset: 0x1E601BC
        public void set_Id(int value)
        {
            this.<Id>k__BackingField = value;
            return;
        }

        // RVA: 0x1E601C4 Offset: 0x1E601C4
        public List<ModelDialogStage> get_Stages()
        {
            return this.<Stages>k__BackingField;
        }

        // RVA: 0x1E601CC Offset: 0x1E601CC
        public void set_Stages(List<ModelDialogStage> value)
        {
            this.<Stages>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x28), value); // tail call
            return;
        }

        // RVA: 0x1E601D4 Offset: 0x1E601D4
        public ModelPerson get_Owner()
        {
            return this.<Owner>k__BackingField;
        }

        // RVA: 0x1E601DC Offset: 0x1E601DC
        public void set_Owner(ModelPerson value)
        {
            this.<Owner>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x30), value); // tail call
            return;
        }

        // RVA: 0x1E601E4 Offset: 0x1E601E4
        public void .ctor()
        {
            if ((*(0x3B0A3D2) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<ModelDialogStage>));
                goto L_1E60224;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelDialogStage>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelDialogStage>));
            *(0x3B0A3D2) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<ModelDialogStage>));
            L_1E60224:
            this.<AllowShow>k__BackingField = 1;
            this.<Id>k__BackingField = -1;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1E6027C;
            System.Collections.Generic.List<object>.ctor(x0, 8);
            this.<Stages>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            System.Object.ctor(this); // tail call
            return;
            L_1E6027C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
