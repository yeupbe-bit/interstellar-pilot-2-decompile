// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Assembly-CSharp.dll
// Namespace: (global)
// TypeDefIndex: 11340
// ============================================================================
public class AutoDestroyPS : MonoBehaviour
{
    // ---- Fields ----
    private float timeLeft; // 0x18

    // ---- Methods ----

    // RVA: 0xBA9958 Offset: 0xBA9958
    private void Awake()
    {
        if ((*(0x3B06654) & 1) != 0) {
            x19 = this;
            x20 = &slot(methodof(UnityEngine.Component.GetComponent<ParticleSystem>()));
            goto L_BA999C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<ParticleSystem>()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B06654) = 1;
        x20 = &slot(methodof(UnityEngine.Component.GetComponent<ParticleSystem>()));
        L_BA999C:
        local_8 = 0;
        t1 = UnityEngine.Component.GetComponent<object>(this);
        if (t1 == 0) {
            x0 = t1;
            goto L_BA9A30;
        }
        t2 = UnityEngine.ParticleSystem.get_main(t1);
        local_8 = t2;
        t3 = UnityEngine.ParticleSystem.MainModule.get_startLifetimeMultiplier((sp + 8));
        t4 = UnityEngine.ParticleSystem.MainModule.get_duration((sp + 8));
        this.timeLeft = (t3 + t4);
        t5 = UnityEngine.Component.get_gameObject(this);
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            f8 = this.timeLeft;
            x19 = t5;
            goto L_BA9A10;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        f8 = this.timeLeft;
        x19 = t5;
        L_BA9A10:
        UnityEngine.Object.Destroy(x19, 0);
        return;
        L_BA9A30:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0xBA9A34 Offset: 0xBA9A34
    public void .ctor()
    {
        UnityEngine.MonoBehaviour.ctor(this); // tail call
        return;
    }
}
