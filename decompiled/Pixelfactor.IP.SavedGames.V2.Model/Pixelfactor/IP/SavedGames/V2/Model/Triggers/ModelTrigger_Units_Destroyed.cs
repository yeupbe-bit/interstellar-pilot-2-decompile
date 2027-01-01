// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Triggers
// TypeDefIndex: 9959
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Triggers
{
    public class ModelTrigger_Units_Destroyed : ModelTrigger
    {
        // ---- Fields ----
        private int <MinCount>k__BackingField; // 0x14
        public List<ModelUnit> Units; // 0x18

        // ---- Methods ----

        // RVA: 0x1E5D524 Offset: 0x1E5D524
        public override TriggerType get_Type()
        {
            return 0x8ca0;
        }

        // RVA: 0x1E5D52C Offset: 0x1E5D52C
        public int get_MinCount()
        {
            return this.<MinCount>k__BackingField;
        }

        // RVA: 0x1E5D534 Offset: 0x1E5D534
        public void set_MinCount(int value)
        {
            this.<MinCount>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5D53C Offset: 0x1E5D53C
        public void .ctor()
        {
            if ((*(0x3B0A3C3) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<ModelUnit>));
                goto L_1E5D57C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelUnit>));
            *(0x3B0A3C3) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<ModelUnit>));
            L_1E5D57C:
            this.<MinCount>k__BackingField = -1;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1E5D5C8;
            System.Collections.Generic.List<object>.ctor(x0);
            this.Units = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            System.Object.ctor(this); // tail call
            return;
            L_1E5D5C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
