// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Core.Units.ActiveUnits
// TypeDefIndex: 2198
// ============================================================================
namespace Pixelfactor.IP.Engine.Core.Units.ActiveUnits
{
    public class ActiveUnitPlanetClouds : MonoBehaviour
    {
        // ---- Fields ----
        public Transform TransformTarget; // 0x18
        public float CloudRotateRateMultiplier; // 0x20
        public Vector3 BaseRotation; // 0x24

        // ---- Methods ----

        // RVA: 0x2133C68 Offset: 0x2133C68
        private void Update()
        {
        }

        // RVA: 0x2133C6C Offset: 0x2133C6C
        public void Rotate()
        {
            if ((*(0x3B0BE41) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2133CAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BE41) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2133CAC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.TransformTarget;
                goto L_2133CC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.TransformTarget;
            L_2133CC0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2133D90;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2133CEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2133CEC:
            if (*(0x3B067FB) != 0) goto L_2133D0C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2133D0C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2133D20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2133D20:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2133D9C;
            t2 = fmod((MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600) * ((int)(this.CloudRotateRateMultiplier))), *(0x2B428E8));
            t3 = UnityEngine.Quaternion.Internal_FromEulerRad(0);
            if (this.TransformTarget == 0) {
                x0 = t3;
                goto L_2133D9C;
            }
            UnityEngine.Transform.set_localRotation(this.TransformTarget, 0); // tail call
            return;
            L_2133D90:
            return;
            L_2133D9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2133DA0 Offset: 0x2133DA0
        public void .ctor()
        {
            this.CloudRotateRateMultiplier = 0x3f800000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
