// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 2
// ============================================================================
public class RealTime : MonoBehaviour
{
    // ---- Fields ----
    private static RealTime mInst; // 0x0
    private float mRealTime; // 0x18
    private float mRealDelta; // 0x1C

    // ---- Methods ----

    // RVA: 0x1D67894 Offset: 0x1D67894
    public static float get_time()
    {
        if ((*(0x3B09CA9) & 1) != 0) {
            x19 = &slot(typeof(UnityEngine.Object));
            x20 = &slot(typeof(RealTime));
            goto L_1D678D8;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(RealTime));
        *(0x3B09CA9) = 1;
        x19 = &slot(typeof(UnityEngine.Object));
        x20 = &slot(typeof(RealTime));
        L_1D678D8:
        if (MEM32(MEM64(x19) + 0xE0) != 0) {
            x19 = MEM64(MEM64(MEM64(x20) + 0xB8));
            goto L_1D678F4;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
        x19 = MEM64(MEM64(MEM64(x20) + 0xB8));
        L_1D678F4:
        t1 = UnityEngine.Object.op_Equality(x19, 0);
        if ((t1 & 1) == 0) {
            x0 = t1;
            goto L_1D6790C;
        }
        RealTime.Spawn();
        L_1D6790C:
        if (MEM64(MEM64(MEM64(x20) + 0xB8)) == 0) goto L_1D6792C;
        return x0;
        L_1D6792C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D67A44 Offset: 0x1D67A44
    public static float get_deltaTime()
    {
        if ((*(0x3B09CAA) & 1) != 0) {
            x19 = &slot(typeof(UnityEngine.Object));
            x20 = &slot(typeof(RealTime));
            goto L_1D67A88;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(RealTime));
        *(0x3B09CAA) = 1;
        x19 = &slot(typeof(UnityEngine.Object));
        x20 = &slot(typeof(RealTime));
        L_1D67A88:
        if (MEM32(MEM64(x19) + 0xE0) != 0) {
            x19 = MEM64(MEM64(MEM64(x20) + 0xB8));
            goto L_1D67AA4;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
        x19 = MEM64(MEM64(MEM64(x20) + 0xB8));
        L_1D67AA4:
        t1 = UnityEngine.Object.op_Equality(x19, 0);
        if ((t1 & 1) == 0) {
            x0 = t1;
            goto L_1D67ABC;
        }
        RealTime.Spawn();
        L_1D67ABC:
        if (MEM64(MEM64(MEM64(x20) + 0xB8)) == 0) goto L_1D67ADC;
        return x0;
        L_1D67ADC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D67930 Offset: 0x1D67930
    private static void Spawn()
    {
        if ((*(0x3B09CAB) & 1) != 0) {
            x20 = &slot(typeof(UnityEngine.GameObject));
            goto L_1D67994;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<RealTime>()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.GameObject));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(RealTime));
        IL2CPP_RUNTIME_CLASS_INIT("_RealTime" /* string literal */);
        *(0x3B09CAB) = 1;
        x20 = &slot(typeof(UnityEngine.GameObject));
        L_1D67994:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1D67A40;
        UnityEngine.GameObject.ctor(x0, "_RealTime" /* string literal */);
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x19 = x0;
            x20 = &slot(typeof(RealTime));
            x21 = &slot(methodof(UnityEngine.GameObject.AddComponent<RealTime>()));
            goto L_1D679E0;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x19 = x0;
        x20 = &slot(typeof(RealTime));
        x21 = &slot(methodof(UnityEngine.GameObject.AddComponent<RealTime>()));
        L_1D679E0:
        UnityEngine.Object.DontDestroyOnLoad(x19);
        t1 = UnityEngine.GameObject.AddComponent<object>(x19);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = t1;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), t1);
        t2 = UnityEngine.Time.get_realtimeSinceStartup();
        if (MEM64(MEM64(MEM64(x20) + 0xB8)) == 0) goto L_1D67A40;
        MEM32(MEM64(MEM64(MEM64(x20) + 0xB8)) + 0x18) = t2;
        return;
        L_1D67A40:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D67AE0 Offset: 0x1D67AE0
    private void Update()
    {
        t1 = UnityEngine.Time.get_realtimeSinceStartup();
        this.mRealTime = t1;
        MEM64(this + 0x20) = ((t1 - this.mRealTime) >= 0 ? min((t1 - this.mRealTime), ?) : 0);
        return;
    }

    // RVA: 0x1D67B18 Offset: 0x1D67B18
    public void .ctor()
    {
        UnityEngine.MonoBehaviour.ctor(this); // tail call
        return;
    }
}
