// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1160
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class AsteroidClass : MonoBehaviour
    {
        // ---- Fields ----
        public List<Transform> RandomYieldPositions; // 0x18
        public AsteroidType AsteroidType; // 0x20
        public float ProbabilityOfYield; // 0x28
        public int MaxYieldQuantity; // 0x2C
        public int MinYieldQuantity; // 0x30
        public int MinTotalYield; // 0x34
        public int MaxTotalYield; // 0x38
        public ExplosionClass YieldExplosionClass; // 0x40
        public List<AsteroidYieldItem> AsteroidYieldItems; // 0x48

        // ---- Methods ----

        // RVA: 0x1F36DBC Offset: 0x1F36DBC
        public void .ctor()
        {
            if ((*(0x3B0AC90) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<Transform>));
                goto L_1F36DFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Transform>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Transform>));
            *(0x3B0AC90) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<Transform>));
            L_1F36DFC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F36E58;
            System.Collections.Generic.List<object>.ctor(x0);
            this.RandomYieldPositions = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            this.ProbabilityOfYield = 0x3e4c;
            this.MaxYieldQuantity = *(0x2B42910);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1F36E58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
