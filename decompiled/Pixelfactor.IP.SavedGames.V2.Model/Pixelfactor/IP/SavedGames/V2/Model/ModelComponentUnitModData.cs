// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9872
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelComponentUnitModData
    {
        // ---- Fields ----
        public List<ModelComponentUnitModDataItem> Items; // 0x10

        // ---- Methods ----

        // RVA: 0x1E59D00 Offset: 0x1E59D00
        public void .ctor()
        {
            if ((*(0x3B0A3B0) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<ModelComponentUnitModDataItem>));
                goto L_1E59D40;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentUnitModDataItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelComponentUnitModDataItem>));
            *(0x3B0A3B0) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<ModelComponentUnitModDataItem>));
            L_1E59D40:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E59D84;
            System.Collections.Generic.List<object>.ctor(x0);
            this.Items = x0;
            IL2CPP_WRITE_BARRIER((this + 0x10), x0);
            System.Object.ctor(this); // tail call
            return;
            L_1E59D84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
