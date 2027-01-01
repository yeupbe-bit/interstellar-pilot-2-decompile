// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Scenarios.Tutorials
// TypeDefIndex: 1005
// ============================================================================
namespace Pixelfactor.IP.Scenarios.Tutorials
{
    public class TutorialShipControls : MonoBehaviour
    {
        // ---- Fields ----
        public Action_Hud_ShowSpeech ShowSteeringMessage; // 0x18
        public Action_Hud_ShowSpeech ThrottleMessage; // 0x20
        public WorldBase WorldBase; // 0x28
        public InputActionReference ThrottleUpAction; // 0x30
        public InputActionReference ThrottleDownAction; // 0x38
        public InputActionReference TurnLeftAction; // 0x40
        public InputActionReference TurnRightAction; // 0x48

        // ---- Methods ----

        // RVA: 0x1EE1540 Offset: 0x1EE1540
        private void Awake()
        {
            if ((*(0x3B0A918) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.WorldBase.InitialisedHandler));
                goto L_1EE1580;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldBase.InitialisedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Scenarios.Tutorials.TutorialShipControls.WorldBase_Initialised()));
            *(0x3B0A918) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.WorldBase.InitialisedHandler));
            L_1EE1580:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1EE15C8;
            Pixelfactor.IP.Engine.WorldBase.InitialisedHandler.ctor(x0, this, methodof(Pixelfactor.IP.Scenarios.Tutorials.TutorialShipControls.WorldBase_Initialised()));
            if (this.WorldBase == 0) goto L_1EE15C8;
            Pixelfactor.IP.Engine.WorldBase.add_Initialised(this.WorldBase, x0); // tail call
            return;
            L_1EE15C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EE15CC Offset: 0x1EE15CC
        private void WorldBase_Initialised(WorldBase sender)
        {
            return;
        }

        // RVA: 0x1EE15D0 Offset: 0x1EE15D0
        private void CustomSetup()
        {
            return;
        }

        // RVA: 0x1EE15D4 Offset: 0x1EE15D4
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
