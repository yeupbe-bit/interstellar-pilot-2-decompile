// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Orders.Buttons
// TypeDefIndex: 608
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Orders.Buttons
{
    public interface IOrderButton
    {
        // ---- Methods ----

        public abstract void Refresh();

        public abstract NewOrderTarget get_OrderTarget();

        public abstract void set_OrderTarget(NewOrderTarget value);

        public abstract Button get_Button();

        public abstract bool get_CanStack();
    }
}
