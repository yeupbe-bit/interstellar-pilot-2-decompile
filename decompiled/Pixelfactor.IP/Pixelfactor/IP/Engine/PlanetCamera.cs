// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1342
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class PlanetCamera : MonoBehaviour
    {
        // ---- Fields ----
        private Color revertAmbientLightColor; // 0x18
        public bool ForceSectorAmbientLighting; // 0x28

        // ---- Methods ----

        // RVA: 0x1FBD794 Offset: 0x1FBD794
        private void OnPreRender()
        {
            if ((*(0x3B0B20B) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FBD7D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B20B) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FBD7D4:
            UnityEngine.RenderSettings.get_ambientLight();
            this.revertAmbientLightColor = f0;
            MEM64(this + 0x20) = f1;
            MEM64(this + 0x20) = f2;
            this.ForceSectorAmbientLighting = f3;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FBD7F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FBD7F8:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FBD8F4;
            if (this.ForceSectorAmbientLighting == 0) goto L_1FBD8F4;
            if (MEM32(x0 + 0xE0) != 0) goto L_1FBD818;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_1FBD818:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_1FBD838;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_1FBD838:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FBD84C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FBD84C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FBD900;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                goto L_1FBD874;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
            L_1FBD874:
            t1 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t1 & 1) == 0) goto L_1FBD8F4;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FBD898;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FBD898:
            if (MEM8(x21 + 0x7FB) != 0) goto L_1FBD8B4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_1FBD8B4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FBD8C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FBD8C8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FBD900;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8) == 0) goto L_1FBD900;
            UnityEngine.RenderSettings.set_ambientLight(0); // tail call
            return;
            L_1FBD8F4:
            return;
            L_1FBD900:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBD904 Offset: 0x1FBD904
        private void OnPostRender()
        {
            UnityEngine.RenderSettings.set_ambientLight(0); // tail call
            return;
        }

        // RVA: 0x1FBD914 Offset: 0x1FBD914
        public void .ctor()
        {
            this.ForceSectorAmbientLighting = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
