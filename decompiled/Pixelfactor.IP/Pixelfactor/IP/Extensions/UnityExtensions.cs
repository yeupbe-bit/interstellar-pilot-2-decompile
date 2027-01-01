// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Extensions
// TypeDefIndex: 1044
// ============================================================================
namespace Pixelfactor.IP.Extensions
{
    public static class UnityExtensions
    {
        // ---- Methods ----

        // RVA: 0x1F05DE4 Offset: 0x1F05DE4
        public static void ToWorldOrigin(Transform transform)
        {
            if (*(0x3B0666F) != 0) {
                x0 = transform;
                x19 = transform;
                goto L_1F05E10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_1F05E10:
            if (transform == 0) goto L_1F05E84;
            UnityEngine.Transform.set_position(transform, 0);
            if (*(0x3B06670) != 0) goto L_1F05E58;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Quaternion));
            *(0x3B06670) = 1;
            L_1F05E58:
            UnityEngine.Transform.set_rotation(transform, 0); // tail call
            return;
            L_1F05E84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
