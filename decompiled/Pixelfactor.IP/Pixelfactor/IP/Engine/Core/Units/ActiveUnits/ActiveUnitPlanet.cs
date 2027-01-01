// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Core.Units.ActiveUnits
// TypeDefIndex: 2197
// ============================================================================
namespace Pixelfactor.IP.Engine.Core.Units.ActiveUnits
{
    public class ActiveUnitPlanet : MonoBehaviour
    {
        // ---- Fields ----
        public MeshRenderer AtmoshphereRenderer; // 0x18
        private Unit unit; // 0x20
        private UnitPlanet planetUnit; // 0x28
        public float PlanetRotation; // 0x30
        public Transform TransformTarget; // 0x38
        public Vector3 BaseRotation; // 0x40

        // ---- Methods ----

        // RVA: 0x2133914 Offset: 0x2133914
        private void Awake()
        {
            if ((*(0x3B0BE3F) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                x22 = &slot(methodof(UnityEngine.Component.GetComponentInParent<Unit>()));
                goto L_213396C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentInParent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<UnitPlanet>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BE3F) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            x22 = &slot(methodof(UnityEngine.Component.GetComponentInParent<Unit>()));
            L_213396C:
            t1 = UnityEngine.Component.GetComponentInParent<object>(this);
            this.unit = t1;
            IL2CPP_WRITE_BARRIER((this + 0x20), t1);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = (this + 0x20);
                x21 = MEM64((this + 0x20));
                goto L_21339A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = (this + 0x20);
            x21 = MEM64((this + 0x20));
            L_21339A0:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_21339DC;
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_21339F0;
            }
            t3 = UnityEngine.Component.GetComponent<object>(MEM64(x20));
            this.planetUnit = t3;
            IL2CPP_WRITE_BARRIER((this + 0x28), t3);
            L_21339DC:
            Pixelfactor.IP.Engine.Core.Units.ActiveUnits.ActiveUnitPlanet.Rotate(this); // tail call
            return;
            L_21339F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2133BFC Offset: 0x2133BFC
        private void FixedUpdate()
        {
            Pixelfactor.IP.Engine.Core.Units.ActiveUnits.ActiveUnitPlanet.Rotate(this); // tail call
            return;
        }

        // RVA: 0x21339F4 Offset: 0x21339F4
        public void Rotate()
        {
            if ((*(0x3B0BE40) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2133A40;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BE40) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2133A40:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.planetUnit;
                goto L_2133A54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.planetUnit;
            L_2133A54:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2133BE0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2133A80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2133A80:
            if (*(0x3B067FB) != 0) goto L_2133AA0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2133AA0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2133AB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2133AB4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2133BF8;
            if (this.planetUnit == 0) goto L_2133BF8;
            t2 = fmod(((MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600) * ((int)(this.PlanetRotation))) * ((int)(MEM32(this.planetUnit + 0x24)))), *(0x2B428E8));
            UnityEngine.Quaternion.Internal_FromEulerRad(0);
            t3 = UnityEngine.Quaternion.Internal_FromEulerRad(0);
            if (this.TransformTarget == 0) {
                x0 = t3;
                goto L_2133BF8;
            }
            UnityEngine.Transform.set_localRotation(this.TransformTarget, 0); // tail call
            return;
            L_2133BE0:
            return;
            L_2133BF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2133C00 Offset: 0x2133C00
        public void .ctor()
        {
            this.PlanetRotation = 0x3e800000;
            if (*(0x3B0666F) != 0) {
                x19 = this;
                goto L_2133C34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_2133C34:
            this.BaseRotation = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0x48) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
