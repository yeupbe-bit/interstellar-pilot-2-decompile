// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.CargoTransfer
// TypeDefIndex: 809
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.CargoTransfer
{
    public class CargoTransferButton : MonoBehaviour
    {
        // ---- Fields ----
        public int TransferQuantity; // 0x18
        public CargoTransferScreen TransferScreen; // 0x20

        // ---- Methods ----

        // RVA: 0x1E995F8 Offset: 0x1E995F8
        public void OnClick()
        {
            if (this.TransferScreen == 0) {
                x0 = this;
                goto L_1E99614;
            }
            Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferScreen.AddToTransfer(this.TransferScreen, this.TransferQuantity); // tail call
            return;
            L_1E99614:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E99654 Offset: 0x1E99654
        public void .ctor()
        {
            this.TransferQuantity = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
