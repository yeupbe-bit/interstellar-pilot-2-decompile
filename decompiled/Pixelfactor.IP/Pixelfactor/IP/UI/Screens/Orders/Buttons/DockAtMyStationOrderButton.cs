// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Orders.Buttons
// TypeDefIndex: 592
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Orders.Buttons
{
    public class DockAtMyStationOrderButton : DockOrderButton
    {
        // ---- Methods ----

        // RVA: 0x21D7FF8 Offset: 0x21D7FF8
        protected override Unit GetTargetUnit()
        {
            if ((*(0x3B0C4AC) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21D8034;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C4AC) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21D8034:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_21D8044;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_21D8044:
            if (*(0x3B067FB) != 0) goto L_21D8064;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21D8064:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21D8078;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21D8078:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21D80C0;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x19 = t1;
                goto L_21D80AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x19 = t1;
            L_21D80AC:
            return Pixelfactor.IP.Engine.UnitExtensions.GetDockUnit(x19); // tail call
            L_21D80C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D80C4 Offset: 0x21D80C4
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
