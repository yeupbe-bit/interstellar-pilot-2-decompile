// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP
// TypeDefIndex: 17
// ============================================================================
namespace Pixelfactor.IP
{
    public class DestroyOnEngineLoad : MonoBehaviour
    {
        // ---- Fields ----
        private EngineASX engine; // 0x18

        // ---- Methods ----

        // RVA: 0x1D68B74 Offset: 0x1D68B74
        private void Update()
        {
            if ((*(0x3B09CBD) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1D68BD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.DestroyOnEngineLoad.engine_WorldLoaded()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX.WorldLoadedHandler));
            *(0x3B09CBD) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1D68BD0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0x18);
                x21 = this.engine;
                goto L_1D68BE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0x18);
            x21 = this.engine;
            L_1D68BE8:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) == 0) goto L_1D68CD8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1D68C14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1D68C14:
            if (*(0x3B067FB) != 0) goto L_1D68C34;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1D68C34:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1D68C48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1D68C48:
            MEM64(x20) = MEM64(MEM64(x0 + 0xB8) + 0x10);
            IL2CPP_WRITE_BARRIER(x20, MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(x20);
                goto L_1D68C70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(x20);
            L_1D68C70:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1D68CD8;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.EngineASX.WorldLoadedHandler));
            if (x0 == 0) goto L_1D68CE8;
            Pixelfactor.IP.Engine.EngineASX.WorldLoadedHandler.ctor(x0, this, methodof(Pixelfactor.IP.DestroyOnEngineLoad.engine_WorldLoaded()));
            if (MEM64(x20) == 0) goto L_1D68CE8;
            Pixelfactor.IP.Engine.EngineASX.add_WorldLoaded(MEM64(x20), x0); // tail call
            return;
            L_1D68CD8:
            return;
            L_1D68CE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D68CEC Offset: 0x1D68CEC
        private void engine_WorldLoaded(EngineASX sender)
        {
            if ((*(0x3B09CBE) & 1) != 0) {
                x1 = sender;
                x19 = this;
                x20 = sender;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX.WorldLoadedHandler));
                goto L_1D68D40;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.DestroyOnEngineLoad.engine_WorldLoaded()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX.WorldLoadedHandler));
            *(0x3B09CBE) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX.WorldLoadedHandler));
            L_1D68D40:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1D68DC0;
            Pixelfactor.IP.Engine.EngineASX.WorldLoadedHandler.ctor(x0, this, methodof(Pixelfactor.IP.DestroyOnEngineLoad.engine_WorldLoaded()));
            if (sender == 0) goto L_1D68DC0;
            Pixelfactor.IP.Engine.EngineASX.remove_WorldLoaded(sender, x0);
            t1 = UnityEngine.Component.get_gameObject(this);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                goto L_1D68DA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            L_1D68DA8:
            UnityEngine.Object.Destroy(x19); // tail call
            return;
            L_1D68DC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D68DC4 Offset: 0x1D68DC4
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
