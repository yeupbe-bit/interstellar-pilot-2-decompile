// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Orders.Buttons
// TypeDefIndex: 593
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Orders.Buttons
{
    public class DockAtMyTargetOrderButton : DockOrderButton
    {
        // ---- Methods ----

        // RVA: 0x21D80D4 Offset: 0x21D80D4
        protected override Unit GetTargetUnit()
        {
            return Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.get_HudTarget(this); // tail call
        }

        // RVA: 0x21D80D8 Offset: 0x21D80D8
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
