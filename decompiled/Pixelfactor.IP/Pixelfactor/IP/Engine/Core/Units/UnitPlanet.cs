// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Core.Units
// TypeDefIndex: 2191
// ============================================================================
namespace Pixelfactor.IP.Engine.Core.Units
{
    public class UnitPlanet : MonoBehaviour
    {
        // ---- Fields ----
        public Vector3 Rotation; // 0x18
        public float RotationRateMultiplier; // 0x24

        // ---- Methods ----

        // RVA: 0x2133164 Offset: 0x2133164
        public bool get_IsMoon()
        {
            if ((*(0x3B0BE38) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                x22 = &slot(methodof(UnityEngine.Component.GetComponent<Moon>()));
                goto L_21331B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Moon>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BE38) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            x22 = &slot(methodof(UnityEngine.Component.GetComponent<Moon>()));
            L_21331B0:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t1;
                goto L_21331D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t1;
            L_21331D4:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
        }

        // RVA: 0x21331F0 Offset: 0x21331F0
        public void .ctor()
        {
            this.RotationRateMultiplier = 0x3f800000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
