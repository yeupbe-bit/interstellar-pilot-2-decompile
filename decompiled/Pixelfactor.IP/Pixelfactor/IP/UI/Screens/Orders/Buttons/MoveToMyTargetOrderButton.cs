// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Orders.Buttons
// TypeDefIndex: 619
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Orders.Buttons
{
    public class MoveToMyTargetOrderButton : MoveToUnitOrderButton
    {
        // ---- Methods ----

        // RVA: 0x21DD778 Offset: 0x21DD778
        protected override Unit GetTargetUnit()
        {
            return Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.get_HudTarget(this); // tail call
        }

        // RVA: 0x21DD77C Offset: 0x21DD77C
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
