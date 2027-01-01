// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Scenarios
// TypeDefIndex: 980
// ============================================================================
namespace Pixelfactor.IP.Scenarios
{
    public class CustomScenarioWorld : WorldBase
    {
        // ---- Methods ----

        // RVA: 0x1ED2A00 Offset: 0x1ED2A00
        protected override void OnNewGame()
        {
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("Not supported" /* string literal */);
            System.Exception.ctor(x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Scenarios.CustomScenarioWorld.OnNewGame()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1ED2A50 Offset: 0x1ED2A50
        protected override void OnLoadGame()
        {
            if ((*(0x3B0A8AB) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1ED2A84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A8AB) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1ED2A84:
            Pixelfactor.IP.Engine.WorldBase.OnLoadGame(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1ED2AA0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1ED2AA0:
            if (*(0x3B067FB) != 0) goto L_1ED2AC0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1ED2AC0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1ED2AD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1ED2AD4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1ED2B10;
            }
            Pixelfactor.IP.Engine.EngineASX.RefreshSectorContentType(MEM64(MEM64(x0 + 0xB8) + 0x10));
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x228))(this, MEM64(MEM64(this) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM8(this + 0xB0) = 1;
            return;
            L_1ED2B10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED2B14 Offset: 0x1ED2B14
        public void .ctor()
        {
            if ((*(0x3B0A8AC) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.WorldBase));
                goto L_1ED2B48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldBase));
            *(0x3B0A8AC) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.WorldBase));
            L_1ED2B48:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1ED2B58;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1ED2B58:
            Pixelfactor.IP.Engine.WorldBase.ctor(this); // tail call
            return;
        }
    }
}
