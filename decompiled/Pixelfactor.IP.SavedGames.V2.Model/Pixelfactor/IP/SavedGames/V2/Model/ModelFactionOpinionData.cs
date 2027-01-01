// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9882
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelFactionOpinionData
    {
        // ---- Fields ----
        public List<ModelFactionOpinionDataItem> Items; // 0x10

        // ---- Methods ----

        // RVA: 0x1E5A7BC Offset: 0x1E5A7BC
        public void .ctor()
        {
            if ((*(0x3B0A3B5) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<ModelFactionOpinionDataItem>));
                goto L_1E5A7FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionOpinionDataItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelFactionOpinionDataItem>));
            *(0x3B0A3B5) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<ModelFactionOpinionDataItem>));
            L_1E5A7FC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E5A840;
            System.Collections.Generic.List<object>.ctor(x0);
            this.Items = x0;
            IL2CPP_WRITE_BARRIER((this + 0x10), x0);
            System.Object.ctor(this); // tail call
            return;
            L_1E5A840:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
