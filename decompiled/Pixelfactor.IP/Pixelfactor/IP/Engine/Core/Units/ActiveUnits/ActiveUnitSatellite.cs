// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Core.Units.ActiveUnits
// TypeDefIndex: 2199
// ============================================================================
namespace Pixelfactor.IP.Engine.Core.Units.ActiveUnits
{
    public class ActiveUnitSatellite : MonoBehaviour
    {
        // ---- Fields ----
        public ActiveUnit ActiveUnit; // 0x18
        public Transform RotateTarget; // 0x20
        public float RotationRate; // 0x28

        // ---- Methods ----

        // RVA: 0x2133DB0 Offset: 0x2133DB0
        private void Update()
        {
            if ((*(0x3B0BE42) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2133DE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BE42) = 1;
            L_2133DE4:
            if (this.ActiveUnit == 0) goto L_2133EE8;
            if (MEM32(this.ActiveUnit + 0x64) >= 0) goto L_2133E4C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.ActiveUnit + 0x70);
                goto L_2133E1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.ActiveUnit + 0x70);
            L_2133E1C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2133E4C;
            if (this.ActiveUnit == 0) {
                x0 = t1;
                goto L_2133EE8;
            }
            if (MEM64(this.ActiveUnit + 0x70) == 0) {
                x0 = MEM64(this.ActiveUnit + 0x70);
                goto L_2133EE8;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_IsUnderConstruction(MEM64(this.ActiveUnit + 0x70));
            if ((t2 & 1) == 0) goto L_2133E60;
            L_2133E4C:
            return;
            L_2133E60:
            if (this.RotateTarget == 0) {
                x0 = this.RotateTarget;
                goto L_2133EE8;
            }
            t3 = UnityEngine.Component.get_transform(this.RotateTarget);
            if (*(0x3B06671) != 0) {
                x20 = t3;
                goto L_2133E94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B06671) = 1;
            x20 = t3;
            L_2133E94:
            t4 = UnityEngine.Time.get_deltaTime();
            if (x20 == 0) goto L_2133EE8;
            UnityEngine.Transform.Rotate(x20, 0, x2); // tail call
            return;
            L_2133EE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2133EEC Offset: 0x2133EEC
        public void .ctor()
        {
            this.RotationRate = 0x40000000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
