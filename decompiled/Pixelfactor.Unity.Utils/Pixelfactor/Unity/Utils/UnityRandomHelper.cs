// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.Unity.Utils.dll
// Namespace: Pixelfactor.Unity.Utils
// TypeDefIndex: 11599
// ============================================================================
namespace Pixelfactor.Unity.Utils
{
    public static class UnityRandomHelper
    {
        // ---- Methods ----

        // RVA: 0x21FFB48 Offset: 0x21FFB48
        public static bool RandBoolean()
        {
            t1 = UnityEngine.Random.Range(0, 2);
            return (t1 == 0 ? 1 : 0);
        }

        // RVA: 0x21FFB6C Offset: 0x21FFB6C
        public static float RandomSign()
        {
            t1 = UnityEngine.Random.Range(0, 2);
            return t1;
        }

        // RVA: 0x21FFB98 Offset: 0x21FFB98
        public static int RandomRangeWithPower(int min, int max, float power)
        {
            UnityEngine.Random.get_value();
            t1 = powf(f0, f0);
            if (*(0x3B06C10) != 0) {
                f8 = (float)(min);
                f9 = (((float)(max) - (float)(min)) * (t1 >= 0 ? min(t1, ?) : 0));
                goto L_21FFC04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06C10) = 1;
            f8 = (float)(min);
            f9 = (((float)(max) - (float)(min)) * (t1 >= 0 ? min(t1, ?) : 0));
            L_21FFC04:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f9 = (f9 + f8);
                x0 = typeof(System.Math);
                goto L_21FFC20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f9 = (f9 + f8);
            L_21FFC20:
            modf((sp + 0x18));
            if (f9 >= 0) {
                f8 = ((int)(f9));
                goto L_21FFC50;
            }
            if (f0 != ?) {
                f1 = ?;
                f8 = ((int)(f9));
                goto L_21FFC78;
            }
            f0 = local_18;
            f1 = ?;
            goto L_21FFC64;
            L_21FFC50:
            if (f0 != ?) {
                f1 = ?;
                goto L_21FFC84;
            }
            f0 = local_18;
            f1 = ?;
            L_21FFC64:
            f0 = ((((int)(f0)) & 1) == 0 ? f0 : (f0 + f1));
            goto L_21FFC8C;
            L_21FFC78:
            f0 = ((int)((f8 + f1)));
            goto L_21FFC8C;
            L_21FFC84:
            f0 = ((int)((f8 + f1)));
            L_21FFC8C:
            return (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0)));
        }

        // RVA: 0x21FFCB4 Offset: 0x21FFCB4
        public static Quaternion RandomYRotation()
        {
            t1 = UnityEngine.Random.Range(0, x1);
            return UnityEngine.Quaternion.Internal_FromEulerRad(0); // tail call
        }
    }
}
