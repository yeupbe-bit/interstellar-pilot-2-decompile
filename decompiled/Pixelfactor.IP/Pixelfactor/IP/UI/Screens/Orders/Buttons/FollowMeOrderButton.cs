// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Orders.Buttons
// TypeDefIndex: 605
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Orders.Buttons
{
    public class FollowMeOrderButton : FollowOrderButton
    {
        // ---- Methods ----

        // RVA: 0x21DA3F8 Offset: 0x21DA3F8
        protected override Unit GetTargetUnit()
        {
            if ((*(0x3B0C4CF) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21DA428;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C4CF) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21DA428:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_21DA438;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_21DA438:
            if (*(0x3B067FB) != 0) goto L_21DA458;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21DA458:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21DA46C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21DA46C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21DA488;
            }
            return Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10)); // tail call
            L_21DA488:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21DA48C Offset: 0x21DA48C
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
