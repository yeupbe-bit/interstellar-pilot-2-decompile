// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Orders.Buttons
// TypeDefIndex: 631
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Orders.Buttons
{
    public class ProtectMeOrderButton : ProtectOrderButton
    {
        // ---- Methods ----

        // RVA: 0x21DF7E4 Offset: 0x21DF7E4
        protected override Unit GetTargetUnit()
        {
            if ((*(0x3B0C51A) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21DF814;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C51A) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21DF814:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_21DF824;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_21DF824:
            if (*(0x3B067FB) != 0) goto L_21DF844;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21DF844:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21DF858;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21DF858:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21DF874;
            }
            return Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10)); // tail call
            L_21DF874:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21DF878 Offset: 0x21DF878
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
