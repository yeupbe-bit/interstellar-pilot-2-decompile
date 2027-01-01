// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Dialog
// TypeDefIndex: 10082
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Dialog
{
    public class ModelDialogStage
    {
        // ---- Fields ----
        private List<ModelDialogMessage> <Messages>k__BackingField; // 0x10
        private List<ModelDialogOption> <Options>k__BackingField; // 0x18
        private int <Id>k__BackingField; // 0x20
        private int <NumTimesShown>k__BackingField; // 0x24
        private ModelDialogStage <NextDialogStage>k__BackingField; // 0x28
        private bool <ChangeDialogEntryStageWhenShown>k__BackingField; // 0x30
        private ModelDialogStage <NewDialogEntryStage>k__BackingField; // 0x38

        // ---- Methods ----

        // RVA: 0x1E6033C Offset: 0x1E6033C
        public List<ModelDialogMessage> get_Messages()
        {
            return this.<Messages>k__BackingField;
        }

        // RVA: 0x1E60344 Offset: 0x1E60344
        public void set_Messages(List<ModelDialogMessage> value)
        {
            this.<Messages>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x1E6034C Offset: 0x1E6034C
        public List<ModelDialogOption> get_Options()
        {
            return this.<Options>k__BackingField;
        }

        // RVA: 0x1E60354 Offset: 0x1E60354
        public void set_Options(List<ModelDialogOption> value)
        {
            this.<Options>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1E6035C Offset: 0x1E6035C
        public int get_Id()
        {
            return this.<Id>k__BackingField;
        }

        // RVA: 0x1E60364 Offset: 0x1E60364
        public void set_Id(int value)
        {
            this.<Id>k__BackingField = value;
            return;
        }

        // RVA: 0x1E6036C Offset: 0x1E6036C
        public int get_NumTimesShown()
        {
            return this.<NumTimesShown>k__BackingField;
        }

        // RVA: 0x1E60374 Offset: 0x1E60374
        public void set_NumTimesShown(int value)
        {
            this.<NumTimesShown>k__BackingField = value;
            return;
        }

        // RVA: 0x1E6037C Offset: 0x1E6037C
        public ModelDialogStage get_NextDialogStage()
        {
            return this.<NextDialogStage>k__BackingField;
        }

        // RVA: 0x1E60384 Offset: 0x1E60384
        public void set_NextDialogStage(ModelDialogStage value)
        {
            this.<NextDialogStage>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x28), value); // tail call
            return;
        }

        // RVA: 0x1E6038C Offset: 0x1E6038C
        public bool get_ChangeDialogEntryStageWhenShown()
        {
            return this.<ChangeDialogEntryStageWhenShown>k__BackingField;
        }

        // RVA: 0x1E60394 Offset: 0x1E60394
        public void set_ChangeDialogEntryStageWhenShown(bool value)
        {
            this.<ChangeDialogEntryStageWhenShown>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E603A0 Offset: 0x1E603A0
        public ModelDialogStage get_NewDialogEntryStage()
        {
            return this.<NewDialogEntryStage>k__BackingField;
        }

        // RVA: 0x1E603A8 Offset: 0x1E603A8
        public void set_NewDialogEntryStage(ModelDialogStage value)
        {
            this.<NewDialogEntryStage>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x38), value); // tail call
            return;
        }

        // RVA: 0x1E603B0 Offset: 0x1E603B0
        public void .ctor()
        {
            if ((*(0x3B0A3D3) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<ModelDialogMessage>));
                goto L_1E60408;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelDialogMessage>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelDialogOption>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelDialogOption>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelDialogMessage>));
            *(0x3B0A3D3) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<ModelDialogMessage>));
            L_1E60408:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E6048C;
            System.Collections.Generic.List<object>.ctor(x0, 4);
            this.<Messages>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x10), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ModelDialogOption>));
            if (x0 == 0) goto L_1E6048C;
            System.Collections.Generic.List<object>.ctor(x0, 4);
            this.<Options>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            System.Object.ctor(this); // tail call
            return;
            L_1E6048C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
