// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP
// TypeDefIndex: 28
// ============================================================================
namespace Pixelfactor.IP
{
    public class MainCamera : MonoBehaviour
    {
        // ---- Fields ----
        public StarParticleSystem StarParticleSystem; // 0x18
        private ShakeModule cameraShake; // 0x20

        // ---- Methods ----

        // RVA: 0x1D6A7A4 Offset: 0x1D6A7A4
        public ShakeModule get_ShakeModule()
        {
            return this.cameraShake;
        }

        // RVA: 0x1D6A7AC Offset: 0x1D6A7AC
        public Vector3 GetSectorPosition()
        {
            if ((*(0x3B09CCF) & 1) != 0) {
                x19 = this;
                goto L_1D6A7E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B09CCF) = 1;
            L_1D6A7E0:
            t1 = UnityEngine.Component.get_transform(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1D6A898;
            }
            UnityEngine.Transform.get_position(t1);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1D6A81C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1D6A81C:
            if (*(0x3B067FB) != 0) goto L_1D6A83C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1D6A83C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1D6A850;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1D6A850:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1D6A898;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                goto L_1D6A898;
            }
            t2 = UnityEngine.Component.get_transform(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8));
            if (t2 == 0) {
                x0 = t2;
                goto L_1D6A898;
            }
            t3 = UnityEngine.Transform.get_position(t2);
            return t3;
            L_1D6A898:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D6A89C Offset: 0x1D6A89C
        public void SetWorldPosition(Vector3 worldPosition)
        {
            if ((*(0x3B09CD0) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = worldPosition;
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1D6A8F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09CD0) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1D6A8F4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.cameraShake;
                goto L_1D6A908;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.cameraShake;
            L_1D6A908:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1D6A948;
            t2 = UnityEngine.Time.get_timeScale();
            if (t2 <= 0) goto L_1D6A948;
            if (this.cameraShake == 0) goto L_1D6AA18;
            f10 = (f10 + MEM32(this.cameraShake + 0x1C));
            f8 = (f8 + MEM32(this.cameraShake + 0x24));
            f9 = (f9 + MEM32(this.cameraShake + 0x20));
            L_1D6A948:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1D6A960;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1D6A960:
            if (*(0x3B067FB) != 0) goto L_1D6A980;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1D6A980:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1D6A994;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1D6A994:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1D6AA18;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                goto L_1D6A9B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
            L_1D6A9B4:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1D6AA00;
            t4 = UnityEngine.Component.get_transform(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_1D6AA18;
            }
            UnityEngine.Transform.set_position(t4, 0); // tail call
            return;
            L_1D6AA00:
            return;
            L_1D6AA18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D6AA1C Offset: 0x1D6AA1C
        public void SetSectorPosition(Vector3 sectorPosition)
        {
            if ((*(0x3B09CD1) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = sectorPosition;
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1D6AA74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09CD1) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1D6AA74:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.cameraShake;
                goto L_1D6AA88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.cameraShake;
            L_1D6AA88:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1D6AAC8;
            t2 = UnityEngine.Time.get_timeScale();
            if (t2 <= 0) goto L_1D6AAC8;
            if (this.cameraShake == 0) goto L_1D6AC0C;
            f10 = (f10 + MEM32(this.cameraShake + 0x1C));
            f8 = (f8 + MEM32(this.cameraShake + 0x24));
            f9 = (f9 + MEM32(this.cameraShake + 0x20));
            L_1D6AAC8:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1D6AAE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1D6AAE0:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_1D6AB00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_1D6AB00:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1D6AB14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1D6AB14:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1D6AC0C;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                goto L_1D6AB34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
            L_1D6AB34:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1D6ABF4;
            t4 = UnityEngine.Component.get_transform(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = t4;
                goto L_1D6AB6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = t4;
            L_1D6AB6C:
            if (MEM8(x23 + 0x7FB) != 0) goto L_1D6AB88;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_1D6AB88:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1D6AB9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1D6AB9C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1D6AC0C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                goto L_1D6AC0C;
            }
            t5 = UnityEngine.Component.get_transform(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8));
            if (t5 == 0) {
                x0 = t5;
                goto L_1D6AC0C;
            }
            t6 = UnityEngine.Transform.get_position(t5);
            if (x19 == 0) {
                x0 = t6;
                goto L_1D6AC0C;
            }
            UnityEngine.Transform.set_localPosition(x19, 0); // tail call
            return;
            L_1D6ABF4:
            return;
            L_1D6AC0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D6AC10 Offset: 0x1D6AC10
        private void Awake()
        {
            return;
        }

        // RVA: 0x1D6AC14 Offset: 0x1D6AC14
        private void Start()
        {
            if ((*(0x3B09CD2) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<ShakeModule>()));
                goto L_1D6AC48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<ShakeModule>()));
            *(0x3B09CD2) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<ShakeModule>()));
            L_1D6AC48:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.cameraShake = t1;
            IL2CPP_WRITE_BARRIER((this + 0x20), t1); // tail call
            return;
        }

        // RVA: 0x1D6AC6C Offset: 0x1D6AC6C
        private void Update()
        {
            return;
        }

        // RVA: 0x1D6AC70 Offset: 0x1D6AC70
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
