// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Orders.Buttons
// TypeDefIndex: 606
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Orders.Buttons
{
    public class FollowMyTargetOrderButton : FollowOrderButton
    {
        // ---- Methods ----

        // RVA: 0x21DA49C Offset: 0x21DA49C
        protected override Unit GetTargetUnit()
        {
            return Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.get_HudTarget(this); // tail call
        }

        // RVA: 0x21DA4A0 Offset: 0x21DA4A0
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
