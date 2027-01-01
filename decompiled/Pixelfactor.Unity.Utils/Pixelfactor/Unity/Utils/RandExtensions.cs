// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.Unity.Utils.dll
// Namespace: Pixelfactor.Unity.Utils
// TypeDefIndex: 11597
// ============================================================================
namespace Pixelfactor.Unity.Utils
{
    public static class RandExtensions
    {
        // ---- Methods ----

        // RVA: 0x21FF998 Offset: 0x21FF998
        public static float NextFloat(Random random)
        {
            if (random == 0) {
                x0 = random;
                goto L_21FF9B8;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(random) + 0x1B8))(random, MEM64(MEM64(random) + 0x1C0), x2, x3, x4, x5, x6, x7);
            return t1;
            L_21FF9B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21FF9BC Offset: 0x21FF9BC
        public static float NextFloat(Random random, float minValue, float maxValue)
        {
            if (random == 0) {
                x0 = random;
                x1 = minValue;
                x2 = maxValue;
                goto L_21FF9F8;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(random) + 0x1B8))(random, MEM64(MEM64(random) + 0x1C0), maxValue, x3, x4, x5, x6, x7);
            return t1;
            L_21FF9F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21FF9FC Offset: 0x21FF9FC
        public static Quaternion RandomQuaternion(Random random)
        {
            if (random == 0) {
                x0 = random;
                goto L_21FFA7C;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(random) + 0x1B8))(random, MEM64(MEM64(random) + 0x1C0), x2, x3, x4, x5, x6, x7);
            t2 = INDIRECT_CALL(MEM64(MEM64(random) + 0x1B8))(random, MEM64(MEM64(random) + 0x1C0), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(random) + 0x1B8))(random, MEM64(MEM64(random) + 0x1C0), x2, x3, x4, x5, x6, x7);
            return UnityEngine.Quaternion.Internal_FromEulerRad(0); // tail call
            L_21FFA7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
