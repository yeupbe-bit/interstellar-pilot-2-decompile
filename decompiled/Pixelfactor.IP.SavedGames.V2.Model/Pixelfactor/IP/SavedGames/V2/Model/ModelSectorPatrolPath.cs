// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9913
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelSectorPatrolPath
    {
        // ---- Fields ----
        private int <Id>k__BackingField; // 0x10
        private ModelSector <Sector>k__BackingField; // 0x18
        private bool <IsLoop>k__BackingField; // 0x20
        private List<ModelSectorPatrolPathNode> <Nodes>k__BackingField; // 0x28

        // ---- Methods ----

        // RVA: 0x1E5C0C4 Offset: 0x1E5C0C4
        public int get_Id()
        {
            return this.<Id>k__BackingField;
        }

        // RVA: 0x1E5C0CC Offset: 0x1E5C0CC
        public void set_Id(int value)
        {
            this.<Id>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5C0D4 Offset: 0x1E5C0D4
        public ModelSector get_Sector()
        {
            return this.<Sector>k__BackingField;
        }

        // RVA: 0x1E5C0DC Offset: 0x1E5C0DC
        public void set_Sector(ModelSector value)
        {
            this.<Sector>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1E5C0E4 Offset: 0x1E5C0E4
        public bool get_IsLoop()
        {
            return this.<IsLoop>k__BackingField;
        }

        // RVA: 0x1E5C0EC Offset: 0x1E5C0EC
        public void set_IsLoop(bool value)
        {
            this.<IsLoop>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5C0F8 Offset: 0x1E5C0F8
        public List<ModelSectorPatrolPathNode> get_Nodes()
        {
            return this.<Nodes>k__BackingField;
        }

        // RVA: 0x1E5C100 Offset: 0x1E5C100
        public void set_Nodes(List<ModelSectorPatrolPathNode> value)
        {
            this.<Nodes>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x28), value); // tail call
            return;
        }

        // RVA: 0x1E5C108 Offset: 0x1E5C108
        public void .ctor()
        {
            if ((*(0x3B0A3BE) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<ModelSectorPatrolPathNode>));
                goto L_1E5C148;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSectorPatrolPathNode>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelSectorPatrolPathNode>));
            *(0x3B0A3BE) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<ModelSectorPatrolPathNode>));
            L_1E5C148:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E5C18C;
            System.Collections.Generic.List<object>.ctor(x0);
            this.<Nodes>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            System.Object.ctor(this); // tail call
            return;
            L_1E5C18C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
