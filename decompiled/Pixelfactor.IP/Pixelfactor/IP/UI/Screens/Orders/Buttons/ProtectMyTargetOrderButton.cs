// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Orders.Buttons
// TypeDefIndex: 632
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Orders.Buttons
{
    public class ProtectMyTargetOrderButton : ProtectOrderButton
    {
        // ---- Methods ----

        // RVA: 0x21DF888 Offset: 0x21DF888
        protected override Unit GetTargetUnit()
        {
            return Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.get_HudTarget(this); // tail call
        }

        // RVA: 0x21DF88C Offset: 0x21DF88C
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
