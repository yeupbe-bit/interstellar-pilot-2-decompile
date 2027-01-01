// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1055
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class AsteroidFieldPrefabSettings : MonoBehaviour
    {
        // ---- Fields ----
        public List<GameObject> Prefabs; // 0x18

        // ---- Methods ----

        // RVA: 0x1F071B8 Offset: 0x1F071B8
        public void .ctor()
        {
            if ((*(0x3B0AAC7) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<GameObject>));
                goto L_1F071F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<GameObject>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<GameObject>));
            *(0x3B0AAC7) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<GameObject>));
            L_1F071F8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F0723C;
            System.Collections.Generic.List<object>.ctor(x0);
            this.Prefabs = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1F0723C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
