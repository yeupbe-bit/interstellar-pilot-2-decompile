// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1153
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class ActiveUnitExplosion : MonoBehaviour
    {
        // ---- Fields ----
        public Unit DestroyedUnit; // 0x18

        // ---- Methods ----

        // RVA: 0x1F3405C Offset: 0x1F3405C
        private void Update()
        {
            if ((*(0x3B0AC7A) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F34090;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC7A) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F34090:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.DestroyedUnit;
                goto L_1F340A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.DestroyedUnit;
            L_1F340A4:
            t1 = UnityEngine.Object.op_Implicit(x20);
            if ((t1 & 1) == 0) goto L_1F340FC;
            t2 = UnityEngine.Component.get_transform(this);
            if (this.DestroyedUnit == 0) {
                x0 = t2;
                goto L_1F34108;
            }
            t3 = UnityEngine.Component.get_transform(this.DestroyedUnit);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F34108;
            }
            t4 = UnityEngine.Transform.get_position(t3);
            if (t2 == 0) {
                x0 = t4;
                goto L_1F34108;
            }
            UnityEngine.Transform.set_position(t2, 0); // tail call
            return;
            L_1F340FC:
            return;
            L_1F34108:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3410C Offset: 0x1F3410C
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
