// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.Unity.Utils.dll
// Namespace: Pixelfactor.Unity.Utils
// TypeDefIndex: 11598
// ============================================================================
namespace Pixelfactor.Unity.Utils
{
    public class SimpleMeshSineAlpha : MonoBehaviour
    {
        // ---- Methods ----

        // RVA: 0x21FFA80 Offset: 0x21FFA80
        private void Update()
        {
            if ((*(0x3B0C663) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<MeshRenderer>()));
                goto L_21FFABC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<MeshRenderer>()));
            *(0x3B0C663) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<MeshRenderer>()));
            L_21FFABC:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_21FFB3C;
            }
            t2 = UnityEngine.Renderer.get_material(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_21FFB3C;
            }
            UnityEngine.Material.get_color(t2);
            UnityEngine.Time.get_time();
            t3 = Pixelfactor.Maths.Sine01(0);
            t4 = UnityEngine.Renderer.get_material(t1);
            if (t4 == 0) {
                x0 = t4;
                goto L_21FFB3C;
            }
            UnityEngine.Material.set_color(t4, 0); // tail call
            return;
            L_21FFB3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21FFB40 Offset: 0x21FFB40
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
