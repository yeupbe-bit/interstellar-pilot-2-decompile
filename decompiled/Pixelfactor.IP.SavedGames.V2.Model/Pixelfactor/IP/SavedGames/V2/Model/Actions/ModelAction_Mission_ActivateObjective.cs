// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Actions
// TypeDefIndex: 10109
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Actions
{
    public class ModelAction_Mission_ActivateObjective : ModelAction
    {
        // ---- Fields ----
        private List<ModelMissionObjective> <Objectives>k__BackingField; // 0x10

        // ---- Methods ----

        // RVA: 0x1E60FB0 Offset: 0x1E60FB0
        public override ActionType get_Type()
        {
            return 0x1;
        }

        // RVA: 0x1E60FBC Offset: 0x1E60FBC
        public List<ModelMissionObjective> get_Objectives()
        {
            return this.<Objectives>k__BackingField;
        }

        // RVA: 0x1E60FC4 Offset: 0x1E60FC4
        public void set_Objectives(List<ModelMissionObjective> value)
        {
            this.<Objectives>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x1E60CDC Offset: 0x1E60CDC
        public void .ctor()
        {
            if ((*(0x3B0A3D6) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<ModelMissionObjective>));
                goto L_1E60D1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelMissionObjective>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelMissionObjective>));
            *(0x3B0A3D6) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<ModelMissionObjective>));
            L_1E60D1C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E60D60;
            System.Collections.Generic.List<object>.ctor(x0);
            this.<Objectives>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x10), x0);
            System.Object.ctor(this); // tail call
            return;
            L_1E60D60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
