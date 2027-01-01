// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP
// TypeDefIndex: 10
// ============================================================================
namespace Pixelfactor.IP
{
    public class AutoDestroyParticles : MonoBehaviour
    {
        // ---- Methods ----

        // RVA: 0x1D687F4 Offset: 0x1D687F4
        private void Update()
        {
            if ((*(0x3B09CBA) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<ParticleSystem>()));
                goto L_1D68834;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<ParticleSystem>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09CBA) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<ParticleSystem>()));
            L_1D68834:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1D6889C;
            }
            t2 = UnityEngine.ParticleSystem.IsAlive(t1);
            if ((t2 & 1) == 0) goto L_1D6885C;
            return;
            L_1D6885C:
            t3 = UnityEngine.Component.get_gameObject(this);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t3;
                goto L_1D68888;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t3;
            L_1D68888:
            UnityEngine.Object.Destroy(x19); // tail call
            return;
            L_1D6889C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D688A0 Offset: 0x1D688A0
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
